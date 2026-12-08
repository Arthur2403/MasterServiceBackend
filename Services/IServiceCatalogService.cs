using ExamBackend.DTOs;
using ExamBackend.Models;

namespace ExamBackend.Services;

public interface IServiceCatalogService
{
    Task<IReadOnlyList<Service>> GetServicesAsync(
        string? sortBy = null,
        string? sortDir = "asc",
        string? search = null,
        bool? onlyActive = null);

    Task<Service?> GetByIdAsync(int id);

    Task<Service> CreateAsync(CreateServiceDto dto);

    Task<bool> UpdateAsync(int id, UpdateServiceDto dto);

    Task<bool> DeleteAsync(int id);
}