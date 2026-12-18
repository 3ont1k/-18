using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace работа_18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {


                double x, a, b, c;
                double v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12;
                a = Convert.ToDouble(textBox1.Text);
                b = Convert.ToDouble(textBox4.Text);
                c = Convert.ToDouble(textBox2.Text);
                v1 = 1 / a;
                v2 = 1 / (b + c);
                v3 = v1 - v2;
                v4 = v1 + v2;
                v5 = v3 / v4;
                v6 = Math.Pow(b, 2);
                v7 = Math.Pow(c, 2);
                v8 = Math.Pow(a, 2);
                v9 = v6 + v7 - v8;
                v10 = 1 + v9 / (2 * b * c);
                v11 = a - b - c;
                v12 = v11 / (a * b * c);
                x = v5 * v10 / v12;
                textBox3.Text = x.ToString();
            }
            catch (Exception ex)
            {
                HandleError(ex);
                textBox1.Clear();
                textBox4.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
        }
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void программаРасчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox4.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
        static void HandleError(Exception ex)
        {
            MessageBox.Show("Проверьте правильность написанных данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);


        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 newF = new Form2();
            newF.Show();
        }
    }
}
