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
        public Form1()
        {
            InitializeComponent();
            
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClearBoard();
            int size = int.Parse(comboBox1.Text);
            DrawBoard(x, y, size);
        }

        private void ClearBoard()
        {
            // Check if the matrix exists
            if (matrix != null)
            {
                // Loop through all buttons and remove them from the form's controls
                foreach (Button btn in matrix)
                {
                    Controls.Remove(btn);
                    btn.Dispose(); // It's good practice to dispose of objects
                }
                // Set the matrix to null to indicate no board is currently drawn
                matrix = null;
            }
        }

        /// <summary>
        /// draw the board
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void DrawBoard(int x, int y, int size)
        {
            int rows;
            int cols;
            Button[,] matrix = new Button[size, size];
            
           

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                x = 60;
                y += 45;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = new Button();

                    matrix[i, j].BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
                    matrix[i, j].Location = new System.Drawing.Point(x, y);
                    matrix[i, j].Name = i.ToString()+","+j.ToString();
                    matrix[i, j].Size = new System.Drawing.Size(40, 40);
                    matrix[i, j].TabIndex = 0;
                    matrix[i, j].Text = "";
                    matrix[i, j].UseVisualStyleBackColor = false;
                    Controls.Add(matrix[i, j]);
                    x += 45;
                }
                
            }
        }
    }
}
