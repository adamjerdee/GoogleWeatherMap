namespace GoogleWeatherMap.Components
{
    public partial class App
    {
        private string? _mapsKey;
        protected override async Task OnInitializedAsync()
        {
            // Runs on server in Blazor Web App bootstrapping
            _mapsKey = await ApiKeyStore.GetGoogleMapsApiKeyAsync();
        }

    }
}
