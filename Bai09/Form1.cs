namespace Bai09
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboShape.Items.Add("Circle");
            cboShape.Items.Add("Square");
            cboShape.Items.Add("Ellipse");
            cboShape.Items.Add("Pie");
            cboShape.Items.Add("Filled Circle");
            cboShape.Items.Add("Filled Square");
            cboShape.Items.Add("Filled Ellipse");
            cboShape.Items.Add("Filled Pie");

            cboShape.SelectedIndex = 0;

         
        }

        private void cboShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnDraw.Invalidate();
        }

        private void pnDraw_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            Rectangle rect = new Rectangle(50, 50, 200, 150);
            Rectangle rectC = new Rectangle(50, 50, 150, 150);
            string shape = cboShape.SelectedItem.ToString();

            switch (shape)
            {
                case "Circle":
                    g.DrawEllipse(Pens.Black, rectC);
                    break;

                case "Filled Circle":
                    g.FillEllipse(Brushes.Maroon, rectC);
                    break;

                case "Square":
                    g.DrawRectangle(Pens.Black, rect);
                    break;

                case "Filled Square":
                    g.FillRectangle(Brushes.Maroon, rect);
                    break;

                case "Ellipse":
                    g.DrawEllipse(Pens.Black, rect);
                    break;

                case "Filled Ellipse":
                    g.FillEllipse(Brushes.Maroon, rect);
                    break;

                case "Pie":
                    g.DrawPie(Pens.Black, rectC, 0, 270);
                    break;

                case "Filled Pie":
                    g.FillPie(Brushes.Maroon, rectC, 0, 270);
                    break;
            }
        }
    }
}
