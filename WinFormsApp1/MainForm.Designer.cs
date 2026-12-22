namespace WinFormsApp1
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabBuilder;
        private System.Windows.Forms.TabPage tabFactory;
        private System.Windows.Forms.TabPage tabPrototype;
        private System.Windows.Forms.TabPage tabSingleton;

        // Вкладка 1
        private System.Windows.Forms.Label lblIn;
        private System.Windows.Forms.TextBox txtIn;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnBadHash;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblOut;
        private System.Windows.Forms.TextBox txtOut;

        // Вкладка 2
        private System.Windows.Forms.Label lblFilm;
        private System.Windows.Forms.TextBox txtFilm;
        private System.Windows.Forms.Label lblLang;
        private System.Windows.Forms.ComboBox cmbLang;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.ListBox lstHistory;

        // Вкладка 3
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnClone;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox listShapes;
        private System.Windows.Forms.Panel canvas;

        // Вкладка 4
        private System.Windows.Forms.Button btnBuild;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblSingleton;
        private System.Windows.Forms.TreeView treeBuilding;
        private System.Windows.Forms.GroupBox grpElevator;
        private System.Windows.Forms.Label lblTarget;
        private System.Windows.Forms.NumericUpDown numFloor;
        private System.Windows.Forms.Button btnCall;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.TextBox txtLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.tabs = new System.Windows.Forms.TabControl();
            this.tabBuilder = new System.Windows.Forms.TabPage();
            this.tabFactory = new System.Windows.Forms.TabPage();
            this.tabPrototype = new System.Windows.Forms.TabPage();
            this.tabSingleton = new System.Windows.Forms.TabPage();

            // === Вкладка 1 ===
            this.lblIn = new System.Windows.Forms.Label();
            this.txtIn = new System.Windows.Forms.TextBox();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnBadHash = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblOut = new System.Windows.Forms.Label();
            this.txtOut = new System.Windows.Forms.TextBox();

            // === Вкладка 2 ===
            this.lblFilm = new System.Windows.Forms.Label();
            this.txtFilm = new System.Windows.Forms.TextBox();
            this.lblLang = new System.Windows.Forms.Label();
            this.cmbLang = new System.Windows.Forms.ComboBox();
            this.btnOrder = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblHistory = new System.Windows.Forms.Label();
            this.lstHistory = new System.Windows.Forms.ListBox();

            // === Вкладка 3 ===
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnClone = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.listShapes = new System.Windows.Forms.ListBox();
            this.canvas = new System.Windows.Forms.Panel();

            // === Вкладка 4 ===
            this.btnBuild = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblSingleton = new System.Windows.Forms.Label();
            this.treeBuilding = new System.Windows.Forms.TreeView();
            this.grpElevator = new System.Windows.Forms.GroupBox();
            this.lblTarget = new System.Windows.Forms.Label();
            this.numFloor = new System.Windows.Forms.NumericUpDown();
            this.btnCall = new System.Windows.Forms.Button();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.TextBox();

            this.tabs.SuspendLayout();
            this.tabBuilder.SuspendLayout();
            this.tabFactory.SuspendLayout();
            this.tabPrototype.SuspendLayout();
            this.tabSingleton.SuspendLayout();
            this.grpElevator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFloor)).BeginInit();
            this.SuspendLayout();

            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabBuilder);
            this.tabs.Controls.Add(this.tabFactory);
            this.tabs.Controls.Add(this.tabPrototype);
            this.tabs.Controls.Add(this.tabSingleton);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(920, 680);
            this.tabs.TabIndex = 0;

            // ============================================================
            // ВКЛАДКА 1. BUILDER
            // ============================================================
            this.tabBuilder.Controls.Add(this.lblIn);
            this.tabBuilder.Controls.Add(this.txtIn);
            this.tabBuilder.Controls.Add(this.btnConvert);
            this.tabBuilder.Controls.Add(this.btnBadHash);
            this.tabBuilder.Controls.Add(this.lblStatus);
            this.tabBuilder.Controls.Add(this.lblOut);
            this.tabBuilder.Controls.Add(this.txtOut);
            this.tabBuilder.Location = new System.Drawing.Point(4, 25);
            this.tabBuilder.Name = "tabBuilder";
            this.tabBuilder.Padding = new System.Windows.Forms.Padding(3);
            this.tabBuilder.Size = new System.Drawing.Size(912, 651);
            this.tabBuilder.TabIndex = 0;
            this.tabBuilder.Text = "1. Builder (TXT → JSON)";
            this.tabBuilder.UseVisualStyleBackColor = true;

            this.lblIn.AutoSize = true;
            this.lblIn.Location = new System.Drawing.Point(10, 10);
            this.lblIn.Name = "lblIn";
            this.lblIn.Size = new System.Drawing.Size(89, 17);
            this.lblIn.TabIndex = 0;
            this.lblIn.Text = "Входной TXT:";

            this.txtIn.Anchor = ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIn.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtIn.Location = new System.Drawing.Point(10, 30);
            this.txtIn.Multiline = true;
            this.txtIn.Name = "txtIn";
            this.txtIn.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtIn.Size = new System.Drawing.Size(890, 220);
            this.txtIn.TabIndex = 1;

            this.btnConvert.Location = new System.Drawing.Point(10, 260);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(220, 30);
            this.btnConvert.TabIndex = 2;
            this.btnConvert.Text = "Конвертировать в JSON";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);

            this.btnBadHash.Location = new System.Drawing.Point(240, 260);
            this.btnBadHash.Name = "btnBadHash";
            this.btnBadHash.Size = new System.Drawing.Size(150, 30);
            this.btnBadHash.TabIndex = 3;
            this.btnBadHash.Text = "Испортить хеш";
            this.btnBadHash.UseVisualStyleBackColor = true;
            this.btnBadHash.Click += new System.EventHandler(this.btnBadHash_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(410, 266);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 19);
            this.lblStatus.TabIndex = 4;

            this.lblOut.AutoSize = true;
            this.lblOut.Location = new System.Drawing.Point(10, 300);
            this.lblOut.Name = "lblOut";
            this.lblOut.Size = new System.Drawing.Size(41, 17);
            this.lblOut.TabIndex = 5;
            this.lblOut.Text = "JSON:";

            this.txtOut.Anchor = ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOut.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtOut.Location = new System.Drawing.Point(10, 320);
            this.txtOut.Multiline = true;
            this.txtOut.Name = "txtOut";
            this.txtOut.ReadOnly = true;
            this.txtOut.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtOut.Size = new System.Drawing.Size(890, 320);
            this.txtOut.TabIndex = 6;

            // ============================================================
            // ВКЛАДКА 2. ABSTRACT FACTORY
            // ============================================================
            this.tabFactory.Controls.Add(this.lblFilm);
            this.tabFactory.Controls.Add(this.txtFilm);
            this.tabFactory.Controls.Add(this.lblLang);
            this.tabFactory.Controls.Add(this.cmbLang);
            this.tabFactory.Controls.Add(this.btnOrder);
            this.tabFactory.Controls.Add(this.lblResult);
            this.tabFactory.Controls.Add(this.lblHistory);
            this.tabFactory.Controls.Add(this.lstHistory);
            this.tabFactory.Location = new System.Drawing.Point(4, 25);
            this.tabFactory.Name = "tabFactory";
            this.tabFactory.Padding = new System.Windows.Forms.Padding(3);
            this.tabFactory.Size = new System.Drawing.Size(912, 651);
            this.tabFactory.TabIndex = 1;
            this.tabFactory.Text = "2. Abstract Factory (Кинопрокат)";
            this.tabFactory.UseVisualStyleBackColor = true;

            this.lblFilm.AutoSize = true;
            this.lblFilm.Location = new System.Drawing.Point(20, 30);
            this.lblFilm.Name = "lblFilm";
            this.lblFilm.Size = new System.Drawing.Size(120, 17);
            this.lblFilm.TabIndex = 0;
            this.lblFilm.Text = "Название фильма:";

            this.txtFilm.Location = new System.Drawing.Point(20, 55);
            this.txtFilm.Name = "txtFilm";
            this.txtFilm.Size = new System.Drawing.Size(350, 22);
            this.txtFilm.TabIndex = 1;
            this.txtFilm.Text = "Inception";

            this.lblLang.AutoSize = true;
            this.lblLang.Location = new System.Drawing.Point(20, 100);
            this.lblLang.Name = "lblLang";
            this.lblLang.Size = new System.Drawing.Size(250, 17);
            this.lblLang.TabIndex = 2;
            this.lblLang.Text = "Язык звуковой дорожки / субтитров:";

            this.cmbLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLang.FormattingEnabled = true;
            this.cmbLang.Location = new System.Drawing.Point(20, 125);
            this.cmbLang.Name = "cmbLang";
            this.cmbLang.Size = new System.Drawing.Size(350, 24);
            this.cmbLang.TabIndex = 3;

            this.btnOrder.Location = new System.Drawing.Point(20, 170);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(180, 35);
            this.btnOrder.TabIndex = 4;
            this.btnOrder.Text = "Заказать фильм";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);

            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblResult.Location = new System.Drawing.Point(20, 230);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 21);
            this.lblResult.TabIndex = 5;

            this.lblHistory.AutoSize = true;
            this.lblHistory.Location = new System.Drawing.Point(20, 300);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(120, 17);
            this.lblHistory.TabIndex = 6;
            this.lblHistory.Text = "История заказов:";

            this.lstHistory.Anchor = ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.lstHistory.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstHistory.FormattingEnabled = true;
            this.lstHistory.ItemHeight = 15;
            this.lstHistory.Location = new System.Drawing.Point(20, 325);
            this.lstHistory.Name = "lstHistory";
            this.lstHistory.Size = new System.Drawing.Size(870, 304);
            this.lstHistory.TabIndex = 7;

            // ============================================================
            // ВКЛАДКА 3. FACTORY METHOD + PROTOTYPE
            // ============================================================
            this.tabPrototype.Controls.Add(this.btnGenerate);
            this.tabPrototype.Controls.Add(this.btnClone);
            this.tabPrototype.Controls.Add(this.btnClear);
            this.tabPrototype.Controls.Add(this.listShapes);
            this.tabPrototype.Controls.Add(this.canvas);
            this.tabPrototype.Location = new System.Drawing.Point(4, 25);
            this.tabPrototype.Name = "tabPrototype";
            this.tabPrototype.Padding = new System.Windows.Forms.Padding(3);
            this.tabPrototype.Size = new System.Drawing.Size(912, 651);
            this.tabPrototype.TabIndex = 2;
            this.tabPrototype.Text = "3. Factory Method + Prototype";
            this.tabPrototype.UseVisualStyleBackColor = true;

            this.btnGenerate.Location = new System.Drawing.Point(20, 20);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(300, 35);
            this.btnGenerate.TabIndex = 0;
            this.btnGenerate.Text = "Сгенерировать случайную фигуру";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            this.btnClone.Enabled = false;
            this.btnClone.Location = new System.Drawing.Point(330, 20);
            this.btnClone.Name = "btnClone";
            this.btnClone.Size = new System.Drawing.Size(220, 35);
            this.btnClone.TabIndex = 1;
            this.btnClone.Text = "Клонировать выделенную";
            this.btnClone.UseVisualStyleBackColor = true;
            this.btnClone.Click += new System.EventHandler(this.btnClone_Click);

            this.btnClear.Location = new System.Drawing.Point(560, 20);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 35);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.listShapes.Anchor = ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.listShapes.Font = new System.Drawing.Font("Consolas", 10F);
            this.listShapes.FormattingEnabled = true;
            this.listShapes.ItemHeight = 16;
            this.listShapes.Location = new System.Drawing.Point(20, 70);
            this.listShapes.Name = "listShapes";
            this.listShapes.Size = new System.Drawing.Size(400, 500);
            this.listShapes.TabIndex = 3;
            this.listShapes.SelectedIndexChanged +=
                new System.EventHandler(this.listShapes_SelectedIndexChanged);

            this.canvas.Anchor = ((System.Windows.Forms.AnchorStyles)
                ((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.canvas.BackColor = System.Drawing.Color.WhiteSmoke;
            this.canvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.canvas.Location = new System.Drawing.Point(440, 70);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(440, 500);
            this.canvas.TabIndex = 4;
            this.canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.canvas_Paint);

            // ============================================================
            // ВКЛАДКА 4. SINGLETON
            // ============================================================
            this.tabSingleton.Controls.Add(this.btnBuild);
            this.tabSingleton.Controls.Add(this.btnReset);
            this.tabSingleton.Controls.Add(this.lblSingleton);
            this.tabSingleton.Controls.Add(this.treeBuilding);
            this.tabSingleton.Controls.Add(this.grpElevator);
            this.tabSingleton.Location = new System.Drawing.Point(4, 25);
            this.tabSingleton.Name = "tabSingleton";
            this.tabSingleton.Padding = new System.Windows.Forms.Padding(3);
            this.tabSingleton.Size = new System.Drawing.Size(912, 651);
            this.tabSingleton.TabIndex = 3;
            this.tabSingleton.Text = "4. Singleton (Здание и лифт)";
            this.tabSingleton.UseVisualStyleBackColor = true;

            this.btnBuild.Location = new System.Drawing.Point(20, 20);
            this.btnBuild.Name = "btnBuild";
            this.btnBuild.Size = new System.Drawing.Size(260, 35);
            this.btnBuild.TabIndex = 0;
            this.btnBuild.Text = "Построить здание на 5 этажей";
            this.btnBuild.UseVisualStyleBackColor = true;
            this.btnBuild.Click += new System.EventHandler(this.btnBuild_Click);

            this.btnReset.Location = new System.Drawing.Point(290, 20);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 35);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "Сбросить";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            this.lblSingleton.AutoSize = true;
            this.lblSingleton.Font = new System.Drawing.Font("Segoe UI", 9F,
                System.Drawing.FontStyle.Italic);
            this.lblSingleton.Location = new System.Drawing.Point(430, 28);
            this.lblSingleton.Name = "lblSingleton";
            this.lblSingleton.Size = new System.Drawing.Size(0, 15);
            this.lblSingleton.TabIndex = 2;

            this.treeBuilding.Anchor = ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.treeBuilding.Location = new System.Drawing.Point(20, 70);
            this.treeBuilding.Name = "treeBuilding";
            this.treeBuilding.Size = new System.Drawing.Size(400, 400);
            this.treeBuilding.TabIndex = 3;

            this.grpElevator.Anchor = ((System.Windows.Forms.AnchorStyles)
                (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpElevator.Controls.Add(this.lblTarget);
            this.grpElevator.Controls.Add(this.numFloor);
            this.grpElevator.Controls.Add(this.btnCall);
            this.grpElevator.Controls.Add(this.lblCurrent);
            this.grpElevator.Controls.Add(this.txtLog);
            this.grpElevator.Location = new System.Drawing.Point(440, 70);
            this.grpElevator.Name = "grpElevator";
            this.grpElevator.Size = new System.Drawing.Size(450, 210);
            this.grpElevator.TabIndex = 4;
            this.grpElevator.TabStop = false;
            this.grpElevator.Text = "Управление лифтом";

            this.lblTarget.AutoSize = true;
            this.lblTarget.Location = new System.Drawing.Point(15, 30);
            this.lblTarget.Name = "lblTarget";
            this.lblTarget.Size = new System.Drawing.Size(100, 17);
            this.lblTarget.TabIndex = 0;
            this.lblTarget.Text = "Целевой этаж:";

            this.numFloor.Location = new System.Drawing.Point(140, 28);
            this.numFloor.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numFloor.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numFloor.Name = "numFloor";
            this.numFloor.Size = new System.Drawing.Size(80, 22);
            this.numFloor.TabIndex = 1;
            this.numFloor.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnCall.Location = new System.Drawing.Point(240, 26);
            this.btnCall.Name = "btnCall";
            this.btnCall.Size = new System.Drawing.Size(150, 28);
            this.btnCall.TabIndex = 2;
            this.btnCall.Text = "Вызвать лифт";
            this.btnCall.UseVisualStyleBackColor = true;
            this.btnCall.Click += new System.EventHandler(this.btnCall_Click);

            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Font = new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.lblCurrent.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblCurrent.Location = new System.Drawing.Point(15, 80);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(0, 21);
            this.lblCurrent.TabIndex = 3;

            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.Location = new System.Drawing.Point(15, 120);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(415, 70);
            this.txtLog.TabIndex = 4;

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 680);
            this.Controls.Add(this.tabs);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа №1. Порождающие паттерны";

            this.tabs.ResumeLayout(false);
            this.tabBuilder.ResumeLayout(false);
            this.tabBuilder.PerformLayout();
            this.tabFactory.ResumeLayout(false);
            this.tabFactory.PerformLayout();
            this.tabPrototype.ResumeLayout(false);
            this.tabSingleton.ResumeLayout(false);
            this.tabSingleton.PerformLayout();
            this.grpElevator.ResumeLayout(false);
            this.grpElevator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFloor)).EndInit();
            this.ResumeLayout(false);
        }
    }
}