using DomainDB.Commands;
using FrameworkDB.Data;

namespace FrameworkDB.Commands;

public class UpdateSmartPhoneCommandHandler
{
    private readonly MacayaDbContext _context;

    public UpdateSmartPhoneCommandHandler(MacayaDbContext context)
    {
        _context = context;
    }

    public async Task<int> HandleAsync(UpdateSmartPhoneCommand command)
    {
        var smartPhone = await _context.SmartPhones.FindAsync(command.Id);
        
        if (smartPhone == null)
            throw new Exception("SmartPhone not found");

        smartPhone.Brand = command.Brand;
        smartPhone.Model = command.Model;
        smartPhone.Color = command.Color;
        smartPhone.Rom = command.Rom;
        smartPhone.Ram = command.Ram;

        await _context.SaveChangesAsync();
        
        return smartPhone.Id;
    }
}
