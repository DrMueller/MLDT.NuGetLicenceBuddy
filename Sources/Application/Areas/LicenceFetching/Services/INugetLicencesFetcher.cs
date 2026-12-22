using Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Models;
using Mmu.Mldt.NuGetLicenceBuddy.Areas.PackageReading.Models;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Services
{
    public interface INugetLicencesFetcher
    {
        Task<IReadOnlyCollection<NugetLicence>> FetchAsync(IReadOnlyCollection<NugetPackage> packages);
    }
}