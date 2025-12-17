namespace Bai10
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            cboEndCap = new ComboBox();
            cboStartCap = new ComboBox();
            cboDashCap = new ComboBox();
            cboLineJoin = new ComboBox();
            cboWidth = new ComboBox();
            cboDashStyle = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlDraw = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.PapayaWhip;
            panel1.Controls.Add(cboEndCap);
            panel1.Controls.Add(cboStartCap);
            panel1.Controls.Add(cboDashCap);
            panel1.Controls.Add(cboLineJoin);
            panel1.Controls.Add(cboWidth);
            panel1.Controls.Add(cboDashStyle);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(326, 418);
            panel1.TabIndex = 0;
            // 
            // cboEndCap
            // 
            cboEndCap.FormattingEnabled = true;
            cboEndCap.Location = new Point(104, 348);
            cboEndCap.Name = "cboEndCap";
            cboEndCap.Size = new Size(183, 28);
            cboEndCap.TabIndex = 11;
            // 
            // cboStartCap
            // 
            cboStartCap.FormattingEnabled = true;
            cboStartCap.Location = new Point(104, 276);
            cboStartCap.Name = "cboStartCap";
            cboStartCap.Size = new Size(183, 28);
            cboStartCap.TabIndex = 10;
            // 
            // cboDashCap
            // 
            cboDashCap.FormattingEnabled = true;
            cboDashCap.Location = new Point(104, 212);
            cboDashCap.Name = "cboDashCap";
            cboDashCap.Size = new Size(183, 28);
            cboDashCap.TabIndex = 9;
            // 
            // cboLineJoin
            // 
            cboLineJoin.FormattingEnabled = true;
            cboLineJoin.Location = new Point(104, 143);
            cboLineJoin.Name = "cboLineJoin";
            cboLineJoin.Size = new Size(183, 28);
            cboLineJoin.TabIndex = 8;
            // 
            // cboWidth
            // 
            cboWidth.FormattingEnabled = true;
            cboWidth.Location = new Point(104, 83);
            cboWidth.Name = "cboWidth";
            cboWidth.Size = new Size(183, 28);
            cboWidth.TabIndex = 7;
            // 
            // cboDashStyle
            // 
            cboDashStyle.FormattingEnabled = true;
            cboDashStyle.Location = new Point(104, 29);
            cboDashStyle.Name = "cboDashStyle";
            cboDashStyle.Size = new Size(183, 28);
            cboDashStyle.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 351);
            label6.Name = "label6";
            label6.Size = new Size(71, 20);
            label6.TabIndex = 5;
            label6.Text = "End Cap :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 284);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 4;
            label5.Text = "Start Cap : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 212);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 3;
            label4.Text = "Dash Cap :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 143);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 2;
            label3.Text = "Line Join :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 83);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Width : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 27);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 0;
            label1.Text = "Dash Style :";
            // 
            // pnlDraw
            // 
            pnlDraw.Location = new Point(324, 1);
            pnlDraw.Name = "pnlDraw";
            pnlDraw.Size = new Size(476, 418);
            pnlDraw.TabIndex = 1;
            pnlDraw.Paint += pnlDraw_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 420);
            Controls.Add(pnlDraw);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Pen Demo";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox cboEndCap;
        private ComboBox cboStartCap;
        private ComboBox cboDashCap;
        private ComboBox cboLineJoin;
        private ComboBox cboWidth;
        private ComboBox cboDashStyle;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel pnlDraw;
    }
}
