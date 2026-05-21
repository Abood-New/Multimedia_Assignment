namespace MyFirstApp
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
            button1 = new Button();
            trackChannel1 = new TrackBar();
            trackChannel2 = new TrackBar();
            trackChannel3 = new TrackBar();
            chkChannel1 = new CheckBox();
            chkChannel2 = new CheckBox();
            chkChannel3 = new CheckBox();
            lblChannel1 = new Label();
            lblChannel2 = new Label();
            lblChannel3 = new Label();
            pictureBox1 = new PictureBox();
            cmbColorSpace = new ComboBox();
            panel1 = new DoubleBufferedPanel();
            label1 = new Label();
            labelRGB = new Label();
            ((System.ComponentModel.ISupportInitialize)trackChannel1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackChannel2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackChannel3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(114, 456);
            button1.Name = "button1";
            button1.Size = new Size(141, 29);
            button1.TabIndex = 3;
            button1.Text = "Upload Image";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // trackChannel1
            // 
            trackChannel1.LargeChange = 25;
            trackChannel1.Location = new Point(594, 35);
            trackChannel1.Maximum = 255;
            trackChannel1.Minimum = -255;
            trackChannel1.Name = "trackChannel1";
            trackChannel1.Size = new Size(130, 56);
            trackChannel1.TabIndex = 4;
            trackChannel1.TickFrequency = 25;
            trackChannel1.Scroll += slidersChanged;
            // 
            // trackChannel2
            // 
            trackChannel2.LargeChange = 25;
            trackChannel2.Location = new Point(594, 111);
            trackChannel2.Maximum = 255;
            trackChannel2.Minimum = -255;
            trackChannel2.Name = "trackChannel2";
            trackChannel2.Size = new Size(130, 56);
            trackChannel2.TabIndex = 5;
            trackChannel2.TickFrequency = 25;
            trackChannel2.Scroll += slidersChanged;
            // 
            // trackChannel3
            // 
            trackChannel3.LargeChange = 25;
            trackChannel3.Location = new Point(594, 199);
            trackChannel3.Maximum = 255;
            trackChannel3.Minimum = -255;
            trackChannel3.Name = "trackChannel3";
            trackChannel3.Size = new Size(130, 56);
            trackChannel3.TabIndex = 6;
            trackChannel3.TickFrequency = 25;
            trackChannel3.Scroll += slidersChanged;
            // 
            // chkChannel1
            // 
            chkChannel1.AutoSize = true;
            chkChannel1.Checked = true;
            chkChannel1.CheckState = CheckState.Checked;
            chkChannel1.Location = new Point(594, 304);
            chkChannel1.Name = "chkChannel1";
            chkChannel1.Size = new Size(92, 24);
            chkChannel1.TabIndex = 7;
            chkChannel1.Text = "Channel1";
            chkChannel1.UseVisualStyleBackColor = true;
            chkChannel1.CheckedChanged += channelsChanged;
            // 
            // chkChannel2
            // 
            chkChannel2.AutoSize = true;
            chkChannel2.Checked = true;
            chkChannel2.CheckState = CheckState.Checked;
            chkChannel2.Location = new Point(594, 346);
            chkChannel2.Name = "chkChannel2";
            chkChannel2.Size = new Size(92, 24);
            chkChannel2.TabIndex = 8;
            chkChannel2.Text = "Channel2";
            chkChannel2.UseVisualStyleBackColor = true;
            chkChannel2.CheckedChanged += channelsChanged;
            // 
            // chkChannel3
            // 
            chkChannel3.AutoSize = true;
            chkChannel3.Checked = true;
            chkChannel3.CheckState = CheckState.Checked;
            chkChannel3.Location = new Point(594, 388);
            chkChannel3.Name = "chkChannel3";
            chkChannel3.Size = new Size(92, 24);
            chkChannel3.TabIndex = 9;
            chkChannel3.Text = "Channel3";
            chkChannel3.UseVisualStyleBackColor = true;
            chkChannel3.CheckedChanged += channelsChanged;
            // 
            // lblChannel1
            // 
            lblChannel1.AutoSize = true;
            lblChannel1.Location = new Point(625, 71);
            lblChannel1.Name = "lblChannel1";
            lblChannel1.Size = new Size(70, 20);
            lblChannel1.TabIndex = 10;
            lblChannel1.Text = "Channel1";
            // 
            // lblChannel2
            // 
            lblChannel2.AutoSize = true;
            lblChannel2.Location = new Point(625, 147);
            lblChannel2.Name = "lblChannel2";
            lblChannel2.Size = new Size(70, 20);
            lblChannel2.TabIndex = 11;
            lblChannel2.Text = "Channel2";
            // 
            // lblChannel3
            // 
            lblChannel3.AutoSize = true;
            lblChannel3.Location = new Point(625, 235);
            lblChannel3.Name = "lblChannel3";
            lblChannel3.Size = new Size(70, 20);
            lblChannel3.TabIndex = 12;
            lblChannel3.Text = "Channel3";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(24, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(390, 392);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.DragDrop += pictureBox1_DragDrop;
            pictureBox1.DragEnter += pictureBox1_DragEnter;
            // 
            // cmbColorSpace
            // 
            cmbColorSpace.FormattingEnabled = true;
            cmbColorSpace.Location = new Point(420, 35);
            cmbColorSpace.Name = "cmbColorSpace";
            cmbColorSpace.Size = new Size(151, 28);
            cmbColorSpace.TabIndex = 13;
            cmbColorSpace.SelectedIndexChanged += cmbColorSpace_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Location = new Point(848, 35);
            panel1.Name = "panel1";
            panel1.Size = new Size(466, 392);
            panel1.TabIndex = 14;
            panel1.Paint += panel1_Paint;
            panel1.MouseClick += panel1_MouseClick;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            panel1.MouseUp += panel1_MouseUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(882, 456);
            label1.Name = "label1";
            label1.Size = new Size(146, 20);
            label1.TabIndex = 15;
            label1.Text = "Value From the Cube";
            // 
            // labelRGB
            // 
            labelRGB.AutoSize = true;
            labelRGB.Location = new Point(1063, 456);
            labelRGB.Name = "labelRGB";
            labelRGB.Size = new Size(0, 20);
            labelRGB.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1366, 547);
            Controls.Add(labelRGB);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(cmbColorSpace);
            Controls.Add(pictureBox1);
            Controls.Add(lblChannel3);
            Controls.Add(lblChannel2);
            Controls.Add(lblChannel1);
            Controls.Add(chkChannel3);
            Controls.Add(chkChannel2);
            Controls.Add(chkChannel1);
            Controls.Add(trackChannel3);
            Controls.Add(trackChannel2);
            Controls.Add(trackChannel1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "My App";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)trackChannel1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackChannel2).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackChannel3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private TrackBar trackChannel1;
        private TrackBar trackChannel2;
        private TrackBar trackChannel3;
        private CheckBox chkChannel1;
        private CheckBox chkChannel2;
        private CheckBox chkChannel3;
        private Label lblChannel1;
        private Label lblChannel2;
        private Label lblChannel3;
        private PictureBox pictureBox1;
        private ComboBox cmbColorSpace;
        private DoubleBufferedPanel panel1;
        private Label label1;
        private Label labelRGB;
    }
}
