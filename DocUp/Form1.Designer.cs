namespace DocUp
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
            pageSetupDialog1 = new PageSetupDialog();
            documentMaker1 = new DocumentMaker(this);
            SuspendLayout();
            // 
            // documentMaker1
            // 
            documentMaker1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            documentMaker1.Dragging = false;
            documentMaker1.GridOffsetX = 0F;
            documentMaker1.GridOffsetY = 0F;
            documentMaker1.GridSnap = false;
            documentMaker1.Location = new Point(12, 12);
            documentMaker1.Name = "documentMaker1";
            documentMaker1.ShowGrid = true;
            documentMaker1.Size = new Size(1152, 599);
            documentMaker1.TabIndex = 1;
            documentMaker1.ZoomScale = 1F;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1176, 623);
            Controls.Add(documentMaker1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion
        private PageSetupDialog pageSetupDialog1;
        private DocumentMaker documentMaker1;
    }
}
