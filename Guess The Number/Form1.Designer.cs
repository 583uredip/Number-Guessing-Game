
namespace Guess_The_Number
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblGuessedNumbers = new System.Windows.Forms.Label();
            this.lblGuessCount = new System.Windows.Forms.Label();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.Exitbutton = new System.Windows.Forms.Button();
            this.PlayAgainbutton = new System.Windows.Forms.Button();
            this.GUESSbutton = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.TImeLeftlabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.panel1.Location = new System.Drawing.Point(-3, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(129, 622);
            this.panel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.DarkOrchid;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1038, 1);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(118, 622);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.AliceBlue;
            this.panel2.Controls.Add(this.lblGuessedNumbers);
            this.panel2.Controls.Add(this.lblGuessCount);
            this.panel2.Controls.Add(this.lblFeedback);
            this.panel2.Controls.Add(this.Exitbutton);
            this.panel2.Controls.Add(this.PlayAgainbutton);
            this.panel2.Controls.Add(this.GUESSbutton);
            this.panel2.Controls.Add(this.textBox1);
            this.panel2.Controls.Add(this.TImeLeftlabel);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(123, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(916, 595);
            this.panel2.TabIndex = 2;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lblGuessedNumbers
            // 
            this.lblGuessedNumbers.AutoSize = true;
            this.lblGuessedNumbers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuessedNumbers.Location = new System.Drawing.Point(264, 501);
            this.lblGuessedNumbers.Name = "lblGuessedNumbers";
            this.lblGuessedNumbers.Size = new System.Drawing.Size(211, 25);
            this.lblGuessedNumbers.TabIndex = 11;
            this.lblGuessedNumbers.Text = "Guessed numbers are:";
            this.lblGuessedNumbers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGuessCount
            // 
            this.lblGuessCount.AutoSize = true;
            this.lblGuessCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuessCount.Location = new System.Drawing.Point(303, 460);
            this.lblGuessCount.Name = "lblGuessCount";
            this.lblGuessCount.Size = new System.Drawing.Size(171, 25);
            this.lblGuessCount.TabIndex = 10;
            this.lblGuessCount.Text = "No of guesses:0/3";
            this.lblGuessCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFeedback
            // 
            this.lblFeedback.AutoSize = true;
            this.lblFeedback.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeedback.Location = new System.Drawing.Point(308, 409);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(0, 25);
            this.lblFeedback.TabIndex = 9;
            this.lblFeedback.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Exitbutton
            // 
            this.Exitbutton.BackColor = System.Drawing.Color.DarkCyan;
            this.Exitbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Exitbutton.ForeColor = System.Drawing.Color.White;
            this.Exitbutton.Location = new System.Drawing.Point(701, 486);
            this.Exitbutton.Name = "Exitbutton";
            this.Exitbutton.Size = new System.Drawing.Size(169, 55);
            this.Exitbutton.TabIndex = 8;
            this.Exitbutton.Text = "Exit";
            this.Exitbutton.UseVisualStyleBackColor = false;
            this.Exitbutton.Click += new System.EventHandler(this.Exitbutton_Click);
            // 
            // PlayAgainbutton
            // 
            this.PlayAgainbutton.BackColor = System.Drawing.Color.DarkCyan;
            this.PlayAgainbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayAgainbutton.ForeColor = System.Drawing.Color.White;
            this.PlayAgainbutton.Location = new System.Drawing.Point(701, 409);
            this.PlayAgainbutton.Name = "PlayAgainbutton";
            this.PlayAgainbutton.Size = new System.Drawing.Size(169, 55);
            this.PlayAgainbutton.TabIndex = 7;
            this.PlayAgainbutton.Text = "Play Again";
            this.PlayAgainbutton.UseVisualStyleBackColor = false;
            this.PlayAgainbutton.Click += new System.EventHandler(this.PlayAgainbutton_Click);
            // 
            // GUESSbutton
            // 
            this.GUESSbutton.BackColor = System.Drawing.Color.Indigo;
            this.GUESSbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GUESSbutton.ForeColor = System.Drawing.Color.White;
            this.GUESSbutton.Location = new System.Drawing.Point(308, 313);
            this.GUESSbutton.Name = "GUESSbutton";
            this.GUESSbutton.Size = new System.Drawing.Size(137, 49);
            this.GUESSbutton.TabIndex = 6;
            this.GUESSbutton.Text = "GUESS";
            this.GUESSbutton.UseVisualStyleBackColor = false;
            this.GUESSbutton.Click += new System.EventHandler(this.GUESSbutton_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.textBox1.Location = new System.Drawing.Point(308, 192);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(123, 95);
            this.textBox1.TabIndex = 5;
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // TImeLeftlabel
            // 
            this.TImeLeftlabel.AutoSize = true;
            this.TImeLeftlabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TImeLeftlabel.Location = new System.Drawing.Point(468, 165);
            this.TImeLeftlabel.Name = "TImeLeftlabel";
            this.TImeLeftlabel.Size = new System.Drawing.Size(99, 25);
            this.TImeLeftlabel.TabIndex = 4;
            this.TImeLeftlabel.Text = "Time Left:";
            this.TImeLeftlabel.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(289, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(186, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Can you guess it?";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(189, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(391, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "I am thinking of a number between1-10 ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(549, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Player Score:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Computer Score:";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RoyalBlue;
            this.ClientSize = new System.Drawing.Size(1151, 619);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblGuessedNumbers;
        private System.Windows.Forms.Label lblGuessCount;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.Button Exitbutton;
        private System.Windows.Forms.Button PlayAgainbutton;
        private System.Windows.Forms.Button GUESSbutton;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label TImeLeftlabel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
    }
}

