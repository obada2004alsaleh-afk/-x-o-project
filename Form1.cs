using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp12
{
    public partial class Form1 : Form
    {
        bool gameOver = false;
        Button[] cells;
        string Check = "null";

        int[][] wins =
            {
    new int[]{0,1,2}, // صف أول
    new int[]{3,4,5}, // صف ثاني
    new int[]{6,7,8}, // صف ثالث
    new int[]{0,3,6}, // عمود أول
    new int[]{1,4,7}, // عمود ثاني
    new int[]{2,5,8}, // عمود ثالث
    new int[]{0,4,8}, // قطري 1
    new int[]{2,4,6}  // قطري 2

            };
        public Form1()
        {
            InitializeComponent();
        }
        string WinnerName;
        private void CheckWinner()
        {

            foreach (var w in wins)
            {
                string a = cells[w[0]].Tag.ToString();
                string b = cells[w[1]].Tag.ToString();
                string c = cells[w[2]].Tag.ToString();


                if (a != "Empty" && a == b && b == c)
                {

                    if (label2.Text == "مودي")
                    {
                        label5.Text = "ليان";
                        WinnerName = "ليان";
                    }
                    else
                    {
                        label5.Text = "مودي";
                        WinnerName = "مودي";
                    }
                    MessageBox.Show("الف مبروك \n" + WinnerName, "winner");
                    foreach (Button btt in cells)
                    {
                        btt.Enabled = false;
                    }
                    label2.Text = "Game Over";
                    return;
                }


            }




        }
        Bitmap gridBitmap;
        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackgroundImage = Properties.Resources.i;
            this.BackgroundImageLayout = ImageLayout.Zoom;
            gridBitmap = new Bitmap(this.Width, this.Height);
            using (Graphics g = Graphics.FromImage(gridBitmap))
            {
                Pen pen = new Pen(Color.White, 9);
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.DrawLine(pen, 230, 50, 230, 225);
                g.DrawLine(pen, 340, 50, 340, 225);
                g.DrawLine(pen, 160, 100, 430, 100);
                g.DrawLine(pen, 160, 160, 430, 160);
            }

            Color color = Color.AliceBlue;
            cells = new Button[]
                  {
                button2,button3, button4, button5, button6,button7,button8,button9,button10


                  };

            foreach (Button b in cells)
            {
                b.Tag = "Empty";
            }



        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        int moveCount = 0;
        private void All_Ckeck_Box(object sender, EventArgs e)
        {
            Button cb = (Button)sender;


            if (cb.Tag != "Empty")
            {
                MessageBox.Show("wrong shoice", "wrong");
                return;
            }

            if (Check == "null" || Check == "o")
            {
                cb.BackgroundImage = Properties.Resources.x_Letter;
                Check = "x";
                label2.Text = "ليان";
                cb.Tag = "x";
            }

            else
            {
                cb.BackgroundImage = Properties.Resources.o;
                Check = "o";
                label2.Text = "مودي";
                cb.Tag = "o";

            }
            moveCount++; // زيادة عداد الحركات

            // استدعاء CheckWinner فقط بعد الحركة الخامسة
            if (moveCount >= 5)
                CheckWinner();

        }



        private void button1_Click(object sender, EventArgs e)
        {
            foreach (var a in cells)
            {
                a.BackgroundImage = Properties.Resources.images;
                a.Tag = "Empty";
                label2.Text = "مودي";
                label5.Text = "In Progress";
                a.Enabled = true;
            }
        }
    }
}
