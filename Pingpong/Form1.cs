using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pingpong
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        // Game state variables
        int playerScore = 0;
        int aiScore = 0;

        int ballX = 5; // horizontal velocity
        int ballY = 5; // vertical velocity
        int playerSpeed = 6; // player paddle speed
        int aiSpeed = 4; // ai paddle maximum step per tick

        bool moveUp = false;
        bool moveDown = false;

        Random rnd = new Random();
        bool gameRunning = false;
        int secondsElapsed = 0;

        public Form1()
        {
            InitializeComponent();
            // Only run runtime initialization (setup, timers) when not in designer
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Runtime)
            {
                // Place paddles and ball correctly at start
                ResetGame();
                // Ensure timers are stopped until game starts
                gameTimer.Enabled = false;
                timeTimer.Enabled = false;
            }
        }

        private void ResetGame()
        {
            playerScore = 0;
            aiScore = 0;
            lblScore.Text = "0 : 0";
            lblInfo.Text = "Presiona SPACE para iniciar";
            gameRunning = false;
            secondsElapsed = 0;
            lblTime.Text = "00:00";
            timeTimer.Enabled = false;

            // center paddles vertically
            pbPlayer.Location = new Point(20, (ClientSize.Height - pbPlayer.Height) / 2);
            pbAI.Location = new Point(ClientSize.Width - 30, (ClientSize.Height - pbAI.Height) / 2);

            ResetBall();
        }

        private void ResetBall()
        {
            // place ball in center
            pbBall.Location = new Point((ClientSize.Width - pbBall.Width) / 2, (ClientSize.Height - pbBall.Height) / 2);

            // choose random initial direction, ensure not zero
            ballX = rnd.Next(0, 2) == 0 ? 5 : -5;
            ballY = rnd.Next(0, 2) == 0 ? 4 : -4;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // Move player paddle based on key state
            if (moveUp)
            {
                pbPlayer.Top -= playerSpeed;
                if (pbPlayer.Top < 0) pbPlayer.Top = 0;
            }
            else if (moveDown)
            {
                pbPlayer.Top += playerSpeed;
                if (pbPlayer.Bottom > ClientSize.Height) pbPlayer.Top = ClientSize.Height - pbPlayer.Height;
            }

            // Simple AI: move towards ball Y position gradually
            int aiCenter = pbAI.Top + pbAI.Height / 2;
            int ballCenterY = pbBall.Top + pbBall.Height / 2;
            if (aiCenter < ballCenterY)
            {
                pbAI.Top += Math.Min(aiSpeed, ballCenterY - aiCenter);
            }
            else if (aiCenter > ballCenterY)
            {
                pbAI.Top -= Math.Min(aiSpeed, aiCenter - ballCenterY);
            }
            // Clamp AI within form
            if (pbAI.Top < 0) pbAI.Top = 0;
            if (pbAI.Bottom > ClientSize.Height) pbAI.Top = ClientSize.Height - pbAI.Height;

            // Move ball
            pbBall.Left += ballX;
            pbBall.Top += ballY;

            // Bounce off top/bottom
            if (pbBall.Top <= 0)
            {
                pbBall.Top = 0;
                ballY = -ballY;
            }
            if (pbBall.Bottom >= ClientSize.Height)
            {
                pbBall.Top = ClientSize.Height - pbBall.Height;
                ballY = -ballY;
            }

            // Collision with player paddle
            if (pbBall.Bounds.IntersectsWith(pbPlayer.Bounds) && ballX < 0)
            {
                // place ball to the right of player paddle to avoid repeated collisions
                pbBall.Left = pbPlayer.Right;
                ballX = -ballX; // reverse X

                // slightly change Y based on where it hits the paddle
                int hitPos = (pbBall.Top + pbBall.Height / 2) - (pbPlayer.Top + pbPlayer.Height / 2);
                ballY = hitPos / 8; // adjust vertical speed
                if (ballY == 0) ballY = rnd.Next(0, 2) == 0 ? 3 : -3;
            }

            // Collision with AI paddle
            if (pbBall.Bounds.IntersectsWith(pbAI.Bounds) && ballX > 0)
            {
                pbBall.Left = pbAI.Left - pbBall.Width;
                ballX = -ballX;

                int hitPos = (pbBall.Top + pbBall.Height / 2) - (pbAI.Top + pbAI.Height / 2);
                ballY = hitPos / 8;
                if (ballY == 0) ballY = rnd.Next(0, 2) == 0 ? 3 : -3;
            }

            // Ball passed left (player missed)
            if (pbBall.Left <= 0)
            {
                aiScore++;
                lblScore.Text = $"{playerScore} : {aiScore}";
                ResetBall();
            }

            // Ball passed right (AI missed)
            if (pbBall.Right >= ClientSize.Width)
            {
                playerScore++;
                lblScore.Text = $"{playerScore} : {aiScore}";
                ResetBall();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && !gameRunning)
            {
                // start the game
                gameRunning = true;
                lblInfo.Text = "";
                gameTimer.Enabled = true;
                // start time timer
                secondsElapsed = 0;
                lblTime.Text = "00:00";
                timeTimer.Enabled = true;
                return;
            }
            if (e.KeyCode == Keys.Up)
            {
                moveUp = true;
            }
            else if (e.KeyCode == Keys.Down)
            {
                moveDown = true;
            }
            else if (e.KeyCode == Keys.R)
            {
                // Restart scores and positions
                ResetGame();
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                moveUp = false;
            }
            else if (e.KeyCode == Keys.Down)
            {
                moveDown = false;
            }
        }

        private void timeTimer_Tick(object sender, EventArgs e)
        {
            secondsElapsed++;
            int minutes = secondsElapsed / 60;
            int seconds = secondsElapsed % 60;
            lblTime.Text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
}
