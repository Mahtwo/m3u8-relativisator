namespace M3u8R
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Platforms/Windows/App.xaml.cs extends MauiWinUIApplication instead which makes it unable to override CreateWindow
            if (DeviceInfo.Current.Platform == DevicePlatform.WinUI)
            {
                return new Window(new AppShell())
                {
                    // Minimum screen resolution is 800x600 or 640x480 in safe mode, with at least 48 pixels used by taskbar
                    Width = 520,
                    Height = 340
                };
            }

            return new Window(new AppShell());
        }
    }
}