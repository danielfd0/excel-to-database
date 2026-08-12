namespace excelToDB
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
            source = new TextBox();
            dest = new TextBox();
            sourceButton = new Button();
            destButton = new Button();
            doButton = new Button();
            progressBar = new ProgressBar();
            SuspendLayout();
            // 
            // source
            // 
            source.Location = new Point(12, 12);
            source.Name = "source";
            source.Size = new Size(573, 23);
            source.TabIndex = 0;
            source.TextChanged += source_TextChanged;
            // 
            // dest
            // 
            dest.Location = new Point(12, 41);
            dest.Name = "dest";
            dest.Size = new Size(573, 23);
            dest.TabIndex = 1;
            dest.TextChanged += dest_TextChanged;
            // 
            // sourceButton
            // 
            sourceButton.Location = new Point(591, 12);
            sourceButton.Name = "sourceButton";
            sourceButton.Size = new Size(197, 23);
            sourceButton.TabIndex = 2;
            sourceButton.Text = "Source";
            sourceButton.UseVisualStyleBackColor = true;
            sourceButton.Click += sourceButton_Click;
            // 
            // destButton
            // 
            destButton.Location = new Point(591, 41);
            destButton.Name = "destButton";
            destButton.Size = new Size(197, 23);
            destButton.TabIndex = 3;
            destButton.Text = "Destination";
            destButton.UseVisualStyleBackColor = true;
            destButton.Click += destButton_Click;
            // 
            // doButton
            // 
            doButton.Location = new Point(591, 70);
            doButton.Name = "doButton";
            doButton.Size = new Size(197, 23);
            doButton.TabIndex = 4;
            doButton.Text = "Do";
            doButton.UseVisualStyleBackColor = true;
            doButton.Click += doButton_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 70);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(573, 23);
            progressBar.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(progressBar);
            Controls.Add(doButton);
            Controls.Add(destButton);
            Controls.Add(sourceButton);
            Controls.Add(dest);
            Controls.Add(source);
            MinimumSize = new Size(816, 489);
            Name = "Form1";
            Text = "Excel to Database (by Daniel)";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox source;
        private TextBox dest;
        private Button sourceButton;
        private Button destButton;
        private Button doButton;
        private ProgressBar progressBar;
    }
}
