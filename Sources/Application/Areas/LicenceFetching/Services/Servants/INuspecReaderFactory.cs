using Mmu.Mldt.NuGetLicenceBuddy.Areas.PackageReading.Models;
using NuGet.Packaging;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Services.Servants
{
    public interface INuspecReaderFactory
    {
        Task<IReadOnlyCollection<(NugetPackage Package, NuspecReader Reader)>> CreateAllAsync(IReadOnlyCollection<NugetPackage> packages);
    }
}