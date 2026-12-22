using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.LanguageExtensions.Types.Maybes;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.Options.Models;

namespace Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.Options.Services
{
    public interface IOptionsFactory
    {
        Maybe<ToolOptions> TryCreating(string[] args);
    }
}