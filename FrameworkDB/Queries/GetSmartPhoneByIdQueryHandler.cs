using DomainDB.Queries;
using FrameworkDB.Data;
using FrameworkDB.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FrameworkDB.Queries;

public class GetSmartPhoneByIdQueryHandler
{
    private readonly MacayaDbContext _context;

    public GetSmartPhoneByIdQueryHandler(MacayaDbContext context)
    {
        _context = context;
    }

    public async Task<SmartPhoneDto?> HandleAsync(GetSmartPhoneByIdQuery query)
    {
        return await _context.SmartPhones
            .Where(s => s.Id == query.Id)
            .Select(s => new SmartPhoneDto
            {
                Id = s.Id,
                Brand = s.Brand,
                Model = s.Model,
                Color = s.Color,
                Rom = s.Rom,
                Ram = s.Ram
            })
            .FirstOrDefaultAsync();
    }
}
