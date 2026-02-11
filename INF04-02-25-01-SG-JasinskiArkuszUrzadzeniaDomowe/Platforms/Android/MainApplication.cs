using Android.App;
using Android.Runtime;

namespace INF04_02_25_01_SG_JasinskiArkuszUrzadzeniaDomowe
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
