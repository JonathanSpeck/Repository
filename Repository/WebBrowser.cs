namespace Repository
{
    public class WebBrowser
    {
        public BrowserName Name { get; set; }
        public int MajorVersion { get; set; }


        public enum BrowserName
        {
            InternetExplorer = 0,
            FireFox = 1,
            GoogleChrome = 2,
        }
    }
}