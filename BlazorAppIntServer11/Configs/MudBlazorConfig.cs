namespace BlazorAppIntServer11.Configs;

public static class MudBlazorConfig
{
    public static IServiceCollection AddMudBlazor(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddMudServices(config =>
        {
            config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
            //config.SnackbarConfiguration.VisibleStateDuration = 5000;
            config.SnackbarConfiguration.ShowTransitionDuration = 300;
            config.SnackbarConfiguration.HideTransitionDuration = 300;
        });
        return serviceCollection;
    }
}