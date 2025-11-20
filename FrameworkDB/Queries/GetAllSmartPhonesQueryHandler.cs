using DomainDB.Queries;
using FrameworkDB.Data;
using FrameworkDB.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FrameworkDB.Queries;

public class GetAllSmartPhonesQueryHandler
{
    private readonly MacayaDbContext _context;

    public GetAllSmartPhonesQueryHandler(MacayaDbContext context)
    {
        _context = context;
    }

    public async Task<List<SmartPhoneDto>> HandleAsync(GetAllSmartPhonesQuery query)
    {
        return await _context.SmartPhones
            .Select(s => new SmartPhoneDto
            {
                Id = s.Id,
                Brand = s.Brand,
                Model = s.Model,
                Color = s.Color,
                Rom = s.Rom,
                Ram = s.Ram
            })
            .ToListAsync();
    }
}
