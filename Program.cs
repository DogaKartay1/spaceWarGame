using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceWarGame
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SpaceWarForm());
        }
    }

    public class SpaceWarForm : Form
    {
        private class Obj
        {
            public RectangleF R;
            public float vx, vy;
            public bool alive = true;
            public Obj(float x, float y, float w, float h, float vx = 0, float vy = 0)
            {
                R = new RectangleF(x, y, w, h);
                this.vx = vx;
                this.vy = vy;
            }
            public void Step()
            {
                R = new RectangleF(R.X + vx, R.Y + vy, R.Width, R.Height);
            }
        }

        private readonly Timer t = new Timer { Interval = 16 };
        private readonly Random rng = new Random();
        private readonly List<Obj> enemies = new List<Obj>();
        private readonly List<Obj> bullets = new List<Obj>();
        private readonly List<PointF> stars = new List<PointF>();

        private Obj player;
        private bool left, right, space;
        private int fireCd = 0;
        private int spawnTick = 0;
        private int score = 0;
        private bool gameOver = false;
        private readonly Font hudFont = new Font("Consolas", 12, FontStyle.Bold);

        public SpaceWarForm()
        {
            Text = "Uzay Savaşı - Zor Mod";
            ClientSize = new Size(480, 720);
            BackColor = Color.Black;
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            InitGame();

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Left) left = true;
                if (e.KeyCode == Keys.Right) right = true;
                if (e.KeyCode == Keys.Space) space = true;
                if (e.KeyCode == Keys.R) { InitGame(); Invalidate(); }
            };
            KeyUp += (s, e) =>
            {
                if (e.KeyCode == Keys.Left) left = false;
                if (e.KeyCode == Keys.Right) right = false;
                if (e.KeyCode == Keys.Space) space = false;
            };

            t.Tick += Update;
            t.Start();
        }

        private void InitGame()
        {
            player = new Obj(ClientSize.Width / 2f - 18, ClientSize.Height - 80, 36, 36);
            enemies.Clear();
            bullets.Clear();
            stars.Clear();
            score = 0;
            gameOver = false;
            fireCd = 0;
            spawnTick = 0;

            for (int i = 0; i < 120; i++)
                stars.Add(new PointF(rng.Next(ClientSize.Width), rng.Next(ClientSize.Height)));
        }

        private void Update(object sender, EventArgs e)
        {
            if (gameOver) { Invalidate(); return; }

            // Yıldız kaydır
            for (int i = 0; i < stars.Count; i++)
            {
                var p = stars[i];
                p.Y += 2;
                if (p.Y > ClientSize.Height) p = new PointF(rng.Next(ClientSize.Width), -5);
                stars[i] = p;
            }

            // Oyuncu hareket
            float speed = 6f;
            if (left) player.R = new RectangleF(Math.Max(0, player.R.X - speed), player.R.Y, player.R.Width, player.R.Height);
            if (right) player.R = new RectangleF(Math.Min(ClientSize.Width - player.R.Width, player.R.X + speed), player.R.Y, player.R.Width, player.R.Height);

            // Ateş
            if (fireCd > 0) fireCd--;
            if (space && fireCd == 0)
            {
                bullets.Add(new Obj(player.R.X + player.R.Width / 2f - 3, player.R.Y - 14, 6, 14, 0, -12f));
                fireCd = 8;
            }

            // Düşman üret
            spawnTick++;
            if (spawnTick % 30 == 0)
            {
                float w = 30, h = 24;
                float x = rng.Next(0, ClientSize.Width - (int)w);
                float y = -h;
                enemies.Add(new Obj(x, y, w, h));
            }

            // Mermiler ilerle
            foreach (var b in bullets) b.Step();

            // Düşmanlar ilerle
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var en = enemies[i];
                if (!en.alive) continue;

                // Oyuncuya doğru yönlendir
                float dx = (player.R.X + player.R.Width / 2f) - (en.R.X + en.R.Width / 2f);
                float dy = (player.R.Y + player.R.Height / 2f) - (en.R.Y + en.R.Height / 2f);
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);

                if (dist != 0)
                {
                    float eSpeed = 2.5f + spawnTick * 0.01f;
                    en.vx = dx / dist * eSpeed;
                    en.vy = dy / dist * eSpeed;
                }
                else
                {
                    en.vx = 0;
                    en.vy = 0;
                }

                en.Step();

                // Ekrana ulaşırsa oyun biter
                if (en.R.Bottom > ClientSize.Height)
                    gameOver = true;

                // Çarpışma oyuncu
                if (en.R.IntersectsWith(player.R))
                {
                    en.alive = false;
                    gameOver = true;
                }
            }

            // Mermi vs düşman
            for (int i = 0; i < bullets.Count; i++)
            {
                var b = bullets[i];
                if (!b.alive) continue;
                for (int j = 0; j < enemies.Count; j++)
                {
                    var en = enemies[j];
                    if (!en.alive) continue;
                    if (b.R.IntersectsWith(en.R))
                    {
                        en.alive = false;
                        b.alive = false;
                        score += 10;
                        break;
                    }
                }
            }

            bullets.RemoveAll(b => !b.alive);
            enemies.RemoveAll(en => !en.alive);

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            foreach (var p in stars)
                g.FillEllipse(Brushes.White, p.X, p.Y, 2, 2);

            DrawShip(g, player.R, Color.DeepSkyBlue);

            foreach (var b in bullets)
                g.FillRectangle(Brushes.Orange, b.R);

            foreach (var en in enemies)
                DrawUfo(g, en.R, Color.IndianRed);

            g.DrawString($"Skor: {score}   (←/→) hareket  (SPACE) ateş  (R) yeniden başlat",
                hudFont, Brushes.LightGreen, 10, 10);

            if (gameOver)
            {
                string over = "OYUN BİTTİ!";
                var sz = g.MeasureString(over, new Font(hudFont.FontFamily, 28, FontStyle.Bold));
                g.DrawString(over, new Font(hudFont.FontFamily, 28, FontStyle.Bold),
                    Brushes.Gold, (ClientSize.Width - sz.Width) / 2, (ClientSize.Height - sz.Height) / 2 - 20);

                string tip = "R ile yeniden başla";
                var sz2 = g.MeasureString(tip, hudFont);
                g.DrawString(tip, hudFont, Brushes.Khaki,
                    (ClientSize.Width - sz2.Width) / 2, (ClientSize.Height - sz2.Height) / 2 + 20);
            }

            base.OnPaint(e);
        }

        private static void DrawShip(Graphics g, RectangleF r, Color c)
        {
            using (SolidBrush b = new SolidBrush(c))
            {
                var p1 = new PointF(r.X + r.Width / 2f, r.Y);
                var p2 = new PointF(r.X, r.Bottom);
                var p3 = new PointF(r.Right, r.Bottom);
                g.FillPolygon(b, new[] { p1, p2, p3 });
            }

            using (SolidBrush b = new SolidBrush(Color.White))
            {
                g.FillRectangle(b, r.X + r.Width / 2f - 3, r.Y + r.Height * 0.35f, 6, r.Height * 0.18f);
            }
        }

        private static void DrawUfo(Graphics g, RectangleF r, Color c)
        {
            using (SolidBrush b = new SolidBrush(c))
            using (Pen pen = new Pen(Color.Black, 1.5f))
            {
                var body = new RectangleF(r.X, r.Y + r.Height * 0.35f, r.Width, r.Height * 0.5f);
                g.FillEllipse(b, body);
                g.DrawEllipse(pen, body);

                var dome = new RectangleF(r.X + r.Width * 0.2f, r.Y, r.Width * 0.6f, r.Height * 0.6f);
                using (SolidBrush domeBrush = new SolidBrush(Color.LightPink))
                {
                    g.FillEllipse(domeBrush, dome);
                }
                g.DrawEllipse(pen, dome);
            }
        }
    }
}


