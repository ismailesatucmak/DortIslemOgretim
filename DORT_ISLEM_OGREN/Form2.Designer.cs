namespace DORT_ISLEM_OGREN
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelQuestions;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblLevelInfo;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelQuestions = new System.Windows.Forms.Panel();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblLevelInfo = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panelQuestions
            // 
            this.panelQuestions.AutoScroll = true;
            this.panelQuestions.Location = new System.Drawing.Point(12, 45);
            this.panelQuestions.Name = "panelQuestions";
            this.panelQuestions.Size = new System.Drawing.Size(540, 300);
            this.panelQuestions.TabIndex = 0;
            // 
            // lblTimer
            // 
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTimer.Location = new System.Drawing.Point(12, 9);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(200, 23);
            this.lblTimer.TabIndex = 1;
            this.lblTimer.Text = "Kalan Süre: 0s";
            // 
            // lblLevelInfo
            // 
            this.lblLevelInfo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblLevelInfo.Location = new System.Drawing.Point(220, 9);
            this.lblLevelInfo.Name = "lblLevelInfo";
            this.lblLevelInfo.Size = new System.Drawing.Size(240, 23);
            this.lblLevelInfo.TabIndex = 2;
            this.lblLevelInfo.Text = "Seviye 1 - Blok 1/4";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExit.Location = new System.Drawing.Point(480, 9);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(72, 27);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Kaydet+Çık";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form2
            // 
            this.ClientSize = new System.Drawing.Size(564, 360);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblLevelInfo);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.panelQuestions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.Text = "Dört İşlem - Oyun";
            this.ResumeLayout(false);
        }
    }
}
