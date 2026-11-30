using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;

namespace Stealth_Game
{
    public partial class Level1 : Form
    {
        private Bitmap playerUp;
        private Bitmap playerDown;
        private Bitmap playerLeft;
        private Bitmap playerRight;

        private Bitmap playerImage;
        private Point playerPosition;

        private int moveSpeed = 2;

        private List<Wall> walls = new List<Wall>();
        private List<Guard> guards = new List<Guard>();
        private bool gameEnded = false;

        private Timer levelTimer = new Timer();
        private TimeSpan elapsedTime = TimeSpan.Zero;
        Timer gameTimer = new Timer();

        private class Wall
        {
            public Rectangle Bounds;
            public Brush Brush;
            public bool IsWinWall; //Means one wall can be marked as the win condition

            public Wall(Rectangle bounds, Brush brush, bool isWinWall = false)
            {
                Bounds = bounds;
                Brush = brush;
                IsWinWall = isWinWall;
            }
        }

        private enum PatrolType
        {
            Vertical,
            Horizontal
        } //In order to have guards move in different directions
        private class Guard
        {
            public PointF Position;

            public float Direction;
            public float VisionAngle;
            public float VisionRange;

            public Image SpriteUp;
            public Image SpriteDown;
            public Image SpriteLeft;
            public Image SpriteRight;

            public Image CurrentSprite;

            public float Min;
            public float Max;
            public float Speed;
            public int MoveDirection = 1;

            public PatrolType PatrolType;

            public Guard(PointF position,
                         float visionAngle,
                         float visionRange,
                         float min,
                         float max,
                         float speed,
                         PatrolType patrolType,
                         Image up,
                         Image down,
                         Image left,
                         Image right)
            {
                Position = position;
                VisionAngle = visionAngle;
                VisionRange = visionRange;
                Min = min;
                Max = max;
                Speed = speed;
                PatrolType = patrolType;

                SpriteUp = up;
                SpriteDown = down;
                SpriteLeft = left;
                SpriteRight = right;

                MoveDirection = 1;

                SetInitialDirection();
            }

            private void SetInitialDirection()
            {
                if (PatrolType == PatrolType.Vertical)
                {
                    Direction = 90f;
                    CurrentSprite = SpriteDown;
                }
                else
                {
                    Direction = 0f;
                    CurrentSprite = SpriteRight;
                }
            }
        }
        public Level1()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += keyIsDown;

            pictureBox1.Paint += pictureBox1_Paint;

            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start(); //Timer for guard movement

            levelTimer.Interval = 10;
            levelTimer.Tick += LevelTimer_Tick;
            levelTimer.Start(); //Timer to track player time

            // Enable smooth drawing
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)
                ?.SetValue(pictureBox1, true, null);

            // Load player sprites
            playerUp = new Bitmap("WarriorUpWalk.png");
            playerDown = new Bitmap("WarriorDownWalk.png");
            playerLeft = new Bitmap("WarriorLeftWalk.png");
            playerRight = new Bitmap("WarriorRightWalk.png");

            playerImage = playerRight;
            playerPosition = new Point(35, 100);

            // Define walls
            walls.Add(new Wall(new Rectangle(210, 80, 20, 50), Brushes.Gray));
            walls.Add(new Wall(new Rectangle(15, 80, 80, 20), Brushes.Gray));
            walls.Add(new Wall(new Rectangle(130, 80, 90, 20), Brushes.Gray));
            walls.Add(new Wall(new Rectangle(180, 170, 140, 20), Brushes.Gray));
            walls.Add(new Wall(new Rectangle(290, 50, 50, 50), Brushes.Transparent, true));

            //Add guards
            guards.Add(new Guard(
                new PointF(260, 120),
                60f,
                100f,
                30f,
                130f,
                1.5f,
                PatrolType.Vertical,
                Properties.Resources.SkeletonWithSwordUpWalk,
                Properties.Resources.SkeletonWithSwordDownWalk,
                Properties.Resources.SkeletonWithSwordLefttRun,
                Properties.Resources.SkeletonWithSwordRightRun1
            )); //Vertical guard

            guards.Add(new Guard(
                new PointF(260, 45),
                60f,
                100f,
                15f,
                200f,
                1.5f,
                PatrolType.Horizontal,
                Properties.Resources.SkeletonWithSwordUpWalk,
                Properties.Resources.SkeletonWithSwordDownWalk,
                Properties.Resources.SkeletonWithSwordLefttRun,
                Properties.Resources.SkeletonWithSwordRightRun1
            )); //Horizontal guard


        }

        private void UpdateGuards()
        {
            foreach (Guard guard in guards)
            {
                if (guard.PatrolType == PatrolType.Vertical)
                {
                    guard.Position = new PointF(
                        guard.Position.X,
                        guard.Position.Y + guard.Speed * guard.MoveDirection
                    );

                    if (guard.Position.Y >= guard.Max)
                    {
                        guard.Position = new PointF(guard.Position.X, guard.Max);
                        guard.MoveDirection = -1;
                        guard.Direction = 270f;
                        guard.CurrentSprite = guard.SpriteUp;
                    }
                    else if (guard.Position.Y <= guard.Min)
                    {
                        guard.Position = new PointF(guard.Position.X, guard.Min);
                        guard.MoveDirection = 1;
                        guard.Direction = 90f;
                        guard.CurrentSprite = guard.SpriteDown;
                    }
                }
                else // Horizontal patrol
                {
                    guard.Position = new PointF(
                        guard.Position.X + guard.Speed * guard.MoveDirection,
                        guard.Position.Y
                    );

                    if (guard.Position.X >= guard.Max)
                    {
                        guard.Position = new PointF(guard.Max, guard.Position.Y);
                        guard.MoveDirection = -1;
                        guard.Direction = 180f;
                        guard.CurrentSprite = guard.SpriteLeft;
                    }
                    else if (guard.Position.X <= guard.Min)
                    {
                        guard.Position = new PointF(guard.Min, guard.Position.Y);
                        guard.MoveDirection = 1;
                        guard.Direction = 0f;
                        guard.CurrentSprite = guard.SpriteRight;
                    }
                }
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            // Draw walls
            foreach (Wall wall in walls)
            {
                e.Graphics.FillRectangle(wall.Brush, wall.Bounds);
            }

            // Draw player
            e.Graphics.DrawImage(playerImage, playerPosition);

            // Draw player hitbox
            Rectangle hitbox = GetPlayerBounds();
            e.Graphics.DrawRectangle(Pens.Transparent, hitbox);

            //Draw guard
            foreach (Guard guard in guards)
            {
                DrawVisionCone(e.Graphics, guard);
                DrawGuard(e.Graphics, guard);
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (gameEnded) return;

            UpdateGuards();
            CheckGuardDetection();
            pictureBox1.Invalidate();
        }
        private void DrawGuard(Graphics g, Guard guard)
        {
            g.DrawImage(
                guard.CurrentSprite,
                guard.Position.X - guard.CurrentSprite.Width / 2,
                guard.Position.Y - guard.CurrentSprite.Height / 2
            );
        }
        private void LevelTimer_Tick(object sender, EventArgs e)
        {
            elapsedTime += TimeSpan.FromMilliseconds(levelTimer.Interval);

            timerLabel.Text = elapsedTime.ToString(@"mm\:ss\.ff");
        }
        private void DrawVisionCone(Graphics g, Guard guard)
        {
            int segments = 25;
            List<PointF> points = new List<PointF>();
            points.Add(guard.Position);

            float start = guard.Direction - guard.VisionAngle / 2;
            float step = guard.VisionAngle / segments;

            for (int i = 0; i <= segments; i++)
            {
                float angle = (start + i * step) * (float)Math.PI / 180f;

                PointF p = new PointF(
                    guard.Position.X + (float)Math.Cos(angle) * guard.VisionRange,
                    guard.Position.Y + (float)Math.Sin(angle) * guard.VisionRange
                );

                points.Add(p);
            }

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(60, Color.Yellow)))
            {
                g.FillPolygon(brush, points.ToArray());
            }
        }

        private void keyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                playerPosition.Y -= moveSpeed;
                playerImage = playerUp;
                //Moves player and changes sprite to be facing correct direction
            }
            else if (e.KeyCode == Keys.S)
            {
                playerPosition.Y += moveSpeed;
                playerImage = playerDown;
                //Moves player and changes sprite to be facing correct direction
            }
            else if (e.KeyCode == Keys.A)
            {
                playerPosition.X -= moveSpeed;
                playerImage = playerLeft;
                //Moves player and changes sprite to be facing correct direction
            }
            else if (e.KeyCode == Keys.D)
            {
                playerPosition.X += moveSpeed;
                playerImage = playerRight;
                //Moves player and changes sprite to be facing correct direction
            }

            ResolveCollisions(); //Checks whether collision has happened
            CheckGuardDetection(); //Checks whether player has been spotted

            pictureBox1.Invalidate();
        }
        private Rectangle GetPlayerBounds()
        {
            int width = 20;
            int height = 20;

            return new Rectangle(
                playerPosition.X + (playerImage.Width / 2) - 10,
                playerPosition.Y + playerImage.Height - 25,
                width,
                height);
        }//Sets player hitbox 
        private void ResolveCollisions()
        {
            Rectangle playerBounds = GetPlayerBounds();

            //Wall collision
            foreach (Wall wall in walls)
            {

                if (playerBounds.IntersectsWith(wall.Bounds))
                {
                    Rectangle intersection = Rectangle.Intersect(playerBounds, wall.Bounds);

                    if (wall.IsWinWall)
                    {
                        WinGame();//Adds a win condition
                        return;
                    }

                    if (intersection.Width < intersection.Height)
                    {
                        // Push left or right
                        if (playerBounds.X < wall.Bounds.X)
                            playerPosition.X -= intersection.Width;
                        else
                            playerPosition.X += intersection.Width;
                    }
                    else
                    {
                        // Push up or down
                        if (playerBounds.Y < wall.Bounds.Y)
                            playerPosition.Y -= intersection.Height;
                        else
                            playerPosition.Y += intersection.Height;
                    }

                    playerBounds = GetPlayerBounds();
                }

                //Level edge collision
                //Left
                if (playerPosition.X < 0)
                    playerPosition.X = 0;
                //Top
                if (playerPosition.Y < 0)
                    playerPosition.Y = 0;
                //Right
                if (playerPosition.X + playerImage.Width > pictureBox1.Width)
                    playerPosition.X = pictureBox1.Width - playerImage.Width;
                //Bottom
                if (playerPosition.Y + playerImage.Height > pictureBox1.Height)
                    playerPosition.Y = pictureBox1.Height - playerImage.Height;
            }

        }

        private void CheckGuardDetection()
        {
            Rectangle playerBounds = GetPlayerBounds();

            PointF playerCenter = new PointF(
                playerBounds.X + playerBounds.Width / 2f,
                playerBounds.Y + playerBounds.Height / 2f
            );

            foreach (Guard guard in guards)
            {
                float dx = playerCenter.X - guard.Position.X;
                float dy = playerCenter.Y - guard.Position.Y;

                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                if (distance > guard.VisionRange)
                    continue;

                float angleToPlayer = (float)(Math.Atan2(dy, dx) * 180f / Math.PI);
                if (angleToPlayer < 0)
                    angleToPlayer += 360;

                float diff = Math.Abs(angleToPlayer - guard.Direction);
                if (diff > 180)
                    diff = 360 - diff;

                if (diff <= guard.VisionAngle / 2f)
                {
                    GameOver(); //Ends game if seen 
                    return;
                }
            }
        }

        private void WinGame()
        {
            if (gameEnded) return;
            gameEnded = true;
            levelTimer.Stop();

            WinScreen win = new WinScreen(elapsedTime);
            win.Show();
            this.Hide();
        }

        private void GameOver()
        {
            if (gameEnded) return;
            gameEnded = true;
            LoseScreen lose = new LoseScreen();
            lose.Show();
            this.Hide();

        }
        public class ScoreEntry
        {
            public string Initials { get; set; }
            public double TimeInSeconds { get; set; }
        }

        public static class LeaderboardManager
        {
            private static string filePath = "leaderboard.json"; //Where the leaderboard will be stored
            public static List<ScoreEntry> LoadScores() //Loads all saved scores from file
            {
                if (!File.Exists(filePath))
                    return new List<ScoreEntry>();
                string json = File.ReadAllText(filePath);
                return JsonConvert.DeserializeObject<List<ScoreEntry>>(json)
                       ?? new List<ScoreEntry>();
            }

            public static void SaveScores(List<ScoreEntry> scores) //Saves the leaderboard list to the file
            {
                string json = JsonConvert.SerializeObject(scores, Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
        }

    }
}
