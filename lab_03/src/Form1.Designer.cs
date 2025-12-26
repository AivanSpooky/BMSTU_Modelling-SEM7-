namespace lab_03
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartCDF = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartPDF = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnPlotUniform = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtUniformB = new System.Windows.Forms.TextBox();
            this.txtUniformA = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtX2 = new System.Windows.Forms.TextBox();
            this.txtX1 = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnPlotExponential = new System.Windows.Forms.Button();
            this.txtExpLambda = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtNormalSigma = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnPlotNormal = new System.Windows.Forms.Button();
            this.txtNormalMu = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtErlangLambda = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnPlotErlang = new System.Windows.Forms.Button();
            this.txtErlangK = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtPoissonLambda = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.lblVariance = new System.Windows.Forms.Label();
            this.lblMean = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartCDF)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPDF)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.SuspendLayout();
            // 
            // chartCDF
            // 
            chartArea3.AxisX.Title = "x";
            chartArea3.AxisY.Title = "F(x)";
            chartArea3.Name = "ChartArea1";
            this.chartCDF.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartCDF.Legends.Add(legend3);
            this.chartCDF.Location = new System.Drawing.Point(12, 12);
            this.chartCDF.Name = "chartCDF";
            series3.BorderWidth = 2;
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Color = System.Drawing.Color.Red;
            series3.Legend = "Legend1";
            series3.MarkerBorderWidth = 2;
            series3.MarkerColor = System.Drawing.Color.Red;
            series3.Name = "F";
            this.chartCDF.Series.Add(series3);
            this.chartCDF.Size = new System.Drawing.Size(639, 300);
            this.chartCDF.TabIndex = 0;
            this.chartCDF.Text = "chart1";
            // 
            // chartPDF
            // 
            chartArea4.AxisX.Title = "x";
            chartArea4.AxisY.Title = "f(x)";
            chartArea4.Name = "ChartArea1";
            this.chartPDF.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chartPDF.Legends.Add(legend4);
            this.chartPDF.Location = new System.Drawing.Point(657, 12);
            this.chartPDF.Name = "chartPDF";
            series4.BorderWidth = 2;
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Color = System.Drawing.Color.Red;
            series4.Legend = "Legend1";
            series4.MarkerBorderWidth = 2;
            series4.MarkerColor = System.Drawing.Color.Red;
            series4.Name = "f";
            this.chartPDF.Series.Add(series4);
            this.chartPDF.Size = new System.Drawing.Size(645, 300);
            this.chartPDF.TabIndex = 1;
            this.chartPDF.Text = "chart2";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnPlotUniform);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtUniformB);
            this.groupBox1.Controls.Add(this.txtUniformA);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(208, 318);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(214, 152);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Равномерное распределение";
            // 
            // btnPlotUniform
            // 
            this.btnPlotUniform.Location = new System.Drawing.Point(9, 109);
            this.btnPlotUniform.Name = "btnPlotUniform";
            this.btnPlotUniform.Size = new System.Drawing.Size(199, 37);
            this.btnPlotUniform.TabIndex = 11;
            this.btnPlotUniform.Text = "Построить";
            this.btnPlotUniform.UseVisualStyleBackColor = true;
            this.btnPlotUniform.Click += new System.EventHandler(this.btnPlotUniform_Click);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(6, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 23);
            this.label4.TabIndex = 10;
            this.label4.Text = "b:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtUniformB
            // 
            this.txtUniformB.Location = new System.Drawing.Point(84, 61);
            this.txtUniformB.Name = "txtUniformB";
            this.txtUniformB.Size = new System.Drawing.Size(100, 20);
            this.txtUniformB.TabIndex = 9;
            // 
            // txtUniformA
            // 
            this.txtUniformA.Location = new System.Drawing.Point(84, 35);
            this.txtUniformA.Name = "txtUniformA";
            this.txtUniformA.Size = new System.Drawing.Size(100, 20);
            this.txtUniformA.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(6, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 23);
            this.label3.TabIndex = 7;
            this.label3.Text = "a:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtX2);
            this.groupBox2.Controls.Add(this.txtX1);
            this.groupBox2.Location = new System.Drawing.Point(12, 318);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(190, 88);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Диапазон отрисовки";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(6, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 23);
            this.label2.TabIndex = 7;
            this.label2.Text = "до x2";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(6, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 23);
            this.label1.TabIndex = 6;
            this.label1.Text = "От x1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtX2
            // 
            this.txtX2.Location = new System.Drawing.Point(84, 57);
            this.txtX2.Name = "txtX2";
            this.txtX2.Size = new System.Drawing.Size(100, 20);
            this.txtX2.TabIndex = 5;
            // 
            // txtX1
            // 
            this.txtX1.Location = new System.Drawing.Point(84, 16);
            this.txtX1.Name = "txtX1";
            this.txtX1.Size = new System.Drawing.Size(100, 20);
            this.txtX1.TabIndex = 4;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnPlotExponential);
            this.groupBox3.Controls.Add(this.txtExpLambda);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Location = new System.Drawing.Point(428, 318);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(214, 152);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Экспоненциальное распределение";
            // 
            // btnPlotExponential
            // 
            this.btnPlotExponential.Location = new System.Drawing.Point(9, 109);
            this.btnPlotExponential.Name = "btnPlotExponential";
            this.btnPlotExponential.Size = new System.Drawing.Size(199, 37);
            this.btnPlotExponential.TabIndex = 11;
            this.btnPlotExponential.Text = "Построить";
            this.btnPlotExponential.UseVisualStyleBackColor = true;
            this.btnPlotExponential.Click += new System.EventHandler(this.btnPlotExponential_Click);
            // 
            // txtExpLambda
            // 
            this.txtExpLambda.Location = new System.Drawing.Point(84, 35);
            this.txtExpLambda.Name = "txtExpLambda";
            this.txtExpLambda.Size = new System.Drawing.Size(100, 20);
            this.txtExpLambda.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(6, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 23);
            this.label6.TabIndex = 7;
            this.label6.Text = "λ:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtNormalSigma);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.btnPlotNormal);
            this.groupBox4.Controls.Add(this.txtNormalMu);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Location = new System.Drawing.Point(648, 318);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(214, 152);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Нормальное распределение";
            // 
            // txtNormalSigma
            // 
            this.txtNormalSigma.Location = new System.Drawing.Point(84, 63);
            this.txtNormalSigma.Name = "txtNormalSigma";
            this.txtNormalSigma.Size = new System.Drawing.Size(100, 20);
            this.txtNormalSigma.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(6, 61);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 23);
            this.label7.TabIndex = 12;
            this.label7.Text = "σ:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPlotNormal
            // 
            this.btnPlotNormal.Location = new System.Drawing.Point(9, 109);
            this.btnPlotNormal.Name = "btnPlotNormal";
            this.btnPlotNormal.Size = new System.Drawing.Size(199, 37);
            this.btnPlotNormal.TabIndex = 11;
            this.btnPlotNormal.Text = "Построить";
            this.btnPlotNormal.UseVisualStyleBackColor = true;
            this.btnPlotNormal.Click += new System.EventHandler(this.btnPlotNormal_Click);
            // 
            // txtNormalMu
            // 
            this.txtNormalMu.Location = new System.Drawing.Point(84, 35);
            this.txtNormalMu.Name = "txtNormalMu";
            this.txtNormalMu.Size = new System.Drawing.Size(100, 20);
            this.txtNormalMu.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(6, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 23);
            this.label5.TabIndex = 7;
            this.label5.Text = "μ:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.groupBox6);
            this.groupBox5.Controls.Add(this.txtErlangLambda);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Controls.Add(this.btnPlotErlang);
            this.groupBox5.Controls.Add(this.txtErlangK);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Location = new System.Drawing.Point(868, 318);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(214, 152);
            this.groupBox5.TabIndex = 6;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Распределение Эрланга";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.textBox1);
            this.groupBox6.Controls.Add(this.label10);
            this.groupBox6.Controls.Add(this.button1);
            this.groupBox6.Controls.Add(this.textBox2);
            this.groupBox6.Controls.Add(this.label11);
            this.groupBox6.Location = new System.Drawing.Point(214, 4);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(214, 152);
            this.groupBox6.TabIndex = 14;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Распределение Эрланга";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(84, 63);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 13;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(6, 61);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(72, 23);
            this.label10.TabIndex = 12;
            this.label10.Text = "λ:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(9, 109);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(199, 37);
            this.button1.TabIndex = 11;
            this.button1.Text = "Построить";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(84, 35);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.Location = new System.Drawing.Point(6, 33);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(72, 23);
            this.label11.TabIndex = 7;
            this.label11.Text = "k:";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtErlangLambda
            // 
            this.txtErlangLambda.Location = new System.Drawing.Point(84, 63);
            this.txtErlangLambda.Name = "txtErlangLambda";
            this.txtErlangLambda.Size = new System.Drawing.Size(100, 20);
            this.txtErlangLambda.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(6, 61);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 23);
            this.label8.TabIndex = 12;
            this.label8.Text = "λ:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPlotErlang
            // 
            this.btnPlotErlang.Location = new System.Drawing.Point(9, 109);
            this.btnPlotErlang.Name = "btnPlotErlang";
            this.btnPlotErlang.Size = new System.Drawing.Size(199, 37);
            this.btnPlotErlang.TabIndex = 11;
            this.btnPlotErlang.Text = "Построить";
            this.btnPlotErlang.UseVisualStyleBackColor = true;
            this.btnPlotErlang.Click += new System.EventHandler(this.btnPlotErlang_Click);
            // 
            // txtErlangK
            // 
            this.txtErlangK.Location = new System.Drawing.Point(84, 35);
            this.txtErlangK.Name = "txtErlangK";
            this.txtErlangK.Size = new System.Drawing.Size(100, 20);
            this.txtErlangK.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.Location = new System.Drawing.Point(6, 33);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 23);
            this.label9.TabIndex = 7;
            this.label9.Text = "k:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.groupBox8);
            this.groupBox7.Controls.Add(this.txtPoissonLambda);
            this.groupBox7.Controls.Add(this.label14);
            this.groupBox7.Controls.Add(this.button3);
            this.groupBox7.Location = new System.Drawing.Point(1088, 318);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(214, 152);
            this.groupBox7.TabIndex = 15;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Пуассоновское распределение";
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.textBox3);
            this.groupBox8.Controls.Add(this.label12);
            this.groupBox8.Controls.Add(this.button2);
            this.groupBox8.Controls.Add(this.textBox4);
            this.groupBox8.Controls.Add(this.label13);
            this.groupBox8.Location = new System.Drawing.Point(214, 4);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(214, 152);
            this.groupBox8.TabIndex = 14;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Распределение Эрланга";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(84, 63);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 13;
            // 
            // label12
            // 
            this.label12.Location = new System.Drawing.Point(6, 61);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(72, 23);
            this.label12.TabIndex = 12;
            this.label12.Text = "λ:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(9, 109);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(199, 37);
            this.button2.TabIndex = 11;
            this.button2.Text = "Построить";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(84, 35);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 20);
            this.textBox4.TabIndex = 8;
            // 
            // label13
            // 
            this.label13.Location = new System.Drawing.Point(6, 33);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(72, 23);
            this.label13.TabIndex = 7;
            this.label13.Text = "k:";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtPoissonLambda
            // 
            this.txtPoissonLambda.Location = new System.Drawing.Point(84, 34);
            this.txtPoissonLambda.Name = "txtPoissonLambda";
            this.txtPoissonLambda.Size = new System.Drawing.Size(100, 20);
            this.txtPoissonLambda.TabIndex = 13;
            // 
            // label14
            // 
            this.label14.Location = new System.Drawing.Point(6, 32);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(72, 23);
            this.label14.TabIndex = 12;
            this.label14.Text = "λ:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(9, 109);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(199, 37);
            this.button3.TabIndex = 11;
            this.button3.Text = "Построить";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnPlotPoisson_Click);
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.lblVariance);
            this.groupBox9.Controls.Add(this.lblMean);
            this.groupBox9.Location = new System.Drawing.Point(12, 412);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(190, 62);
            this.groupBox9.TabIndex = 16;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Полученные параметры";
            // 
            // lblVariance
            // 
            this.lblVariance.Location = new System.Drawing.Point(6, 38);
            this.lblVariance.Name = "lblVariance";
            this.lblVariance.Size = new System.Drawing.Size(178, 19);
            this.lblVariance.TabIndex = 1;
            this.lblVariance.Text = "Дисперсия: ";
            this.lblVariance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMean
            // 
            this.lblMean.Location = new System.Drawing.Point(6, 19);
            this.lblMean.Name = "lblMean";
            this.lblMean.Size = new System.Drawing.Size(178, 19);
            this.lblMean.TabIndex = 0;
            this.lblMean.Text = "Мат. ожидание: ";
            this.lblMean.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 486);
            this.Controls.Add(this.groupBox9);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chartPDF);
            this.Controls.Add(this.chartCDF);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chartCDF)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPDF)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartCDF;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPDF;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtX2;
        private System.Windows.Forms.TextBox txtX1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnPlotUniform;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtUniformB;
        private System.Windows.Forms.TextBox txtUniformA;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnPlotExponential;
        private System.Windows.Forms.TextBox txtExpLambda;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtNormalSigma;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnPlotNormal;
        private System.Windows.Forms.TextBox txtNormalMu;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtErlangLambda;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnPlotErlang;
        private System.Windows.Forms.TextBox txtErlangK;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtPoissonLambda;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.Label lblMean;
        private System.Windows.Forms.Label lblVariance;
    }
}

