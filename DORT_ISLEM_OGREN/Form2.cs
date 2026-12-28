using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace DORT_ISLEM_OGREN
{
    public partial class Form2 : Form
    {
        private int levelNumber;
        private bool randomOps;
        private Operation? forcedOp;
        private Level currentLevel;
        private int currentBlockIndex = 0;
        private int blockSize = 5;
        private int timeLeftSeconds;
        private System.Windows.Forms.Timer uiTimer;
        private int totalCorrect = 0;
        private int totalPoints = 0;

        private Label[] lblQuestion = new Label[5];
        private TextBox[] txtAnswer = new TextBox[5];
        private Button[] btnPas = new Button[5];
        private Button[] btnCheck = new Button[5];

        public Form2(int levelNumber, bool randomOps, Operation? forcedOp)
        {
            InitializeComponent();
            this.levelNumber = levelNumber;
            this.randomOps = randomOps;
            this.forcedOp = forcedOp;
            SetupLevel();
            BuildDynamicUI();
            StartTimerForLevel();
            RenderBlock();
        }

        private void SetupLevel()
        {
            currentLevel = QuestionGenerator.CreateLevel(levelNumber, randomOps, forcedOp);
            currentBlockIndex = 0;
            totalCorrect = 0;
            totalPoints = 0;
        }

        private void BuildDynamicUI()
        {
            panelQuestions.Controls.Clear();
            int y = 10;
            for (int i = 0; i < 5; i++)
            {
                var lbl = new Label() { Left = 10, Top = y, Width = 220, Text = "Soru", Font = new System.Drawing.Font("Segoe UI", 14F) };
                var txt = new TextBox() { Left = 240, Top = y - 5, Width = 120, Font = new System.Drawing.Font("Segoe UI", 12F) };
                var pas = new Button() { Left = 370, Top = y - 5, Width = 70, Text = "PAS" };
                var chk = new Button() { Left = 450, Top = y - 5, Width = 80, Text = "Onayla" };
                int idx = i;
                pas.Click += (s, e) => OnPasClicked(idx);
                chk.Click += (s, e) => OnCheckClicked(idx);
                panelQuestions.Controls.Add(lbl);
                panelQuestions.Controls.Add(txt);
                panelQuestions.Controls.Add(pas);
                panelQuestions.Controls.Add(chk);
                lblQuestion[i] = lbl;
                txtAnswer[i] = txt;
                btnPas[i] = pas;
                btnCheck[i] = chk;
                y += 50;
            }

            lblLevelInfo.Text = $"Seviye {levelNumber} - Blok {currentBlockIndex + 1}/4";
        }

        private void StartTimerForLevel()
        {
            int baseSeconds = 90;
            timeLeftSeconds = baseSeconds + (levelNumber - 1) * 30;
            lblTimer.Text = $"Kalan Süre: {timeLeftSeconds}s";

            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 1000;
            uiTimer.Tick += UiTimer_Tick;
            uiTimer.Start();
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            timeLeftSeconds--;
            lblTimer.Text = $"Kalan Süre: {timeLeftSeconds}s";
            if (timeLeftSeconds <= 0)
            {
                uiTimer.Stop();
                FinishLevelDueToTimeout();
            }
        }

        private void FinishLevelDueToTimeout()
        {
            MessageBox.Show("Süre doldu! Bu seviye tamamlandı (zaman doldu). Doğru sayısı değerlendiriliyor.");
            EvaluateLevelEnd();
        }

        private void RenderBlock()
        {
            lblLevelInfo.Text = $"Seviye {levelNumber} - Blok {currentBlockIndex + 1}/4";
            int start = currentBlockIndex * blockSize;
            for (int i = 0; i < blockSize; i++)
            {
                var q = currentLevel.Questions[start + i];
                lblQuestion[i].Text = q.ToDisplayString();
                txtAnswer[i].Text = q.IsAnswered ? q.CorrectAnswer.ToString() : "";
                txtAnswer[i].Enabled = !q.IsAnswered;
                btnPas[i].Enabled = !q.IsAnswered;
                btnCheck[i].Enabled = !q.IsAnswered;
            }
        }

        private void OnPasClicked(int idx)
        {
            int qIndex = currentBlockIndex * blockSize + idx;
            var q = currentLevel.Questions[qIndex];
            if (q.IsPassedOnce)
            {
                q.IsAnswered = true;
                q.IsCorrect = false;
                btnPas[idx].Enabled = false;
                txtAnswer[idx].Enabled = false;
                btnCheck[idx].Enabled = false;
            }
            else
            {
                q.IsPassedOnce = true;
                txtAnswer[idx].Text = "PAS";
            }
            CheckBlockCompletion();
        }

        private void OnCheckClicked(int idx)
        {
            int qIndex = currentBlockIndex * blockSize + idx;
            var q = currentLevel.Questions[qIndex];
            if (q.IsAnswered) return;

            string txt = txtAnswer[idx].Text.Trim();
            if (string.IsNullOrEmpty(txt))
            {
                MessageBox.Show("Lütfen cevap girin ya da PAS'a basın.");
                return;
            }
            if (!int.TryParse(txt, out int val))
            {
                MessageBox.Show("Lütfen geçerli bir sayı girin.");
                return;
            }

            q.IsAnswered = true;
            q.IsCorrect = val == q.CorrectAnswer;
            if (q.IsCorrect)
            {
                totalCorrect++;
                totalPoints += PointsForLevel(levelNumber);
            }
            txtAnswer[idx].Enabled = false;
            btnPas[idx].Enabled = false;
            btnCheck[idx].Enabled = false;

            CheckBlockCompletion();
        }

        private int PointsForLevel(int lvl) => lvl * 5;

        private void CheckBlockCompletion()
        {
            int start = currentBlockIndex * blockSize;
            bool allProcessed = true;
            for (int i = 0; i < blockSize; i++)
            {
                var q = currentLevel.Questions[start + i];
                if (!q.IsAnswered && !q.IsPassedOnce) { allProcessed = false; break; }
            }

            if (allProcessed)
            {
                if (currentBlockIndex < 3)
                {
                    currentBlockIndex++;
                    RenderBlock();
                }
                else
                {
                    HandleEndOfLevel();
                }
            }
        }

        private void HandleEndOfLevel()
        {
            var pasIndices = currentLevel.Questions
                .Select((q, idx) => new { q, idx })
                .Where(x => x.q.IsPassedOnce && !x.q.IsAnswered)
                .Select(x => x.idx)
                .ToList();

            if (pasIndices.Count == 0)
            {
                EvaluateLevelEnd();
                return;
            }

            MessageBox.Show($"Seviyede {pasIndices.Count} paslanan soru var. Şimdi bunlar tekrar sorulacak. İkinci PAS yanlış sayılacak.");
            var rerunQuestions = pasIndices.Select(i => currentLevel.Questions[i]).ToList();
            ShowPasReRun(rerunQuestions);
        }

        private void ShowPasReRun(List<Question> rerunQuestions)
        {
            int pos = 0;
            while (pos < rerunQuestions.Count)
            {
                var group = rerunQuestions.Skip(pos).Take(5).ToList();
                foreach (var q in group)
                {
                    bool resolved = false;
                    while (!resolved)
                    {
                        string input = Microsoft.VisualBasic.Interaction.InputBox($"{q.ToDisplayString()}\n(Cevap girin ya da 'PAS' yazın):", "Pas tekrar", "");
                        if (string.IsNullOrEmpty(input))
                        {
                            MessageBox.Show("Boş bırakılamaz. 'PAS' yazabilirsiniz.");
                            continue;
                        }
                        if (input.Trim().ToUpper() == "PAS")
                        {
                            if (q.IsPassedOnce && !q.IsAnswered)
                            {
                                q.IsAnswered = true;
                                q.IsCorrect = false;
                                resolved = true;
                            }
                            else
                            {
                                q.IsPassedOnce = true;
                            }
                        }
                        else
                        {
                            if (int.TryParse(input.Trim(), out int val))
                            {
                                q.IsAnswered = true;
                                q.IsCorrect = (val == q.CorrectAnswer);
                                if (q.IsCorrect)
                                {
                                    totalCorrect++;
                                    totalPoints += PointsForLevel(levelNumber);
                                }
                                resolved = true;
                            }
                            else
                            {
                                MessageBox.Show("Lütfen sayı girin veya 'PAS' yazın.");
                            }
                        }
                    }
                }
                pos += 5;
            }

            EvaluateLevelEnd();
        }

        private void EvaluateLevelEnd()
        {
            uiTimer?.Stop();

            int correctCount = currentLevel.Questions.Count(q => q.IsCorrect);
            int stars = 0;
            if (correctCount >= 19) stars = 3;
            else if (correctCount >= 16) stars = 2;
            else if (correctCount >= 11) stars = 1;
            else stars = 0;

            var rec = new ScoreRecord
            {
                Player = Program.State.PlayerName,
                Level = levelNumber,
                CorrectCount = correctCount,
                Points = totalPoints,
                When = DateTime.Now,
                Stars = stars
            };

            Storage.AddScore(rec);

            if (correctCount >= 11)
            {
                if (levelNumber < GameState.MaxLevel)
                {
                    Program.State.UnlockLevel(levelNumber + 1);
                    Program.State.CurrentLevel = levelNumber + 1;
                }
            }
            Storage.SaveState(Program.State);

            MessageBox.Show($"Seviye bitti.\nDoğru: {correctCount}/20\nPuan: {totalPoints}\nYıldız: {stars}");
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Program.State.CurrentLevel = levelNumber;
            Storage.SaveState(Program.State);
            this.Close();
        }
    }
}
