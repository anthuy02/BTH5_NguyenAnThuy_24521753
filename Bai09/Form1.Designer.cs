namespace Bai09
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
            cboShape = new ComboBox();
            pnDraw = new Panel();
            SuspendLayout();
            // 
            // cboShape
            // 
            cboShape.FormattingEnabled = true;
            cboShape.Location = new Point(37, 28);
            cboShape.Name = "cboShape";
            cboShape.Size = new Size(174, 28);
            cboShape.TabIndex = 0;
            cboShape.SelectedIndexChanged += cboShape_SelectedIndexChanged;
            // 
            // pnDraw
            // 
            pnDraw.Location = new Point(43, 94);
            pnDraw.Name = "pnDraw";
            pnDraw.Size = new Size(419, 252);
            pnDraw.TabIndex = 1;
            pnDraw.Paint += pnDraw_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(503, 387);
            Controls.Add(pnDraw);
            Controls.Add(cboShape);
            Name = "Form1";
            Text = "ComboBox Test";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboShape;
        private Panel pnDraw;
    }
}
