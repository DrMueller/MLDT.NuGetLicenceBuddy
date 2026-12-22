using Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Models;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.AllowedLicences.Services
{
    public interface IAllowedLicencesChecker
    {
        void CheckLicences(
            IReadOnlyCollection<NugetLicence> licences,
            string allowedLicences);
    }
}