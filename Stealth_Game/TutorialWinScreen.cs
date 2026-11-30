using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Stealth_Game
{
    public partial class TutorialWinScreen : Form
    {
        public TutorialWinScreen()
        {
            InitializeComponent();
        }
            
        private TimeSpan playerTime;
        

        public TutorialWinScreen(TimeSpan time)
        {
            InitializeComponent();

            playerTime = time;

            lblTime.Text = $"You Won! Your time was {time:mm\\:ss\\.ff}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainMenu main = new MainMenu();
            main.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
