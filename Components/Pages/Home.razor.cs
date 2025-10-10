using Microsoft.JSInterop;

namespace GoogleWeatherMap.Components.Pages
{
    public partial class Home
    {
        // JS interop callback handle
        private DotNetObjectReference<Home>? _objRef;

        // Map click + forecast state
        private Coords? lastClick;
        private bool loading;
        private string? error;
        private List<NwsPeriod>? forecast;
        private string? city;
        private string? state;

        // Two-row, seven-column data built from forecast
        private NwsPeriod?[] topRow = new NwsPeriod?[7];
        private NwsPeriod?[] bottomRow = new NwsPeriod?[7];

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;

            _objRef = DotNetObjectReference.Create(this);

            // Create the map and wire click callback
            await JS.InvokeVoidAsync("blazorMaps.create", "map", new
            {
                center = new { lat = 41.5868, lng = -93.6250 },
                zoom = 11,
                dotNetRef = _objRef,
            });

            await Log.InfoAsync("Map initialized", source: "Home.razor");
        }

        [JSInvokable]
        public async Task OnMapClick(Coords c)
        {
            lastClick = c;
            loading = true;
            error = null;
            forecast = null;
            StateHasChanged();

            try
            {
                var result = await Weather.GetSevenDayAsync(c.Lat, c.Lng);
                forecast = result.Periods.ToList();
                city = result.City;
                state = result.State;

                BuildTwoRowLayout(forecast);

                await Log.InfoAsync("Fetched NWS forecast",
                    new { c.Lat, c.Lng, Count = forecast.Count, city, state },
                    "Home.razor");
            }
            catch (Exception ex)
            {
                error = "Failed to load forecast from the National Weather Service.";
                await Log.ErrorAsync("NWS forecast error", ex, new { c.Lat, c.Lng }, "Home.razor");
            }
            finally
            {
                loading = false;
                StateHasChanged();
            }
        }

        private void BuildTwoRowLayout(IReadOnlyList<NwsPeriod> periods)
        {
            // Group by calendar date and choose first Day and first Night entry for each day
            var byDate = periods
                .GroupBy(p => p.StartTime.Date)
                .OrderBy(g => g.Key)
                .Take(7)
                .Select(g => new
                {
                    Date = g.Key,
                    Day = g.Where(p => p.IsDaytime).OrderBy(p => p.StartTime).FirstOrDefault(),
                    Night = g.Where(p => !p.IsDaytime).OrderBy(p => p.StartTime).FirstOrDefault()
                })
                .ToList();

            // Determine "now" at the location using the first period's offset
            var first = periods.FirstOrDefault();
            var zonedNow = first is null
                ? DateTimeOffset.UtcNow
                : DateTimeOffset.UtcNow.ToOffset(first.StartTime.Offset);

            // Find the current (or most recent) period to decide if it's day or night at location
            var current = periods
                .OrderBy(p => p.StartTime)
                .LastOrDefault(p => p.StartTime <= zonedNow);

            bool topIsDay = current?.IsDaytime ?? true;

            topRow = new NwsPeriod?[7];
            bottomRow = new NwsPeriod?[7];

            for (int i = 0; i < 7; i++)
            {
                var d = i < byDate.Count ? byDate[i] : null;
                if (d is null) continue;

                if (topIsDay)
                {
                    topRow[i] = d.Day ?? d.Night;
                    bottomRow[i] = d.Night ?? d.Day;
                }
                else
                {
                    topRow[i] = d.Night ?? d.Day;
                    bottomRow[i] = d.Day ?? d.Night;
                }
            }
        }

        public class Coords { public double Lat { get; set; } public double Lng { get; set; } }

        public void Dispose() => _objRef?.Dispose();

    }
}
