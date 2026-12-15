using System.Net;

namespace Haversack.DocsSite;

internal static class PreviewServer
{
    private static readonly Dictionary<string, string> _contentTypes = new(StringComparer.Ordinal)
    {
        [".html"] = "text/html; charset=utf-8",
        [".js"] = "text/javascript; charset=utf-8",
        [".css"] = "text/css; charset=utf-8",
        [".json"] = "application/json; charset=utf-8",
        [".svg"] = "image/svg+xml",
        [".woff2"] = "font/woff2",
        [".ico"] = "image/x-icon",
    };

    public static async Task RunAsync(string root, int port)
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://localhost:{port}/");
        listener.Start();
        Console.WriteLine($"Serving http://localhost:{port}/, Ctrl+C to stop.");

        while (listener.IsListening)
        {
            HttpListenerContext context = await listener.GetContextAsync();
            string path = Path.GetFullPath(Path.Combine(root, Uri.UnescapeDataString(context.Request.Url!.AbsolutePath).TrimStart('/')));
            if (Directory.Exists(path))
                path = Path.Combine(path, "index.html");

            if (path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal) && File.Exists(path))
            {
                context.Response.ContentType = _contentTypes.GetValueOrDefault(Path.GetExtension(path), "application/octet-stream");
                await context.Response.OutputStream.WriteAsync(await File.ReadAllBytesAsync(path));
            }
            else
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            }

            context.Response.Close();
        }
    }
}
