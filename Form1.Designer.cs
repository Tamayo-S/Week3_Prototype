namespace Week3_Prototype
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
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            btnAdd = new Button();
            lblQueue = new Label();
            lstQueue = new ListBox();
            lblCount = new Label();
            btnRemove = new Button();
            lblStatus = new Label();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.MediumPurple;
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(834, 124);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = Color.FromArgb(211, 231, 220);
            lblSubtitle.Location = new Point(28, 65);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(281, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Organizing and manage waiting students";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(25, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(241, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Queue";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(66, 54, 80);
            lblName.Location = new Point(30, 140);
            lblName.Name = "lblName";
            lblName.Size = new Size(120, 21);
            lblName.TabIndex = 1;
            lblName.Text = "Student Name";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.Location = new Point(30, 174);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.PlaceholderText = "\tEnter student name";
            txtName.Size = new Size(350, 29);
            txtName.TabIndex = 0;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.BackColor = Color.MediumPurple;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(398, 174);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "+ Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblQueue
            // 
            lblQueue.AutoSize = true;
            lblQueue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQueue.ForeColor = Color.FromArgb(66, 54, 80);
            lblQueue.Location = new Point(30, 235);
            lblQueue.Name = "lblQueue";
            lblQueue.Size = new Size(124, 21);
            lblQueue.TabIndex = 2;
            lblQueue.Text = "Waiting Queue";
            // 
            // lstQueue
            // 
            lstQueue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstQueue.BackColor = Color.White;
            lstQueue.BorderStyle = BorderStyle.FixedSingle;
            lstQueue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstQueue.ForeColor = Color.FromArgb(66, 54, 80);
            lstQueue.FormattingEnabled = true;
            lstQueue.IntegralHeight = false;
            lstQueue.Location = new Point(30, 270);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(770, 190);
            lstQueue.TabIndex = 2;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCount.AutoSize = true;
            lblCount.ForeColor = Color.FromArgb(117, 97, 141);
            lblCount.Location = new Point(726, 238);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(74, 19);
            lblCount.TabIndex = 3;
            lblCount.Text = "0 students";
            // 
            // btnRemove
            // 
            btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRemove.BackColor = Color.FromArgb(232, 221, 248);
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemove.ForeColor = Color.FromArgb(101, 68, 155);
            btnRemove.Location = new Point(667, 466);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(133, 30);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(101, 68, 155);
            lblStatus.Location = new Point(28, 618);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(91, 19);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status: Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 246);
            ClientSize = new Size(834, 636);
            Controls.Add(lblStatus);
            Controls.Add(btnRemove);
            Controls.Add(lblCount);
            Controls.Add(lstQueue);
            Controls.Add(lblQueue);
            Controls.Add(btnAdd);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Queue Management System";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblName;
        private TextBox txtName;
        private Button btnAdd;
        private Label lblQueue;
        private ListBox lstQueue;
        private Label lblCount;
        private Button btnRemove;
        private Label lblStatus;
    }
}
