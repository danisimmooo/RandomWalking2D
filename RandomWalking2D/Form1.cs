using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RandomWalking2D.Core;

namespace RandomWalking2D
{
    public partial class Form1 : Form
    {
        private readonly List<PointF> trajectory = new List<PointF>();
        private readonly Random random = new Random();

        private RandomWalkResult result;
        private bool isRunning;
        private bool statisticsFinished;
        private bool animationFinished;

        private double currentX;
        private double currentY;
        private int currentStep;
        private int totalSteps;
        private double stepLength;

        private List<double> histogramDistances = new List<double>();

        public Form1()
        {
            InitializeComponent();

            this.MaximizeBox = false;

            this.DoubleBuffered = true;
            EnableDoubleBuffering(pnlCanvas);
            EnableDoubleBuffering(pnlHistogram);

            InitializeColorLists();

            btnStart.Click += BtnStart_Click;
            btnReset.Click += BtnReset_Click;
            btnExport.Click += BtnExport_Click;

            animationTimer.Tick += AnimationTimer_Tick;

            pnlCanvas.Paint += PnlCanvas_Paint;
            pnlHistogram.Paint += PnlHistogram_Paint;

            cmbTrajectoryColor.SelectedIndexChanged += AppearanceChanged;
            cmbGridColor.SelectedIndexChanged += AppearanceChanged;
            cmbPointColor.SelectedIndexChanged += AppearanceChanged;
            cmbHistogramColor.SelectedIndexChanged += AppearanceChanged;

            numLineWidth.ValueChanged += AppearanceChanged;

            chkShowTrajectory.CheckedChanged += AppearanceChanged;
            chkShowFinalPoints.CheckedChanged += AppearanceChanged;

            animationTimer.Interval = 30;
            animationTimer.Enabled = false;

            chkShowTrajectory.Checked = true;
            chkShowFinalPoints.Checked = true;

            numLineWidth.ValueChanged += AppearanceChanged;
            numBinWidth.ValueChanged += AppearanceChanged;

            lblStatus.Text = "Готово к запуску";
        }

        private static readonly Dictionary<string, Color> ColorMap =
            new Dictionary<string, Color>
            {
                { "Чёрный", Color.Black },
                { "Белый", Color.White },
                { "Красный", Color.Red },
                { "Зелёный", Color.Green },
                { "Синий", Color.Blue },
                { "Жёлтый", Color.Yellow },
                { "Оранжевый", Color.Orange },
                { "Фиолетовый", Color.Purple },
                { "Розовый", Color.Pink },
                { "Серый", Color.Gray },
                { "Голубой", Color.Cyan },
                { "Пурпурный", Color.Magenta },
                { "Коричневый", Color.Brown },
                { "Салатовый", Color.Lime },
                { "Тёмно-синий", Color.Navy }
            };

        private void InitializeColorLists()
        {
            string[] colors = ColorMap.Keys.ToArray();

            ComboBox[] boxes =
            {
                cmbTrajectoryColor,
                cmbGridColor,
                cmbPointColor,
                cmbHistogramColor
            };

            foreach (ComboBox box in boxes)
            {
                box.Items.Clear();
                box.Items.AddRange(colors);
                box.DropDownStyle = ComboBoxStyle.DropDownList;
            }

            cmbTrajectoryColor.SelectedItem = "Синий";
            cmbGridColor.SelectedItem = "Серый";
            cmbPointColor.SelectedItem = "Красный";
            cmbHistogramColor.SelectedItem = "Оранжевый";
        }
        private Color GetSelectedColor(ComboBox box, Color fallback)
        {
            if (box.SelectedItem == null)
                return fallback;

            string key = box.SelectedItem.ToString();
            return ColorMap.TryGetValue(key, out Color color) ? color : fallback;
        }

        private static void EnableDoubleBuffering(Control control)
        {
            typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        private void AppearanceChanged(object sender, EventArgs e)
        {
            pnlCanvas.Invalidate();
            pnlHistogram.Invalidate();
        }

        private async void BtnStart_Click(object sender, EventArgs e)
        {
            if (isRunning)
                return;

            totalSteps = (int)numSteps.Value;
            int simulations = (int)numSimulations.Value;
            stepLength = (double)numStepLength.Value;

            if (totalSteps <= 0 || simulations <= 0 || stepLength <= 0)
            {
                MessageBox.Show("Проверьте параметры эксперимента.");
                return;
            }

            isRunning = true;
            statisticsFinished = false;
            animationFinished = false;

            result = null;
            histogramDistances.Clear();

            trajectory.Clear();
            trajectory.Add(new PointF(0, 0));

            currentX = 0;
            currentY = 0;
            currentStep = 0;

            btnStart.Enabled = false;
            btnReset.Enabled = false;
            btnExport.Enabled = false;

            lblStatus.Text = "Выполнение эксперимента...";

            pnlCanvas.Invalidate();
            pnlHistogram.Invalidate();

            animationTimer.Start();

            try
            {
                RandomWalkStatistics statistics =
                    new RandomWalkStatistics();

                result = await Task.Run(() =>
                    statistics.RunExperiments(
                        totalSteps,
                        stepLength,
                        simulations));

                statisticsFinished = true;
                ShowStatistics();
                TryFinishRun();
            }
            catch (Exception ex)
            {
                animationTimer.Stop();
                isRunning = false;

                btnStart.Enabled = true;
                btnReset.Enabled = true;

                lblStatus.Text = "Ошибка эксперимента";

                MessageBox.Show(
                    "Не удалось выполнить эксперимент:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (currentStep >= totalSteps)
            {
                animationTimer.Stop();
                animationFinished = true;
                TryFinishRun();
                return;
            }

            double angle = random.NextDouble() * Math.PI * 2;

            currentX += stepLength * Math.Cos(angle);
            currentY += stepLength * Math.Sin(angle);

            trajectory.Add(new PointF(
                (float)currentX,
                (float)currentY));

            currentStep++;

            pnlCanvas.Invalidate();

            if (currentStep >= totalSteps)
            {
                animationTimer.Stop();
                animationFinished = true;
                TryFinishRun();
            }
        }

        private void TryFinishRun()
        {
            if (!statisticsFinished || !animationFinished)
                return;

            isRunning = false;

            btnStart.Enabled = true;
            btnReset.Enabled = true;
            btnExport.Enabled = true;

            lblStatus.Text = "Эксперимент завершён";

            pnlCanvas.Invalidate();
            pnlHistogram.Invalidate();
        }

        private void ShowStatistics()
        {
            if (result == null)
                return;

            lblMeanSquare.Text =
                "Средний квадрат расстояния: " +
                result.MeanSquareDistance.ToString("F4");

            lblTheoretical.Text =
                "Теоретическое значение: " +
                result.TheoreticalMeanSquare.ToString("F4");

            lblDifference.Text =
                "Разница: " +
                result.Difference.ToString("F4");

            histogramDistances = result.Distances.ToList();

            pnlHistogram.Invalidate();
        }

        private static double GetNiceGridStep(double rawStep)
        {
            if (rawStep <= 0 || double.IsNaN(rawStep) || double.IsInfinity(rawStep))
                return 1.0;

            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(rawStep)));
            double normalized = rawStep / magnitude;

            double niceNormalized;
            if (normalized <= 1.5)
                niceNormalized = 1.0;
            else if (normalized <= 3.5)
                niceNormalized = 2.0;
            else if (normalized <= 7.5)
                niceNormalized = 5.0;
            else
                niceNormalized = 10.0;

            return niceNormalized * magnitude;
        }

        private void PnlCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int width = pnlCanvas.ClientSize.Width;
            int height = pnlCanvas.ClientSize.Height;

            if (width <= 0 || height <= 0)
                return;

            g.Clear(Color.White);

            Color gridColor =
                GetSelectedColor(cmbGridColor, Color.Gray);

            Color trajectoryColor =
                GetSelectedColor(cmbTrajectoryColor, Color.Blue);

            Color pointColor =
                GetSelectedColor(cmbPointColor, Color.Red);

            float cx = width / 2f;
            float cy = height / 2f;
            float scale = CalculateScale(width, height);

            if (scale <= 0.0001f)
                scale = 1f;

            // Целевой размер клетки в пикселях (~40 px), переводим в мировые единицы и округляем
            double rawWorldStep = 40.0 / scale;
            double worldStep = GetNiceGridStep(rawWorldStep);
            float pxStep = (float)(worldStep * scale);

            // Защита от слишком мелкой сетки, если масштаб выродился
            if (pxStep < 18f)
            {
                worldStep = GetNiceGridStep(rawWorldStep * 2.0);
                pxStep = (float)(worldStep * scale);
            }

            using (Pen gridPen = new Pen(gridColor, 1))
            using (Pen axisPen = new Pen(Color.DarkGray, 1.5f))
            using (Font labelFont = new Font("Arial", 7))
            using (Brush labelBrush = new SolidBrush(Color.DimGray))
            {
                // Вертикальные линии сетки вправо от центра
                int k = 1;
                for (float x = cx + pxStep; x < width; x += pxStep, k++)
                {
                    g.DrawLine(gridPen, x, 0, x, height);
                    string val = (worldStep * k).ToString("0.##");
                    g.DrawString(val, labelFont, labelBrush, x + 2f, cy + 2f);
                }

                // Вертикальные линии сетки влево от центра
                k = 1;
                for (float x = cx - pxStep; x >= 0; x -= pxStep, k++)
                {
                    g.DrawLine(gridPen, x, 0, x, height);
                    string val = (-worldStep * k).ToString("0.##");
                    g.DrawString(val, labelFont, labelBrush, x + 2f, cy + 2f);
                }

                // Горизонтальные линии сетки вниз от центра (отрицательный Y)
                k = 1;
                for (float y = cy + pxStep; y < height; y += pxStep, k++)
                {
                    g.DrawLine(gridPen, 0, y, width, y);
                    string val = (-worldStep * k).ToString("0.##");
                    g.DrawString(val, labelFont, labelBrush, cx + 3f, y + 1f);
                }

                // Горизонтальные линии сетки вверх от центра (положительный Y)
                k = 1;
                for (float y = cy - pxStep; y >= 0; y -= pxStep, k++)
                {
                    g.DrawLine(gridPen, 0, y, width, y);
                    string val = (worldStep * k).ToString("0.##");
                    g.DrawString(val, labelFont, labelBrush, cx + 3f, y + 1f);
                }

                g.DrawLine(axisPen, cx, 0, cx, height);
                g.DrawLine(axisPen, 0, cy, width, cy);

                g.DrawString("X", labelFont, Brushes.Black, width - 12f, cy - 14f);
                g.DrawString("Y", labelFont, Brushes.Black, cx + 4f, 2f);
            }

            Func<PointF, PointF> transform = p =>
                new PointF(
                    cx + p.X * scale,
                    cy - p.Y * scale);

            float lineWidth = Math.Max(1f, (float)numLineWidth.Value);

            if (chkShowTrajectory.Checked && trajectory.Count > 1)
            {
                using (Pen pen = new Pen(trajectoryColor, lineWidth))
                {
                    for (int i = 1; i < trajectory.Count; i++)
                    {
                        PointF a = transform(trajectory[i - 1]);
                        PointF b = transform(trajectory[i]);

                        g.DrawLine(pen, a, b);
                    }
                }
            }

            if (chkShowFinalPoints.Checked &&
                result != null && animationFinished)
            {
                using (Brush brush = new SolidBrush(pointColor))
                {
                    for (int i = 0; i < result.FinalX.Length; i++)
                    {
                        PointF p = transform(new PointF(
                            (float)result.FinalX[i],
                            (float)result.FinalY[i]));

                        g.FillEllipse(brush, p.X - 3.5f, p.Y - 3.5f, 7, 7);
                    }
                }
            }

            PointF origin = transform(new PointF(0, 0));

            using (Brush brush = new SolidBrush(Color.Black))
            {
                g.FillEllipse(
                    brush,
                    origin.X - 4f,
                    origin.Y - 4f,
                    8f,
                    8f);
            }
        }

        private float CalculateScale(int width, int height)
        {
            float maxValue = 1;

            foreach (PointF p in trajectory)
            {
                maxValue = Math.Max(maxValue, Math.Abs(p.X));
                maxValue = Math.Max(maxValue, Math.Abs(p.Y));
            }

            if (result != null && animationFinished)
            {
                foreach (double x in result.FinalX)
                    maxValue = Math.Max(maxValue, (float)Math.Abs(x));

                foreach (double y in result.FinalY)
                    maxValue = Math.Max(maxValue, (float)Math.Abs(y));
            }

            float available = Math.Min(width, height) * 0.42f;

            return available / (maxValue + 1);
        }

        private void PnlHistogram_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int width = pnlHistogram.ClientSize.Width;
            int height = pnlHistogram.ClientSize.Height;

            if (width <= 0 || height <= 0)
                return;

            g.Clear(Color.White);

            if (histogramDistances == null ||
                histogramDistances.Count == 0)
            {
                g.DrawString(
                    "Гистограмма появится после проведения эксперимента",
                    Font,
                    Brushes.Gray,
                    10,
                    10);

                return;
            }

            double maxDistance = histogramDistances.Max();

            if (maxDistance <= 0)
                maxDistance = 1;

            double manualStep = (double)numBinWidth.Value;
            double binWidth;
            int bins;

            if (manualStep > 0)
            {
                binWidth = manualStep;
                bins = (int)Math.Ceiling(maxDistance / binWidth);
                bins = Math.Max(1, Math.Min(25, bins));
            }
            else
            {
                bins = Math.Min(6, histogramDistances.Count);
                bins = Math.Max(1, bins);
                binWidth = maxDistance / bins;
            }

            int[] counts = new int[bins];

            foreach (double distance in histogramDistances)
            {
                int index = (int)(distance / binWidth);

                if (index >= bins)
                    index = bins - 1;

                if (index < 0)
                    index = 0;

                counts[index]++;
            }

            int maxCount = counts.Max();

            if (maxCount == 0)
                return;

            const float topMargin = 22f;
            const float bottomMargin = 32f;
            float plotHeight = Math.Max(10f, height - topMargin - bottomMargin);
            float baselineY = height - bottomMargin;
            float barWidth = (float)width / bins;

            Color barColor =
                GetSelectedColor(cmbHistogramColor, Color.Orange);

            using (Brush brush = new SolidBrush(barColor))
            using (Pen axis = new Pen(Color.Black, 1))
            using (Font font = new Font("Arial", 8))
            {
                for (int i = 0; i < bins; i++)
                {
                    float barHeight = (float)counts[i] / maxCount * plotHeight;
                    float x = i * barWidth;
                    float y = baselineY - barHeight;

                    g.FillRectangle(
                        brush,
                        x + 2f,
                        y,
                        Math.Max(1f, barWidth - 4f),
                        barHeight);

                    if (counts[i] > 0)
                    {
                        string label = counts[i].ToString();
                        SizeF textSize = g.MeasureString(label, font);
                        float textX = x + (barWidth - textSize.Width) / 2f;
                        float textY = Math.Max(2f, y - textSize.Height - 2f);

                        g.DrawString(label, font, Brushes.Black, textX, textY);
                    }
                }

                g.DrawLine(axis, 0, baselineY, width, baselineY);

                float labelY = baselineY + 3f;

                for (int i = 0; i < bins; i++)
                {
                    double edge = binWidth * i;
                    string edgeLabel = edge.ToString("0.#");
                    float edgeX = i * barWidth;

                    g.DrawString(edgeLabel, font, Brushes.Black, edgeX, labelY);
                }

                string axisTitle = manualStep > 0
                    ? $"Расстояние (шаг: {binWidth:0.#})"
                    : "Расстояние (авто)";

                SizeF titleSize = g.MeasureString(axisTitle, font);
                g.DrawString(
                    axisTitle,
                    font,
                    Brushes.DimGray,
                    (width - titleSize.Width) / 2f,
                    labelY + 13f);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            animationTimer.Stop();

            isRunning = false;
            statisticsFinished = false;
            animationFinished = false;

            trajectory.Clear();
            trajectory.Add(new PointF(0, 0));

            histogramDistances.Clear();
            result = null;

            currentX = 0;
            currentY = 0;
            currentStep = 0;

            lblMeanSquare.Text = "Средний квадрат расстояния: —";
            lblTheoretical.Text = "Теоретическое значение: —";
            lblDifference.Text = "Разница: —";
            lblStatus.Text = "Готово к запуску";

            btnStart.Enabled = true;
            btnReset.Enabled = true;
            btnExport.Enabled = false;

            pnlCanvas.Invalidate();
            pnlHistogram.Invalidate();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (result == null)
            {
                MessageBox.Show("Сначала выполните эксперимент.");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "RandomWalkResults.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (StreamWriter writer =
                        new StreamWriter(
                            dialog.FileName,
                            false,
                            Encoding.UTF8))
                    {
                        writer.WriteLine("Parameter;Value");
                        writer.WriteLine("Steps;" + result.Steps);
                        writer.WriteLine("Simulations;" + result.Simulations);
                        writer.WriteLine("StepLength;" + result.StepLength);
                        writer.WriteLine(
                            "MeanSquareDistance;" +
                            result.MeanSquareDistance);

                        writer.WriteLine(
                            "TheoreticalMeanSquare;" +
                            result.TheoreticalMeanSquare);

                        writer.WriteLine("Difference;" + result.Difference);

                        writer.WriteLine();
                        writer.WriteLine("Simulation;FinalX;FinalY;Distance");

                        for (int i = 0; i < result.Distances.Length; i++)
                        {
                            writer.WriteLine(
                                (i + 1) + ";" +
                                result.FinalX[i] + ";" +
                                result.FinalY[i] + ";" +
                                result.Distances[i]);
                        }
                    }

                    MessageBox.Show(
                        "Результаты успешно сохранены.",
                        "Экспорт",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка сохранения файла:\n" + ex.Message);
                }
            }
        }

        // Совместимость со старыми привязками событий в Designer.
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            BtnExport_Click(sender, e);
        }
    }
}
