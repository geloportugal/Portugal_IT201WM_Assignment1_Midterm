namespace GradeComputationSystem
{
    partial class Form1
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
        /// Required method for Designer support.
        /// Do not modify the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPrelim = new System.Windows.Forms.TabPage();
            this.flpPrelim = new System.Windows.Forms.FlowLayoutPanel();
            this.tabMidterm = new System.Windows.Forms.TabPage();
            this.flpMidterm = new System.Windows.Forms.FlowLayoutPanel();
            this.tabFinals = new System.Windows.Forms.TabPage();
            this.flpFinals = new System.Windows.Forms.FlowLayoutPanel();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtFinalComputedGrade = new System.Windows.Forms.TextBox();
            this.lblFinalComputedGrade = new System.Windows.Forms.Label();
            this.txtFinalsGrade = new System.Windows.Forms.TextBox();
            this.lblFinalsGrade = new System.Windows.Forms.Label();
            this.txtMidtermGrade = new System.Windows.Forms.TextBox();
            this.lblMidtermGrade = new System.Windows.Forms.Label();
            this.txtPrelimGrade = new System.Windows.Forms.TextBox();
            this.lblPrelimGrade = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCompute = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabPrelim.SuspendLayout();
            this.tabMidterm.SuspendLayout();
            this.tabFinals.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(87)))), ((int)(((byte)(129)))));
            this.pnlTop.Controls.Add(this.lblSubtitle);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1384, 86);
            this.pnlTop.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSubtitle.Location = new System.Drawing.Point(28, 49);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(399, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Control Structures and Exception Handling in C# Windows Forms";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(324, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Grade Computation System";
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPrelim);
            this.tabControlMain.Controls.Add(this.tabMidterm);
            this.tabControlMain.Controls.Add(this.tabFinals);
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControlMain.Location = new System.Drawing.Point(12, 92);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1082, 642);
            this.tabControlMain.TabIndex = 1;
            // 
            // tabPrelim
            // 
            this.tabPrelim.Controls.Add(this.flpPrelim);
            this.tabPrelim.Location = new System.Drawing.Point(4, 26);
            this.tabPrelim.Name = "tabPrelim";
            this.tabPrelim.Padding = new System.Windows.Forms.Padding(3);
            this.tabPrelim.Size = new System.Drawing.Size(1074, 612);
            this.tabPrelim.TabIndex = 0;
            this.tabPrelim.Text = "Prelim";
            this.tabPrelim.UseVisualStyleBackColor = true;
            // 
            // flpPrelim
            // 
            this.flpPrelim.AutoScroll = true;
            this.flpPrelim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.flpPrelim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpPrelim.Location = new System.Drawing.Point(3, 3);
            this.flpPrelim.Name = "flpPrelim";
            this.flpPrelim.Padding = new System.Windows.Forms.Padding(10);
            this.flpPrelim.Size = new System.Drawing.Size(1068, 606);
            this.flpPrelim.TabIndex = 0;
            // 
            // tabMidterm
            // 
            this.tabMidterm.Controls.Add(this.flpMidterm);
            this.tabMidterm.Location = new System.Drawing.Point(4, 26);
            this.tabMidterm.Name = "tabMidterm";
            this.tabMidterm.Padding = new System.Windows.Forms.Padding(3);
            this.tabMidterm.Size = new System.Drawing.Size(1074, 612);
            this.tabMidterm.TabIndex = 1;
            this.tabMidterm.Text = "Midterm";
            this.tabMidterm.UseVisualStyleBackColor = true;
            // 
            // flpMidterm
            // 
            this.flpMidterm.AutoScroll = true;
            this.flpMidterm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.flpMidterm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMidterm.Location = new System.Drawing.Point(3, 3);
            this.flpMidterm.Name = "flpMidterm";
            this.flpMidterm.Padding = new System.Windows.Forms.Padding(10);
            this.flpMidterm.Size = new System.Drawing.Size(1068, 606);
            this.flpMidterm.TabIndex = 0;
            // 
            // tabFinals
            // 
            this.tabFinals.Controls.Add(this.flpFinals);
            this.tabFinals.Location = new System.Drawing.Point(4, 26);
            this.tabFinals.Name = "tabFinals";
            this.tabFinals.Padding = new System.Windows.Forms.Padding(3);
            this.tabFinals.Size = new System.Drawing.Size(1074, 612);
            this.tabFinals.TabIndex = 2;
            this.tabFinals.Text = "Finals";
            this.tabFinals.UseVisualStyleBackColor = true;
            // 
            // flpFinals
            // 
            this.flpFinals.AutoScroll = true;
            this.flpFinals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.flpFinals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFinals.Location = new System.Drawing.Point(3, 3);
            this.flpFinals.Name = "flpFinals";
            this.flpFinals.Padding = new System.Windows.Forms.Padding(10);
            this.flpFinals.Size = new System.Drawing.Size(1068, 606);
            this.flpFinals.TabIndex = 0;
            // 
            // grpSummary
            // 
            this.grpSummary.BackColor = System.Drawing.Color.White;
            this.grpSummary.Controls.Add(this.lblRemarks);
            this.grpSummary.Controls.Add(this.txtFinalComputedGrade);
            this.grpSummary.Controls.Add(this.lblFinalComputedGrade);
            this.grpSummary.Controls.Add(this.txtFinalsGrade);
            this.grpSummary.Controls.Add(this.lblFinalsGrade);
            this.grpSummary.Controls.Add(this.txtMidtermGrade);
            this.grpSummary.Controls.Add(this.lblMidtermGrade);
            this.grpSummary.Controls.Add(this.txtPrelimGrade);
            this.grpSummary.Controls.Add(this.lblPrelimGrade);
            this.grpSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSummary.Location = new System.Drawing.Point(1107, 93);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new System.Drawing.Size(265, 326);
            this.grpSummary.TabIndex = 2;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Computed Results";
            // 
            // lblRemarks
            // 
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRemarks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.lblRemarks.Location = new System.Drawing.Point(18, 279);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(77, 20);
            this.lblRemarks.TabIndex = 8;
            this.lblRemarks.Text = "Remarks:";
            // 
            // txtFinalComputedGrade
            // 
            this.txtFinalComputedGrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtFinalComputedGrade.Location = new System.Drawing.Point(22, 231);
            this.txtFinalComputedGrade.Name = "txtFinalComputedGrade";
            this.txtFinalComputedGrade.ReadOnly = true;
            this.txtFinalComputedGrade.Size = new System.Drawing.Size(220, 25);
            this.txtFinalComputedGrade.TabIndex = 7;
            // 
            // lblFinalComputedGrade
            // 
            this.lblFinalComputedGrade.AutoSize = true;
            this.lblFinalComputedGrade.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFinalComputedGrade.Location = new System.Drawing.Point(19, 211);
            this.lblFinalComputedGrade.Name = "lblFinalComputedGrade";
            this.lblFinalComputedGrade.Size = new System.Drawing.Size(130, 15);
            this.lblFinalComputedGrade.TabIndex = 6;
            this.lblFinalComputedGrade.Text = "Final Computed Grade";
            // 
            // txtFinalsGrade
            // 
            this.txtFinalsGrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtFinalsGrade.Location = new System.Drawing.Point(22, 170);
            this.txtFinalsGrade.Name = "txtFinalsGrade";
            this.txtFinalsGrade.ReadOnly = true;
            this.txtFinalsGrade.Size = new System.Drawing.Size(220, 25);
            this.txtFinalsGrade.TabIndex = 5;
            // 
            // lblFinalsGrade
            // 
            this.lblFinalsGrade.AutoSize = true;
            this.lblFinalsGrade.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFinalsGrade.Location = new System.Drawing.Point(19, 150);
            this.lblFinalsGrade.Name = "lblFinalsGrade";
            this.lblFinalsGrade.Size = new System.Drawing.Size(68, 15);
            this.lblFinalsGrade.TabIndex = 4;
            this.lblFinalsGrade.Text = "Finals Grade";
            // 
            // txtMidtermGrade
            // 
            this.txtMidtermGrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtMidtermGrade.Location = new System.Drawing.Point(22, 109);
            this.txtMidtermGrade.Name = "txtMidtermGrade";
            this.txtMidtermGrade.ReadOnly = true;
            this.txtMidtermGrade.Size = new System.Drawing.Size(220, 25);
            this.txtMidtermGrade.TabIndex = 3;
            // 
            // lblMidtermGrade
            // 
            this.lblMidtermGrade.AutoSize = true;
            this.lblMidtermGrade.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMidtermGrade.Location = new System.Drawing.Point(19, 89);
            this.lblMidtermGrade.Name = "lblMidtermGrade";
            this.lblMidtermGrade.Size = new System.Drawing.Size(86, 15);
            this.lblMidtermGrade.TabIndex = 2;
            this.lblMidtermGrade.Text = "Midterm Grade";
            // 
            // txtPrelimGrade
            // 
            this.txtPrelimGrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtPrelimGrade.Location = new System.Drawing.Point(22, 48);
            this.txtPrelimGrade.Name = "txtPrelimGrade";
            this.txtPrelimGrade.ReadOnly = true;
            this.txtPrelimGrade.Size = new System.Drawing.Size(220, 25);
            this.txtPrelimGrade.TabIndex = 1;
            // 
            // lblPrelimGrade
            // 
            this.lblPrelimGrade.AutoSize = true;
            this.lblPrelimGrade.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrelimGrade.Location = new System.Drawing.Point(19, 28);
            this.lblPrelimGrade.Name = "lblPrelimGrade";
            this.lblPrelimGrade.Size = new System.Drawing.Size(72, 15);
            this.lblPrelimGrade.TabIndex = 0;
            this.lblPrelimGrade.Text = "Prelim Grade";
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnExit);
            this.panelButtons.Controls.Add(this.btnClear);
            this.panelButtons.Controls.Add(this.btnCompute);
            this.panelButtons.Location = new System.Drawing.Point(1107, 435);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(265, 163);
            this.panelButtons.TabIndex = 3;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(22, 109);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(220, 40);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(22, 59);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(220, 40);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnCompute
            // 
            this.btnCompute.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnCompute.FlatAppearance.BorderSize = 0;
            this.btnCompute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompute.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCompute.ForeColor = System.Drawing.Color.White;
            this.btnCompute.Location = new System.Drawing.Point(22, 9);
            this.btnCompute.Name = "btnCompute";
            this.btnCompute.Size = new System.Drawing.Size(220, 40);
            this.btnCompute.TabIndex = 0;
            this.btnCompute.Text = "Compute";
            this.btnCompute.UseVisualStyleBackColor = false;
            this.btnCompute.Click += new System.EventHandler(this.btnCompute_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1384, 746);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.grpSummary);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grade Computation System";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabPrelim.ResumeLayout(false);
            this.tabMidterm.ResumeLayout(false);
            this.tabFinals.ResumeLayout(false);
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPrelim;
        private System.Windows.Forms.TabPage tabMidterm;
        private System.Windows.Forms.TabPage tabFinals;
        private System.Windows.Forms.FlowLayoutPanel flpPrelim;
        private System.Windows.Forms.FlowLayoutPanel flpMidterm;
        private System.Windows.Forms.FlowLayoutPanel flpFinals;
        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.TextBox txtPrelimGrade;
        private System.Windows.Forms.Label lblPrelimGrade;
        private System.Windows.Forms.TextBox txtMidtermGrade;
        private System.Windows.Forms.Label lblMidtermGrade;
        private System.Windows.Forms.TextBox txtFinalsGrade;
        private System.Windows.Forms.Label lblFinalsGrade;
        private System.Windows.Forms.TextBox txtFinalComputedGrade;
        private System.Windows.Forms.Label lblFinalComputedGrade;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnCompute;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
    }
}
