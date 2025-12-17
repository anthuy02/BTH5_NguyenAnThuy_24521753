using System.Diagnostics.Eventing.Reader;
using System.Drawing.Drawing2D;

namespace Bai11
{
    public partial class Form1 : Form
    {
        bool isDrawing = false;
        Point startPoint, endPoint;
        Color drawColor = Color.Black;
        Bitmap canvas;
        Graphics gCanvas;
        Bitmap textureBitmap;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            radLine.Checked = true;
            radSolid.Checked = true;
            txtWidth.Text = "5";

            canvas = new Bitmap(picDraw.Width, picDraw.Height);
            gCanvas = Graphics.FromImage(canvas);
            gCanvas.Clear(Color.White);

            textureBitmap = new Bitmap("vai.jpg");
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                drawColor = dlg.Color;
            }
        }

        private void picDraw_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                startPoint = e.Location;
                isDrawing = true;
            }
        }

        private void picDraw_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                endPoint = e.Location;
                picDraw.Invalidate();
            }
        }

        private void picDraw_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            isDrawing = false;

            Rectangle rect = GetRectangle(startPoint, endPoint);
            int width = int.Parse(txtWidth.Text);

            if (radLine.Checked)
            {
                using (Pen pen = new Pen(drawColor, width))
                {
                    gCanvas.DrawLine(pen, startPoint, endPoint);
                }
            }
            else
            {
                using (Brush brush = CreateBrush(rect))
                {
                    if (radRec.Checked)
                        gCanvas.FillRectangle(brush, rect);
                    else
                        gCanvas.FillEllipse(brush, rect);
                }
            }

            picDraw.Invalidate();
        }

        Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p1.X - p2.X),
                Math.Abs(p1.Y - p2.Y));
        }

        Brush CreateBrush(Rectangle rect)
        {
            if (rect.Width <= 0 || rect.Height <= 0)
                rect = new Rectangle(rect.X, rect.Y, 1, 1);

            if (radSolid.Checked)
            {
                return new SolidBrush(Color.Green);
            }
            else if (radHatch.Checked)
            {
                return new HatchBrush(
                    HatchStyle.Horizontal,
                    Color.Blue,
                    Color.Green);
            }
            else if (radTexture.Checked)
            {
                TextureBrush tb = new TextureBrush(textureBitmap);
                tb.WrapMode = WrapMode.Tile;
                return tb;
            }
            else if (radGradient.Checked)
            {
                return new LinearGradientBrush(
                    rect,
                    Color.Red,
                    Color.Green,
                    LinearGradientMode.Vertical);
            }

            return new SolidBrush(Color.Green);
        }

        private void picDraw_Paint(object sender, PaintEventArgs e)
        {

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (canvas != null)
                g.DrawImageUnscaled(canvas, 0, 0);

            if (!isDrawing) return;
            Rectangle rect = GetRectangle(startPoint, endPoint);
            int width = int.Parse(txtWidth.Text);

            if (radLine.Checked)
            {
                using (Pen pen = new Pen(drawColor, width))
                {
                    g.DrawLine(pen, startPoint, endPoint);
                }
            }
            else
            {
                using (Brush brush = CreateBrush(rect))
                {
                    if (radRec.Checked)
                        g.FillRectangle(brush, rect);
                    else
                        g.FillEllipse(brush, rect);
                }
            }
        }
    }
}
