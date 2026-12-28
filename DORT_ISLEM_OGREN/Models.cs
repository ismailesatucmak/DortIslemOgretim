using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DORT_ISLEM_OGREN
{
    public enum Operation { Add, Subtract, Multiply, Divide }

    public class Question
    {
        public int A { get; set; }
        public int B { get; set; }
        public Operation Op { get; set; }
        public int CorrectAnswer { get; set; }
        public bool IsPassedOnce { get; set; } = false;
        public bool IsAnswered { get; set; } = false;
        public bool IsCorrect { get; set; } = false;

        public string ToDisplayString()
        {
            string op = Op switch
            {
                Operation.Add => "+",
                Operation.Subtract => "-",
                Operation.Multiply => "×",
                Operation.Divide => "÷",
                _ => "?"
            };
            return $"{A} {op} {B} =";
        }
    }

    public class Level
    {
        public int LevelNumber { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();
    }

    public class GameState
    {
        public const int MaxLevel = 5;
        public string PlayerName { get; set; } = "";
        public int CurrentLevel { get; set; } = 1;
        public bool[] UnlockedLevels { get; set; } = new bool[MaxLevel + 1];
        public List<ScoreRecord> ScoreBoard { get; set; } = new List<ScoreRecord>();

        public GameState()
        {
            for (int i = 0; i < UnlockedLevels.Length; i++) UnlockedLevels[i] = false;
            UnlockedLevels[1] = true;
        }

        public void UnlockLevel(int lvl)
        {
            if (lvl >= 1 && lvl <= MaxLevel) UnlockedLevels[lvl] = true;
        }
    }

    public class ScoreRecord
    {
        public string Player { get; set; }
        public int Level { get; set; }
        public int CorrectCount { get; set; }
        public int Points { get; set; }
        public DateTime When { get; set; }
        public int Stars { get; set; }
    }

    public static class Storage
    {
        private static string statePath = "state.json";
        private static string scoresPath = "scores.txt";

        public static GameState LoadState()
        {
            try
            {
                if (File.Exists(statePath))
                {
                    var json = File.ReadAllText(statePath);
                    var st = JsonSerializer.Deserialize<GameState>(json);
                    if (st != null) return st;
                }
            }
            catch { }
            return new GameState();
        }

        public static void SaveState(GameState s)
        {
            try
            {
                var json = JsonSerializer.Serialize(s, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(statePath, json);
            }
            catch { }
        }

        public static void AddScore(ScoreRecord rec)
        {
            try
            {
                var line = $"{rec.When:yyyy-MM-dd HH:mm} | {rec.Player} | L{rec.Level} | Correct:{rec.CorrectCount} | Pts:{rec.Points} | Stars:{rec.Stars}";
                File.AppendAllLines(scoresPath, new[] { line });
                Program.State.ScoreBoard.Add(rec);
                SaveState(Program.State);
            }
            catch { }
        }
    }

    public static class QuestionGenerator
    {
        private static Random rnd = new Random();

        public static Question CreateQuestion(int level, Operation? forcedOp = null)
        {
            int digits = Math.Min(1 + (level - 1), 3);
            int min = (int)Math.Pow(10, digits - 1);
            int max = (int)Math.Pow(10, digits) - 1;
            if (digits == 1) { min = 1; max = 9; }

            Operation op = forcedOp ?? (Operation)rnd.Next(0, 4);

            int a, b, correct;
            switch (op)
            {
                case Operation.Add:
                    a = rnd.Next(min, max + 1);
                    b = rnd.Next(min, max + 1);
                    correct = a + b;
                    break;
                case Operation.Subtract:
                    a = rnd.Next(min, max + 1);
                    b = rnd.Next(min, Math.Min(a, max) + 1);
                    correct = a - b;
                    break;
                case Operation.Multiply:
                    a = rnd.Next(1, Math.Max(3, max / 10 + 1));
                    b = rnd.Next(1, Math.Max(3, max / 10 + 1));
                    correct = a * b;
                    break;
                case Operation.Divide:
                    b = rnd.Next(1, Math.Max(2, max / 10 + 1));
                    correct = rnd.Next(1, Math.Max(2, max / 10 + 1));
                    a = b * correct;
                    break;
                default:
                    a = 1; b = 1; correct = 2; break;
            }

            return new Question { A = a, B = b, Op = op, CorrectAnswer = correct };
        }

        public static Level CreateLevel(int levelNumber, bool randomOps, Operation? forcedOp)
        {
            var lvl = new Level { LevelNumber = levelNumber };
            for (int i = 0; i < 20; i++)
            {
                var q = CreateQuestion(levelNumber, randomOps ? null : forcedOp);
                lvl.Questions.Add(q);
            }
            return lvl;
        }
    }
}
