namespace WindowsFormsApp1
{
    partial class APDTest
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            APDTestLabel = new System.Windows.Forms.Label();
            APDTestButton = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // APDTestLabel
            // 
            APDTestLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            APDTestLabel.BackColor = System.Drawing.Color.White;
            APDTestLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            APDTestLabel.Location = new System.Drawing.Point(14, 10);
            APDTestLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            APDTestLabel.Name = "APDTestLabel";
            APDTestLabel.Size = new System.Drawing.Size(948, 405);
            APDTestLabel.TabIndex = 0;
            APDTestLabel.Text = "Result";
            APDTestLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // APDTestButton
            // 
            APDTestButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            APDTestButton.Location = new System.Drawing.Point(15, 419);
            APDTestButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            APDTestButton.Name = "APDTestButton";
            APDTestButton.Size = new System.Drawing.Size(947, 31);
            APDTestButton.TabIndex = 1;
            APDTestButton.Text = "Test";
            APDTestButton.UseVisualStyleBackColor = true;
            APDTestButton.Click += APDTestButton_Click;
            // 
            // APDTest
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(976, 464);
            Controls.Add(APDTestButton);
            Controls.Add(APDTestLabel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            ImeMode = System.Windows.Forms.ImeMode.Off;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "APDTest";
            Text = "Test APD DLL";
            FormClosing += APDTest_FormClosing;
            Load += APDTest_Load;
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label APDTestLabel;
        private System.Windows.Forms.Button APDTestButton;
    }
}

