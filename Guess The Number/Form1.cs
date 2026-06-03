using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Guess_The_Number
{
    public partial class Form1 : Form
    {
        int secretNumber;
        int guessCount = 0;
        int playerScore = 0;
        int computerScore = 0;
        string guessedList = "";
        int timeLeft = 60;
        public Form1()
        {
            InitializeComponent();
            StartNewRound();
        }

        void StartNewRound()
        {
            timer1.Stop();
            Random rnd = new Random();
            secretNumber = rnd.Next(1, 11);
            guessCount = 0;
            guessedList = "";

            textBox1.Text = "";
            lblFeedback.Text = "";
            lblGuessCount.Text = "No. of guesses: 0/3";
            lblGuessedNumbers.Text = "Guessed numbers are: ";
            label1.Text = "Computer Score: " + computerScore;
            label2.Text = "Player Score: " + playerScore;
            timeLeft = 60;
            TImeLeftlabel.Text = "Time left: 60 seconds";
            timer1.Start();
        }

        private void GUESSbutton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int playerGuess))
            {
                lblFeedback.Text = "Please enter a valid number!";
                textBox1.Text = "";
                return;
            }
            if (playerGuess < 1 || playerGuess > 10)
            {
                lblFeedback.Text = "Enter a number between 1 and 10!";
                textBox1.Text = "";
                return;
            }

            guessCount++;
            guessedList += playerGuess + " ";
            lblGuessCount.Text = $"No. of guesses: {guessCount}/3";
            lblGuessedNumbers.Text = "Guessed numbers are: " + guessedList;
            if (playerGuess == secretNumber)
            {
                playerScore++;
                label2.Text = "Player Score: " + playerScore;
                lblFeedback.Text = " Correct! You win this round!";
                MessageBox.Show("Correct! The number was " + secretNumber, "You Win!");
                StartNewRound();
            }
            else if (playerGuess > secretNumber)
            {
                lblFeedback.Text = "Your guess is too high.";
                textBox1.Text = "";
            }
            else
            {
                lblFeedback.Text = "Your guess is too low.";
                textBox1.Text = "";
            }
            if (guessCount >= 3 && playerGuess != secretNumber)
            {
                computerScore++;
                label1.Text = "Computer Score: " + computerScore;
                lblFeedback.Text = "❌ Out of guesses! The number was " + secretNumber;
                MessageBox.Show("Computer wins! The number was " + secretNumber, "Computer Wins!");
                StartNewRound();
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            TImeLeftlabel.Text = "Time left: " + timeLeft + " seconds";

            if (timeLeft <= 0)
            {
                timer1.Stop();
                computerScore++;
                label1.Text = "Computer Score: " + computerScore;
                lblFeedback.Text = "Time up! The number was " + secretNumber;
                MessageBox.Show("Time's up! The number was " + secretNumber, "Computer Wins!");
                StartNewRound();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void PlayAgainbutton_Click(object sender, EventArgs e)
        {
            StartNewRound();

        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
