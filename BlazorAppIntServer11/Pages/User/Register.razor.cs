namespace BlazorAppIntServer11.Pages.User;

public partial class Register(UserService userService)
{
    [PersistentState]
    public RegisterModel vm { get; set; } = null!;

    protected override void OnInitialized()
    {
        vm ??= new RegisterModel();
    }

    private async Task Submit()
    {
        try
        {
            var result = await userService.RegisterAsync(vm);

            if (result == Guid.Empty)
            {
                snackbar.Add("این ایمیل قبلاً ثبت شده است", Severity.Warning);
                return;
            }

            snackbar.Add("ثبت نام با موفقیت انجام شد", Severity.Success);
            navigationManager.NavigateTo("/Login");
        }
        catch (Exception)
        {
            snackbar.Add("خطایی هنگام ثبت نام رخ داد", Severity.Error);
        }
    }
}