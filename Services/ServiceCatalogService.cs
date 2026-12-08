using ExamBackend.Data;
using ExamBackend.DTOs;
using ExamBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamBackend.Services;

public class ServiceCatalogService : IServiceCatalogService
{
    private readonly AppDbContext _context;

    public ServiceCatalogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Service>> GetServicesAsync(
        string? sortBy = null,
        string? sortDir = "asc",
        string? search = null,
        bool? onlyActive = null)
    {
        IQueryable<Service> query = _context.Services.AsNoTracking();

        if (onlyActive.HasValue)
        {
            query = query.Where(s => s.IsActive == onlyActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim();
            query = query.Where(s =>
                s.Title.Contains(term) ||
                (s.Description != null && s.Description.Contains(term)));
        }

        bool descending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy?.Trim().ToLowerInvariant() switch
        {
            "price" or "baseprice" => descending
                ? query.OrderByDescending(s => s.BasePrice).ThenBy(s => s.Id)
                : query.OrderBy(s => s.BasePrice).ThenBy(s => s.Id),
            "title" => descending
                ? query.OrderByDescending(s => s.Title).ThenBy(s => s.Id)
                : query.OrderBy(s => s.Title).ThenBy(s => s.Id),
            "active" or "isactive" => descending
                ? query.OrderByDescending(s => s.IsActive).ThenBy(s => s.Id)
                : query.OrderBy(s => s.IsActive).ThenBy(s => s.Id),
            _ => descending
                ? query.OrderByDescending(s => s.Id)
                : query.OrderBy(s => s.Id)
        };

        return await query.ToListAsync();
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        return await _context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Service> CreateAsync(CreateServiceDto dto)
    {
        var service = new Service
        {
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            BasePrice = dto.BasePrice,
            IsActive = dto.IsActive
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        return service;
    }

    public async Task<bool> UpdateAsync(int id, UpdateServiceDto dto)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service is null)
        {
            return false;
        }

        service.Title = dto.Title.Trim();
        service.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        service.BasePrice = dto.BasePrice;
        service.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service is null)
        {
            return false;
        }

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();
        return true;
    }
}