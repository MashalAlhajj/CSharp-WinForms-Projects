using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XO_Game.Properties;

namespace XO_Game
{
    public partial class Form1 : Form
    {
        enum enPlayerTurn { Player1,Player2};
        enum enWhoWinner { Player1,Player2,Draw,InProsses};

        struct stGameStatuce
        {
            public   enWhoWinner Winner;
            public bool GameOver;
            public short PlayerCounter;


        }
        stGameStatuce GameStatuce;
        enPlayerTurn Player=enPlayerTurn.Player1;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color white = Color.FromArgb(255, 255, 255, 255);

            Pen whitePen = new Pen(white);
            whitePen.Width = 15;


            whitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            whitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;


            e.Graphics.DrawLine(whitePen, 400, 300, 1050, 300);
            e.Graphics.DrawLine(whitePen, 400, 460, 1050, 460);



            e.Graphics.DrawLine(whitePen, 610, 180, 610, 620);
            e.Graphics.DrawLine(whitePen, 840, 180, 840, 620);
        }



        public void EndGame()
        {
            lbTurn.Text = "Game Over";


            switch (GameStatuce.Winner)
            {

                case enWhoWinner.Player1:
                    lbWinner.Text = "Player 1";
                    break;

                    case enWhoWinner.Player2:
                    lbWinner.Text = "Player 2";
                    break;
                default:
                    lbWinner.Text = "Draw";
                    break;


            }

            MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }
        public bool CheckValue(Button btn1,Button btn2,Button btn3)
        {

            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() ==btn2.Tag.ToString() &&btn2.Tag.ToString()== btn3.Tag.ToString())
            {
                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;

                if (btn1.Tag.ToString() == "X")
                {

                    GameStatuce.Winner = enWhoWinner.Player1;
                    lbWinner.Text = "Player 1";
                    GameStatuce.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatuce.Winner = enWhoWinner.Player2;
                    lbWinner.Text = "Player 2";
                    GameStatuce.GameOver = true;
                    EndGame();
                    return true;
                    

                }


            }
                GameStatuce.GameOver= false;
            
            return false;


        }
        public void CheckWinner()
        {

            CheckValue(button1, button2, button3);



            CheckValue(button4, button5, button6);
           

            CheckValue(button7, button8, button9) ;
           

            CheckValue(button1, button4, button7) ;
           

            CheckValue(button2, button5, button8) ;
           
            CheckValue(button3, button6, button9) ;
            

            CheckValue(button1, button5, button9) ;


            CheckValue(button3, button5, button7) ;
            
        }
        public void ChanceImage(Button btn)
        {

            if (btn.Tag.ToString() == "?")
            {


                switch (Player)
                {
                    case enPlayerTurn.Player1:
                        btn.Image = Resources.X;
                        Player= enPlayerTurn.Player2;
                        lbTurn.Text = "Player 2";
                        GameStatuce.PlayerCounter++;
                        btn.Tag= "X";
                        CheckWinner();

                        break;

                    case enPlayerTurn.Player2:
                        btn.Image = Resources.O;
                        Player = enPlayerTurn.Player1;
                        lbTurn.Text = "Player 1";
                        GameStatuce.PlayerCounter++;
                        btn.Tag = "O";
                        CheckWinner();

                        break;
                }


            }
            else
            {
                MessageBox.Show("Wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
         
            
            
            if (GameStatuce.PlayerCounter == 9 && GameStatuce.GameOver == false)
            {
                lbWinner.Text = "Draw";
                GameStatuce.Winner = enWhoWinner.Draw;
                GameStatuce.GameOver = false;

            }



        }
        private void button_Click(object sender, EventArgs e)
        {
            ChanceImage((Button) sender);
        }
     

        void RestButton(Button btn)
        {


            btn.Image = Resources.question_mark_96;
            btn.BackColor = Color.Black;
            btn.Tag = "?";

        }

        void RestartGame(Button btn)
        {
            RestButton(button1);
            RestButton(button2);
            RestButton(button3);
            RestButton(button4);
            RestButton(button5);
            RestButton(button6);
            RestButton(button7);
            RestButton(button8);
            RestButton(button9);


            Player = enPlayerTurn.Player1;
            lbWinner.Text = "In Prosses";
            GameStatuce.PlayerCounter = 0;
            GameStatuce.GameOver = true;

        }
        private void button10_Click(object sender, EventArgs e)
        {
            RestartGame(btnRestartGame);
        }
    }
}
