namespace Stealth_Game
{
    partial class MainMenu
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
            this.playButton = new System.Windows.Forms.Button();
            this.tutButton = new System.Windows.Forms.Button();
            this.quitButton = new System.Windows.Forms.Button();
            this.listBoxLeaderboard = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // playButton
            // 
            this.playButton.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.playButton.Font = new System.Drawing.Font("Bahnschrift", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.playButton.Location = new System.Drawing.Point(12, 151);
            this.playButton.Name = "playButton";
            this.playButton.Size = new System.Drawing.Size(165, 64);
            this.playButton.TabIndex = 0;
            this.playButton.Text = "Play";
            this.playButton.UseVisualStyleBackColor = false;
            this.playButton.Click += new System.EventHandler(this.Level1Load);
            // 
            // tutButton
            // 
            this.tutButton.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tutButton.Font = new System.Drawing.Font("Bahnschrift", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tutButton.Location = new System.Drawing.Point(12, 221);
            this.tutButton.Name = "tutButton";
            this.tutButton.Size = new System.Drawing.Size(165, 64);
            this.tutButton.TabIndex = 1;
            this.tutButton.Text = "Tutorial";
            this.tutButton.UseVisualStyleBackColor = false;
            this.tutButton.Click += new System.EventHandler(this.TutorialLoad);
            // 
            // quitButton
            // 
            this.quitButton.BackColor = System.Drawing.Color.IndianRed;
            this.quitButton.Font = new System.Drawing.Font("Bahnschrift", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quitButton.Location = new System.Drawing.Point(12, 361);
            this.quitButton.Name = "quitButton";
            this.quitButton.Size = new System.Drawing.Size(165, 64);
            this.quitButton.TabIndex = 3;
            this.quitButton.Text = "Quit";
            this.quitButton.UseVisualStyleBackColor = false;
            this.quitButton.Click += new System.EventHandler(this.quitButton_Click);
            // 
            // listBoxLeaderboard
            // 
            this.listBoxLeaderboard.Font = new System.Drawing.Font("Bahnschrift Condensed", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxLeaderboard.FormattingEnabled = true;
            this.listBoxLeaderboard.ItemHeight = 39;
            this.listBoxLeaderboard.Location = new System.Drawing.Point(570, 152);
            this.listBoxLeaderboard.Name = "listBoxLeaderboard";
            this.listBoxLeaderboard.Size = new System.Drawing.Size(260, 355);
            this.listBoxLeaderboard.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button1.Font = new System.Drawing.Font("Bahnschrift", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(12, 291);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(165, 64);
            this.button1.TabIndex = 5;
            this.button1.Text = "Options";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Stealth_Game.Properties.Resources.Main_Menu1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(878, 544);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.listBoxLeaderboard);
            this.Controls.Add(this.quitButton);
            this.Controls.Add(this.tutButton);
            this.Controls.Add(this.playButton);
            this.DoubleBuffered = true;
            this.Name = "MainMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Menu";
            this.Load += new System.EventHandler(this.MainMenu_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button playButton;
        private System.Windows.Forms.Button tutButton;
        private System.Windows.Forms.Button quitButton;
        private System.Windows.Forms.ListBox listBoxLeaderboard;
        private System.Windows.Forms.Button button1;
    }
}

