using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace miniPOS.Utilidades
{
    public static class EstiloBotones
    {
        public static void AplicarEstilo(Button btn, Color? colorFondo = null)
        {
            if (colorFondo == null)
            {
                string texto = btn.Text.ToLower();

                if (texto.Contains("guardar") || texto.Contains("ingresar") || texto.Contains("consultar") || texto.Contains("buscar"))
                    colorFondo = Color.FromArgb(46, 204, 113);
                else if (texto.Contains("editar") || texto.Contains("actualizar") || texto.Contains("ver"))
                    colorFondo = Color.FromArgb(52, 152, 219);
                else if (texto.Contains("eliminar"))
                    colorFondo = Color.FromArgb(231, 76, 60);
                else if (texto.Contains("limpiar") || texto.Contains("cancelar"))
                    colorFondo = Color.FromArgb(149, 165, 166);
                else if (texto.Contains("nuevo") || texto.Contains("agregar"))
                    colorFondo = Color.FromArgb(46, 204, 113);
                else if (texto.Contains("finalizar"))
                    colorFondo = Color.FromArgb(41, 128, 185);
                else
                    colorFondo = Color.FromArgb(52, 73, 94);
            }

            btn.BackColor = colorFondo.Value;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = ControlPaint.Light(colorFondo.Value, 0.7f);
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = colorFondo.Value;
            };
        }

        public static void AplicarEstiloATodos(Form form)
        {
            foreach (Control ctrl in form.Controls)
            {
                if (ctrl is Button btn)
                {
                    AplicarEstilo(btn);
                }
                else if (ctrl.HasChildren)
                {
                    AplicarEstiloAControlesHijos(ctrl);
                }
            }
        }

        private static void AplicarEstiloAControlesHijos(Control padre)
        {
            foreach (Control ctrl in padre.Controls)
            {
                if (ctrl is Button btn)
                {
                    AplicarEstilo(btn);
                }
                else if (ctrl.HasChildren)
                {
                    AplicarEstiloAControlesHijos(ctrl);
                }
            }
        }
    }

}
