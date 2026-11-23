using BlazorAppIntServer11.Services;
using MudBlazor;

namespace BlazorAppIntServer11.Pages.User
{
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
                    Snackbar.Add("این ایمیل قبلاً ثبت شده است", Severity.Warning);
                    return;
                }
                Snackbar.Add("ثبت نام با موفقیت انجام شد", Severity.Success);
                navigationManager.NavigateTo("/Login");
            }
            catch (Exception)
            {
                Snackbar.Add("خطایی هنگام ثبت نام رخ داد", Severity.Error);
            }
            finally
            {
                _loading = false;
            }
        }
    }
}