using FrameworkDB.DTOs;
using System.Collections.ObjectModel;

namespace MacayaWPF.Stores;

public class SmartPhoneStore
{
    private readonly ObservableCollection<SmartPhoneDto> _smartPhones = new();

    public IEnumerable<SmartPhoneDto> SmartPhones => _smartPhones;

    public event Action? SmartPhonesLoaded;
    public event Action<SmartPhoneDto>? SmartPhoneAdded;
    public event Action<SmartPhoneDto>? SmartPhoneUpdated;
    public event Action<int>? SmartPhoneDeleted;

    public void Load(IEnumerable<SmartPhoneDto> smartPhones)
    {
        _smartPhones.Clear();
        foreach (var phone in smartPhones)
        {
            _smartPhones.Add(phone);
        }
        SmartPhonesLoaded?.Invoke();
    }

    public void Add(SmartPhoneDto smartPhone)
    {
        _smartPhones.Add(smartPhone);
        SmartPhoneAdded?.Invoke(smartPhone);
    }

    public void Update(SmartPhoneDto smartPhone)
    {
        var existing = _smartPhones.FirstOrDefault(s => s.Id == smartPhone.Id);
        if (existing != null)
        {
            var index = _smartPhones.IndexOf(existing);
            _smartPhones[index] = smartPhone;
            SmartPhoneUpdated?.Invoke(smartPhone);
        }
    }

    public void Delete(int id)
    {
        var smartPhone = _smartPhones.FirstOrDefault(s => s.Id == id);
        if (smartPhone != null)
        {
            _smartPhones.Remove(smartPhone);
            SmartPhoneDeleted?.Invoke(id);
        }
    }
}
