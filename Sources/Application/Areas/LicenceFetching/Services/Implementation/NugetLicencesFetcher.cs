using System.IO.Abstractions;
using JetBrains.Annotations;
using Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Models;
using Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Services.Servants;
using Mmu.Mldt.NuGetLicenceBuddy.Areas.PackageReading.Models;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.LanguageExtensions.Types.Maybes;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.Logging.Services;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Services.Implementation
{
    [UsedImplicitly]
    public class NugetLicencesFetcher(
        ILicenceFileReader fileReader,
        ILoggingService logger,
        INuspecReaderFactory nuspecReaderFactory,
        IFileSystem fileSystem)
        : INugetLicencesFetcher
    {
        public async Task<IReadOnlyCollection<NugetLicence>> FetchAsync(IReadOnlyCollection<NugetPackage> packages)
        {
            var result = new List<NugetLicence>();
            var nuspecReaders = await nuspecReaderFactory.CreateAllAsync(packages);

            foreach (var nuspec in nuspecReaders)
            {
                var nuspecIdentity = nuspec.Reader.GetIdentity();
                var nuspecVersion = nuspec.Reader.GetVersion();
                var licenceUrl = nuspec.Reader.GetLicenseUrl() ?? string.Empty;
                logger.LogDebug($"Getting licence for package {nuspecIdentity.Id}..");

                var licence = await fileReader
                    .TryReadingAsync(licenceUrl)
                    .ReduceAsync(() => Licence.None);

                result.Add(new NugetLicence(
                    nuspecIdentity.Id,
                    nuspecVersion.ToFullString(),
                    licenceUrl,
                    fileSystem.Path.GetFileNameWithoutExtension(nuspec.Package.DllName),
                    licence));
            }

            return result
                .OrderBy(f => f.NugetIdentifier, StringComparer.InvariantCulture)
                .ToList();
        }
    }
}