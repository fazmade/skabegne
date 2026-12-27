namespace skabegne
{
    partial class Form1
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
            this.filebox = new System.Windows.Forms.TextBox();
            this.didyouknowthistellsyouthatthisisusedforthefilellocationselection = new System.Windows.Forms.Label();
            this.selectfilebutton = new System.Windows.Forms.Button();
            this.compilebutton = new System.Windows.Forms.Button();
            this.consoleout = new System.Windows.Forms.RichTextBox();
            this.crerc = new System.Windows.Forms.Label();
            this.compileoption = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // filebox
            // 
            this.filebox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filebox.Location = new System.Drawing.Point(12, 37);
            this.filebox.Name = "filebox";
            this.filebox.Size = new System.Drawing.Size(284, 20);
            this.filebox.TabIndex = 0;
            this.filebox.TextChanged += new System.EventHandler(this.filebox_TextChanged);
            // 
            // didyouknowthistellsyouthatthisisusedforthefilellocationselection
            // 
            this.didyouknowthistellsyouthatthisisusedforthefilellocationselection.AutoSize = true;
            this.didyouknowthistellsyouthatthisisusedforthefilellocationselection.Location = new System.Drawing.Point(13, 13);
            this.didyouknowthistellsyouthatthisisusedforthefilellocationselection.Name = "didyouknowthistellsyouthatthisisusedforthefilellocationselection";
            this.didyouknowthistellsyouthatthisisusedforthefilellocationselection.Size = new System.Drawing.Size(60, 13);
            this.didyouknowthistellsyouthatthisisusedforthefilellocationselection.TabIndex = 1;
            this.didyouknowthistellsyouthatthisisusedforthefilellocationselection.Text = "file location";
            // 
            // selectfilebutton
            // 
            this.selectfilebutton.Location = new System.Drawing.Point(79, 8);
            this.selectfilebutton.Name = "selectfilebutton";
            this.selectfilebutton.Size = new System.Drawing.Size(75, 23);
            this.selectfilebutton.TabIndex = 2;
            this.selectfilebutton.Text = "seletc fiel";
            this.selectfilebutton.UseVisualStyleBackColor = true;
            this.selectfilebutton.Click += new System.EventHandler(this.selectfilebutton_Click);
            // 
            // compilebutton
            // 
            this.compilebutton.Location = new System.Drawing.Point(12, 63);
            this.compilebutton.Name = "compilebutton";
            this.compilebutton.Size = new System.Drawing.Size(75, 23);
            this.compilebutton.TabIndex = 3;
            this.compilebutton.Text = "compile";
            this.compilebutton.UseVisualStyleBackColor = true;
            this.compilebutton.Click += new System.EventHandler(this.compilebutton_Click);
            // 
            // consoleout
            // 
            this.consoleout.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.consoleout.Location = new System.Drawing.Point(12, 92);
            this.consoleout.Name = "consoleout";
            this.consoleout.Size = new System.Drawing.Size(284, 215);
            this.consoleout.TabIndex = 4;
            this.consoleout.Text = "";
            // 
            // crerc
            // 
            this.crerc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.crerc.AutoSize = true;
            this.crerc.Location = new System.Drawing.Point(12, 314);
            this.crerc.Name = "crerc";
            this.crerc.Size = new System.Drawing.Size(66, 13);
            this.crerc.TabIndex = 5;
            this.crerc.Text = "made by ME";
            // 
            // compileoption
            // 
            this.compileoption.FormattingEnabled = true;
            this.compileoption.Items.AddRange(new object[] {
            "binary (default)",
            "tokens (raw)",
            "tokens (processed)",
            "tokens (prebinary)"});
            this.compileoption.Location = new System.Drawing.Point(94, 64);
            this.compileoption.Name = "compileoption";
            this.compileoption.Size = new System.Drawing.Size(121, 21);
            this.compileoption.TabIndex = 6;
            this.compileoption.Text = "binary (default)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 339);
            this.Controls.Add(this.compileoption);
            this.Controls.Add(this.crerc);
            this.Controls.Add(this.consoleout);
            this.Controls.Add(this.compilebutton);
            this.Controls.Add(this.selectfilebutton);
            this.Controls.Add(this.didyouknowthistellsyouthatthisisusedforthefilellocationselection);
            this.Controls.Add(this.filebox);
            this.Name = "Form1";
            this.Text = "Skabegne";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox filebox;
        private System.Windows.Forms.Label didyouknowthistellsyouthatthisisusedforthefilellocationselection;
        private System.Windows.Forms.Button selectfilebutton;
        private System.Windows.Forms.Button compilebutton;
        private System.Windows.Forms.RichTextBox consoleout;
        private System.Windows.Forms.Label crerc;
        private System.Windows.Forms.ComboBox compileoption;
    }
}

