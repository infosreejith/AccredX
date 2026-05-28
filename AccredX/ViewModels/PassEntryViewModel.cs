using System.Diagnostics;
using System.Windows.Input;
using AccredX.Domain.Data;
using AccredX.Domain.Services;

namespace AccredX.ViewModels;

public class PassEntryViewModel : BaseViewModel
{
    readonly IPassService _passService;

    // ── Dropdown source lists ─────────────────────────────────────────────

    public List<string> Organisations { get; } =
    [
        "UAE Football Association",
        "Abu Dhabi Sports Council",
        "Dubai Sports Council",
        "FIFA",
        "Asian Football Confederation",
        "Emirates Football Association",
        "Al Ain FC",
        "Al Ahli SC",
        "Shabab Al Ahli Dubai",
        "Al Wasl FC",
        "Sky Sports",
        "BBC Sport",
        "Al Arabiya",
        "Al Jazeera Sport",
        "Reuters",
        "AFP",
        "AP",
        "Getty Images",
        "Other"
    ];

    public List<string> Categories { get; } =
    [
        "Press",
        "Broadcast",
        "Photographer",
        "Official",
        "VIP",
        "Team Staff",
        "Security",
        "Medical",
        "Technical",
        "Host Broadcaster",
        "Volunteer",
        "Other"
    ];

    public List<string> Professions { get; } =
    [
        "Journalist",
        "Reporter",
        "Correspondent",
        "Photographer",
        "Cameraman",
        "Videographer",
        "Editor",
        "Producer",
        "Commentator",
        "Analyst",
        "Coach",
        "Team Official",
        "Doctor",
        "Physiotherapist",
        "Security Officer",
        "Administrator",
        "Volunteer",
        "Other"
    ];

    public List<string> Nationalities { get; } =
    [
        "Afghan", "Albanian", "Algerian", "Argentinian", "Australian",
        "Austrian", "Bahraini", "Bangladeshi", "Belgian", "Brazilian",
        "British", "Canadian", "Chinese", "Colombian", "Croatian",
        "Czech", "Danish", "Dutch", "Egyptian", "Emirati",
        "Ethiopian", "Finnish", "French", "German", "Ghanaian",
        "Greek", "Indian", "Indonesian", "Iranian", "Iraqi",
        "Irish", "Italian", "Japanese", "Jordanian", "Kenyan",
        "Korean", "Kuwaiti", "Lebanese", "Malaysian", "Moroccan",
        "Mexican", "Nigerian", "Norwegian", "Omani", "Pakistani",
        "Palestinian", "Polish", "Portuguese", "Qatari", "Romanian",
        "Russian", "Saudi Arabian", "Senegalese", "Serbian", "South African",
        "Spanish", "Swedish", "Swiss", "Syrian", "Thai",
        "Tunisian", "Turkish", "Ukrainian", "American", "Yemeni",
        "Other"
    ];

    public List<string> AttachmentTypes { get; } =
    [
        "Passport Photo",
        "ID Card (Front)",
        "ID Card (Back)",
        "Passport (Photo Page)",
        "Emirates ID",
        "Visa Copy",
        "Press Card",
        "Letter of Authorization",
        "Medical Certificate",
        "Other"
    ];

    // ── Personal Information ──────────────────────────────────────────────

    string? _organisation;
    public string? Organisation { get => _organisation; set => SetProperty(ref _organisation, value); }

    string? _category;
    public string? Category { get => _category; set => SetProperty(ref _category, value); }

    string _firstName = string.Empty;
    public string FirstName { get => _firstName; set => SetProperty(ref _firstName, value); }

    string _lastName = string.Empty;
    public string LastName { get => _lastName; set => SetProperty(ref _lastName, value); }

    string? _profession;
    public string? Profession { get => _profession; set => SetProperty(ref _profession, value); }

    string? _popularName;
    public string? PopularName { get => _popularName; set => SetProperty(ref _popularName, value); }

    string? _phoneNo;
    public string? PhoneNo { get => _phoneNo; set => SetProperty(ref _phoneNo, value); }

    string? _email;
    public string? Email { get => _email; set => SetProperty(ref _email, value); }

    // ── Identification ────────────────────────────────────────────────────

    string? _passportNo;
    public string? PassportNo { get => _passportNo; set => SetProperty(ref _passportNo, value); }

    DateTime? _dateOfBirth;
    public DateTime? DateOfBirth { get => _dateOfBirth; set => SetProperty(ref _dateOfBirth, value); }

    string? _emiratesId;
    public string? EmiratesId { get => _emiratesId; set => SetProperty(ref _emiratesId, value); }

    string? _nationality;
    public string? Nationality { get => _nationality; set => SetProperty(ref _nationality, value); }

    string? _nameArabic;
    public string? NameArabic { get => _nameArabic; set => SetProperty(ref _nameArabic, value); }

    string? _uaepId;
    public string? UaepId { get => _uaepId; set => SetProperty(ref _uaepId, value); }

    // ── Access Zones ──────────────────────────────────────────────────────

    bool _zone1;  public bool Zone1  { get => _zone1;  set => SetProperty(ref _zone1,  value); }
    bool _zone2;  public bool Zone2  { get => _zone2;  set => SetProperty(ref _zone2,  value); }
    bool _zone3;  public bool Zone3  { get => _zone3;  set => SetProperty(ref _zone3,  value); }
    bool _zone4;  public bool Zone4  { get => _zone4;  set => SetProperty(ref _zone4,  value); }
    bool _zone5;  public bool Zone5  { get => _zone5;  set => SetProperty(ref _zone5,  value); }
    bool _zone6;  public bool Zone6  { get => _zone6;  set => SetProperty(ref _zone6,  value); }
    bool _zone7;  public bool Zone7  { get => _zone7;  set => SetProperty(ref _zone7,  value); }
    bool _zone8;  public bool Zone8  { get => _zone8;  set => SetProperty(ref _zone8,  value); }
    bool _zone9;  public bool Zone9  { get => _zone9;  set => SetProperty(ref _zone9,  value); }
    bool _zoneStar; public bool ZoneStar { get => _zoneStar; set => SetProperty(ref _zoneStar, value); }
    bool _zoneBibs; public bool ZoneBibs { get => _zoneBibs; set => SetProperty(ref _zoneBibs, value); }

    // ── Remarks ───────────────────────────────────────────────────────────

    string? _remarks;
    public string? Remarks { get => _remarks; set => SetProperty(ref _remarks, value); }

    // ── Attachment ────────────────────────────────────────────────────────

    string? _attachmentType;
    public string? AttachmentType { get => _attachmentType; set => SetProperty(ref _attachmentType, value); }

    string? _selectedFileName;
    public string? SelectedFileName { get => _selectedFileName; set => SetProperty(ref _selectedFileName, value); }

    // ── Status ────────────────────────────────────────────────────────────

    bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set { if (SetProperty(ref _isLoading, value)) OnPropertyChanged(nameof(IsNotLoading)); }
    }
    public bool IsNotLoading => !_isLoading;

    string? _statusMessage;
    public string? StatusMessage
    {
        get => _statusMessage;
        set { if (SetProperty(ref _statusMessage, value)) OnPropertyChanged(nameof(IsError)); }
    }

    bool _isSuccess;
    public bool IsSuccess
    {
        get => _isSuccess;
        set { if (SetProperty(ref _isSuccess, value)) OnPropertyChanged(nameof(IsError)); }
    }
    public bool IsError => !string.IsNullOrEmpty(_statusMessage) && !_isSuccess;

    // ── Commands ──────────────────────────────────────────────────────────

    public ICommand SaveDraftCommand  { get; }
    public ICommand SubmitCommand     { get; }
    public ICommand AddAttachmentCommand { get; }

    // ── Constructor ───────────────────────────────────────────────────────

    public PassEntryViewModel(IPassService passService)
    {
        _passService = passService;

        SaveDraftCommand = new Command(
            execute:    async () => await SaveAsync(submitAfter: false),
            canExecute: ()    => !_isLoading);

        SubmitCommand = new Command(
            execute:    async () => await SaveAsync(submitAfter: true),
            canExecute: ()    => !_isLoading);

        AddAttachmentCommand = new Command(async () => await PickFileAsync());
    }

    // ── Operations ────────────────────────────────────────────────────────

    async Task SaveAsync(bool submitAfter)
    {
        StatusMessage = null;
        IsSuccess     = false;

        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
        {
            StatusMessage = "First Name and Last Name are required.";
            return;
        }

        IsLoading = true;
        ((Command)SaveDraftCommand).ChangeCanExecute();
        ((Command)SubmitCommand).ChangeCanExecute();

        try
        {
            var token = await SecureStorage.GetAsync("AuthToken") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(token))
            {
                StatusMessage = "Session expired. Please log in again.";
                return;
            }

            var request = BuildRequest();

            var result = submitAfter
                ? await _passService.SubmitAsync(token, request)
                : await _passService.CreateDraftAsync(token, request);

            if (result.Success)
            {
                IsSuccess = true;
                StatusMessage = submitAfter
                    ? $"Application #{result.Id} submitted for approval."
                    : $"Application #{result.Id} saved as draft.";
            }
            else
            {
                StatusMessage = result.ErrorMessage ?? "Operation failed. Please try again.";
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[PassEntryViewModel] Error: {ex}");
            StatusMessage = "An unexpected error occurred. Please try again.";
        }
        finally
        {
            IsLoading = false;
            ((Command)SaveDraftCommand).ChangeCanExecute();
            ((Command)SubmitCommand).ChangeCanExecute();
        }
    }

    CreatePassRequest BuildRequest() => new(
        FirstName:    FirstName.Trim(),
        LastName:     LastName.Trim(),
        PopularName:  PopularName?.Trim(),
        Organisation: Organisation,
        Category:     Category,
        Profession:   Profession,
        PhoneNo:      PhoneNo?.Trim(),
        Email:        Email?.Trim(),
        PassportNo:   PassportNo?.Trim(),
        DateOfBirth:  DateOfBirth,
        EmiratesId:   EmiratesId?.Trim(),
        Nationality:  Nationality,
        NameArabic:   NameArabic?.Trim(),
        UaepId:       UaepId?.Trim(),
        AccessZones:  BuildZoneString(),
        Remarks:      Remarks?.Trim()
    );

    string? BuildZoneString()
    {
        var zones = new List<string>();
        if (Zone1)  zones.Add("1");
        if (Zone2)  zones.Add("2");
        if (Zone3)  zones.Add("3");
        if (Zone4)  zones.Add("4");
        if (Zone5)  zones.Add("5");
        if (Zone6)  zones.Add("6");
        if (Zone7)  zones.Add("7");
        if (Zone8)  zones.Add("8");
        if (Zone9)  zones.Add("9");
        if (ZoneStar) zones.Add("*");
        if (ZoneBibs) zones.Add("Bibs");
        return zones.Count > 0 ? string.Join(",", zones) : null;
    }

    async Task PickFileAsync()
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle    = "Select Attachment",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.iOS,     new[] { "public.image", "public.pdf" } },
                    { DevicePlatform.Android, new[] { "image/*", "application/pdf" } }
                })
            });

            if (result is not null)
                SelectedFileName = result.FileName;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[PassEntryViewModel] FilePicker error: {ex.Message}");
        }
    }
}
