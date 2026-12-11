using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTasks.Services;

namespace MauiTasks.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _auth;
    
    private readonly DatabaseService _db;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string fullName = string.Empty;

    [ObservableProperty]
    private bool isRegisterMode;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public string ModeTitle => IsRegisterMode ? "Create Account" : "Sign In";
    public string SubmitButtonText => IsRegisterMode ? "Register" : "Sign In";
    public string ToggleButtonText => IsRegisterMode
        ? "Already have an account? Sign In"
        : "Don't have an account? Register";

    public LoginViewModel(AuthService auth, DatabaseService db)
    {
        _auth = auth;
        _db = db;
    }

    [RelayCommand]
    private void ToggleMode()
    {
        IsRegisterMode = !IsRegisterMode;
        ErrorMessage = string.Empty;
        OnPropertyChanged(nameof(ModeTitle));
        OnPropertyChanged(nameof(SubmitButtonText));
        OnPropertyChanged(nameof(ToggleButtonText));
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Email and password are required.";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        bool success;
        if (IsRegisterMode)
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                ErrorMessage = "Full name is required for registration.";
                IsLoading = false;
                return;
            }
            success = await _auth.RegisterAsync(Email, Password, FullName);
        }
        else
        {
            success = await _auth.LoginAsync(Email, Password);
        }

        IsLoading = false;

        if (success)
        {
            var userId = await _auth.GetUserIdFromTokenAsync();
            _db.SetCurrentUser(userId);

            await Shell.Current.GoToAsync("//TasksPage");
        }
        else
        {
            ErrorMessage = IsRegisterMode
                ? "Registration failed. Email may already be in use."
                : "Invalid email or password.";
        }
    }
}