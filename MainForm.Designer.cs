namespace Paste_As_Typing
{
    partial class MainForm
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
			components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			rtbTest = new RichTextBox();
			nudKeystrokeDelay = new NumericUpDown();
			lblKeystrokeDelay = new Label();
			lblKeys = new Label();
			niMain = new NotifyIcon(components);
			((System.ComponentModel.ISupportInitialize)nudKeystrokeDelay).BeginInit();
			SuspendLayout();
			// 
			// rtbTest
			// 
			rtbTest.Location = new Point(12, 42);
			rtbTest.Name = "rtbTest";
			rtbTest.Size = new Size(360, 107);
			rtbTest.TabIndex = 0;
			rtbTest.Text = "";
			// 
			// nudKeystrokeDelay
			// 
			nudKeystrokeDelay.Location = new Point(135, 12);
			nudKeystrokeDelay.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
			nudKeystrokeDelay.Name = "nudKeystrokeDelay";
			nudKeystrokeDelay.Size = new Size(53, 23);
			nudKeystrokeDelay.TabIndex = 1;
			nudKeystrokeDelay.ValueChanged += nudKeystrokeDelay_ValueChanged;
			// 
			// lblKeystrokeDelay
			// 
			lblKeystrokeDelay.AutoSize = true;
			lblKeystrokeDelay.Location = new Point(12, 14);
			lblKeystrokeDelay.Name = "lblKeystrokeDelay";
			lblKeystrokeDelay.Size = new Size(117, 15);
			lblKeystrokeDelay.TabIndex = 2;
			lblKeystrokeDelay.Text = "Keystroke Delay (ms)";
			// 
			// lblKeys
			// 
			lblKeys.AutoSize = true;
			lblKeys.Location = new Point(275, 9);
			lblKeys.Name = "lblKeys";
			lblKeys.Size = new Size(97, 30);
			lblKeys.TabIndex = 3;
			lblKeys.Text = "Paste Key: Insert\r\nPause Key: Pause";
			// 
			// niMain
			// 
			niMain.Icon = (Icon)resources.GetObject("niMain.Icon");
			niMain.Text = "Paste As Typing";
			niMain.MouseDoubleClick += niMain_MouseDoubleClick;
			// 
			// MainForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(384, 161);
			Controls.Add(lblKeys);
			Controls.Add(lblKeystrokeDelay);
			Controls.Add(nudKeystrokeDelay);
			Controls.Add(rtbTest);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			Name = "MainForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Paste As Typing";
			FormClosing += MainForm_FormClosing;
			Load += MainForm_Load;
			Resize += MainForm_Resize;
			((System.ComponentModel.ISupportInitialize)nudKeystrokeDelay).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private RichTextBox rtbTest;
		private NumericUpDown nudKeystrokeDelay;
		private Label lblKeystrokeDelay;
		private Label lblKeys;
		private NotifyIcon niMain;
	}
}
