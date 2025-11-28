using System.Text;

namespace PlaylistYouTubeExtractor.Services
{
    public static class CsvExporter
    {
        public static void WriteUrls(string path, List<string> urls)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
            using var sw = new StreamWriter(fs, new UTF8Encoding(false));
            sw.WriteLine("URLs");
            foreach (var url in urls)
            {
                sw.WriteLine(url);
            }
        }
    }
}

