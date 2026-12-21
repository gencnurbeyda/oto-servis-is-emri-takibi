using DevExpress.XtraEditors;

namespace OtoServis.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new XtraForm { Text = "Oto Servis İş Emri Takibi" };
        Application.Run(form);
    }
}
