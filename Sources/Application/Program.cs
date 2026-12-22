using JetBrains.Annotations;
using Mmu.Mldt.NuGetLicenceBuddy.Areas.Orchestration.Services;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.DependencyInjection;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.LanguageExtensions.Types.Maybes;
using Mmu.Mldt.NuGetLicenceBuddy.Infrastructure.Options.Services;

namespace Mmu.Mldt.NuGetLicenceBuddy
{
    [PublicAPI]
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var container = ContainerFactory.Create();

            var optionsFactory = container.GetInstance<IOptionsFactory>();
            await optionsFactory
                .TryCreating(args)
                .WhenSomeAsync(async opt =>
                {
                    var orchestrator = container.GetInstance<IOrchestrator>();
                    await orchestrator.OrchestrateAsync(opt);
                });
        }
    }
}