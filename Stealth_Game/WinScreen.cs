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
    public partial class WinScreen : Form
    {
        private TimeSpan playerTime;

        public WinScreen(TimeSpan time)
        {
            InitializeComponent();

            playerTime = time;
            lblTime.Text = $"You Won! Your time was {time:mm\\:ss\\.ff}";
        }
        public WinScreen()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string initials = txtInitials.Text.ToUpper();
            var scores = LeaderboardManager.LoadScores();

            scores.Add(new ScoreEntry
            {
                Initials = initials,
                TimeInSeconds = playerTime.TotalSeconds
            });

            // Sort fastest first
            scores = scores.OrderBy(s => s.TimeInSeconds).Take(5).ToList();

            LeaderboardManager.SaveScores(scores);
            MessageBox.Show("Score Saved!");

            // Go back to main menu
            MainMenu menu = new MainMenu();
            menu.Show();
            this.Close();
        }
    }
}
