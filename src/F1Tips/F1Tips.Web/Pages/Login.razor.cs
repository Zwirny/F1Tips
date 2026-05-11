using F1Tips.Shared.Dto;
using F1Tips.Web.Serivces.Abstract;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace F1Tips.Web.Pages;

public partial class Login
{
    private LoginDto loginModel = new();
    private string? errorMessage;

    [Inject]
    public IJSRuntime JSRuntime { get; set; } = default!;

    [Inject]
    public IAuthService _authService { get; set; } = default!;

    [Inject]
    NavigationManager Navigation { get; set; } = default!;

    private async Task HandleLogin()
    {

        var response = await _authService.LoginAsync(loginModel);

        if (response != null)
        {
            await JSRuntime.InvokeVoidAsync("localStorage.setItem", "jwtToken", response.Token);
            Navigation.NavigateTo("/Verwaltung");
        }
        else
        {
            errorMessage = "Login failed. Please check credentials.";
        }
    }
}
