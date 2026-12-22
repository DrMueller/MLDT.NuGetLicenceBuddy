using Mmu.Mldt.NuGetLicenceBuddy.Areas.PackageReading.Models;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.LanguageExtensions.Types.Maybes;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.PackageReading.Services
{
    public interface IPackageReader
    {
        Task<Maybe<NugetPackages>> TryReadingAsync(
            string sourcePath,
            bool includeTransitiveDependencies,
            string? excludePackagesFilterOption);
    }
}