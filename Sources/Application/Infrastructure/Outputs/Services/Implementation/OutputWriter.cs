using System.IO.Abstractions;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.Logging.Services;

namespace Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.Outputs.Services.Implementation
{
    public class OutputWriter(
        ILoggingService logger,
        IFileSystem fileSystem) : IOutputWriter
    {
        public async Task WriteToFileAsync(string text)
        {
            var outputPath = Environment.CurrentDirectory;
            var outputFilePath = fileSystem.Path.Combine(outputPath, "licences.txt");
            logger.LogDebug($"Writing output to {outputFilePath}..");
            await fileSystem.File.WriteAllTextAsync(outputFilePath, text);
        }
    }
}