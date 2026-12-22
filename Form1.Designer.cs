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
            this.label1 = new System.Windows.Forms.Label();
            this.selectfilebutton = new System.Windows.Forms.Button();
            this.compilebutton = new System.Windows.Forms.Button();
            this.consoleout = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // filebox
            // 
            this.filebox.Location = new System.Drawing.Point(12, 37);
            this.filebox.Name = "filebox";
            this.filebox.Size = new System.Drawing.Size(284, 20);
            this.filebox.TabIndex = 0;
            this.filebox.TextChanged += new System.EventHandler(this.filebox_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "file location";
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
            this.compilebutton.Location = new System.Drawing.Point(116, 110);
            this.compilebutton.Name = "compilebutton";
            this.compilebutton.Size = new System.Drawing.Size(75, 23);
            this.compilebutton.TabIndex = 3;
            this.compilebutton.Text = "compile";
            this.compilebutton.UseVisualStyleBackColor = true;
            this.compilebutton.Click += new System.EventHandler(this.compilebutton_Click);
            // 
            // consoleout
            // 
            this.consoleout.Location = new System.Drawing.Point(315, 10);
            this.consoleout.Name = "consoleout";
            this.consoleout.Size = new System.Drawing.Size(232, 215);
            this.consoleout.TabIndex = 4;
            this.consoleout.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.consoleout);
            this.Controls.Add(this.compilebutton);
            this.Controls.Add(this.selectfilebutton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.filebox);
            this.Name = "Form1";
            this.Text = "Skabegne";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox filebox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button selectfilebutton;
        private System.Windows.Forms.Button compilebutton;
        private System.Windows.Forms.RichTextBox consoleout;
    }
}

