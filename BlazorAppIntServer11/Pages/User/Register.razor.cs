namespace BlazorAppIntServer11.Pages.User;

public partial class Register(UserService userService)
{
    //[PersistentState]
    public RegisterModel vm { get; set; } = new();
    //protected override void OnInitialized()
    //{
    //    vm ??= new RegisterModel();
    //}

    private bool _passwordVisible;
    private void TogglePasswordVisibility() => _passwordVisible = !_passwordVisible;

    private bool _passwordVisible2;
    private void TogglePasswordVisibility2() => _passwordVisible2 = !_passwordVisible2;

    private async Task Submit()
    {
        var result = await userService.Register(vm);
        snackbar.Add("ثبت نام با موفقیت انجام شد", Severity.Success);
        navigationManager.NavigateTo("/Login");
    }
}