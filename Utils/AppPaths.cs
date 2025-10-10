namespace SzyfrAfiniczny.Utils
{
    public class AppPaths
    {
        private static readonly string Base = AppContext.BaseDirectory;
        private static readonly string FilesFolder = Path.Combine(Base, "Files");

        public static string FriendMessageToDecode => GetFilePath("friend-message-to-decode.txt");
        public static string MyEncoded => GetFilePath("my-encoded.txt");
        public static string MyDecoded => GetFilePath("my-decoded.txt");

        private static string GetFilePath(string fileName)
        {
            if (!Directory.Exists(FilesFolder))
                throw new DirectoryNotFoundException($"Folder nie istnieje: {FilesFolder}");

            string path = Path.Combine(FilesFolder, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Plik nie istnieje: {path}");

            return path;
        }
    }
}
