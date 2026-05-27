using miniPOS.Vistas;

namespace miniPOS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Lanzar el FrmLogin primero
            using (FrmLogin login = new FrmLogin())
            {
                if (login.ShowDialog() == DialogResult.OK && login.UsuarioAutenticado != null)
                {
                    // Accede al perfil según el usuario si el login fue exitoso
                    Application.Run(new FrmInicio(login.UsuarioAutenticado));
                }
                else
                {
                    // Si cancela o cierra el login, se finaliza la ejecución sin abrir la aplicación
                    Application.Exit();
                }
            }
        }
    }
}