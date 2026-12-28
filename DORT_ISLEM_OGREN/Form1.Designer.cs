namespace DORT_ISLEM_OGREN
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cmbOperation;
        private System.Windows.Forms.Label lblCurrentLevel;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnLoadState;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.cmbOperation = new System.Windows.Forms.ComboBox();
            this.lblCurrentLevel = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnLoadState = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtName.Location = new System.Drawing.Point(14, 14);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(260, 29);
            this.txtName.TabIndex = 0;
            this.txtName.PlaceholderText = "İsim Soyisim";
            // 
            // cmbOperation
            // 
            this.cmbOperation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperation.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbOperation.Location = new System.Drawing.Point(14, 54);
            this.cmbOperation.Name = "cmbOperation";
            this.cmbOperation.Size = new System.Drawing.Size(260, 29);
            this.cmbOperation.TabIndex = 1;
            // 
            // lblCurrentLevel
            // 
            this.lblCurrentLevel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCurrentLevel.Location = new System.Drawing.Point(14, 98);
            this.lblCurrentLevel.Name = "lblCurrentLevel";
            this.lblCurrentLevel.Size = new System.Drawing.Size(260, 23);
            this.lblCurrentLevel.TabIndex = 2;
            this.lblCurrentLevel.Text = "Güncel Seviye: 1";
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnStart.Location = new System.Drawing.Point(14, 130);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(120, 36);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "Başlat";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnLoadState
            // 
            this.btnLoadState.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLoadState.Location = new System.Drawing.Point(154, 130);
            this.btnLoadState.Name = "btnLoadState";
            this.btnLoadState.Size = new System.Drawing.Size(120, 36);
            this.btnLoadState.TabIndex = 4;
            this.btnLoadState.Text = "Kayıtları Yükle";
            this.btnLoadState.UseVisualStyleBackColor = true;
            this.btnLoadState.Click += new System.EventHandler(this.btnLoadState_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(292, 186);
            this.Controls.Add(this.btnLoadState);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblCurrentLevel);
            this.Controls.Add(this.cmbOperation);
            this.Controls.Add(this.txtName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Dört İşlem - Başlangıç";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
