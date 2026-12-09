using Week3_Prototype.Forms;
using Week3_Prototype.Data;
namespace Week3_Prototype;
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Contains("--setup"))
        {
            try
            {
                DatabaseSetup.Initialize();
                MessageBox.Show("Week4Library and Books are ready. You can now run the application.", "Database setup");
                return 0;
            }
            catch (BookDataException ex)
            {
                MessageBox.Show(ex.Message, "Database setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 1;
            }
        }
        Application.Run(new MainForm());
        return 0;
    }
}
