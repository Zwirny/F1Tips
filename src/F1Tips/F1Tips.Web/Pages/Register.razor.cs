using F1Tips.Shared.Dto;
using F1Tips.Web.Serivces.Abstract;
using Microsoft.AspNetCore.Components;

namespace F1Tips.Web.Pages;

public partial class Register
{
    private RegisterDto registerModel = new();
    private string? errorMessage;

    [Inject]
    public IAuthService AuthService { get; set; } = default!;

    [Inject]
    public NavigationManager Navigation { get; set; } = default!;

    private async Task HandleRegister()
    {
        try
        {
            var response = await AuthService.RegisterAsync(registerModel);

            if (response != null)
            {
                Navigation.NavigateTo("/Login");
            }
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
    }
}
