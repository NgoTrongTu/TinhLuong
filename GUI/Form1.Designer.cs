namespace TinhLuong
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
            Menu = new MenuStrip();
            chứcVụToolStripMenuItem = new ToolStripMenuItem();
            diemDanhToolStripMenuItem = new ToolStripMenuItem();
            thưởngPhạtToolStripMenuItem = new ToolStripMenuItem();
            lươngToolStripMenuItem = new ToolStripMenuItem();
            pMenu = new Panel();
            Menu.SuspendLayout();
            SuspendLayout();
            // 
            // Menu
            // 
            Menu.Items.AddRange(new ToolStripItem[] { chứcVụToolStripMenuItem, diemDanhToolStripMenuItem, thưởngPhạtToolStripMenuItem, lươngToolStripMenuItem });
            Menu.Location = new Point(0, 0);
            Menu.Name = "Menu";
            Menu.Size = new Size(800, 24);
            Menu.TabIndex = 0;
            Menu.Text = "menuStrip1";
            // 
            // chứcVụToolStripMenuItem
            // 
            chứcVụToolStripMenuItem.Name = "chứcVụToolStripMenuItem";
            chứcVụToolStripMenuItem.Size = new Size(64, 20);
            chứcVụToolStripMenuItem.Text = "Chức Vụ";
            chứcVụToolStripMenuItem.Click += chứcVụToolStripMenuItem_Click;
            // 
            // diemDanhToolStripMenuItem
            // 
            diemDanhToolStripMenuItem.Name = "diemDanhToolStripMenuItem";
            diemDanhToolStripMenuItem.Size = new Size(75, 20);
            diemDanhToolStripMenuItem.Text = "DiemDanh";
            diemDanhToolStripMenuItem.Click += diemDanhToolStripMenuItem_Click;
            // 
            // thưởngPhạtToolStripMenuItem
            // 
            thưởngPhạtToolStripMenuItem.Name = "thưởngPhạtToolStripMenuItem";
            thưởngPhạtToolStripMenuItem.Size = new Size(88, 20);
            thưởngPhạtToolStripMenuItem.Text = "Thưởng Phạt";
            thưởngPhạtToolStripMenuItem.Click += thưởngPhạtToolStripMenuItem_Click;
            // 
            // lươngToolStripMenuItem
            // 
            lươngToolStripMenuItem.Name = "lươngToolStripMenuItem";
            lươngToolStripMenuItem.Size = new Size(53, 20);
            lươngToolStripMenuItem.Text = "Lương";
            lươngToolStripMenuItem.Click += lươngToolStripMenuItem_Click;
            // 
            // pMenu
            // 
            pMenu.Dock = DockStyle.Fill;
            pMenu.Location = new Point(0, 24);
            pMenu.Name = "pMenu";
            pMenu.Size = new Size(800, 426);
            pMenu.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pMenu);
            Controls.Add(Menu);
            MainMenuStrip = Menu;
            Name = "Form1";
            Text = "Menu";
            Load += chứcVụToolStripMenuItem_Click;
            Menu.ResumeLayout(false);
            Menu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip Menu;
        private ToolStripMenuItem chứcVụToolStripMenuItem;
        private ToolStripMenuItem thưởngPhạtToolStripMenuItem;
        private ToolStripMenuItem lươngToolStripMenuItem;
        private Panel pMenu;
        private ToolStripMenuItem diemDanhToolStripMenuItem;
    }
}
