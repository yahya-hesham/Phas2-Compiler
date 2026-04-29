using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp29
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox textBox1;
        private Button button1;
        private DataGridView dataGridView1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBox1 = new TextBox();
            this.button1 = new Button();
            this.dataGridView1 = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // textBox1
            this.textBox1.Location = new Point(20, 20);
            this.textBox1.Size = new Size(300, 25);
            this.textBox1.Name = "textBox1";

            // button1
            this.button1.Location = new Point(340, 20);
            this.button1.Size = new Size(100, 25);
            this.button1.Name = "button1";
            this.button1.Text = "Run";
            this.button1.Click += new EventHandler(this.button1_Click);

            // dataGridView1
            this.dataGridView1.Location = new Point(20, 60);
            this.dataGridView1.Size = new Size(700, 300);
            this.dataGridView1.Name = "dataGridView1";

            // Form1
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Tiny Language Lexer";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
