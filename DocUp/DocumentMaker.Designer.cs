namespace DocUp
{
    partial class DocumentMaker
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            cbShowGrid = new CheckBox();
            cbSnapGrid = new CheckBox();
            numGridSize = new NumericUpDown();
            label1 = new Label();
            numGridOffsetX = new NumericUpDown();
            numGridOffsetY = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            propertyGrid1 = new PropertyGrid();
            splitContainer1 = new SplitContainer();
            btnAddTextBox = new Button();
            splitContainer2 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)numGridSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGridOffsetX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGridOffsetY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(687, 694);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            panel1.MouseDoubleClick += panel1_MouseDoubleClick;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            panel1.MouseUp += panel1_MouseUp;
            panel1.PreviewKeyDown += panel1_PreviewKeyDown;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 20;
            timer1.Tick += timer1_Tick;
            // 
            // cbShowGrid
            // 
            cbShowGrid.AutoSize = true;
            cbShowGrid.Location = new Point(3, 3);
            cbShowGrid.Name = "cbShowGrid";
            cbShowGrid.Size = new Size(80, 19);
            cbShowGrid.TabIndex = 1;
            cbShowGrid.Text = "Show Grid";
            cbShowGrid.UseVisualStyleBackColor = true;
            cbShowGrid.CheckedChanged += cbShowGrid_CheckedChanged;
            // 
            // cbSnapGrid
            // 
            cbSnapGrid.AutoSize = true;
            cbSnapGrid.Location = new Point(3, 28);
            cbSnapGrid.Name = "cbSnapGrid";
            cbSnapGrid.Size = new Size(77, 19);
            cbSnapGrid.TabIndex = 2;
            cbSnapGrid.Text = "Snap Grid";
            cbSnapGrid.UseVisualStyleBackColor = true;
            cbSnapGrid.CheckedChanged += cbSnapGrid_CheckedChanged;
            // 
            // numGridSize
            // 
            numGridSize.Location = new Point(3, 68);
            numGridSize.Name = "numGridSize";
            numGridSize.Size = new Size(82, 23);
            numGridSize.TabIndex = 3;
            numGridSize.ValueChanged += numGridSize_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 50);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 4;
            label1.Text = "Grid Size";
            // 
            // numGridOffsetX
            // 
            numGridOffsetX.Location = new Point(1, 112);
            numGridOffsetX.Name = "numGridOffsetX";
            numGridOffsetX.Size = new Size(82, 23);
            numGridOffsetX.TabIndex = 5;
            numGridOffsetX.ValueChanged += numGridOffsetX_ValueChanged;
            // 
            // numGridOffsetY
            // 
            numGridOffsetY.Location = new Point(3, 156);
            numGridOffsetY.Name = "numGridOffsetY";
            numGridOffsetY.Size = new Size(82, 23);
            numGridOffsetY.TabIndex = 6;
            numGridOffsetY.ValueChanged += numGridOffsetY_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 94);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 7;
            label2.Text = "Grid Offset X";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 138);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 8;
            label3.Text = "Grid Offset Y";
            // 
            // propertyGrid1
            // 
            propertyGrid1.Dock = DockStyle.Fill;
            propertyGrid1.Location = new Point(0, 0);
            propertyGrid1.Name = "propertyGrid1";
            propertyGrid1.Size = new Size(277, 694);
            propertyGrid1.TabIndex = 9;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnAddTextBox);
            splitContainer1.Panel1.Controls.Add(cbShowGrid);
            splitContainer1.Panel1.Controls.Add(cbSnapGrid);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(numGridSize);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(numGridOffsetY);
            splitContainer1.Panel1.Controls.Add(numGridOffsetX);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(1170, 694);
            splitContainer1.SplitterDistance = 198;
            splitContainer1.TabIndex = 10;
            // 
            // btnAddTextBox
            // 
            btnAddTextBox.Location = new Point(3, 211);
            btnAddTextBox.Name = "btnAddTextBox";
            btnAddTextBox.Size = new Size(192, 23);
            btnAddTextBox.TabIndex = 9;
            btnAddTextBox.Text = "Add TextBox";
            btnAddTextBox.UseVisualStyleBackColor = true;
            btnAddTextBox.Click += btnAddTextBox_Click;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.FixedPanel = FixedPanel.Panel2;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(panel1);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(propertyGrid1);
            splitContainer2.Size = new Size(968, 694);
            splitContainer2.SplitterDistance = 687;
            splitContainer2.TabIndex = 0;
            // 
            // DocumentMaker
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Name = "DocumentMaker";
            Size = new Size(1170, 694);
            ((System.ComponentModel.ISupportInitialize)numGridSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGridOffsetX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGridOffsetY).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private System.Windows.Forms.Timer timer1;
        private DocumentTextBox documentTextBox1;
        private CheckBox cbShowGrid;
        private CheckBox cbSnapGrid;
        private NumericUpDown numGridSize;
        private Label label1;
        private NumericUpDown numGridOffsetX;
        private NumericUpDown numGridOffsetY;
        private Label label2;
        private Label label3;
        private PropertyGrid propertyGrid1;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private Button btnAddTextBox;
    }
}
