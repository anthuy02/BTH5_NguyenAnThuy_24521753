namespace Bai11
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel4 = new Panel();
            radGradient = new RadioButton();
            radTexture = new RadioButton();
            radHatch = new RadioButton();
            radSolid = new RadioButton();
            panel3 = new Panel();
            btnColor = new Button();
            txtWidth = new TextBox();
            label4 = new Label();
            panel2 = new Panel();
            radEllipse = new RadioButton();
            radRec = new RadioButton();
            radLine = new RadioButton();
            picDraw = new PictureBox();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDraw).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.PapayaWhip;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(223, 547);
            panel1.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(24, 282);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 5;
            label3.Text = "Brushes";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Blue;
            label2.Location = new Point(23, 158);
            label2.Name = "label2";
            label2.Size = new Size(32, 20);
            label2.TabIndex = 4;
            label2.Text = "Pen";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(23, 18);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 3;
            label1.Text = "Shapes";
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(radGradient);
            panel4.Controls.Add(radTexture);
            panel4.Controls.Add(radHatch);
            panel4.Controls.Add(radSolid);
            panel4.Location = new Point(15, 293);
            panel4.Name = "panel4";
            panel4.Size = new Size(193, 223);
            panel4.TabIndex = 2;
            // 
            // radGradient
            // 
            radGradient.AutoSize = true;
            radGradient.Location = new Point(11, 122);
            radGradient.Name = "radGradient";
            radGradient.Size = new Size(163, 24);
            radGradient.TabIndex = 6;
            radGradient.TabStop = true;
            radGradient.Text = "LinearGradientBrush";
            radGradient.UseVisualStyleBackColor = true;
            // 
            // radTexture
            // 
            radTexture.AutoSize = true;
            radTexture.Location = new Point(11, 82);
            radTexture.Name = "radTexture";
            radTexture.Size = new Size(114, 24);
            radTexture.TabIndex = 5;
            radTexture.TabStop = true;
            radTexture.Text = "TextureBrush";
            radTexture.UseVisualStyleBackColor = true;
            // 
            // radHatch
            // 
            radHatch.AutoSize = true;
            radHatch.Location = new Point(11, 44);
            radHatch.Name = "radHatch";
            radHatch.Size = new Size(105, 24);
            radHatch.TabIndex = 4;
            radHatch.TabStop = true;
            radHatch.Text = "HatchBrush";
            radHatch.UseVisualStyleBackColor = true;
            // 
            // radSolid
            // 
            radSolid.AutoSize = true;
            radSolid.Location = new Point(11, 12);
            radSolid.Name = "radSolid";
            radSolid.Size = new Size(100, 24);
            radSolid.TabIndex = 3;
            radSolid.TabStop = true;
            radSolid.Text = "SolidBrush";
            radSolid.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(btnColor);
            panel3.Controls.Add(txtWidth);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(15, 170);
            panel3.Name = "panel3";
            panel3.Size = new Size(193, 94);
            panel3.TabIndex = 1;
            // 
            // btnColor
            // 
            btnColor.Location = new Point(33, 51);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(127, 29);
            btnColor.TabIndex = 2;
            btnColor.Text = "Color";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(70, 12);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(78, 27);
            txtWidth.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 13);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 0;
            label4.Text = "Width:";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(radEllipse);
            panel2.Controls.Add(radRec);
            panel2.Controls.Add(radLine);
            panel2.Location = new Point(15, 28);
            panel2.Name = "panel2";
            panel2.Size = new Size(193, 115);
            panel2.TabIndex = 0;
            // 
            // radEllipse
            // 
            radEllipse.AutoSize = true;
            radEllipse.Location = new Point(11, 75);
            radEllipse.Name = "radEllipse";
            radEllipse.Size = new Size(73, 24);
            radEllipse.TabIndex = 2;
            radEllipse.TabStop = true;
            radEllipse.Text = "Ellipse";
            radEllipse.UseVisualStyleBackColor = true;
            // 
            // radRec
            // 
            radRec.AutoSize = true;
            radRec.Location = new Point(11, 45);
            radRec.Name = "radRec";
            radRec.Size = new Size(96, 24);
            radRec.TabIndex = 1;
            radRec.TabStop = true;
            radRec.Text = "Rectangle";
            radRec.UseVisualStyleBackColor = true;
            // 
            // radLine
            // 
            radLine.AutoSize = true;
            radLine.Location = new Point(11, 17);
            radLine.Name = "radLine";
            radLine.Size = new Size(57, 24);
            radLine.TabIndex = 0;
            radLine.TabStop = true;
            radLine.Text = "Line";
            radLine.UseVisualStyleBackColor = true;
            // 
            // picDraw
            // 
            picDraw.Location = new Point(224, 1);
            picDraw.Name = "picDraw";
            picDraw.Size = new Size(576, 547);
            picDraw.TabIndex = 1;
            picDraw.TabStop = false;
            picDraw.Paint += picDraw_Paint;
            picDraw.MouseDown += picDraw_MouseDown;
            picDraw.MouseMove += picDraw_MouseMove;
            picDraw.MouseUp += picDraw_MouseUp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 545);
            Controls.Add(picDraw);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDraw).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Label label1;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Label label3;
        private RadioButton radGradient;
        private RadioButton radTexture;
        private RadioButton radHatch;
        private RadioButton radSolid;
        private Button btnColor;
        private TextBox txtWidth;
        private Label label4;
        private RadioButton radEllipse;
        private RadioButton radRec;
        private RadioButton radLine;
        private PictureBox picDraw;
    }
}
