using WebArgel_v9.Interfaces;

namespace WebArgel_v9.Services
{
    public class FileSaveNetworkService : IFileSaveNetworkService
    {
        public void SaveFile(byte[] content, string fileName)
        {
            var basePath = @"\\10.10.20.5\FTP_ARGEL\COMMANDES";
            var archive = @"\\10.10.20.5\FTP_ARGEL\Archive_Commande";
            Directory.CreateDirectory(basePath);
            Directory.CreateDirectory(archive);
            var commandes = Path.Combine(basePath,fileName);
            var archivePath = Path.Combine(archive, fileName);

            System.IO.File.WriteAllBytes(commandes, content);
            System.IO.File.WriteAllBytes(archivePath, content);
        }
    }
}
