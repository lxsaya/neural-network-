using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using WindowsFormsApp1.NeuroNet;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private double[] inputPixels;
        private Network network;

        public Form1()
        {
            InitializeComponent();

            inputPixels = new double[15];
            network = new Network();
        }

        private void OnPixelButtonClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (button.BackColor == Color.White)
            {
                button.BackColor = Color.Black;
                inputPixels[button.TabIndex] = 1d;
            }
            else
            {
                button.BackColor = Color.White;
                inputPixels[button.TabIndex] = 0d;
            }
        }

        //сохранить в файл ОБУЧАЮЩИЙ пример 
        private void button_SaveTrainSample_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "train.txt";
            string tmpStr = NecessaryOutput.Value.ToString();

            for (int i = 0; i < inputPixels.Length; i++)
            {
                tmpStr += " " + inputPixels[i].ToString();
            }
            tmpStr += "\n";
            File.AppendAllText(path, tmpStr);

        }

        //сохранить в файл Тестовый пример 
        private void button_SaveTestSample_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "test.txt";
            string tmpStr = NecessaryOutput.Value.ToString();

            for (int i = 0; i < inputPixels.Length; i++)
            {
                tmpStr += " " + inputPixels[i].ToString();
            }
            tmpStr += "\n";
            File.AppendAllText(path, tmpStr);

        }

        // Обработчик события клика кнопки "Распознать"
        private void recognizeButton_Click(object sender, EventArgs e)
        {
            network.ForwardPass(network, inputPixels);
            label_Output.Text = network.Fact.ToList().IndexOf(network.Fact.Max()).ToString();
            label_Probability.Text = (100 * network.Fact.Max()).ToString("0.00") + "%";
        }

        private void button_Training_Click(object sender, EventArgs e)
        {
            network.Train(network);

            for (int i = 0; i < network.E_error_avr.Length; i++)
            {
                chart_Eavr.Series[0].Points.AddY(network.E_error_avr[i]);
            }
            MessageBox.Show("Обучение успешно завершено.", "информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

