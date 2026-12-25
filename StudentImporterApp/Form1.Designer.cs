namespace StudentImporterApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblValidTitle;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label lblErrorTitle;
        private System.Windows.Forms.ListBox lstErrors;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnLoad = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblValidTitle = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.lblErrorTitle = new System.Windows.Forms.Label();
            this.lstErrors = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(760, 480);
            this.Text = "Tələbə Siyahısı İdxalçısı (Bonus Tapşırıq)";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);

            this.btnLoad.Text = "Faylı yüklə";
            this.btnLoad.Location = new System.Drawing.Point(20, 18);
            this.btnLoad.Size = new System.Drawing.Size(140, 34);
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            this.lblStatus.Text = "Hazır";
            this.lblStatus.Location = new System.Drawing.Point(175, 25);
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            this.lblValidTitle.Text = "Düzgün tələbələr:";
            this.lblValidTitle.Location = new System.Drawing.Point(20, 68);
            this.lblValidTitle.AutoSize = true;

            this.dgvStudents.Location = new System.Drawing.Point(20, 92);
            this.dgvStudents.Size = new System.Drawing.Size(720, 185);
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.lblErrorTitle.Text = "Xətalı elementlər:";
            this.lblErrorTitle.Location = new System.Drawing.Point(20, 290);
            this.lblErrorTitle.AutoSize = true;

            this.lstErrors.Location = new System.Drawing.Point(20, 314);
            this.lstErrors.Size = new System.Drawing.Size(720, 145);

            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblValidTitle);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.lblErrorTitle);
            this.Controls.Add(this.lstErrors);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
