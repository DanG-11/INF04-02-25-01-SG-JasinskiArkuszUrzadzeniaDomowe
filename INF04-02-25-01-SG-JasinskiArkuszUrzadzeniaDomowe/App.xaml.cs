namespace INF04_02_25_01_SG_JasinskiArkuszUrzadzeniaDomowe
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}