using System;
using System.Windows.Forms;

namespace DORT_ISLEM_OGREN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitUI();
        }

        private void InitUI()
        {
            cmbOperation.Items.Clear();
            cmbOperation.Items.Add("Rastgele");
            cmbOperation.Items.Add("Toplama");
            cmbOperation.Items.Add("Çıkarma");
            cmbOperation.Items.Add("Çarpma");
            cmbOperation.Items.Add("Bölme");
            cmbOperation.SelectedIndex = 0;

            var s = Program.State;
            lblCurrentLevel.Text = $"Güncel Seviye: {s.CurrentLevel}";
            txtName.Text = s.PlayerName ?? "";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            var name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Lütfen isim girin.");
                return;
            }

            Program.State.PlayerName = name;
            Storage.SaveState(Program.State);

            bool randomOps = cmbOperation.SelectedIndex == 0;
            Operation? op = null;
            if (!randomOps)
            {
                switch (cmbOperation.SelectedItem.ToString())
                {
                    case "Toplama": op = Operation.Add; break;
                    case "Çıkarma": op = Operation.Subtract; break;
                    case "Çarpma": op = Operation.Multiply; break;
                    case "Bölme": op = Operation.Divide; break;
                }
            }

            int lvl = Program.State.CurrentLevel;
            if (!Program.State.UnlockedLevels[lvl])
            {
                MessageBox.Show($"Seviye {lvl} kilitli. Lütfen önce bir üst seviyeyi açın.");
                return;
            }

            var gameForm = new Form2(lvl, randomOps, op);
            this.Hide();
            gameForm.FormClosed += (s, ev) => { this.Show(); lblCurrentLevel.Text = $"Güncel Seviye: {Program.State.CurrentLevel}"; };
            gameForm.Show();
        }

        private void btnLoadState_Click(object sender, EventArgs e)
        {
            Program.State = Storage.LoadState();
            InitUI();
            MessageBox.Show("Kayıtlar yüklendi.");
        }
    }
}
