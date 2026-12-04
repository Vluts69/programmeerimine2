using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class LocalFileClient : IFileClient
    {
        private readonly string _fileRoot;

        public LocalFileClient(string fileRoot)
        {
            _fileRoot = fileRoot;
        }

        public async Task Save(string file, string fileStore, Stream inputStream)
        {
            var folderPath = Path.Combine(_fileRoot, fileStore);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var filePath = Path.Combine(folderPath, file);
            using var stream = new FileStream(filePath, FileMode.Create);

            await inputStream.CopyToAsync(stream);
        }
    }
}
