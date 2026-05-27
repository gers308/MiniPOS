using System;
using System.Drawing;
using System.Windows.Forms;

namespace miniPOS.Utilidades
{
    public class TextBoxTransparente : TextBox
    {
        public TextBoxTransparente()
        {
            // Activar soporte para fondo transparente
            this.SetStyle(ControlStyles.SupportsTransparentBackColor |
                          ControlStyles.UserPaint |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.DoubleBuffer, true);

            // Hacer el fondo transparente
            this.BackColor = Color.Transparent;

            // Sin borde 3D
            this.BorderStyle = BorderStyle.None;

            // Fuente moderna
            this.Font = new Font("Segoe UI", 11F);
            this.ForeColor = Color.FromArgb(44, 62, 80);
        }

        // Evento para dibujar el texto y un borde inferior sutil
        protected override void OnPaint(PaintEventArgs e)
        {
            // Dibujar el texto
            using (Brush brush = new SolidBrush(this.ForeColor))
            {
                e.Graphics.DrawString(this.Text, this.Font, brush, 2, (this.Height - this.Font.Height) / 2);
            }

            // Dibujar línea inferior (borde sutil)
            using (Pen pen = new Pen(Color.FromArgb(180, 180, 180), 1))
            {
                e.Graphics.DrawLine(pen, 0, this.Height - 1, this.Width, this.Height - 1);
            }

            // Si tiene el foco, dibujar línea inferior más oscura
            if (this.Focused)
            {
                using (Pen penFocus = new Pen(Color.FromArgb(46, 204, 113), 2))
                {
                    e.Graphics.DrawLine(penFocus, 0, this.Height - 2, this.Width, this.Height - 2);
                }
            }
        }

        // Forzar redibujo cuando el texto cambia
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            this.Invalidate();
        }

        // Forzar redibujo cuando obtiene o pierde el foco
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            this.Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            this.Invalidate();
        }

        // Asegurar que el control se redibuje cuando cambia de tamaño
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
    }
}