using Mmu.Mldt.NuGetLicenceBuddy.Areas.OutputReading.Models;

namespace Mmu.Mldt.NuGetLicenceBuddy.Areas.OutputReading.Services
{
    public interface IAssemblyInfoReader
    {
        Task<IReadOnlyCollection<AssemblyInfo>> ReadAllAsync(string outputPath);
    }
}