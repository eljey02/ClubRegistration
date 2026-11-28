using System;
using System.Windows.Forms;

namespace ClubRegistration
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmClubRegistration());
        }
    }
}
