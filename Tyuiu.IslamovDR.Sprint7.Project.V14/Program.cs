namespace Tyuiu.IslamovDR.Sprint7.Project.V14
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain_IDR());
        }
    }
}
