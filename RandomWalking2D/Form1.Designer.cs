namespace RandomWalking2D
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.numSteps = new System.Windows.Forms.NumericUpDown();
            this.numSimulations = new System.Windows.Forms.NumericUpDown();
            this.numStepLength = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbTrajectoryColor = new System.Windows.Forms.ComboBox();
            this.cmbGridColor = new System.Windows.Forms.ComboBox();
            this.cmbPointColor = new System.Windows.Forms.ComboBox();
            this.cmbHistogramColor = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.numLineWidth = new System.Windows.Forms.NumericUpDown();
            this.chkShowTrajectory = new System.Windows.Forms.CheckBox();
            this.chkShowFinalPoints = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlCanvas = new System.Windows.Forms.Panel();
            this.pnlHistogram = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblMeanSquare = new System.Windows.Forms.Label();
            this.lblTheoretical = new System.Windows.Forms.Label();
            this.lblDifference = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.animationTimer = new System.Windows.Forms.Timer(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.numBinWidth = new System.Windows.Forms.NumericUpDown();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numSteps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSimulations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLineWidth)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBinWidth)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // numSteps
            // 
            this.numSteps.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numSteps.Location = new System.Drawing.Point(27, 31);
            this.numSteps.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numSteps.Name = "numSteps";
            this.numSteps.Size = new System.Drawing.Size(120, 35);
            this.numSteps.TabIndex = 0;
            this.numSteps.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // numSimulations
            // 
            this.numSimulations.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numSimulations.Location = new System.Drawing.Point(27, 72);
            this.numSimulations.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numSimulations.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numSimulations.Name = "numSimulations";
            this.numSimulations.Size = new System.Drawing.Size(120, 35);
            this.numSimulations.TabIndex = 1;
            this.numSimulations.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            // 
            // numStepLength
            // 
            this.numStepLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numStepLength.Location = new System.Drawing.Point(27, 112);
            this.numStepLength.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numStepLength.Name = "numStepLength";
            this.numStepLength.Size = new System.Drawing.Size(120, 35);
            this.numStepLength.TabIndex = 2;
            this.numStepLength.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(168, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 29);
            this.label1.TabIndex = 3;
            this.label1.Text = "Количество шагов N";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(168, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(365, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Количество экспериментов M";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(168, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 29);
            this.label3.TabIndex = 5;
            this.label3.Text = "Длина шага L";
            // 
            // cmbTrajectoryColor
            // 
            this.cmbTrajectoryColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbTrajectoryColor.FormattingEnabled = true;
            this.cmbTrajectoryColor.Location = new System.Drawing.Point(32, 39);
            this.cmbTrajectoryColor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbTrajectoryColor.Name = "cmbTrajectoryColor";
            this.cmbTrajectoryColor.Size = new System.Drawing.Size(174, 37);
            this.cmbTrajectoryColor.TabIndex = 6;
            // 
            // cmbGridColor
            // 
            this.cmbGridColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbGridColor.FormattingEnabled = true;
            this.cmbGridColor.Location = new System.Drawing.Point(32, 85);
            this.cmbGridColor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbGridColor.Name = "cmbGridColor";
            this.cmbGridColor.Size = new System.Drawing.Size(174, 37);
            this.cmbGridColor.TabIndex = 7;
            // 
            // cmbPointColor
            // 
            this.cmbPointColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbPointColor.FormattingEnabled = true;
            this.cmbPointColor.Location = new System.Drawing.Point(32, 130);
            this.cmbPointColor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbPointColor.Name = "cmbPointColor";
            this.cmbPointColor.Size = new System.Drawing.Size(174, 37);
            this.cmbPointColor.TabIndex = 8;
            // 
            // cmbHistogramColor
            // 
            this.cmbHistogramColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbHistogramColor.FormattingEnabled = true;
            this.cmbHistogramColor.Location = new System.Drawing.Point(32, 172);
            this.cmbHistogramColor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbHistogramColor.Name = "cmbHistogramColor";
            this.cmbHistogramColor.Size = new System.Drawing.Size(174, 37);
            this.cmbHistogramColor.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(212, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(210, 29);
            this.label4.TabIndex = 10;
            this.label4.Text = "Цвет траектории";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(210, 88);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 29);
            this.label5.TabIndex = 11;
            this.label5.Text = "Цвет сетки";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(210, 132);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(259, 29);
            this.label6.TabIndex = 12;
            this.label6.Text = "Цвет конечных точек";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(210, 176);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(230, 29);
            this.label7.TabIndex = 13;
            this.label7.Text = "Цвет гистограммы";
            // 
            // numLineWidth
            // 
            this.numLineWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numLineWidth.Location = new System.Drawing.Point(32, 231);
            this.numLineWidth.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numLineWidth.Name = "numLineWidth";
            this.numLineWidth.Size = new System.Drawing.Size(120, 35);
            this.numLineWidth.TabIndex = 14;
            // 
            // chkShowTrajectory
            // 
            this.chkShowTrajectory.AutoSize = true;
            this.chkShowTrajectory.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkShowTrajectory.Location = new System.Drawing.Point(32, 281);
            this.chkShowTrajectory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkShowTrajectory.Name = "chkShowTrajectory";
            this.chkShowTrajectory.Size = new System.Drawing.Size(320, 33);
            this.chkShowTrajectory.TabIndex = 15;
            this.chkShowTrajectory.Text = "Показывать траекторию";
            this.chkShowTrajectory.UseVisualStyleBackColor = true;
            // 
            // chkShowFinalPoints
            // 
            this.chkShowFinalPoints.AutoSize = true;
            this.chkShowFinalPoints.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chkShowFinalPoints.Location = new System.Drawing.Point(32, 325);
            this.chkShowFinalPoints.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkShowFinalPoints.Name = "chkShowFinalPoints";
            this.chkShowFinalPoints.Size = new System.Drawing.Size(370, 33);
            this.chkShowFinalPoints.TabIndex = 16;
            this.chkShowFinalPoints.Text = "Показывать конечные точки";
            this.chkShowFinalPoints.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(177, 236);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(202, 29);
            this.label8.TabIndex = 17;
            this.label8.Text = "Толщина линии";
            // 
            // pnlCanvas
            // 
            this.pnlCanvas.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlCanvas.Location = new System.Drawing.Point(590, 59);
            this.pnlCanvas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlCanvas.Name = "pnlCanvas";
            this.pnlCanvas.Size = new System.Drawing.Size(518, 516);
            this.pnlCanvas.TabIndex = 18;
            // 
            // pnlHistogram
            // 
            this.pnlHistogram.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlHistogram.Location = new System.Drawing.Point(1134, 59);
            this.pnlHistogram.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlHistogram.Name = "pnlHistogram";
            this.pnlHistogram.Size = new System.Drawing.Size(518, 516);
            this.pnlHistogram.TabIndex = 19;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(584, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(307, 32);
            this.label9.TabIndex = 20;
            this.label9.Text = "Отрисовка траектори:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label10.Location = new System.Drawing.Point(1128, 12);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(344, 32);
            this.label10.TabIndex = 21;
            this.label10.Text = "Отрисовка гистограммы:";
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnStart.Location = new System.Drawing.Point(18, 672);
            this.btnStart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(166, 75);
            this.btnStart.TabIndex = 22;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReset.Location = new System.Drawing.Point(202, 672);
            this.btnReset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(166, 75);
            this.btnReset.TabIndex = 23;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExport.Location = new System.Drawing.Point(384, 672);
            this.btnExport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(166, 75);
            this.btnExport.TabIndex = 24;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // lblMeanSquare
            // 
            this.lblMeanSquare.AutoSize = true;
            this.lblMeanSquare.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMeanSquare.Location = new System.Drawing.Point(18, 35);
            this.lblMeanSquare.Name = "lblMeanSquare";
            this.lblMeanSquare.Size = new System.Drawing.Size(361, 29);
            this.lblMeanSquare.TabIndex = 25;
            this.lblMeanSquare.Text = "Средний квадрат расстояния:";
            // 
            // lblTheoretical
            // 
            this.lblTheoretical.AutoSize = true;
            this.lblTheoretical.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTheoretical.Location = new System.Drawing.Point(18, 70);
            this.lblTheoretical.Name = "lblTheoretical";
            this.lblTheoretical.Size = new System.Drawing.Size(319, 29);
            this.lblTheoretical.TabIndex = 26;
            this.lblTheoretical.Text = "Теоритические значение:";
            // 
            // lblDifference
            // 
            this.lblDifference.AutoSize = true;
            this.lblDifference.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDifference.Location = new System.Drawing.Point(18, 108);
            this.lblDifference.Name = "lblDifference";
            this.lblDifference.Size = new System.Drawing.Size(119, 29);
            this.lblDifference.TabIndex = 27;
            this.lblDifference.Text = "Разница:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStatus.Location = new System.Drawing.Point(6, 40);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(152, 29);
            this.lblStatus.TabIndex = 28;
            this.lblStatus.Text = "Готовность ";
            // 
            // animationTimer
            // 
            this.animationTimer.Interval = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbTrajectoryColor);
            this.groupBox1.Controls.Add(this.cmbGridColor);
            this.groupBox1.Controls.Add(this.cmbPointColor);
            this.groupBox1.Controls.Add(this.cmbHistogramColor);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.numLineWidth);
            this.groupBox1.Controls.Add(this.chkShowTrajectory);
            this.groupBox1.Controls.Add(this.chkShowFinalPoints);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(18, 274);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(485, 382);
            this.groupBox1.TabIndex = 29;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Кастомизация:";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.numBinWidth);
            this.groupBox2.Controls.Add(this.numSteps);
            this.groupBox2.Controls.Add(this.numSimulations);
            this.groupBox2.Controls.Add(this.numStepLength);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(18, 64);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(546, 204);
            this.groupBox2.TabIndex = 30;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Параметры:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(168, 156);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(365, 29);
            this.label12.TabIndex = 33;
            this.label12.Text = "Цена деления (0 - авторасчет)";
            // 
            // numBinWidth
            // 
            this.numBinWidth.DecimalPlaces = 1;
            this.numBinWidth.Location = new System.Drawing.Point(27, 154);
            this.numBinWidth.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.numBinWidth.Name = "numBinWidth";
            this.numBinWidth.Size = new System.Drawing.Size(120, 35);
            this.numBinWidth.TabIndex = 32;
            this.numBinWidth.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblMeanSquare);
            this.groupBox3.Controls.Add(this.lblTheoretical);
            this.groupBox3.Controls.Add(this.lblDifference);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(590, 592);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Size = new System.Drawing.Size(604, 155);
            this.groupBox3.TabIndex = 31;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Результаты:";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lblStatus);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox4.Location = new System.Drawing.Point(1220, 592);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Size = new System.Drawing.Size(369, 88);
            this.groupBox4.TabIndex = 32;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Состояние: ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label11.Location = new System.Drawing.Point(12, 12);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(475, 40);
            this.label11.TabIndex = 33;
            this.label11.Text = "Случайное блуждание 2D";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(1677, 759);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.pnlHistogram);
            this.Controls.Add(this.pnlCanvas);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.Text = "SluchainoeBluzhdanie2D";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSteps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSimulations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLineWidth)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBinWidth)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numSteps;
        private System.Windows.Forms.NumericUpDown numSimulations;
        private System.Windows.Forms.NumericUpDown numStepLength;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbTrajectoryColor;
        private System.Windows.Forms.ComboBox cmbGridColor;
        private System.Windows.Forms.ComboBox cmbPointColor;
        private System.Windows.Forms.ComboBox cmbHistogramColor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numLineWidth;
        private System.Windows.Forms.CheckBox chkShowTrajectory;
        private System.Windows.Forms.CheckBox chkShowFinalPoints;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnlCanvas;
        private System.Windows.Forms.Panel pnlHistogram;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblMeanSquare;
        private System.Windows.Forms.Label lblTheoretical;
        private System.Windows.Forms.Label lblDifference;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer animationTimer;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.NumericUpDown numBinWidth;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label11;
    }
}

