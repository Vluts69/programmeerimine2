using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public interface IFileClient
    {
        Task Save(string file, string fileStore, Stream inputStream);

        // Delete()
        // Get()
        // List()
    }
}
