namespace WinFormsApp.MDIForm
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
            menuStrip1 = new MenuStrip();
            Me = new ToolStripMenuItem();
            mnuMax = new ToolStripMenuItem();
            mnuMinimize = new ToolStripMenuItem();
            mnuNormal = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            mnuClose = new ToolStripMenuItem();
            mnuCloseall = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            menuA = new ToolStripMenuItem();
            MenuB = new ToolStripMenuItem();
            menuC = new ToolStripMenuItem();
            จดเรยงฟอรToolStripMenuItem = new ToolStripMenuItem();
            mnunumCascade = new ToolStripMenuItem();
            mnuhorizontal = new ToolStripMenuItem();
            mnuvertical = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { Me, menuA, MenuB, menuC, จดเรยงฟอรToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // Me
            // 
            Me.DropDownItems.AddRange(new ToolStripItem[] { mnuMax, mnuMinimize, mnuNormal, toolStripSeparator2, mnuClose, mnuCloseall, toolStripSeparator1, mnuExit });
            Me.Name = "Me";
            Me.Size = new Size(55, 24);
            Me.Text = "ฟอร์ม";
            // 
            // mnuMax
            // 
            mnuMax.Name = "mnuMax";
            mnuMax.Size = new Size(251, 26);
            mnuMax.Text = "ขยาย (Maxminal)";
            mnuMax.Click += mnuMax_Click;
            // 
            // mnuMinimize
            // 
            mnuMinimize.Name = "mnuMinimize";
            mnuMinimize.Size = new Size(251, 26);
            mnuMinimize.Text = "ย่อ (Mininum)";
            mnuMinimize.Click += mnuMinimize_Click;
            // 
            // mnuNormal
            // 
            mnuNormal.Name = "mnuNormal";
            mnuNormal.Size = new Size(251, 26);
            mnuNormal.Text = "ปกติ (normal)";
            mnuNormal.Click += mnuNormal_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(248, 6);
            // 
            // mnuClose
            // 
            mnuClose.Name = "mnuClose";
            mnuClose.Size = new Size(251, 26);
            mnuClose.Text = "ปิดฟอร์ม (close)";
            mnuClose.Click += mnuClose_Click;
            // 
            // mnuCloseall
            // 
            mnuCloseall.Name = "mnuCloseall";
            mnuCloseall.Size = new Size(251, 26);
            mnuCloseall.Text = "ปิดฟอร์มทั้งหมด (close all)";
            mnuCloseall.Click += mnuCloseall_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(248, 6);
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(251, 26);
            mnuExit.Text = "ปิดโปรแกรม (Exit)";
            mnuExit.Click += mnuExit_Click;
            // 
            // menuA
            // 
            menuA.Name = "menuA";
            menuA.Size = new Size(69, 24);
            menuA.Text = "ฟอร์ม A";
            menuA.Click += menuA_Click;
            // 
            // MenuB
            // 
            MenuB.Name = "MenuB";
            MenuB.Size = new Size(68, 24);
            MenuB.Text = "ฟอร์ม B";
            MenuB.Click += MenuB_Click;
            // 
            // menuC
            // 
            menuC.Name = "menuC";
            menuC.Size = new Size(68, 24);
            menuC.Text = "ฟอร์ม C";
            menuC.Click += menuC_Click;
            // 
            // จดเรยงฟอรToolStripMenuItem
            // 
            จดเรยงฟอรToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnunumCascade, mnuhorizontal, mnuvertical });
            จดเรยงฟอรToolStripMenuItem.Name = "จดเรยงฟอรToolStripMenuItem";
            จดเรยงฟอรToolStripMenuItem.Size = new Size(96, 24);
            จดเรยงฟอรToolStripMenuItem.Text = "จัดเรียงฟอร์ม";
            // 
            // mnunumCascade
            // 
            mnunumCascade.Name = "mnunumCascade";
            mnunumCascade.Size = new Size(246, 26);
            mnunumCascade.Text = "เรียงลำดับ (Cascade)";
            mnunumCascade.Click += mnunumlist_Click;
            // 
            // mnuhorizontal
            // 
            mnuhorizontal.Name = "mnuhorizontal";
            mnuhorizontal.Size = new Size(246, 26);
            mnuhorizontal.Text = "เรียงแนวนอน (horizontal)";
            mnuhorizontal.Click += mnuhorizontal_Click;
            // 
            // mnuvertical
            // 
            mnuvertical.Name = "mnuvertical";
            mnuvertical.Size = new Size(246, 26);
            mnuvertical.Text = "เรียงแนวตั้ง (vertical)";
            mnuvertical.Click += mnuvertical_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "test";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem Me;
        private ToolStripMenuItem menuA;
        private ToolStripMenuItem MenuB;
        private ToolStripMenuItem menuC;
        private ToolStripMenuItem mnuMax;
        private ToolStripMenuItem mnuMinimize;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuNormal;
        private ToolStripMenuItem mnuClose;
        private ToolStripMenuItem mnuCloseall;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem จดเรยงฟอรToolStripMenuItem;
        private ToolStripMenuItem mnunumCascade;
        private ToolStripMenuItem mnuhorizontal;
        private ToolStripMenuItem mnuvertical;
    }
}
