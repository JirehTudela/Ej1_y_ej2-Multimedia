namespace Ej1ClasificacionTexturas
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
            pictureBox1 = new PictureBox();
            btnCargar = new Button();
            panelColorActual = new Panel();
            pictureBox2 = new PictureBox();
            textBoxR = new TextBox();
            textBoxG = new TextBox();
            textBoxB = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnCambioClick2 = new Button();
            btnSuavizado = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(34, 56);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(632, 484);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(713, 92);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(197, 44);
            btnCargar.TabIndex = 1;
            btnCargar.Text = "Cargar Imagen";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // panelColorActual
            // 
            panelColorActual.Location = new Point(777, 203);
            panelColorActual.Name = "panelColorActual";
            panelColorActual.Size = new Size(75, 66);
            panelColorActual.TabIndex = 4;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(947, 56);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(632, 484);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // textBoxR
            // 
            textBoxR.Location = new Point(767, 293);
            textBoxR.Name = "textBoxR";
            textBoxR.Size = new Size(125, 27);
            textBoxR.TabIndex = 7;
            // 
            // textBoxG
            // 
            textBoxG.Location = new Point(767, 341);
            textBoxG.Name = "textBoxG";
            textBoxG.Size = new Size(125, 27);
            textBoxG.TabIndex = 8;
            // 
            // textBoxB
            // 
            textBoxB.Location = new Point(767, 387);
            textBoxB.Name = "textBoxB";
            textBoxB.Size = new Size(125, 27);
            textBoxB.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(730, 296);
            label1.Name = "label1";
            label1.Size = new Size(21, 20);
            label1.TabIndex = 10;
            label1.Text = "R:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(730, 344);
            label2.Name = "label2";
            label2.Size = new Size(22, 20);
            label2.TabIndex = 11;
            label2.Text = "G:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(730, 390);
            label3.Name = "label3";
            label3.Size = new Size(21, 20);
            label3.TabIndex = 12;
            label3.Text = "B:";
            // 
            // btnCambioClick2
            // 
            btnCambioClick2.Location = new Point(713, 142);
            btnCambioClick2.Name = "btnCambioClick2";
            btnCambioClick2.Size = new Size(197, 43);
            btnCambioClick2.TabIndex = 13;
            btnCambioClick2.Text = "Seleccionar Textura";
            btnCambioClick2.UseVisualStyleBackColor = true;
            btnCambioClick2.Click += btnCambioClick2_Click;
            // 
            // btnSuavizado
            // 
            btnSuavizado.Location = new Point(713, 449);
            btnSuavizado.Name = "btnSuavizado";
            btnSuavizado.Size = new Size(197, 44);
            btnSuavizado.TabIndex = 14;
            btnSuavizado.Text = "Suavizar Imagen";
            btnSuavizado.UseVisualStyleBackColor = true;
            btnSuavizado.Click += btnSuavizado_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1611, 604);
            Controls.Add(btnSuavizado);
            Controls.Add(btnCambioClick2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxB);
            Controls.Add(textBoxG);
            Controls.Add(textBoxR);
            Controls.Add(pictureBox2);
            Controls.Add(panelColorActual);
            Controls.Add(btnCargar);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnCargar;
        private Panel panelColorActual;
        private PictureBox pictureBox2;
        private TextBox textBoxR;
        private TextBox textBoxG;
        private TextBox textBoxB;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnCambioClick2;
        private Button btnSuavizado;
    }
}
