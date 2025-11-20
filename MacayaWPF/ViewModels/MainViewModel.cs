using DomainDB.Commands;
using DomainDB.Queries;
using FrameworkDB.Commands;
using FrameworkDB.DTOs;
using FrameworkDB.Queries;
using MacayaWPF.Commands;
using MacayaWPF.Stores;
using System.Collections.ObjectModel;
using System.Windows;

namespace MacayaWPF.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly SmartPhoneStore _store;
    private readonly CreateSmartPhoneCommandHandler _createHandler;
    private readonly UpdateSmartPhoneCommandHandler _updateHandler;
    private readonly DeleteSmartPhoneCommandHandler _deleteHandler;
    private readonly GetAllSmartPhonesQueryHandler _getAllHandler;

    private string _brand = string.Empty;
    private string _model = string.Empty;
    private string _color = string.Empty;
    private string _rom = string.Empty;
    private string _ram = string.Empty;
    private SmartPhoneDto? _selectedPhone;
    private bool _isEditMode;

    public MainViewModel(
        SmartPhoneStore store,
        CreateSmartPhoneCommandHandler createHandler,
        UpdateSmartPhoneCommandHandler updateHandler,
        DeleteSmartPhoneCommandHandler deleteHandler,
        GetAllSmartPhonesQueryHandler getAllHandler)
    {
        _store = store;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _getAllHandler = getAllHandler;

        SmartPhones = new ObservableCollection<SmartPhoneDto>(_store.SmartPhones);

        AddCommand = new AsyncRelayCommand(async _ => await AddAsync(), _ => !IsEditMode);
        UpdateCommand = new AsyncRelayCommand(async _ => await UpdateAsync(), _ => IsEditMode);
        DeleteCommand = new AsyncRelayCommand(async _ => await DeleteAsync(), _ => IsEditMode);
        ClearCommand = new RelayCommand(_ => Clear());

        _store.SmartPhonesLoaded += OnSmartPhonesLoaded;
        _store.SmartPhoneAdded += OnSmartPhoneAdded;
        _store.SmartPhoneUpdated += OnSmartPhoneUpdated;
        _store.SmartPhoneDeleted += OnSmartPhoneDeleted;

        _ = LoadSmartPhonesAsync();
    }

    public ObservableCollection<SmartPhoneDto> SmartPhones { get; }

    public string Brand
    {
        get => _brand;
        set => SetProperty(ref _brand, value);
    }

    public string Model
    {
        get => _model;
        set => SetProperty(ref _model, value);
    }

    public string Color
    {
        get => _color;
        set => SetProperty(ref _color, value);
    }

    public string Rom
    {
        get => _rom;
        set => SetProperty(ref _rom, value);
    }

    public string Ram
    {
        get => _ram;
        set => SetProperty(ref _ram, value);
    }

    public SmartPhoneDto? SelectedPhone
    {
        get => _selectedPhone;
        set
        {
            SetProperty(ref _selectedPhone, value);
            if (value != null)
            {
                Brand = value.Brand;
                Model = value.Model;
                Color = value.Color;
                Rom = value.Rom.ToString();
                Ram = value.Ram.ToString();
                IsEditMode = true;
            }
        }
    }

    public bool IsEditMode
    {
        get => _isEditMode;
        set => SetProperty(ref _isEditMode, value);
    }

    public AsyncRelayCommand AddCommand { get; }
    public AsyncRelayCommand UpdateCommand { get; }
    public AsyncRelayCommand DeleteCommand { get; }
    public RelayCommand ClearCommand { get; }

    private async Task LoadSmartPhonesAsync()
    {
        try
        {
            var phones = await _getAllHandler.HandleAsync(new GetAllSmartPhonesQuery());
            _store.Load(phones);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task AddAsync()
    {
        if (!ValidateInput())
            return;

        try
        {
            var command = new CreateSmartPhoneCommand
            {
                Brand = Brand,
                Model = Model,
                Color = Color,
                Rom = int.Parse(Rom),
                Ram = int.Parse(Ram)
            };

            var id = await _createHandler.HandleAsync(command);

            var newPhone = new SmartPhoneDto
            {
                Id = id,
                Brand = Brand,
                Model = Model,
                Color = Color,
                Rom = int.Parse(Rom),
                Ram = int.Parse(Ram)
            };

            _store.Add(newPhone);
            Clear();
            MessageBox.Show("SmartPhone added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding smartphone: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task UpdateAsync()
    {
        if (SelectedPhone == null || !ValidateInput())
            return;

        try
        {
            var command = new UpdateSmartPhoneCommand
            {
                Id = SelectedPhone.Id,
                Brand = Brand,
                Model = Model,
                Color = Color,
                Rom = int.Parse(Rom),
                Ram = int.Parse(Ram)
            };

            await _updateHandler.HandleAsync(command);

            var updatedPhone = new SmartPhoneDto
            {
                Id = SelectedPhone.Id,
                Brand = Brand,
                Model = Model,
                Color = Color,
                Rom = int.Parse(Rom),
                Ram = int.Parse(Ram)
            };

            _store.Update(updatedPhone);
            Clear();
            MessageBox.Show("SmartPhone updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating smartphone: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedPhone == null)
            return;

        var result = MessageBox.Show(
            $"Are you sure you want to delete {SelectedPhone.Brand} {SelectedPhone.Model}?",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            var command = new DeleteSmartPhoneCommand { Id = SelectedPhone.Id };
            await _deleteHandler.HandleAsync(command);

            _store.Delete(SelectedPhone.Id);
            Clear();
            MessageBox.Show("SmartPhone deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error deleting smartphone: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Clear()
    {
        Brand = string.Empty;
        Model = string.Empty;
        Color = string.Empty;
        Rom = string.Empty;
        Ram = string.Empty;
        SelectedPhone = null;
        IsEditMode = false;
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(Brand) || string.IsNullOrWhiteSpace(Model) ||
            string.IsNullOrWhiteSpace(Color) || string.IsNullOrWhiteSpace(Rom) ||
            string.IsNullOrWhiteSpace(Ram))
        {
            MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!int.TryParse(Rom, out _) || !int.TryParse(Ram, out _))
        {
            MessageBox.Show("ROM and RAM must be valid numbers.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void OnSmartPhonesLoaded()
    {
        SmartPhones.Clear();
        foreach (var phone in _store.SmartPhones)
        {
            SmartPhones.Add(phone);
        }
    }

    private void OnSmartPhoneAdded(SmartPhoneDto phone)
    {
        SmartPhones.Add(phone);
    }

    private void OnSmartPhoneUpdated(SmartPhoneDto phone)
    {
        var existing = SmartPhones.FirstOrDefault(s => s.Id == phone.Id);
        if (existing != null)
        {
            var index = SmartPhones.IndexOf(existing);
            SmartPhones[index] = phone;
        }
    }

    private void OnSmartPhoneDeleted(int id)
    {
        var phone = SmartPhones.FirstOrDefault(s => s.Id == id);
        if (phone != null)
        {
            SmartPhones.Remove(phone);
        }
    }
}
