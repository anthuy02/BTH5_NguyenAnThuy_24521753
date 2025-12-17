namespace Bai04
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
            label1 = new Label();
            label2 = new Label();
            chkBold = new CheckBox();
            chkItalic = new CheckBox();
            chkUnderline = new CheckBox();
            label3 = new Label();
            btnColor = new Button();
            cboFont = new ComboBox();
            panel1 = new Panel();
            rdoRight = new RadioButton();
            rdoCenter = new RadioButton();
            rdoLeft = new RadioButton();
            rtbText = new RichTextBox();
            nudSize = new NumericUpDown();
            label4 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 67);
            label1.Name = "label1";
            label1.Size = new Size(71, 36);
            label1.TabIndex = 0;
            label1.Text = "Font";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Trebuchet MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(402, 68);
            label2.Name = "label2";
            label2.Size = new Size(64, 36);
            label2.TabIndex = 1;
            label2.Text = "Size";
            // 
            // chkBold
            // 
            chkBold.AutoSize = true;
            chkBold.Font = new Font("Cascadia Code", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkBold.Location = new Point(31, 113);
            chkBold.Name = "chkBold";
            chkBold.Size = new Size(57, 44);
            chkBold.TabIndex = 2;
            chkBold.Text = "B";
            chkBold.UseVisualStyleBackColor = true;
            chkBold.CheckedChanged += chkBold_CheckedChanged;
            // 
            // chkItalic
            // 
            chkItalic.AutoSize = true;
            chkItalic.Font = new Font("Cascadia Code", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkItalic.Location = new Point(94, 113);
            chkItalic.Name = "chkItalic";
            chkItalic.Size = new Size(57, 44);
            chkItalic.TabIndex = 3;
            chkItalic.Text = "I";
            chkItalic.UseVisualStyleBackColor = true;
            chkItalic.CheckedChanged += chkItalic_CheckedChanged;
            // 
            // chkUnderline
            // 
            chkUnderline.AutoSize = true;
            chkUnderline.Font = new Font("Trebuchet MS", 18F, FontStyle.Underline, GraphicsUnit.Point, 0);
            chkUnderline.Location = new Point(157, 115);
            chkUnderline.Name = "chkUnderline";
            chkUnderline.Size = new Size(58, 42);
            chkUnderline.TabIndex = 4;
            chkUnderline.Text = "U";
            chkUnderline.UseVisualStyleBackColor = true;
            chkUnderline.CheckedChanged += chkUnderline_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Trebuchet MS", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(419, 125);
            label3.Name = "label3";
            label3.Size = new Size(66, 28);
            label3.TabIndex = 5;
            label3.Text = "Color";
            // 
            // btnColor
            // 
            btnColor.Location = new Point(491, 125);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(52, 29);
            btnColor.TabIndex = 6;
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // cboFont
            // 
            cboFont.FormattingEnabled = true;
            cboFont.Location = new Point(101, 75);
            cboFont.Name = "cboFont";
            cboFont.Size = new Size(234, 28);
            cboFont.TabIndex = 7;
            cboFont.SelectedIndexChanged += cboFont_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(rdoRight);
            panel1.Controls.Add(rdoCenter);
            panel1.Controls.Add(rdoLeft);
            panel1.Location = new Point(31, 191);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 168);
            panel1.TabIndex = 9;
            // 
            // rdoRight
            // 
            rdoRight.AutoSize = true;
            rdoRight.Location = new Point(20, 119);
            rdoRight.Name = "rdoRight";
            rdoRight.Size = new Size(65, 24);
            rdoRight.TabIndex = 2;
            rdoRight.TabStop = true;
            rdoRight.Text = "Right";
            rdoRight.UseVisualStyleBackColor = true;
            rdoRight.CheckedChanged += rdoRight_CheckedChanged;
            // 
            // rdoCenter
            // 
            rdoCenter.AutoSize = true;
            rdoCenter.Location = new Point(20, 76);
            rdoCenter.Name = "rdoCenter";
            rdoCenter.Size = new Size(73, 24);
            rdoCenter.TabIndex = 1;
            rdoCenter.TabStop = true;
            rdoCenter.Text = "Center";
            rdoCenter.UseVisualStyleBackColor = true;
            rdoCenter.CheckedChanged += rdoCenter_CheckedChanged;
            // 
            // rdoLeft
            // 
            rdoLeft.AutoSize = true;
            rdoLeft.Location = new Point(20, 34);
            rdoLeft.Name = "rdoLeft";
            rdoLeft.Size = new Size(55, 24);
            rdoLeft.TabIndex = 0;
            rdoLeft.TabStop = true;
            rdoLeft.Text = "Left";
            rdoLeft.UseVisualStyleBackColor = true;
            rdoLeft.CheckedChanged += rdoLeft_CheckedChanged;
            // 
            // rtbText
            // 
            rtbText.Location = new Point(305, 225);
            rtbText.Name = "rtbText";
            rtbText.Size = new Size(335, 74);
            rtbText.TabIndex = 10;
            rtbText.Text = "";
            // 
            // nudSize
            // 
            nudSize.Location = new Point(472, 74);
            nudSize.Name = "nudSize";
            nudSize.Size = new Size(150, 27);
            nudSize.TabIndex = 11;
            nudSize.Value = new decimal(new int[] { 13, 0, 0, 0 });
            nudSize.ValueChanged += nudSize_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 181);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 12;
            label4.Text = "Allign Text";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(681, 387);
            Controls.Add(label4);
            Controls.Add(nudSize);
            Controls.Add(rtbText);
            Controls.Add(panel1);
            Controls.Add(cboFont);
            Controls.Add(btnColor);
            Controls.Add(label3);
            Controls.Add(chkUnderline);
            Controls.Add(chkItalic);
            Controls.Add(chkBold);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private CheckBox chkBold;
        private CheckBox chkItalic;
        private CheckBox chkUnderline;
        private Label label3;
        private Button btnColor;
        private ComboBox cboFont;
        private Panel panel1;
        private RadioButton rdoLeft;
        private RadioButton rdoRight;
        private RadioButton rdoCenter;
        private RichTextBox rtbText;
        private NumericUpDown nudSize;
        private Label label4;
    }
}
