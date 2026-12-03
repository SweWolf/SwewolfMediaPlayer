// IptvLists.cs: the channel lists in the IPTV menu (name and web address). The player starts with two public lists (iptv-org and Free-TV);
// the user can rename or remove them, add others (IPTV > List Manager) and bring the two back.
//
// Kept in %AppData%\SweWolfSoftware\SwewolfMediaPlayer\iptv-lists.json (the user would miss it). Only the lists are here: what is known about the
// channels (Favorites, Hidden Channels, the history of Check Channels) is kept by stream address, once for all lists.
//
// History:
//   2026-12-02  First version.

using System.Text.Json;

namespace SwewolfMediaPlayer
{
    internal sealed class IptvList
    {
        public string Name { get; set; } = "";
        public string Url { get; set; } = "";
    }

    internal static class IptvLists
    {
        public static List<IptvList> Defaults() => new()
        {
            new IptvList { Name = "iptv-org (All Channels)", Url = "https://iptv-org.github.io/iptv/index.m3u" },
            new IptvList { Name = "Free-TV", Url = "https://raw.githubusercontent.com/Free-TV/IPTV/master/playlist.m3u8" },
        };

        private static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SwewolfMediaPlayer", "iptv-lists.json");

        // The saved lists; the two public ones when nothing is saved yet (or the file cannot be read).
        public static List<IptvList> Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var lists = JsonSerializer.Deserialize<List<IptvList>>(File.ReadAllText(FilePath));
                    if (lists != null)
                    {
                        lists.RemoveAll(l => string.IsNullOrWhiteSpace(l.Name) || string.IsNullOrWhiteSpace(l.Url));
                        return lists;   // may be empty: the user removed all of them
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // Unreadable file: start with the public lists.
            }
            return Defaults();
        }

        public static void Save(List<IptvList> lists)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(lists, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Not being able to save the lists is not worth a message; they are as before the next time.
            }
        }

        // True for an address the player can open as a list: a web address (http or https).
        public static bool IsWebAddress(string text) =>
            Uri.TryCreate(text, UriKind.Absolute, out Uri? uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
