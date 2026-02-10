namespace Fruit_stand
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            banana_pictureBox = new PictureBox();
            apple_pictureBox = new PictureBox();
            orange_pictureBox = new PictureBox();
            pear_pictureBox = new PictureBox();
            resetButton = new Button();
            exitButton = new Button();
            totallabel = new Label();
            totallabel2 = new Label();
            ((System.ComponentModel.ISupportInitialize)banana_pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)apple_pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)orange_pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pear_pictureBox).BeginInit();
            SuspendLayout();
            // 
            // banana_pictureBox
            // 
            banana_pictureBox.BorderStyle = BorderStyle.FixedSingle;
            banana_pictureBox.Image = Properties.Resources.BananaPrice;
            banana_pictureBox.Location = new Point(41, 37);
            banana_pictureBox.Name = "banana_pictureBox";
            banana_pictureBox.Size = new Size(192, 296);
            banana_pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            banana_pictureBox.TabIndex = 0;
            banana_pictureBox.TabStop = false;
            banana_pictureBox.Click += banana_pictureBox_Click;
            // 
            // apple_pictureBox
            // 
            apple_pictureBox.BorderStyle = BorderStyle.FixedSingle;
            apple_pictureBox.Image = Properties.Resources.ApplePrice;
            apple_pictureBox.Location = new Point(300, 37);
            apple_pictureBox.Name = "apple_pictureBox";
            apple_pictureBox.Size = new Size(192, 296);
            apple_pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            apple_pictureBox.TabIndex = 1;
            apple_pictureBox.TabStop = false;
            apple_pictureBox.Click += apple_pictureBox_Click;
            // 
            // orange_pictureBox
            // 
            orange_pictureBox.BorderStyle = BorderStyle.FixedSingle;
            orange_pictureBox.Image = Properties.Resources.OrangePrice;
            orange_pictureBox.Location = new Point(41, 361);
            orange_pictureBox.Name = "orange_pictureBox";
            orange_pictureBox.Size = new Size(192, 296);
            orange_pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            orange_pictureBox.TabIndex = 2;
            orange_pictureBox.TabStop = false;
            orange_pictureBox.Click += orange_pictureBox_Click;
            // 
            // pear_pictureBox
            // 
            pear_pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pear_pictureBox.Image = Properties.Resources.PearPrice;
            pear_pictureBox.Location = new Point(300, 361);
            pear_pictureBox.Name = "pear_pictureBox";
            pear_pictureBox.Size = new Size(192, 296);
            pear_pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pear_pictureBox.TabIndex = 3;
            pear_pictureBox.TabStop = false;
            pear_pictureBox.Click += pear_pictureBox_Click;
            // 
            // resetButton
            // 
            resetButton.Location = new Point(640, 523);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(111, 54);
            resetButton.TabIndex = 4;
            resetButton.Text = "Reset";
            resetButton.UseVisualStyleBackColor = true;
            resetButton.Click += resetButton_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(640, 628);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(111, 54);
            exitButton.TabIndex = 5;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // totallabel
            // 
            totallabel.BorderStyle = BorderStyle.FixedSingle;
            totallabel.Location = new Point(624, 96);
            totallabel.Name = "totallabel";
            totallabel.Size = new Size(115, 35);
            totallabel.TabIndex = 6;
            totallabel.Text = "Total";
            totallabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // totallabel2
            // 
            totallabel2.BorderStyle = BorderStyle.FixedSingle;
            totallabel2.Location = new Point(624, 172);
            totallabel2.Name = "totallabel2";
            totallabel2.Size = new Size(115, 32);
            totallabel2.TabIndex = 7;
            totallabel2.Text = "$0.00";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 832);
            Controls.Add(totallabel2);
            Controls.Add(totallabel);
            Controls.Add(exitButton);
            Controls.Add(resetButton);
            Controls.Add(pear_pictureBox);
            Controls.Add(orange_pictureBox);
            Controls.Add(apple_pictureBox);
            Controls.Add(banana_pictureBox);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)banana_pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)apple_pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)orange_pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)pear_pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox banana_pictureBox;
        private PictureBox apple_pictureBox;
        private PictureBox orange_pictureBox;
        private PictureBox pear_pictureBox;
        private Button resetButton;
        private Button exitButton;
        private Label totallabel;
        private Label totallabel2;
    }
}
