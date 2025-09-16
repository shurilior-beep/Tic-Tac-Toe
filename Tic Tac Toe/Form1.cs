using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tic_Tac_Toe
{
    public partial class Form1 : Form
    {
        private Button[,] matrix;
        int x, y = 60;
        int size;
        public static bool turn = true;

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int size;
            if (int.TryParse(comboBox1.Text, out size))
            {
                ClearBoard();
                DrawBoard(60, 60, size);
            }
        }
        public void ClearBoard()
        {
            if (matrix != null)
            {
                foreach (Button btn in matrix)
                {

                    Controls.Remove(btn);
                    btn.Dispose();
                    turn = true;

                }
            }
        }








        /// <summary>
        /// draw the board
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void DrawBoard(int x, int y, int size)
        {

            matrix = new Button[size, size];



            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                x = 60;
                y += 45;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = new Button();

                    matrix[i, j].Location = new System.Drawing.Point(x, y);
                    matrix[i, j].Name = i.ToString() + "," + j.ToString();
                    matrix[i, j].Size = new System.Drawing.Size(40, 40);
                    matrix[i, j].TabIndex = 0;
                    matrix[i, j].Text = "";
                    matrix[i, j].UseVisualStyleBackColor = false;
                    Controls.Add(matrix[i, j]);
                    x += 45;
                    matrix[i, j].Click += new System.EventHandler(this.Turns);
                    matrix[i, j].Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
                }

            }
        }
        public void Turns(object sender, EventArgs e)

        {
            if (turn == true)
            {
                ((Button)sender).Text = "x";
                turn = false;
                ((Button)sender).Enabled = false;
            }
            else if (turn == false)
            {
                ((Button)sender).Text = "o";
                turn = true;
                ((Button)sender).Enabled = false;

            }
        }
        private void WinRules()
        {
            if CheckRows()
                
        }
        private bool Checkrows()
        {
            bool win = true;
            for (int i = 0; i < matrix.GetLength(0) - 1; i++)
            {
                win = true;
                for (int j = 0; j < matrix.GetLength(1) - 1; j++) 
                {
                    
                    if ((matrix[i, j].Text) == (matrix[i , j + 1]).Text)
                    {
                        win = true;
                    }
                    else
                    {
                        win = false;
                    }
                }
            }
            if (win)
                return true;
            return false;
        }




    }

}
