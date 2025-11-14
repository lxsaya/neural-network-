namespace WindowsFormsApp1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.NecessaryOutput = new System.Windows.Forms.NumericUpDown();
            this.button16 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.label_Output = new System.Windows.Forms.Label();
            this.label_Probability = new System.Windows.Forms.Label();
            this.button18 = new System.Windows.Forms.Button();
            this.Training = new System.Windows.Forms.Button();
            this.chart_Eavr = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.NecessaryOutput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Eavr)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(18, 78);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(59, 57);
            this.button1.TabIndex = 0;
            this.button1.Text = "0";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(83, 78);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(56, 58);
            this.button2.TabIndex = 1;
            this.button2.Text = "1";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Location = new System.Drawing.Point(145, 78);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(59, 58);
            this.button3.TabIndex = 2;
            this.button3.Text = "2";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.White;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Location = new System.Drawing.Point(145, 142);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(59, 59);
            this.button4.TabIndex = 5;
            this.button4.Text = "5";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.White;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Location = new System.Drawing.Point(83, 142);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(56, 59);
            this.button5.TabIndex = 4;
            this.button5.Text = "4";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.White;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Location = new System.Drawing.Point(18, 141);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(59, 58);
            this.button6.TabIndex = 3;
            this.button6.Text = "3";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.White;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Location = new System.Drawing.Point(145, 207);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(59, 56);
            this.button7.TabIndex = 8;
            this.button7.Text = "8";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.White;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Location = new System.Drawing.Point(83, 207);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(56, 56);
            this.button8.TabIndex = 7;
            this.button8.Text = "7";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.White;
            this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button9.Location = new System.Drawing.Point(18, 205);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(58, 58);
            this.button9.TabIndex = 6;
            this.button9.Text = "6";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button10
            // 
            this.button10.BackColor = System.Drawing.Color.White;
            this.button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button10.Location = new System.Drawing.Point(145, 269);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(59, 57);
            this.button10.TabIndex = 11;
            this.button10.Text = "11";
            this.button10.UseVisualStyleBackColor = false;
            this.button10.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button11
            // 
            this.button11.BackColor = System.Drawing.Color.White;
            this.button11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button11.Location = new System.Drawing.Point(83, 269);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(56, 56);
            this.button11.TabIndex = 10;
            this.button11.Text = "10";
            this.button11.UseVisualStyleBackColor = false;
            this.button11.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button12
            // 
            this.button12.BackColor = System.Drawing.Color.White;
            this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button12.Location = new System.Drawing.Point(18, 271);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(59, 55);
            this.button12.TabIndex = 9;
            this.button12.Text = "9";
            this.button12.UseVisualStyleBackColor = false;
            this.button12.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button13
            // 
            this.button13.BackColor = System.Drawing.Color.White;
            this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button13.Location = new System.Drawing.Point(145, 332);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(59, 54);
            this.button13.TabIndex = 14;
            this.button13.Text = "14";
            this.button13.UseVisualStyleBackColor = false;
            this.button13.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button14
            // 
            this.button14.BackColor = System.Drawing.Color.White;
            this.button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button14.Location = new System.Drawing.Point(83, 332);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(56, 54);
            this.button14.TabIndex = 13;
            this.button14.Text = "13";
            this.button14.UseVisualStyleBackColor = false;
            this.button14.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // button15
            // 
            this.button15.BackColor = System.Drawing.Color.White;
            this.button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button15.Location = new System.Drawing.Point(18, 332);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(59, 54);
            this.button15.TabIndex = 12;
            this.button15.Text = "12";
            this.button15.UseVisualStyleBackColor = false;
            this.button15.Click += new System.EventHandler(this.OnPixelButtonClick);
            // 
            // NecessaryOutput
            // 
            this.NecessaryOutput.Location = new System.Drawing.Point(39, 412);
            this.NecessaryOutput.Name = "NecessaryOutput";
            this.NecessaryOutput.Size = new System.Drawing.Size(120, 22);
            this.NecessaryOutput.TabIndex = 18;
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(39, 450);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(47, 44);
            this.button16.TabIndex = 16;
            this.button16.Text = "test";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.button_SaveTestSample_Click);
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(111, 450);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(48, 44);
            this.button17.TabIndex = 17;
            this.button17.Text = "train";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.button_SaveTrainSample_Click);
            // 
            // label_Output
            // 
            this.label_Output.AutoSize = true;
            this.label_Output.Font = new System.Drawing.Font("Microsoft Sans Serif", 24.192F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Output.Location = new System.Drawing.Point(12, 20);
            this.label_Output.Name = "label_Output";
            this.label_Output.Size = new System.Drawing.Size(88, 48);
            this.label_Output.TabIndex = 19;
            this.label_Output.Text = "Out";
            // 
            // label_Probability
            // 
            this.label_Probability.AutoSize = true;
            this.label_Probability.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.128F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Probability.Location = new System.Drawing.Point(167, 33);
            this.label_Probability.Name = "label_Probability";
            this.label_Probability.Size = new System.Drawing.Size(183, 32);
            this.label_Probability.TabIndex = 20;
            this.label_Probability.Text = "Вероятность";
            // 
            // button18
            // 
            this.button18.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.128F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button18.Location = new System.Drawing.Point(227, 92);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(179, 44);
            this.button18.TabIndex = 21;
            this.button18.Text = "Распознать";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.recognizeButton_Click);
            // 
            // Training
            // 
            this.Training.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.824F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Training.Location = new System.Drawing.Point(227, 142);
            this.Training.Name = "Training";
            this.Training.Size = new System.Drawing.Size(136, 44);
            this.Training.TabIndex = 22;
            this.Training.Text = "Обучить";
            this.Training.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Training.UseVisualStyleBackColor = true;
            this.Training.Click += new System.EventHandler(this.button_Training_Click);
            // 
            // chart_Eavr
            // 
            chartArea1.Name = "ChartArea1";
            this.chart_Eavr.ChartAreas.Add(chartArea1);
            this.chart_Eavr.Location = new System.Drawing.Point(429, 92);
            this.chart_Eavr.Name = "chart_Eavr";
            series1.BorderWidth = 3;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Name = "Series1";
            this.chart_Eavr.Series.Add(series1);
            this.chart_Eavr.Size = new System.Drawing.Size(706, 402);
            this.chart_Eavr.TabIndex = 23;
            this.chart_Eavr.Text = "chart1";
            title1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.792F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            title1.Name = "Title1";
            title1.Text = "График средних энергий ошибок";
            this.chart_Eavr.Titles.Add(title1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(125F, 125F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1147, 526);
            this.Controls.Add(this.chart_Eavr);
            this.Controls.Add(this.Training);
            this.Controls.Add(this.button18);
            this.Controls.Add(this.label_Probability);
            this.Controls.Add(this.label_Output);
            this.Controls.Add(this.button17);
            this.Controls.Add(this.button16);
            this.Controls.Add(this.NecessaryOutput);
            this.Controls.Add(this.button13);
            this.Controls.Add(this.button14);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.NecessaryOutput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Eavr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.NumericUpDown NecessaryOutput;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.Button button17;
        private System.Windows.Forms.Label label_Output;
        private System.Windows.Forms.Label label_Probability;
        private System.Windows.Forms.Button button18;
        private System.Windows.Forms.Button Training;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Eavr;
    }
}

