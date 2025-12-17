namespace Bai06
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
            FontsList = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // FontsList
            // 
            FontsList.AutoScroll = true;
            FontsList.FlowDirection = FlowDirection.TopDown;
            FontsList.Location = new Point(17, 24);
            FontsList.Name = "FontsList";
            FontsList.Size = new Size(478, 572);
            FontsList.TabIndex = 0;
            FontsList.WrapContents = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(517, 608);
            Controls.Add(FontsList);
            Name = "Form1";
            Text = "All Fonts";
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel FontsList;
    }
}
