using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.Options.Models;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.Orchestration.Services
{
    public interface IOrchestrator
    {
        Task OrchestrateAsync(
            ToolOptions options);
    }
}