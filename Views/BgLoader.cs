using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace visual2_1125170080.Views
{
    public static class BgLoader
    {
        private const string MovingMoney = "movingmoney.local";

        public static void LoadVideo(WebView2 webViewSection)
        {
            string vFolder = GetVideoFolder();

            webViewSection.CoreWebView2.SetVirtualHostNameToFolderMapping(
                MovingMoney,
                vFolder,
                CoreWebView2HostResourceAccessKind.Allow
                );

            string htmlContent = $@"
                <html>
                    <body style='margin:0; padding:0; overflow:hidden; background:#000;'>
                        <video autoplay loop muted playsinline style='width:100vw; height:100vh; object-fit:cover;'>
                            <source src='https://{MovingMoney}/ambativasi.mp4' type='video/mp4'>
                        </video>
                    </body>
                </html>";

            // Tulis HTML ke folder yang sama dengan video lalu buka lewat virtual host,
            // supaya halaman dan video berada di origin yang sama (NavigateToString berasal dari about:blank).
            System.IO.File.WriteAllText(System.IO.Path.Combine(vFolder, "bg.html"), htmlContent);
            webViewSection.CoreWebView2.Navigate($"https://{MovingMoney}/bg.html");
        }

        private static string GetVideoFolder()
        {
            // Utamakan folder Media di output (bin), fallback ke folder project saat dijalankan dari Visual Studio.
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string outputFolder = System.IO.Path.Combine(baseDir, "Media", "video");
            if (System.IO.Directory.Exists(outputFolder))
                return outputFolder;

            int binIndex = baseDir.IndexOf("bin", StringComparison.OrdinalIgnoreCase);
            string projectDir = binIndex > 0 ? baseDir.Substring(0, binIndex) : baseDir;
            return System.IO.Path.Combine(projectDir, "Media", "video");
        }
    }
}
