using Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Models;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.LanguageExtensions.Types.Maybes;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.LicenceFetching.Services.Servants
{
    public interface ILicenceFileReader
    {
        Task<Maybe<Licence>> TryReadingAsync(string licenceUrl);
    }
}