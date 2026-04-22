using Microsoft.Extensions.DependencyInjection;
using Our.Umbraco.Jupix.Configuration;
using Our.Umbraco.Jupix.Services;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Our.Umbraco.Jupix.Composing;

/// <summary>
/// Wires the JUPIX integration into the Umbraco DI container.
/// Composers run automatically on application startup.
/// </summary>
public class JupixComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services
            .AddOptions<JupixOptions>()
            .Bind(builder.Config.GetSection(JupixOptions.SectionName))
            .ValidateOnStart();

        builder.Services.AddHttpClient(nameof(JupixService));

        builder.Services.AddSingleton<IJupixFeedParser, JupixXmlFeedParser>();
        builder.Services.AddSingleton<IJupixService, JupixService>();
        builder.Services.AddHostedService<JupixBackgroundSyncService>();
    }
}
