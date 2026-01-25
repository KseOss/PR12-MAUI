using PR12_MAUI.Services;

namespace PR12_MAUI
{
    public partial class App : Application
    {
        // Общий сервис данных
        public static DataService Data { get; } = new DataService();

        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }
    }
}
