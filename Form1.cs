using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Game_project_practice
{
    public partial class Form1 : Form
    {
        List<PictureBox> fires = new List<PictureBox>();
        Random rand = new Random();
        PictureBox enemy;
        PictureBox enemy1;
        int score = 0;
        Label scoreLabel;
        string enemyDirection = "MovingRight";
        string enemy1Direction = "MovingLeft";
        List<PictureBox> enemyFires = new List<PictureBox>();
        int enemyLastTimeToFire = 0;
        int enemy1LastTimeToFire = 0;
        bool isenemyLive = true;
        bool isenemy1Live = true;
        bool gameStarted = false;
        bool gameOver = false;
        Panel startScreen;
        Panel endScreen;
        public Form1()
        {
            InitializeComponent();
            CreateGameScreens();
        }
        private void CreateGameScreens()
        {
         
            startScreen = new Panel();
            startScreen.Dock = DockStyle.Fill;
            startScreen.BackColor = Color.Black;

            Label startLabel = new Label();
            startLabel.Dock = DockStyle.Fill;
            startLabel.Text = "SPACE SHOOTER\n\nPRESS SPACE TO START";
            startLabel.ForeColor = Color.White;
            startLabel.BackColor = Color.Black;
            startLabel.TextAlign = ContentAlignment.MiddleCenter;
            startLabel.Font = new Font("Arial", 24, FontStyle.Bold);

            startScreen.Controls.Add(startLabel);
            endScreen = new Panel();
            endScreen.Dock = DockStyle.Fill;
            endScreen.BackColor = Color.Black;

            Label endLabel = new Label();
            endLabel.Dock = DockStyle.Fill;
            endLabel.Text = "GAME OVER\n\nYOUR PLAYER IS DESTROYED";
            endLabel.ForeColor = Color.Red;
            endLabel.BackColor = Color.Black;
            endLabel.TextAlign = ContentAlignment.MiddleCenter;
            endLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            endScreen.Controls.Add(endLabel);
            this.Controls.Add(startScreen);
            this.Controls.Add(endScreen);
            endScreen.Visible = false;
            startScreen.BringToFront();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            enemy = createEnemy(Properties.Resources.enemy);
            enemy1 = createEnemy(Properties.Resources.enemy1);
            this.Controls.Add(enemy);
            this.Controls.Add(enemy1);
            playerHealth.Minimum = 0;
            playerHealth.Maximum = 50;
            playerHealth.Value = 50;
            playerHealth.Visible = false;
            startScreen.BringToFront();
            scoreLabel = new Label();
            scoreLabel.Text = "Score: 0";
            scoreLabel.ForeColor = Color.Yellow;
            scoreLabel.BackColor = Color.Black;
            scoreLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            scoreLabel.AutoSize = true;
            scoreLabel.Location = new System.Drawing.Point(10, 10);
            this.Controls.Add(scoreLabel);
            scoreLabel.BringToFront();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (gameStarted == false)
            {
                if (Keyboard.IsKeyPressed(Key.Space))
                {
                    gameStarted = true;
                    startScreen.Visible = false;
                }

                return;
            }

            if (gameOver == true)
            {
                return;
            }
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                player.Left -= 10;
            }

            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                player.Left += 10;
            }
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                
                Image fireImage = Properties.Resources.fire;
                PictureBox pbfire = createFire(fireImage,player);
                fires.Add(pbfire);
                this.Controls.Add(pbfire);
                pbfire.BringToFront();
            }
            foreach (PictureBox fire in fires.ToList())
            {
                fire.Top -= 30;
                if (fire.Bottom < 0)
                {
                    fires.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
            }
            if (isenemyLive == true)
            {
                moveEnemy(enemy, ref enemyDirection);
            }

            if (isenemy1Live == true)
            {
                moveEnemy1(enemy1, ref enemy1Direction);
            }
       
            if (isenemyLive == true)
            {
                enemyLastTimeToFire++;
                if (enemyLastTimeToFire >= 5)
                {
                    Image fireImage = Properties.Resources.Fire1;
                    PictureBox pbFire = createFire(fireImage, enemy);
                    pbFire.Top = enemy.Bottom;
                    pbFire.Tag = enemy;
                    enemyFires.Add(pbFire);
                    this.Controls.Add(pbFire);
                    pbFire.BringToFront();
                    enemyLastTimeToFire = 0;
                }
            }
                if (isenemy1Live == true)
                {
                enemy1LastTimeToFire++;
                if (enemy1LastTimeToFire >= 5)
                    {
                        Image fireImage = Properties.Resources.Fire2;
                        PictureBox pbFire = createFire(fireImage, enemy1);
                        pbFire.Top = enemy1.Bottom;
                        pbFire.Tag = enemy1;
                        enemyFires.Add(pbFire);
                        this.Controls.Add(pbFire);
                        pbFire.BringToFront();
                        enemy1LastTimeToFire = 0;
                    }
                }
            for(int idx = 0; idx < enemyFires.Count; idx++)
            {
                if (enemyFires[idx].Top > this.Height)
                {
                    enemyFires.Remove(enemyFires[idx]);
                }
            }
            foreach(PictureBox bullets in enemyFires)
            {
                bullets.Top = bullets.Top +20;
            }
            foreach(PictureBox bullets in enemyFires.ToList())
            {
                if (bullets.Bounds.IntersectsWith(player.Bounds))
                {
                    if (playerHealth.Value >= 10)
                    {
                        playerHealth.Value -= 10;
                    }
                    else
                    {
                        playerHealth.Value = 0;
                    }
                    enemyFires.Remove(bullets);
                    this.Controls.Remove(bullets);
                    bullets.Dispose();
                }
            }
            if (playerHealth.Value == 0 && gameOver == false)
            {
                gameOver = true;

                player.Hide();

                timer1.Enabled = false;
                TimeGameLoop.Enabled = false;

                endScreen.Visible = true;
                endScreen.BringToFront();
            }
            foreach (PictureBox bullets in enemyFires)
            {
                if (bullets.Bounds.IntersectsWith(player.Bounds))
                {
                    if (playerHealth.Value > 0)
                    {
                        playerHealth.Value = playerHealth.Value - 10;
                    }
                }

            }              
            foreach (PictureBox bullets in fires.ToList())
            {
                if (isenemyLive && bullets.Bounds.IntersectsWith(enemy.Bounds))
                {
                    enemy.Hide();
                    isenemyLive = false;

                    score += 10;
                    scoreLabel.Text = "Score: " + score;

                    fires.Remove(bullets);
                    this.Controls.Remove(bullets);
                    bullets.Dispose();
                }

                else if (isenemy1Live && bullets.Bounds.IntersectsWith(enemy1.Bounds))
                {
                    enemy1.Hide();
                    isenemy1Live = false;

                    score += 10;
                    scoreLabel.Text = "Score: " + score;

                    fires.Remove(bullets);
                    this.Controls.Remove(bullets);
                    bullets.Dispose();
                }
            }

        }
        private void TimeGameLoop_Tick(object sender, EventArgs e)
        {
            if (isenemyLive == false && isenemy1Live == false)
            {
                TimeGameLoop.Enabled = false;
                MessageBox.Show("You Won.");
                this.Close();
            }
        }
        private void moveEnemy(PictureBox enemy,ref String enemyDirection)
        {
            if(enemyDirection=="MovingRight")
            {
                enemy.Left = enemy.Left + 10;
            }
            if (enemyDirection == "MovingLeft")
            {
                enemy.Left = enemy.Left - 10;
            }
            if ((enemy.Left + enemy.Width) > this.Width)
            {
                enemyDirection = "MovingLeft";
            }
            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }
        }
        private void moveEnemy1(PictureBox enemy1, ref String enmey1Diretion)
        {
            if (enmey1Diretion == "MovingRight")
            {
                enemy1.Left = enemy1.Left + 10;
            }

            if (enmey1Diretion == "MovingLeft")
            {
                enemy1.Left = enemy1.Left - 10;
            }

            if ((enemy1.Left + enemy1.Width) > this.Width)
            {
                enmey1Diretion = "MovingLeft";
            }

            if (enemy1.Left <= 2)
            {
                enmey1Diretion = "MovingRight";
            }
        }
        private PictureBox createFire(Image fireImage,PictureBox source)
        {
            PictureBox pbfire = new PictureBox();
            pbfire.Image = fireImage;
            pbfire.Width = 10;
            pbfire.Height =20;
            pbfire.SizeMode = PictureBoxSizeMode.StretchImage;
            pbfire.BackColor = Color.Transparent;
            System.Drawing.Point fireLocation;
            fireLocation = new System.Drawing.Point();
            fireLocation.X = source.Left + (source.Width / 2) - 5;
            fireLocation.Y = source.Top - pbfire.Height;
            pbfire.Location = fireLocation;
            return pbfire;
        }
        private PictureBox createEnemy(Image img)
        {
            PictureBox pbEnemy = new PictureBox();
            int left = rand.Next(30, this.Width);
            int top = rand.Next(5, 80);
            pbEnemy.Left = left;
            pbEnemy.Top = top;
            pbEnemy.Height = 50;
            pbEnemy.Width = 50;
            pbEnemy.BackColor = Color.Transparent;
            pbEnemy.Image = img;
            pbEnemy.SizeMode = PictureBoxSizeMode.StretchImage;
            return pbEnemy;
       
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
           
        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
          
        }
    }
}
