namespace BlazorAppIntServer11.Common;

public abstract class AppComponentBase : ComponentBase, IHandleEvent
{
    [Inject]
    protected AppExceptionHandlerService ExceptionService { get; set; } = null!;

    Task IHandleEvent.HandleEventAsync(EventCallbackWorkItem callback, object? arg)
    {
        return HandleEventAsync(callback, arg);
    }

    private async Task HandleEventAsync(EventCallbackWorkItem callback, object? arg)
    {
        try
        {
            var task = callback.InvokeAsync(arg);
            StateHasChanged();
            await task;
        }
        catch (OperationCanceledException)
        {
            // عملیات لغو شده
        }
        catch (Exception ex)
        {
            ExceptionService.Handle(ex);
        }
        StateHasChanged();
    }
}