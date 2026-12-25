namespace BlazorAppIntServer11.Pages.User;

public partial class Register(UserService userService)
{
    //[PersistentState]
    public RegisterModel vm { get; set; } = new();
    //protected override void OnInitialized()
    //{
    //    vm ??= new RegisterModel();
    //}

    private async Task Submit()
    {
        var result = await userService.RegisterAsync(vm);
        snackbar.Add("ثبت نام با موفقیت انجام شد", Severity.Success);
        navigationManager.NavigateTo("/Login");
    }
}