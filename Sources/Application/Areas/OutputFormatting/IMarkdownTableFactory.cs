using Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Models;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.OutputFormatting
{
    public interface IMarkdownTableFactory
    {
        string CreateTable(IReadOnlyCollection<NugetLicence> licences);
    }
}