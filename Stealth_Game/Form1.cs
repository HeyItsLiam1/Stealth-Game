using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Stealth_Game.Level1;

namespace Stealth_Game
{
    public partial class MainMenu : Form
    {

        System.Media.SoundPlayer player = new System.Media.SoundPlayer();

        public MainMenu()
        {
            InitializeComponent();

        }

        private void quitButton_Click(object sender, EventArgs e)
        {
            Application.Exit(); //Quit button - closes program
        }

        private void Level1Load(object sender, EventArgs e)
        {
            Level1 start = new Level1();
            start.Show();
            this.Hide(); //Play button - starts level one and closes the main menu
        }

        private void TutorialLoad(object sender, EventArgs e)
        {
            Tutorial easy = new Tutorial();
            easy.Show();
            this.Hide(); //Tutorial button - starts tutorial level and closes the main menu
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            var scores = LeaderboardManager.LoadScores();

            listBoxLeaderboard.Items.Clear();

            int rank = 1;

            foreach (var score in scores)
            {
                TimeSpan time = TimeSpan.FromSeconds(score.TimeInSeconds);

                listBoxLeaderboard.Items.Add(
                    $"{rank}. {score.Initials} - {time:mm\\:ss\\.ff}"
                );

                rank++;
            }
        }
    }
}
