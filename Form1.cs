using org.mariuszgromada.math.mxparser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Net.Mime.MediaTypeNames;

namespace Practika_Metod1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(1010, 580);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Function f = new Function("f(x) = " + textBox1.Text);
                double Xmin = double.Parse(textBox8.Text);
                double Xmax = double.Parse(textBox7.Text);
                double Step = double.Parse(textBox6.Text);

                int count = (int)((Xmax - Xmin) / Step) + 1;
                double[] x = new double[count];
                double[] y = new double[count];

                bool hasValidPoints = false;

                for (int i = 0; i < count; i++)
                {
                    x[i] = Xmin + Step * i;
                    try
                    {
                        y[i] = f.calculate(x[i]);
                        if (!double.IsNaN(y[i]) && !double.IsInfinity(y[i]))
                            hasValidPoints = true;
                    }
                    catch
                    {
                        y[i] = double.NaN;
                    }
                }
                if (!hasValidPoints)
                {
                    MessageBox.Show("Нет точек для построения графика!");
                    return;
                }

                chart1.Series[0].Points.Clear();
                for (int i = 0; i < count; i++)
                    if (!double.IsNaN(y[i]) && !double.IsInfinity(y[i]))
                        chart1.Series[0].Points.AddXY(x[i], y[i]);

                chart1.Series[0].ChartType = SeriesChartType.Line;
                chart1.ChartAreas[0].AxisX.Minimum = Xmin;
                chart1.ChartAreas[0].AxisX.Maximum = Xmax;
                chart1.ChartAreas[0].AxisY.Minimum = double.Parse(textBox10.Text);
                chart1.ChartAreas[0].AxisY.Maximum = double.Parse(textBox9.Text);
                chart1.ChartAreas[0].AxisX.Crossing = 0;
                chart1.ChartAreas[0].AxisY.Crossing = 0;
                chart1.ChartAreas[0].AxisX.LineWidth = 2;
                chart1.ChartAreas[0].AxisY.LineWidth = 2;
            }
            catch
            {
                MessageBox.Show("Ошибка ввода данных!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Function f = new Function("f(x) = " + textBox1.Text);

                double a = Convert.ToDouble(textBox2.Text);
                double b = Convert.ToDouble(textBox3.Text);
                double tochnost = Convert.ToDouble(textBox5.Text);

                double fa = f.calculate(a);

                double fb = f.calculate(b);

                if (fa * fb < 0)
                {
                    while ((b - a) > tochnost)
                    {
                        double c = (a + b) / 2;

                        fa = f.calculate(a);

                        fb = f.calculate(b);

                        double fc = f.calculate(c);

                        if (fc == 0)
                        {
                            a = c;
                            break;
                        }
                        else
                        {
                            if ((fa * fc) < 0)
                            {
                                b = c;
                            }
                            else
                            {
                                a = c;
                            }
                        }
                    }
                    textBox4.Text += Convert.ToString(a) + Environment.NewLine;
                }
                else { textBox4.Text += "Корней нет" + Environment.NewLine;}
            }
            catch { }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "2*sin(x+(pi/3))-0.5*x^2+1";
            textBox8.Text = "-5";
            textBox7.Text = "5";
            textBox10.Text = "-5";
            textBox9.Text = "5";
            textBox6.Text = "1";
            textBox5.Text = "0,0000001";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                Function f = new Function("f(x) = " + textBox1.Text);


                double a = Convert.ToDouble(textBox2.Text);
                double b = Convert.ToDouble(textBox3.Text);
                double tochnost = Convert.ToDouble(textBox5.Text);
                double Xn;
                double h;

                Function firstValue = new Function("first(x) = der(f(x), x)");
                firstValue.addDefinitions(f);

                Function secondValue = new Function("second(x) = der(first(x), x)");
                secondValue.addDefinitions(firstValue);

                double fa = f.calculate(a);
                double fb = f.calculate(b);
                if (fa * fb < 0)
                {
                    double f1 = firstValue.calculate(a);
                    double f2 = secondValue.calculate(a);

                    if ((fa * f2) > 0)
                    {
                        Xn = a;
                    }
                    else
                    {
                        Xn = b;
                    }

                    do
                    {
                        double fXn = f.calculate(Xn);
                        double fXn1 = firstValue.calculate(Xn);
                        h = fXn / fXn1;
                        double Xn_1 = Xn - h;

                        Xn = Xn_1;

                    }
                    while (Math.Abs(h) >= tochnost || Math.Abs(f.calculate(Xn)) >= tochnost);
                    textBox4.Text += Convert.ToString(Xn) + Environment.NewLine;
                }
                else { textBox4.Text += "Корней нет" + Environment.NewLine; }
            }
            catch { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                Function f = new Function("f(x) = " + textBox1.Text);

                double a = Convert.ToDouble(textBox2.Text);
                double b = Convert.ToDouble(textBox3.Text);
                double fa = f.calculate(a);
                double fb = f.calculate(b);
                if (fa * fb < 0)
                {
                    double tochnost = Convert.ToDouble(textBox5.Text);
                    double Xn_1_1 = a;
                    double Xn = b;
                    double Xn_1;

                    do
                    {
                        double fXn_1_1 = f.calculate(Xn_1_1);
                        double fXn = f.calculate(Xn);

                        Xn_1 = Xn - fXn * (Xn - Xn_1_1) / (fXn - fXn_1_1);

                        Xn_1_1 = Xn;
                        Xn = Xn_1;
                    }
                    while (Math.Abs(Xn - Xn_1_1) >= tochnost && Math.Abs(f.calculate(Xn)) >= tochnost);
                    textBox4.Text += Convert.ToString(Xn) + Environment.NewLine;
                }
                else { textBox4.Text += "Корней нет" + Environment.NewLine; }
            }
            catch {}
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                Function f = new Function("f(x) = " + textBox1.Text);
                double a = Convert.ToDouble(textBox2.Text);
                double b = Convert.ToDouble(textBox3.Text);
                double fa = f.calculate(a);
                double fb = f.calculate(b);
                if (fa * fb < 0)
                {

                    double tochnost = Convert.ToDouble(textBox5.Text);
                    double Xn = (a + b) / 2;

                    Function firstValue = new Function("first(x) = der(f(x), x)");
                    firstValue.addDefinitions(f);

                    do
                    {
                        double fXn = f.calculate(Xn);
                        double f1 = firstValue.calculate(Xn);
                        double lambda = 1 / f1;
                        double fiXn = Xn - lambda * fXn;

                        Xn = fiXn;
                    }
                    while (Math.Abs(f.calculate(Xn)) >= tochnost);
                    textBox4.Text += Convert.ToString(Xn) + Environment.NewLine;
                }
                else { textBox4.Text += "Корней нет" + Environment.NewLine; }
            }
            catch {}
        }
    }
}
