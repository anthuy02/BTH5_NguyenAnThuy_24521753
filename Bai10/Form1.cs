using System.Drawing.Drawing2D;

namespace Bai10
{
    public partial class Form1 : Form
    {
        bool isDrawing = false;
        Point startPoint, endPoint;

        List<DrawLine> lines = new List<DrawLine>();
        public Form1()
        {
            InitializeComponent();
            LoadComboBoxes();

            cboDashStyle.SelectedIndexChanged += ComboBox_Changed;
            cboWidth.SelectedIndexChanged += ComboBox_Changed;
            cboLineJoin.SelectedIndexChanged += ComboBox_Changed;
            cboDashCap.SelectedIndexChanged += ComboBox_Changed;
            cboStartCap.SelectedIndexChanged += ComboBox_Changed;
            cboEndCap.SelectedIndexChanged += ComboBox_Changed;

            pnlDraw.MouseDown += pnlDraw_MouseDown;
            pnlDraw.MouseMove += pnlDraw_MouseMove;
            pnlDraw.MouseUp += pnlDraw_MouseUp;
        }

        void LoadComboBoxes()
        {
            cboDashStyle.DataSource = Enum.GetValues(typeof(DashStyle));
            cboLineJoin.DataSource = Enum.GetValues(typeof(LineJoin));
            cboDashCap.DataSource = Enum.GetValues(typeof(DashCap));
            cboStartCap.DataSource = Enum.GetValues(typeof(LineCap));
            cboEndCap.DataSource = Enum.GetValues(typeof(LineCap));

            cboWidth.Items.AddRange(new object[] { 1, 2, 3, 5, 8, 12 });
            cboWidth.SelectedIndex = 3;
        }

        Pen CreateCurrentPen()
        {
            Pen pen = new Pen(Color.Red, Convert.ToInt32(cboWidth.SelectedItem));
            pen.DashStyle = (DashStyle)cboDashStyle.SelectedItem;
            pen.DashCap = (DashCap)cboDashCap.SelectedItem;
            pen.LineJoin = (LineJoin)cboLineJoin.SelectedItem;
            pen.StartCap = (LineCap)cboStartCap.SelectedItem;
            pen.EndCap = (LineCap)cboEndCap.SelectedItem;
            return pen;
        }

        private void pnlDraw_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (var l in lines)
            {
                g.DrawLine(l.Pen, l.Start, l.End);
            }

            if (isDrawing)
            {
                using (Pen tempPen = CreateCurrentPen())
                {
                    g.DrawLine(tempPen, startPoint, endPoint);
                }
            }
        }

        private void pnlDraw_MouseDown(object sender, MouseEventArgs e)
        {
            startPoint = e.Location;
            endPoint = e.Location;
            isDrawing = true;
        }

        private void pnlDraw_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                endPoint = e.Location;
                pnlDraw.Invalidate();
            }
        }

        private void pnlDraw_MouseUp(object sender, MouseEventArgs e)
        {
            endPoint = e.Location;
            isDrawing = false;
            lines.Add(new DrawLine
            {
                Start = startPoint,
                End = endPoint,
                Pen = CreateCurrentPen()
            });

            pnlDraw.Invalidate();
        }
        private void ComboBox_Changed(object sender, EventArgs e)
        {
            pnlDraw.Invalidate(); 
        }
    }

    class DrawLine
    {
        public Point Start;
        public Point End;
        public Pen Pen;
    }
}
