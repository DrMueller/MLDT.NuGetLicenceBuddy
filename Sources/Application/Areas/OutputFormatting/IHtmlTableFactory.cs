using Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Models;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.OutputFormatting
{
    public interface IHtmlTableFactory
    {
        string CreateTable(IReadOnlyCollection<NugetLicence> licences);
    }
}