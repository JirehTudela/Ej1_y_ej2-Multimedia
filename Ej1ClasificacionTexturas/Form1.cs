using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ej1ClasificacionTexturas
{
    public partial class Form1 : Form
    {
        Bitmap bmpOriginal;
        Bitmap bmpResultado;

        int aR = 0, aG = 0, aB = 0;
        bool muestraTomada = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (var tempBmp = new Bitmap(ofd.FileName))
                {
                    bmpOriginal = new Bitmap(tempBmp);
                }

                pictureBox1.Image = bmpOriginal;
                bmpResultado = new Bitmap(bmpOriginal);
                pictureBox2.Image = bmpResultado;
            }
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (bmpOriginal == null) return;

            int sumaR = 0, sumaG = 0, sumaB = 0;
            int contador = 0;

            // Área de 10x10 píxeles
            for (int i = e.X - 5; i < e.X + 5; i++)
            {
                for (int j = e.Y - 5; j < e.Y + 5; j++)
                {
                    if (i >= 0 && i < bmpOriginal.Width && j >= 0 && j < bmpOriginal.Height)
                    {
                        Color c = bmpOriginal.GetPixel(i, j);
                        sumaR += c.R;
                        sumaG += c.G;
                        sumaB += c.B;
                        contador++;
                    }
                }
            }

            if (contador > 0)
            {
                aR = sumaR / contador;
                aG = sumaG / contador;
                aB = sumaB / contador;

                // Actualizamos los TextBox
                textBoxR.Text = aR.ToString();
                textBoxG.Text = aG.ToString();
                textBoxB.Text = aB.ToString();

                panelColorActual.BackColor = Color.FromArgb(aR, aG, aB);

                muestraTomada = true;
            }
        }
        private void btnCambioClick2_Click(object sender, EventArgs e)
        {
            if (bmpOriginal == null || !muestraTomada)
            {
                MessageBox.Show("Primero carga una imagen y luego haz clic en la textura que deseas clasificar.");
                return;
            }

            bmpResultado = new Bitmap(bmpOriginal);
            int tamañoBloque = 10;
            int tolerancia = 45;

            for (int x = 0; x < bmpOriginal.Width; x += tamañoBloque)
            {
                for (int y = 0; y < bmpOriginal.Height; y += tamañoBloque)
                {
                    int sumR = 0, sumG = 0, sumB = 0;
                    int cantidad = 0;

                    for (int i = 0; i < tamañoBloque; i++)
                    {
                        for (int j = 0; j < tamañoBloque; j++)
                        {
                            if (x + i < bmpOriginal.Width && y + j < bmpOriginal.Height)
                            {
                                Color c = bmpOriginal.GetPixel(x + i, y + j);
                                sumR += c.R;
                                sumG += c.G;
                                sumB += c.B;
                                cantidad++;
                            }
                        }
                    }

                    if (cantidad > 0)
                    {
                        int avgR = sumR / cantidad;
                        int avgG = sumG / cantidad;
                        int avgB = sumB / cantidad;

                        double distancia = Math.Sqrt(Math.Pow(avgR - aR, 2) +
                                                     Math.Pow(avgG - aG, 2) +
                                                     Math.Pow(avgB - aB, 2));

                        if (distancia < tolerancia)
                        {
                            for (int i = 0; i < tamañoBloque; i++)
                            {
                                for (int j = 0; j < tamañoBloque; j++)
                                {
                                    if (x + i < bmpResultado.Width && y + j < bmpResultado.Height)
                                    {
                                        bmpResultado.SetPixel(x + i, y + j, Color.Black);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            pictureBox2.Image = bmpResultado;
        }

        private void btnSuavizado_Click(object sender, EventArgs e)
        {
            if (bmpOriginal == null)
            {
                MessageBox.Show("Carga una imagen primero.");
                return;
            }

            Bitmap bmpSuavizado = new Bitmap(bmpOriginal.Width, bmpOriginal.Height);

            for (int x = 1; x < bmpOriginal.Width - 1; x++)
            {
                for (int y = 1; y < bmpOriginal.Height - 1; y++)
                {
                    int sumR = 0, sumG = 0, sumB = 0;

                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            Color c = bmpOriginal.GetPixel(x + i, y + j);
                            sumR += c.R;
                            sumG += c.G;
                            sumB += c.B;
                        }
                    }

                    int avgR = sumR / 9;
                    int avgG = sumG / 9;
                    int avgB = sumB / 9;

                    bmpSuavizado.SetPixel(x, y, Color.FromArgb(avgR, avgG, avgB));
                }
            }

            pictureBox2.Image = bmpSuavizado;
        }
    }
}