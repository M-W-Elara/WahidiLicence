namespace WahidiLicence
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
            frmLicenseAgreement = new Label();
            lblCompany = new Label();
            lblUsers = new Label();
            txtCompanyName = new TextBox();
            txtNumberOfUsers = new TextBox();
            lstOutput = new ListBox();
            btnCal = new Button();
            btnClear = new Button();
            btnQuit = new Button();
            grpSupport = new GroupBox();
            rdoPremiumSupport = new RadioButton();
            rdoStandardSupport = new RadioButton();
            rdoNoSupport = new RadioButton();
            openFileDialog1 = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            transactionsToolStripMenuItem = new ToolStripMenuItem();
            displayTransactionsToolStripMenuItem = new ToolStripMenuItem();
            grpSupport.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // frmLicenseAgreement
            // 
            frmLicenseAgreement.AutoSize = true;
            frmLicenseAgreement.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            frmLicenseAgreement.Location = new Point(199, 59);
            frmLicenseAgreement.Name = "frmLicenseAgreement";
            frmLicenseAgreement.Size = new Size(227, 21);
            frmLicenseAgreement.TabIndex = 0;
            frmLicenseAgreement.Text = "Software License Agreement";
            // 
            // lblCompany
            // 
            lblCompany.AutoSize = true;
            lblCompany.Location = new Point(149, 130);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(97, 15);
            lblCompany.TabIndex = 1;
            lblCompany.Text = "Company Name:";
            // 
            // lblUsers
            // 
            lblUsers.AutoSize = true;
            lblUsers.Location = new Point(149, 165);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(99, 15);
            lblUsers.TabIndex = 2;
            lblUsers.Text = "Number of Users:";
            lblUsers.Click += lblUsers_Click;
            // 
            // txtCompanyName
            // 
            txtCompanyName.Location = new Point(282, 130);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(100, 23);
            txtCompanyName.TabIndex = 3;
            txtCompanyName.Enter += txtCompanyName_Enter;
            txtCompanyName.Leave += txtCompanyName_Leave;
            // 
            // txtNumberOfUsers
            // 
            txtNumberOfUsers.BackColor = Color.White;
            txtNumberOfUsers.ForeColor = SystemColors.WindowText;
            txtNumberOfUsers.Location = new Point(282, 165);
            txtNumberOfUsers.Name = "txtNumberOfUsers";
            txtNumberOfUsers.Size = new Size(100, 23);
            txtNumberOfUsers.TabIndex = 4;
            txtNumberOfUsers.Enter += txtNumberOfUsers_Enter;
            txtNumberOfUsers.Leave += txtNumberOfUsers_Leave;
            // 
            // lstOutput
            // 
            lstOutput.FormattingEnabled = true;
            lstOutput.Location = new Point(160, 397);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(261, 124);
            lstOutput.TabIndex = 5;
            lstOutput.TabStop = false;
            // 
            // btnCal
            // 
            btnCal.Location = new Point(78, 335);
            btnCal.Name = "btnCal";
            btnCal.Size = new Size(97, 59);
            btnCal.TabIndex = 6;
            btnCal.Text = "Calculate && &Display";
            btnCal.UseVisualStyleBackColor = true;
            btnCal.Click += btnCal_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(231, 335);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(97, 56);
            btnClear.TabIndex = 7;
            btnClear.Text = "C&lear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnQuit
            // 
            btnQuit.Location = new Point(391, 335);
            btnQuit.Name = "btnQuit";
            btnQuit.Size = new Size(97, 56);
            btnQuit.TabIndex = 8;
            btnQuit.Text = "&Quit";
            btnQuit.UseVisualStyleBackColor = true;
            btnQuit.Click += btnQuit_Click;
            // 
            // grpSupport
            // 
            grpSupport.Controls.Add(rdoPremiumSupport);
            grpSupport.Controls.Add(rdoStandardSupport);
            grpSupport.Controls.Add(rdoNoSupport);
            grpSupport.Location = new Point(149, 206);
            grpSupport.Name = "grpSupport";
            grpSupport.Size = new Size(261, 109);
            grpSupport.TabIndex = 9;
            grpSupport.TabStop = false;
            grpSupport.Text = "Software Support Options";
            grpSupport.Enter += grpSupport_Enter;
            // 
            // rdoPremiumSupport
            // 
            rdoPremiumSupport.AutoSize = true;
            rdoPremiumSupport.Location = new Point(10, 75);
            rdoPremiumSupport.Name = "rdoPremiumSupport";
            rdoPremiumSupport.Size = new Size(119, 19);
            rdoPremiumSupport.TabIndex = 2;
            rdoPremiumSupport.TabStop = true;
            rdoPremiumSupport.Text = "Premium Support";
            rdoPremiumSupport.UseVisualStyleBackColor = true;
            rdoPremiumSupport.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // rdoStandardSupport
            // 
            rdoStandardSupport.AutoSize = true;
            rdoStandardSupport.Location = new Point(10, 50);
            rdoStandardSupport.Name = "rdoStandardSupport";
            rdoStandardSupport.Size = new Size(117, 19);
            rdoStandardSupport.TabIndex = 1;
            rdoStandardSupport.TabStop = true;
            rdoStandardSupport.Text = "Standard Support";
            rdoStandardSupport.UseVisualStyleBackColor = true;
            rdoStandardSupport.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rdoNoSupport
            // 
            rdoNoSupport.AutoSize = true;
            rdoNoSupport.Location = new Point(10, 25);
            rdoNoSupport.Name = "rdoNoSupport";
            rdoNoSupport.Size = new Size(86, 19);
            rdoNoSupport.TabIndex = 0;
            rdoNoSupport.TabStop = true;
            rdoNoSupport.Text = "No Support";
            rdoNoSupport.UseVisualStyleBackColor = true;
            rdoNoSupport.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { transactionsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 10;
            menuStrip1.Text = "menuStrip1";
            // 
            // transactionsToolStripMenuItem
            // 
            transactionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { displayTransactionsToolStripMenuItem });
            transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            transactionsToolStripMenuItem.Size = new Size(85, 20);
            transactionsToolStripMenuItem.Text = "Transactions";
            transactionsToolStripMenuItem.Click += transactionsToolStripMenuItem_Click;
            // 
            // displayTransactionsToolStripMenuItem
            // 
            displayTransactionsToolStripMenuItem.Name = "displayTransactionsToolStripMenuItem";
            displayTransactionsToolStripMenuItem.Size = new Size(181, 22);
            displayTransactionsToolStripMenuItem.Text = "Display Transactions";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 609);
            Controls.Add(grpSupport);
            Controls.Add(btnQuit);
            Controls.Add(btnClear);
            Controls.Add(btnCal);
            Controls.Add(lstOutput);
            Controls.Add(txtNumberOfUsers);
            Controls.Add(txtCompanyName);
            Controls.Add(lblUsers);
            Controls.Add(lblCompany);
            Controls.Add(frmLicenseAgreement);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Mahnaaz (Elara) Wahidi";
            Load += Form1_Load;
            grpSupport.ResumeLayout(false);
            grpSupport.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label frmLicenseAgreement;
        private Label lblCompany;
        private Label lblUsers;
        private TextBox txtCompanyName;
        private TextBox txtNumberOfUsers;
        private ListBox lstOutput;
        private Button btnCal;
        private Button btnClear;
        private Button btnQuit;
        private GroupBox grpSupport;
        private RadioButton rdoPremiumSupport;
        private RadioButton rdoStandardSupport;
        private RadioButton rdoNoSupport;
        private OpenFileDialog openFileDialog1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem transactionsToolStripMenuItem;
        private ToolStripMenuItem displayTransactionsToolStripMenuItem;
    }
}
