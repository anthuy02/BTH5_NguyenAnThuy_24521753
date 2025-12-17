using System;
using System.Drawing.Text;

namespace Bai04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InstalledFontCollection fonts = new InstalledFontCollection();
            foreach (FontFamily font in fonts.Families)
            {
                cboFont.Items.Add(font.Name);
            }
            cboFont.SelectedIndex = 0;
            nudSize.Value = 13;

        }

        private void UpdateFont()
        {
            if (cboFont.SelectedItem == null) return;

            string fontName = cboFont.SelectedItem.ToString();
            float fontSize = (float)nudSize.Value; 

            FontStyle st = FontStyle.Regular;
            if (chkBold.Checked) st |= FontStyle.Bold;
            if (chkItalic.Checked) st |= FontStyle.Italic;
            if (chkUnderline.Checked) st |= FontStyle.Underline;

            FontFamily ff = new FontFamily(fontName);

            if (!ff.IsStyleAvailable(st))
            {
               
                st = FontStyle.Regular;
            }

            rtbText.Font = new Font(ff, fontSize, st);
        }

        private void cboFont_SelectedIndexChanged(object sender, EventArgs e) => UpdateFont();
        private void nudSize_ValueChanged(object sender, EventArgs e) => UpdateFont();
        private void chkBold_CheckedChanged(object sender, EventArgs e) => UpdateFont();
        private void chkItalic_CheckedChanged(object sender, EventArgs e) => UpdateFont();
        private void chkUnderline_CheckedChanged(object sender, EventArgs e) => UpdateFont();


        private void UpdateAlignment()
        {
            if (rdoLeft.Checked) rtbText.SelectionAlignment = HorizontalAlignment.Left;
            else if (rdoCenter.Checked) rtbText.SelectionAlignment = HorizontalAlignment.Center;
            else if (rdoRight.Checked) rtbText.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void rdoLeft_CheckedChanged(object sender, EventArgs e) => UpdateAlignment();
        private void rdoCenter_CheckedChanged(object sender, EventArgs e) => UpdateAlignment();
        private void rdoRight_CheckedChanged(object sender, EventArgs e) => UpdateAlignment();

        private void btnColor_Click(object sender, EventArgs e)
        {
            using(ColorDialog color = new ColorDialog())
            {
                color.Color = rtbText.ForeColor;
                if(color.ShowDialog() == DialogResult.OK)
                {
                    rtbText.ForeColor = color.Color;
                    btnColor.BackColor = color.Color;
                }
            }
        }
    }
}
