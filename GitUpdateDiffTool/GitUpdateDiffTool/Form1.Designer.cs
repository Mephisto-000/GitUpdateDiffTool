namespace GitUpdateDiffTool
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblRepoPath = new Label();
            txtRepoPath = new TextBox();
            btnBrowseRepo = new Button();
            lblOldCommit = new Label();
            txtOldCommit = new TextBox();
            lblNewCommit = new Label();
            txtNewCommit = new TextBox();
            lblOutputZip = new Label();
            txtOutputZip = new TextBox();
            btnBrowseOutput = new Button();
            btnCreateZip = new Button();
            txtLog = new TextBox();
            SuspendLayout();
            lblRepoPath.AutoSize = true;
            lblRepoPath.Location = new Point(12, 15);
            lblRepoPath.Name = "lblRepoPath";
            lblRepoPath.Size = new Size(67, 15);
            lblRepoPath.TabIndex = 0;
            lblRepoPath.Text = "Git 資料夾";

            txtRepoPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRepoPath.Location = new Point(12, 33);
            txtRepoPath.Name = "txtRepoPath";
            txtRepoPath.Size = new Size(650, 23);
            txtRepoPath.TabIndex = 1;

            btnBrowseRepo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseRepo.Location = new Point(668, 31);
            btnBrowseRepo.Name = "btnBrowseRepo";
            btnBrowseRepo.Size = new Size(104, 27);
            btnBrowseRepo.TabIndex = 2;
            btnBrowseRepo.Text = "選擇資料夾";
            btnBrowseRepo.UseVisualStyleBackColor = true;
            btnBrowseRepo.Click += btnBrowseRepo_Click;

            lblOldCommit.AutoSize = true;
            lblOldCommit.Location = new Point(12, 72);
            lblOldCommit.Name = "lblOldCommit";
            lblOldCommit.Size = new Size(64, 15);
            lblOldCommit.TabIndex = 3;
            lblOldCommit.Text = "舊 commit";

            txtOldCommit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtOldCommit.Location = new Point(12, 90);
            txtOldCommit.Name = "txtOldCommit";
            txtOldCommit.PlaceholderText = "例如：0000000";
            txtOldCommit.Size = new Size(760, 23);
            txtOldCommit.TabIndex = 4;

            lblNewCommit.AutoSize = true;
            lblNewCommit.Location = new Point(12, 129);
            lblNewCommit.Name = "lblNewCommit";
            lblNewCommit.Size = new Size(138, 15);
            lblNewCommit.TabIndex = 5;
            lblNewCommit.Text = "新 commit（匯出來源）";

            txtNewCommit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNewCommit.Location = new Point(12, 147);
            txtNewCommit.Name = "txtNewCommit";
            txtNewCommit.PlaceholderText = "例如：1111111 或 HEAD";
            txtNewCommit.Size = new Size(760, 23);
            txtNewCommit.TabIndex = 6;

            lblOutputZip.AutoSize = true;
            lblOutputZip.Location = new Point(12, 186);
            lblOutputZip.Name = "lblOutputZip";
            lblOutputZip.Size = new Size(61, 15);
            lblOutputZip.TabIndex = 7;
            lblOutputZip.Text = "輸出 ZIP";

            txtOutputZip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtOutputZip.Location = new Point(12, 204);
            txtOutputZip.Name = "txtOutputZip";
            txtOutputZip.Size = new Size(650, 23);
            txtOutputZip.TabIndex = 8;

            btnBrowseOutput.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseOutput.Location = new Point(668, 202);
            btnBrowseOutput.Name = "btnBrowseOutput";
            btnBrowseOutput.Size = new Size(104, 27);
            btnBrowseOutput.TabIndex = 9;
            btnBrowseOutput.Text = "另存為";
            btnBrowseOutput.UseVisualStyleBackColor = true;
            btnBrowseOutput.Click += btnBrowseOutput_Click;

            btnCreateZip.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateZip.Location = new Point(648, 244);
            btnCreateZip.Name = "btnCreateZip";
            btnCreateZip.Size = new Size(124, 34);
            btnCreateZip.TabIndex = 10;
            btnCreateZip.Text = "建立差異 ZIP";
            btnCreateZip.UseVisualStyleBackColor = true;
            btnCreateZip.Click += btnCreateZip_Click;

            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.Location = new Point(12, 294);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(760, 155);
            txtLog.TabIndex = 11;

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(txtLog);
            Controls.Add(btnCreateZip);
            Controls.Add(btnBrowseOutput);
            Controls.Add(txtOutputZip);
            Controls.Add(lblOutputZip);
            Controls.Add(txtNewCommit);
            Controls.Add(lblNewCommit);
            Controls.Add(txtOldCommit);
            Controls.Add(lblOldCommit);
            Controls.Add(btnBrowseRepo);
            Controls.Add(txtRepoPath);
            Controls.Add(lblRepoPath);
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Git Update Diff Tool";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRepoPath;
        private TextBox txtRepoPath;
        private Button btnBrowseRepo;
        private Label lblOldCommit;
        private TextBox txtOldCommit;
        private Label lblNewCommit;
        private TextBox txtNewCommit;
        private Label lblOutputZip;
        private TextBox txtOutputZip;
        private Button btnBrowseOutput;
        private Button btnCreateZip;
        private TextBox txtLog;
    }
}
