namespace SistemApotik
{
    partial class frmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mASTERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.oBATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sUPPLIERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uSERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tRANSAKSIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jUALToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bELIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lAPORANToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lAPORANJUALToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lAPORANBELIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kELUARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mASTERToolStripMenuItem,
            this.tRANSAKSIToolStripMenuItem,
            this.lAPORANToolStripMenuItem,
            this.kELUARToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(843, 28);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // mASTERToolStripMenuItem
            // 
            this.mASTERToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.oBATToolStripMenuItem,
            this.sUPPLIERToolStripMenuItem,
            this.uSERToolStripMenuItem});
            this.mASTERToolStripMenuItem.Name = "mASTERToolStripMenuItem";
            this.mASTERToolStripMenuItem.Size = new System.Drawing.Size(79, 24);
            this.mASTERToolStripMenuItem.Text = "MASTER";
            this.mASTERToolStripMenuItem.VisibleChanged += new System.EventHandler(this.mASTERToolStripMenuItem_VisibleChanged);
            // 
            // oBATToolStripMenuItem
            // 
            this.oBATToolStripMenuItem.Name = "oBATToolStripMenuItem";
            this.oBATToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.oBATToolStripMenuItem.Text = "OBAT";
            this.oBATToolStripMenuItem.Click += new System.EventHandler(this.oBATToolStripMenuItem_Click);
            // 
            // sUPPLIERToolStripMenuItem
            // 
            this.sUPPLIERToolStripMenuItem.Name = "sUPPLIERToolStripMenuItem";
            this.sUPPLIERToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.sUPPLIERToolStripMenuItem.Text = "SUPPLIER";
            this.sUPPLIERToolStripMenuItem.Click += new System.EventHandler(this.sUPPLIERToolStripMenuItem_Click);
            // 
            // uSERToolStripMenuItem
            // 
            this.uSERToolStripMenuItem.Name = "uSERToolStripMenuItem";
            this.uSERToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.uSERToolStripMenuItem.Text = "USER";
            this.uSERToolStripMenuItem.Click += new System.EventHandler(this.uSERToolStripMenuItem_Click);
            // 
            // tRANSAKSIToolStripMenuItem
            // 
            this.tRANSAKSIToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.jUALToolStripMenuItem,
            this.bELIToolStripMenuItem});
            this.tRANSAKSIToolStripMenuItem.Name = "tRANSAKSIToolStripMenuItem";
            this.tRANSAKSIToolStripMenuItem.Size = new System.Drawing.Size(100, 24);
            this.tRANSAKSIToolStripMenuItem.Text = "TRANSAKSI";
            // 
            // jUALToolStripMenuItem
            // 
            this.jUALToolStripMenuItem.Name = "jUALToolStripMenuItem";
            this.jUALToolStripMenuItem.Size = new System.Drawing.Size(124, 26);
            this.jUALToolStripMenuItem.Text = "JUAL";
            this.jUALToolStripMenuItem.Click += new System.EventHandler(this.jUALToolStripMenuItem_Click);
            // 
            // bELIToolStripMenuItem
            // 
            this.bELIToolStripMenuItem.Name = "bELIToolStripMenuItem";
            this.bELIToolStripMenuItem.Size = new System.Drawing.Size(124, 26);
            this.bELIToolStripMenuItem.Text = "BELI";
            this.bELIToolStripMenuItem.Click += new System.EventHandler(this.bELIToolStripMenuItem_Click);
            // 
            // lAPORANToolStripMenuItem
            // 
            this.lAPORANToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lAPORANJUALToolStripMenuItem,
            this.lAPORANBELIToolStripMenuItem});
            this.lAPORANToolStripMenuItem.Name = "lAPORANToolStripMenuItem";
            this.lAPORANToolStripMenuItem.Size = new System.Drawing.Size(89, 24);
            this.lAPORANToolStripMenuItem.Text = "LAPORAN";
            // 
            // lAPORANJUALToolStripMenuItem
            // 
            this.lAPORANJUALToolStripMenuItem.Name = "lAPORANJUALToolStripMenuItem";
            this.lAPORANJUALToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.lAPORANJUALToolStripMenuItem.Text = "LAPORAN JUAL";
            this.lAPORANJUALToolStripMenuItem.Click += new System.EventHandler(this.lAPORANJUALToolStripMenuItem_Click);
            // 
            // lAPORANBELIToolStripMenuItem
            // 
            this.lAPORANBELIToolStripMenuItem.Name = "lAPORANBELIToolStripMenuItem";
            this.lAPORANBELIToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.lAPORANBELIToolStripMenuItem.Text = "LAPORAN BELI";
            this.lAPORANBELIToolStripMenuItem.Click += new System.EventHandler(this.lAPORANBELIToolStripMenuItem_Click);
            // 
            // kELUARToolStripMenuItem
            // 
            this.kELUARToolStripMenuItem.ForeColor = System.Drawing.Color.Red;
            this.kELUARToolStripMenuItem.Name = "kELUARToolStripMenuItem";
            this.kELUARToolStripMenuItem.Size = new System.Drawing.Size(76, 24);
            this.kELUARToolStripMenuItem.Text = "KELUAR";
            this.kELUARToolStripMenuItem.Click += new System.EventHandler(this.kELUARToolStripMenuItem_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 532);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip.Size = new System.Drawing.Size(843, 26);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(49, 20);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(843, 558);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMenu";
            this.Text = "FORM MENU";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMenu_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem mASTERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem oBATToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sUPPLIERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem uSERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tRANSAKSIToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jUALToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bELIToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lAPORANToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lAPORANJUALToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lAPORANBELIToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kELUARToolStripMenuItem;
    }
}



