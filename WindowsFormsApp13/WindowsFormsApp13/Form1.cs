using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pathInput = "t.txt";
            string pathOutput = "t1.txt";

            if (!File.Exists(pathInput))
            {
                MessageBox.Show("Файл t.txt не найден!");
                return;
            }

            string text = File.ReadAllText(pathInput);
            textBox1.Text = text;

            Stack<int> stack = new Stack<int>();
            StringBuilder result = new StringBuilder(text);
            bool hasErrors = false;

            for (int i = 0; i < result.Length; i++)
            {
                if (result[i] == '(')
                {
                    stack.Push(i);
                }
                else if (result[i] == ')')
                {
                    if (stack.Count > 0)
                    {
                        stack.Pop();
                    }
                    else
                    {
                        MessageBox.Show("Лишняя ) в позиции: " + (i + 1));
                        result.Remove(i, 1);
                        i--;
                        hasErrors = true;
                    }
                }
            }

            while (stack.Count > 0)
            {
                int pos = stack.Pop();
                MessageBox.Show("Лишняя ( в позиции: " + (pos + 1));
                result.Remove(pos, 1);
                hasErrors = true;
            }

            if (!hasErrors)
            {
                MessageBox.Show("Скобки сбалансированы");
            }

            File.WriteAllText(pathOutput, result.ToString());
            textBox2.Text = result.ToString();
        }
    }
}
