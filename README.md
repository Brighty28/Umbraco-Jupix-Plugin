# Our.Umbraco.Jupix

[![NuGet](https://img.shields.io/nuget/v/Our.Umbraco.Jupix.svg)](https://www.nuget.org/packages/Our.Umbraco.Jupix/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

An Umbraco package that integrates the [JUPIX](https://www.jupix.co.uk/) estate agency CRM property feed with your Umbraco website. Ingests the JUPIX XML/JSON property feed, caches listings locally, and exposes them to Razor views, ModelsBuilder, and the Content Delivery API.

Built for **Umbraco 13 (LTS) and 14+**.

## Features

- Scheduled polling of the JUPIX property feed (configurable interval)
- Strongly-typed property models (`PropertyListing`, `Address`, `Media`, etc.)
- Local cache with change detection (only writes when the feed delta changes)
- `IJupixService` for querying properties from Razor, controllers, or API endpoints
- Management Dashboard section in the Umbraco backoffice for manual sync and status
- Public API controller for headless/SPA consumption: `GET /umbraco/api/jupix/properties`
- Extensible feed parser (override `IJupixFeedParser` to adapt to custom feed formats)

## Installation

```bash
dotnet add package Our.Umbraco.Jupix
```

## Configuration

Add a `Jupix` section to your `appsettings.json`:

```json
{
  "Jupix": {
    "FeedUrl": "https://feeds.jupix.co.uk/YOUR_FEED_ID/properties.xml",
    "ApiKey": "your-api-key-if-required",
    "SyncIntervalMinutes": 30,
    "EnableBackgroundSync": true
  }
}
```

## Usage

```csharp
public class PropertiesController : RenderController
{
    private readonly IJupixService _jupix;

    public PropertiesController(
        ILogger<PropertiesController> logger,
        ICompositeViewEngine viewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        IJupixService jupix)
        : base(logger, viewEngine, umbracoContextAccessor)
    {
        _jupix = jupix;
    }

    public async Task<IActionResult> Index()
    {
        var listings = await _jupix.GetAllAsync();
        return CurrentTemplate(listings);
    }
}
```

## Packaging for the Umbraco Marketplace

The package is tagged with `umbraco-marketplace` and includes the README in the NuGet
artifact. To build and publish:

```bash
dotnet pack src/Our.Umbraco.Jupix/Our.Umbraco.Jupix.csproj -c Release
dotnet nuget push bin/Release/Our.Umbraco.Jupix.1.0.0.nupkg \
  --api-key $NUGET_API_KEY \
  --source https://api.nuget.org/v3/index.json
```

Then list the package at https://marketplace.umbraco.com.

## License

[MIT](LICENSE)
