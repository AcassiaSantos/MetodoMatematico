using Microsoft.AspNetCore.WebUtilities;
using System.Text.RegularExpressions;

namespace MetodoMatematico.API.Services
{
    /// <summary>
    /// Valida links externos de videoaulas: YouTube ou arquivo de vídeo em HTTPS.
    /// </summary>
    public static partial class VideoUrlValidador
    {
        private const int TamanhoMaximo = 500;

        private static readonly string[] HostsYouTube =
        {
            "youtube.com", "www.youtube.com", "m.youtube.com", "music.youtube.com",
            "youtube-nocookie.com", "www.youtube-nocookie.com", "youtu.be"
        };

        private static readonly string[] ExtensoesVideo =
        {
            ".mp4", ".m4v", ".webm", ".ogv"
        };

        [GeneratedRegex("^[A-Za-z0-9_-]{11}\\z")]
        private static partial Regex IdYouTube();

        /// <summary>Devolve o endereço padronizado ou lança ArgumentException.</summary>
        public static string Normalizar(string url)
        {
            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
                uri.Scheme != Uri.UriSchemeHttps)
                throw new ArgumentException(
                    "Informe um link completo, começando com https://.");

            var host = uri.IdnHost.ToLowerInvariant();

            // Sem credenciais, portas alternativas, IPs ou nomes de rede interna.
            if (uri.UserInfo.Length > 0 ||
                !uri.IsDefaultPort ||
                uri.HostNameType != UriHostNameType.Dns ||
                !host.Contains('.') ||
                host.EndsWith('.') ||
                host.EndsWith(".localhost") ||
                host.EndsWith(".local") ||
                host.EndsWith(".internal"))
                throw new ArgumentException("Este endereço não é permitido.");

            if (HostsYouTube.Contains(host))
            {
                var id = ExtrairIdYouTube(uri, host);

                if (id == null || !IdYouTube().IsMatch(id))
                    throw new ArgumentException(
                        "O link do YouTube precisa ser de um vídeo, e não de um canal ou playlist.");

                return $"https://www.youtube.com/watch?v={id}";
            }

            var extensao = Path.GetExtension(uri.AbsolutePath).ToLowerInvariant();

            if (!ExtensoesVideo.Contains(extensao))
                throw new ArgumentException(
                    "Use um link do YouTube ou um link direto para um vídeo MP4, M4V, WEBM ou OGV.");

            var endereco = uri.GetComponents(
                UriComponents.SchemeAndServer | UriComponents.PathAndQuery,
                UriFormat.UriEscaped);

            if (endereco.Length > TamanhoMaximo)
                throw new ArgumentException(
                    $"O link deve ter no máximo {TamanhoMaximo} caracteres.");

            return endereco;
        }

        private static string? ExtrairIdYouTube(Uri uri, string host)
        {
            var partes = uri.AbsolutePath.Split(
                '/', StringSplitOptions.RemoveEmptyEntries);

            if (host == "youtu.be")
                return partes.FirstOrDefault();

            if (partes is ["watch"])
                return QueryHelpers.ParseQuery(uri.Query)
                    .TryGetValue("v", out var v) ? v.ToString() : null;

            return partes is ["embed" or "shorts" or "live", var id, ..] ? id : null;
        }
    }
}
