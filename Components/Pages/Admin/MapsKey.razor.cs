namespace GoogleWeatherMap.Components.Pages.Admin
{
    public partial class MapsKey
    {
        private string? key;
        private bool saved;

        private async Task Save()
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                await Store.SetGoogleMapsApiKeyAsync(key);
                saved = true;
            }
        }
    }
}
