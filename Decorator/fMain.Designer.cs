namespace Decorator
{
    partial class fMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.picCanvas = new System.Windows.Forms.PictureBox();
            this.panLeft = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbInfo = new System.Windows.Forms.Label();
            this.lbChain = new System.Windows.Forms.Label();
            this.Очистити = new System.Windows.Forms.Button();
            this.Показати = new System.Windows.Forms.Button();
            this.gboxStats = new System.Windows.Forms.GroupBox();
            this.chkVisual = new System.Windows.Forms.CheckBox();
            this.chkConsole = new System.Windows.Forms.CheckBox();
            this.gboxTriangle = new System.Windows.Forms.GroupBox();
            this.nudHeight = new System.Windows.Forms.NumericUpDown();
            this.nudBase = new System.Windows.Forms.NumericUpDown();
            this.panColor = new System.Windows.Forms.Panel();
            this.btnColor = new System.Windows.Forms.Button();
            this.lbHeight = new System.Windows.Forms.Label();
            this.lbBase = new System.Windows.Forms.Label();
            this.panTop = new System.Windows.Forms.Panel();
            this.lbTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picCanvas)).BeginInit();
            this.panLeft.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gboxStats.SuspendLayout();
            this.gboxTriangle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBase)).BeginInit();
            this.panTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // picCanvas
            // 
            this.picCanvas.BackColor = System.Drawing.Color.White;
            this.picCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCanvas.Location = new System.Drawing.Point(308, 51);
            this.picCanvas.Name = "picCanvas";
            this.picCanvas.Size = new System.Drawing.Size(564, 462);
            this.picCanvas.TabIndex = 5;
            this.picCanvas.TabStop = false;
            // 
            // panLeft
            // 
            this.panLeft.Controls.Add(this.groupBox1);
            this.panLeft.Controls.Add(this.Очистити);
            this.panLeft.Controls.Add(this.Показати);
            this.panLeft.Controls.Add(this.gboxStats);
            this.panLeft.Controls.Add(this.gboxTriangle);
            this.panLeft.Location = new System.Drawing.Point(0, 48);
            this.panLeft.Name = "panLeft";
            this.panLeft.Size = new System.Drawing.Size(302, 467);
            this.panLeft.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbInfo);
            this.groupBox1.Controls.Add(this.lbChain);
            this.groupBox1.Location = new System.Drawing.Point(3, 365);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(296, 99);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Результат";
            // 
            // lbInfo
            // 
            this.lbInfo.AutoSize = true;
            this.lbInfo.Location = new System.Drawing.Point(9, 67);
            this.lbInfo.Name = "lbInfo";
            this.lbInfo.Size = new System.Drawing.Size(53, 13);
            this.lbInfo.TabIndex = 4;
            this.lbInfo.Text = "Кількість";
            // 
            // lbChain
            // 
            this.lbChain.AutoSize = true;
            this.lbChain.Location = new System.Drawing.Point(9, 33);
            this.lbChain.Name = "lbChain";
            this.lbChain.Size = new System.Drawing.Size(37, 13);
            this.lbChain.TabIndex = 3;
            this.lbChain.Text = "Текст";
            // 
            // Очистити
            // 
            this.Очистити.Location = new System.Drawing.Point(148, 338);
            this.Очистити.Name = "Очистити";
            this.Очистити.Size = new System.Drawing.Size(75, 23);
            this.Очистити.TabIndex = 8;
            this.Очистити.Text = "Очистити";
            this.Очистити.UseVisualStyleBackColor = true;
            this.Очистити.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Показати
            // 
            this.Показати.Location = new System.Drawing.Point(67, 338);
            this.Показати.Name = "Показати";
            this.Показати.Size = new System.Drawing.Size(75, 23);
            this.Показати.TabIndex = 7;
            this.Показати.Text = "Показати ";
            this.Показати.UseVisualStyleBackColor = true;
            this.Показати.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // gboxStats
            // 
            this.gboxStats.Controls.Add(this.chkVisual);
            this.gboxStats.Controls.Add(this.chkConsole);
            this.gboxStats.Location = new System.Drawing.Point(3, 233);
            this.gboxStats.Name = "gboxStats";
            this.gboxStats.Size = new System.Drawing.Size(296, 99);
            this.gboxStats.TabIndex = 1;
            this.gboxStats.TabStop = false;
            this.gboxStats.Text = "Декоратори";
            // 
            // chkVisual
            // 
            this.chkVisual.AutoSize = true;
            this.chkVisual.Location = new System.Drawing.Point(12, 61);
            this.chkVisual.Name = "chkVisual";
            this.chkVisual.Size = new System.Drawing.Size(108, 17);
            this.chkVisual.TabIndex = 1;
            this.chkVisual.Text = "Показати у вікні";
            this.chkVisual.UseVisualStyleBackColor = true;
            // 
            // chkConsole
            // 
            this.chkConsole.AutoSize = true;
            this.chkConsole.Location = new System.Drawing.Point(12, 29);
            this.chkConsole.Name = "chkConsole";
            this.chkConsole.Size = new System.Drawing.Size(125, 17);
            this.chkConsole.TabIndex = 0;
            this.chkConsole.Text = "Показати в консолі";
            this.chkConsole.UseVisualStyleBackColor = true;
            // 
            // gboxTriangle
            // 
            this.gboxTriangle.Controls.Add(this.nudHeight);
            this.gboxTriangle.Controls.Add(this.nudBase);
            this.gboxTriangle.Controls.Add(this.panColor);
            this.gboxTriangle.Controls.Add(this.btnColor);
            this.gboxTriangle.Controls.Add(this.lbHeight);
            this.gboxTriangle.Controls.Add(this.lbBase);
            this.gboxTriangle.Location = new System.Drawing.Point(3, 3);
            this.gboxTriangle.Name = "gboxTriangle";
            this.gboxTriangle.Size = new System.Drawing.Size(296, 224);
            this.gboxTriangle.TabIndex = 0;
            this.gboxTriangle.TabStop = false;
            this.gboxTriangle.Text = "Трикутник";
            // 
            // nudHeight
            // 
            this.nudHeight.Location = new System.Drawing.Point(171, 61);
            this.nudHeight.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudHeight.Name = "nudHeight";
            this.nudHeight.Size = new System.Drawing.Size(119, 20);
            this.nudHeight.TabIndex = 14;
            this.nudHeight.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudHeight.ValueChanged += new System.EventHandler(this.nudHeight_ValueChanged);
            // 
            // nudBase
            // 
            this.nudBase.Location = new System.Drawing.Point(171, 27);
            this.nudBase.Maximum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudBase.Name = "nudBase";
            this.nudBase.Size = new System.Drawing.Size(119, 20);
            this.nudBase.TabIndex = 11;
            this.nudBase.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // panColor
            // 
            this.panColor.BackColor = System.Drawing.Color.Black;
            this.panColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panColor.Location = new System.Drawing.Point(266, 198);
            this.panColor.Name = "panColor";
            this.panColor.Size = new System.Drawing.Size(24, 20);
            this.panColor.TabIndex = 9;
            // 
            // btnColor
            // 
            this.btnColor.Location = new System.Drawing.Point(9, 195);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(75, 23);
            this.btnColor.TabIndex = 6;
            this.btnColor.Text = "Колір";
            this.btnColor.UseVisualStyleBackColor = true;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            // 
            // lbHeight
            // 
            this.lbHeight.AutoSize = true;
            this.lbHeight.Location = new System.Drawing.Point(9, 68);
            this.lbHeight.Name = "lbHeight";
            this.lbHeight.Size = new System.Drawing.Size(43, 13);
            this.lbHeight.TabIndex = 2;
            this.lbHeight.Text = "Висота";
            // 
            // lbBase
            // 
            this.lbBase.AutoSize = true;
            this.lbBase.Location = new System.Drawing.Point(9, 34);
            this.lbBase.Name = "lbBase";
            this.lbBase.Size = new System.Drawing.Size(45, 13);
            this.lbBase.TabIndex = 1;
            this.lbBase.Text = "Основа";
            // 
            // panTop
            // 
            this.panTop.Controls.Add(this.lbTitle);
            this.panTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panTop.Location = new System.Drawing.Point(0, 0);
            this.panTop.Name = "panTop";
            this.panTop.Size = new System.Drawing.Size(884, 36);
            this.panTop.TabIndex = 3;
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.Location = new System.Drawing.Point(12, 9);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(90, 13);
            this.lbTitle.TabIndex = 0;
            this.lbTitle.Text = "Палітра шрифтів";
            // 
            // fMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 521);
            this.Controls.Add(this.picCanvas);
            this.Controls.Add(this.panLeft);
            this.Controls.Add(this.panTop);
            this.Name = "fMain";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picCanvas)).EndInit();
            this.panLeft.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gboxStats.ResumeLayout(false);
            this.gboxStats.PerformLayout();
            this.gboxTriangle.ResumeLayout(false);
            this.gboxTriangle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBase)).EndInit();
            this.panTop.ResumeLayout(false);
            this.panTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picCanvas;
        private System.Windows.Forms.Panel panLeft;
        private System.Windows.Forms.Button Очистити;
        private System.Windows.Forms.Button Показати;
        private System.Windows.Forms.GroupBox gboxStats;
        private System.Windows.Forms.CheckBox chkVisual;
        private System.Windows.Forms.CheckBox chkConsole;
        private System.Windows.Forms.GroupBox gboxTriangle;
        private System.Windows.Forms.NumericUpDown nudHeight;
        private System.Windows.Forms.NumericUpDown nudBase;
        private System.Windows.Forms.Panel panColor;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Label lbHeight;
        private System.Windows.Forms.Label lbBase;
        private System.Windows.Forms.Panel panTop;
        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbInfo;
        private System.Windows.Forms.Label lbChain;
    }
}

