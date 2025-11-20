using DomainDB.Commands;
using DomainDB.Models;
using FrameworkDB.Data;

namespace FrameworkDB.Commands;

public class CreateSmartPhoneCommandHandler
{
    private readonly MacayaDbContext _context;

    public CreateSmartPhoneCommandHandler(MacayaDbContext context)
    {
        _context = context;
    }

    public async Task<int> HandleAsync(CreateSmartPhoneCommand command)
    {
        var smartPhone = new SmartPhone
        {
            Brand = command.Brand,
            Model = command.Model,
            Color = command.Color,
            Rom = command.Rom,
            Ram = command.Ram
        };

        _context.SmartPhones.Add(smartPhone);
        await _context.SaveChangesAsync();

        return smartPhone.Id;
    }
}
