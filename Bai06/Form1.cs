using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Bai06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadAllFonts();
        }

        private void LoadAllFonts()
        {
            InstalledFontCollection fontCollection = new InstalledFontCollection();

            foreach (FontFamily font in fontCollection.Families)
            {
                Label lbl = new Label();
                lbl.AutoSize = true;
                lbl.Text = font.Name;
                lbl.Padding = new Padding(5);
                lbl.Margin = new Padding(5);

                try
                {
                    lbl.Font = new Font(font.Name, 16, FontStyle.Regular);
                }
                catch
                {
                    continue;
                }

                FontsList.Controls.Add(lbl);

                int requiredWidth = lbl.Right + 20;
                if (requiredWidth > FontsList.AutoScrollMinSize.Width)
                {
                    FontsList.AutoScrollMinSize =
                        new Size(requiredWidth, FontsList.AutoScrollMinSize.Height);
                }
            }
        }
    }
}
