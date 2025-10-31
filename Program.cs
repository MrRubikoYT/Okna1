using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Okna1
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new FormMaterial());
            //Application.Run(new FormClient());
            //Application.Run(new FormPetli());
            //Application.Run(new FormRuchka());
            //Application.Run(new FormZamok());
            //Application.Run(new FormGlav());
            //Application.Run(new FormSostav());
            //Application.Run(new FormZakaz());
            Application.Run(new FormLogin());
            //Application.Run(new FormOtchet());
        }
    }
}
