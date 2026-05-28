using System;
using AccredX.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;
using AccredX.Views;

namespace AccredX.ViewModels;

// [QueryProperty(nameof(Status), "Status")]
// public class UserListViewModel : BaseViewModel
// {
//     public string Status { get; set; }
//     public string PageTitle => $"{Status} Users";

//     public ObservableCollection<UserModel> Users { get; set; }

//     public UserListViewModel()
//     {
//         Users = new ObservableCollection<UserModel>();
//     }

//     public void LoadUsers()
//     {
//         Users.Clear();

//         // Replace with API call
//         Users.Add(new UserModel
//         {
//             Name = "Arjun Kumar",
//             UserId = "EMP001",
//             Photo = "user.jpg",
//             Status = Status
//         });
//     }
// }

public class UserListViewModel : BaseViewModel
{
    public string Status { get; set; }

    public Color StatusBackgroundColor => Status switch
    {
        "Approved" => Color.FromArgb("#ECFDF5"), // green
        "Pending" => Color.FromArgb("#FEF3C7"), // amber
        "Rejected" => Color.FromArgb("#FEE2E2"), // red
        _ => Color.FromArgb("#E5E7EB")
    };

    public Color StatusTextColor => Status switch
    {
        "Approved" => Color.FromArgb("#065F46"),
        "Pending" => Color.FromArgb("#92400E"),
        "Rejected" => Color.FromArgb("#991B1B"),
        _ => Colors.Black
    };
    public ICommand UserSelectedCommand => new Command<UserModel>(async (user) =>
    {
        if (user == null)
            return;

        // Navigate to detail page
        await Shell.Current.GoToAsync(nameof(ProfileDetailPage),
            new Dictionary<string, object>
            {
            { "User", user }
            });

    });


    string searchText;
    public ObservableCollection<UserModel> Users { get; } =
        new ObservableCollection<UserModel>();
    public ICommand UserTappedCommand { get; }
    public UserListViewModel()
    {
        UserTappedCommand = new Command<UserModel>(async user =>
        {
            if (user == null)
                return;

            await Shell.Current.GoToAsync(
                "profile",
                new Dictionary<string, object>
                {
                { "User", user }
                });
        });

    }

    // Master list (unfiltered)
    List<UserModel> allUsers = new();

    public string SearchText
    {
        get => searchText;
        set
        {
            SetProperty(ref searchText, value);
            ApplySearch();
        }
    }

    public void LoadUsers()
    {
        allUsers.Clear();
        Users.Clear();

        allUsers.Add(new UserModel
        {
            FirstName = "Michael",
            LastName = "Johnson",
            Photo = "profile_placeholder.png",
            Status = "Approved",
            Designation = "Software Engineer",
            Position = "Backend Developer",
            Organisation = "TechNova Inc"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "Emily",
            LastName = "Clark",
            Photo = "profile_placeholder.png",
            Status = "Pending",
            Designation = "Product Designer",
            Position = "UI/UX Designer",
            Organisation = "Creative Labs"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "Daniel",
            LastName = "Anderson",
            Photo = "profile_placeholder.png",
            Status = "Approved",
            Designation = "Project Manager",
            Position = "Delivery Manager",
            Organisation = "Innovate Solutions"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "Sarah",
            LastName = "Williams",
            Photo = "profile_placeholder.png",
            Status = "Rejected",
            Designation = "Business Analyst",
            Position = "Analyst",
            Organisation = "Enterprise Systems"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "James",
            LastName = "Miller",
            Photo = "profile_placeholder.png",
            Status = "Approved",
            Designation = "DevOps Engineer",
            Position = "Cloud Engineer",
            Organisation = "CloudWorks"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "Olivia",
            LastName = "Brown",
            Photo = "profile_placeholder.png",
            Status = "Pending",
            Designation = "HR Manager",
            Position = "People Operations",
            Organisation = "PeopleFirst Corp"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "Christopher",
            LastName = "Davis",
            Photo = "profile_placeholder.png",
            Status = "Approved",
            Designation = "QA Engineer",
            Position = "Automation Tester",
            Organisation = "QualitySoft"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "Amanda",
            LastName = "Wilson",
            Photo = "profile_placeholder.png",
            Status = "Rejected",
            Designation = "Finance Manager",
            Position = "Accounting",
            Organisation = "FinServe LLC"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "Matthew",
            LastName = "Taylor",
            Photo = "profile_placeholder.png",
            Status = "Approved",
            Designation = "Mobile Developer",
            Position = "iOS Engineer",
            Organisation = "AppForge"
        });

        allUsers.Add(new UserModel
        {
            FirstName = "Lauren",
            LastName = "Harris",
            Photo = "profile_placeholder.png",
            Status = "Pending",
            Designation = "Marketing Lead",
            Position = "Digital Marketing",
            Organisation = "BrandSphere"
        });

        ApplySearch();
    }

    void ApplySearch()
    {
        Users.Clear();

        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? allUsers
            : allUsers.Where(u =>
                u.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) //||
                                                                                    // u.UserId.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                );

        foreach (var user in filtered)
            Users.Add(user);
    }
}

