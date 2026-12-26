namespace BlazorAppIntServer11.Configs;

public class AppExceptionHandlerService(ISnackbar snackbar, ILogger<AppExceptionHandlerService> logger)
{
    public void Handle(Exception exception)
    {
        if (exception is AppException appException)
        {
            snackbar.Add(appException.Message, appException.Severity);
            return;
        }
        logger.LogError(exception, "Unhandled application exception");
        snackbar.Add(exception.Message, Severity.Error);
        //snackbar.Add("خطای غیرمنتظره‌ای رخ داده است", Severity.Error);
    }
}