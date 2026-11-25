namespace BlazorAppIntServer11.Pages.User;

public partial class Register(UserService userService)
{
    private RegisterModel _model = new();
    private bool _loading;

    private async Task RegisterAsync()
    {
        if (_loading)
            return;
        _loading = true;
        try
        {
            var result = await userService.RegisterAsync(_model);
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
        finally
        {
            _loading = false;
        }
    }
}