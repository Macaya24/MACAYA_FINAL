using DomainDB.Commands;
using FrameworkDB.Data;

namespace FrameworkDB.Commands;

public class DeleteSmartPhoneCommandHandler
{
    private readonly MacayaDbContext _context;

    public DeleteSmartPhoneCommandHandler(MacayaDbContext context)
    {
        _context = context;
    }

    public async Task HandleAsync(DeleteSmartPhoneCommand command)
    {
        var smartPhone = await _context.SmartPhones.FindAsync(command.Id);
        
        if (smartPhone == null)
            throw new Exception("SmartPhone not found");

        _context.SmartPhones.Remove(smartPhone);
        await _context.SaveChangesAsync();
    }
}
