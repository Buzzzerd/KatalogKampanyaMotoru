using System;
using System.Windows.Forms;
using KatalogKampanyaMotoru.Formlar;
using KatalogKampanyaMotoru.Veritabani;

namespace KatalogKampanyaMotoru
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                VeritabaniYoneticisi veritabani = new VeritabaniYoneticisi();
                veritabani.VeritabaniniHazirla();
                Application.Run(new FrmAnaMenu());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uygulama başlatılırken beklenmeyen bir hata oluştu: " + ex.Message, "Başlangıç Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
