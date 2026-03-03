using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Remulla_IT201NS_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void label40_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox25_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox34_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double lecA, labA;

            double.TryParse(textBox6.Text, out lecA);
            double.TryParse(textBox8.Text, out labA);

            textBox9.Text = (lecA + labA).ToString();

            double lecB, labB;

            double.TryParse(textBox16.Text, out lecB);
            double.TryParse(textBox17.Text, out labB);

            textBox18.Text = (lecB + labB).ToString();

            double lecC, labC;

            double.TryParse(textBox25.Text, out lecC);
            double.TryParse(textBox26.Text, out labC);

            textBox27.Text = (lecC + labC).ToString();

            double lecD, labD;

            double.TryParse(textBox34.Text, out lecD);
            double.TryParse(textBox35.Text, out labD);

            textBox36.Text = (lecD + labD).ToString();

            double lecE, labE;

            double.TryParse(textBox43.Text, out lecE);
            double.TryParse(textBox44.Text, out labE);

            textBox45.Text = (lecE + labE).ToString();

            double lecF, labF;

            double.TryParse(textBox52.Text, out lecF);
            double.TryParse(textBox53.Text, out labF);

            textBox54.Text = (lecF + labF).ToString();

            double lecG, labG;

            double.TryParse(textBox61.Text, out lecG);
            double.TryParse(textBox62.Text, out labG);

            textBox63.Text = (lecG + labG).ToString();

            textBox67.Text = (lecG + labG + lecA + lecB + lecC + lecD + lecE + lecF + labA + labB + labC + labD + labE + labF).ToString();
            double totlabu = labA + labB + labC + labD + labE + labF + labG;

            //fee calc//
            double tcreu, totaltfee, miscfee, comlabfee, sapfee, ciscolabfee,
                exbookfee, totothfee, tottuifee, instfee, downpay, firstinst,
                secinst, thirdinst, amountdue, grandtot, discount;

            double.TryParse(textBox67.Text, out tcreu);
            double.TryParse(textBox73.Text, out totaltfee);
            double.TryParse(textBox74.Text, out miscfee);
            double.TryParse(textBox68.Text, out comlabfee);
            double.TryParse(textBox69.Text, out sapfee);
            double.TryParse(textBox70.Text, out ciscolabfee);
            double.TryParse(textBox71.Text, out exbookfee);
            double.TryParse(textBox72.Text, out totothfee);
            double.TryParse(textBox73.Text, out tottuifee);
            double.TryParse(textBox74.Text, out instfee);
            double.TryParse(textBox75.Text, out downpay);
            double.TryParse(textBox76.Text, out firstinst);
            double.TryParse(textBox77.Text, out secinst);
            double.TryParse(textBox78.Text, out thirdinst);
            double.TryParse(textBox79.Text, out amountdue);
            double.TryParse(textBox80.Text, out grandtot);
            double.TryParse(textBox81.Text, out discount);

            textBox73.Text = (tcreu * 1500).ToString();

            comlabfee = totlabu * 2500.00;
            sapfee = 2000.00;
            ciscolabfee = 4500.00;
            exbookfee = 450.00;

            textBox68.Text = (totlabu * 2500.00).ToString();
            textBox69.Text = (2000.00).ToString();
            textBox70.Text = (4500.00).ToString();
            textBox71.Text = (450.00).ToString();
            textBox72.Text = (comlabfee + sapfee + ciscolabfee + exbookfee).ToString();
            textBox74.Text = (comlabfee + sapfee + ciscolabfee + exbookfee).ToString();

            tottuifee = totaltfee + miscfee;
            textBox75.Text = (tottuifee).ToString();
            textBox77.Text = (8000.00).ToString();
            textBox78.Text = ((tottuifee - 8000)/3).ToString();
            textBox79.Text = ((tottuifee - 8000) / 3).ToString();
            textBox80.Text = ((tottuifee - 8000) / 3).ToString();
            textBox82.Text = (tottuifee).ToString();

        }

        private void textBox71_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox70_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox17.Clear();
            textBox18.Clear();
            textBox19.Clear();
            textBox20.Clear();
            textBox21.Clear();
            textBox22.Clear();
            textBox23.Clear();
            textBox24.Clear();
            textBox25.Clear();
            textBox26.Clear();
            textBox27.Clear();
            textBox28.Clear();
            textBox29.Clear();
            textBox30.Clear();
            textBox31.Clear();
            textBox32.Clear();
            textBox33.Clear();
            textBox34.Clear();
            textBox35.Clear();
            textBox36.Clear();
            textBox37.Clear();
            textBox38.Clear();
            textBox39.Clear();
            textBox40.Clear();
            textBox41.Clear();
            textBox42.Clear();
            textBox43.Clear();
            textBox44.Clear();
            textBox45.Clear();
            textBox46.Clear();
            textBox47.Clear();
            textBox48.Clear();
            textBox49.Clear();
            textBox50.Clear();
            textBox51.Clear();
            textBox52.Clear();
            textBox53.Clear();
            textBox54.Clear();
            textBox55.Clear();
            textBox56.Clear();
            textBox57.Clear();
            textBox58.Clear();
            textBox59.Clear();
            textBox60.Clear();
            textBox61.Clear();
            textBox62.Clear();
            textBox63.Clear();
            textBox64.Clear();
            textBox65.Clear();
            textBox66.Clear();
            textBox67.Clear();
            comboBox1.Text = string.Empty;
            comboBox2.Text = string.Empty;
            comboBox3.Text = string.Empty;
            comboBox4.Text = string.Empty;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox68.Clear();
            textBox69.Clear();
            textBox70.Clear();
            textBox71.Clear();
            textBox72.Clear();
            textBox73.Clear();
            textBox74.Clear();
            textBox75.Clear();
            textBox76.Clear();
            textBox77.Clear();
            textBox78.Clear();
            textBox79.Clear();
            textBox80.Clear();
            textBox81.Clear();
            textBox82.Clear();
            textBox83.Clear();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Add("BS informatio technology");
            comboBox1.Items.Add("BS computer engineering");
            comboBox1.Items.Add("BS computer science");
            comboBox1.Items.Add("BS mechanical engineering");
            comboBox1.Items.Add("BS electrical engineering");
            comboBox1.Items.Add("BS industrial engineering");
        }
    }
}
