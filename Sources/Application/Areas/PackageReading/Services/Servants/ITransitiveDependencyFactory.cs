using Mmu.Mldt.NuGetLicenceBuddy.Areas.PackageReading.Models;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.PackageReading.Services.Servants
{
    public interface ITransitiveDependencyFactory
    {
        Task<IReadOnlyCollection<TransitiveDependency>> CreateAsync(
            string netVersion,
            NugetIdentifier nugetIdentifier);
    }
}