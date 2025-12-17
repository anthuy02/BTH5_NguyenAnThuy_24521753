using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Bai08
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true; 
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Width = 500;
            this.Height = 500;
            this.BackColor = Color.Black;

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += (s, ev) => this.Invalidate();
            timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int r = 200;
            g.TranslateTransform(ClientSize.Width / 2, ClientSize.Height / 2);
            for (int i = 0; i < 60; i++)
            {
                if (i % 5 == 0)
                    g.FillEllipse(Brushes.White, -8, -r - 8, 16, 16);
                else
                    g.FillEllipse(Brushes.White, -2, -r - 2, 4, 4);

                g.RotateTransform(6);
            }

            DateTime now = DateTime.Now;

            g.ResetTransform();
            g.TranslateTransform(ClientSize.Width / 2, ClientSize.Height / 2);
            g.RotateTransform(now.Second * 6);
            g.DrawLine(new Pen(Color.Red, 2), 0, 20, 0, -r + 20);

            g.ResetTransform();
            g.TranslateTransform(ClientSize.Width / 2, ClientSize.Height / 2);
            g.RotateTransform(now.Minute * 6);
            g.DrawLine(new Pen(Color.White, 5), 0, 10, 0, -r + 50);

            g.ResetTransform();
            g.TranslateTransform(ClientSize.Width / 2, ClientSize.Height / 2);
            g.RotateTransform((now.Hour % 12) * 30);
            g.DrawLine(new Pen(Color.White, 8), 0, 10, 0, -r + 80);

            g.ResetTransform();
            g.TranslateTransform(ClientSize.Width / 2, ClientSize.Height / 2);
            g.FillEllipse(Brushes.White, -6, -6, 12, 12);
        }
    }
}
