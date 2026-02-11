using ObjCRuntime;
using UIKit;

namespace INF04_02_25_01_SG_JasinskiArkuszUrzadzeniaDomowe
{
    public class Program
    {
        // This is the main entry point of the application.
        static void Main(string[] args)
        {
            // if you want to use a different Application Delegate class from "AppDelegate"
            // you can specify it here.
            UIApplication.Main(args, null, typeof(AppDelegate));
        }
    }
}
