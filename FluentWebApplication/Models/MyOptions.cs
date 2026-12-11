#nullable disable
namespace FluentWebApplication.Models;

/// <summary>
/// Represents the configuration options for the application.
/// </summary>
/// <remarks>
/// This class is used to bind configuration settings from a specific section in the application's configuration file.
/// It includes properties for application-specific settings such as the application name, retry count, timeout duration, and logging preferences.
/// </remarks>
public sealed class MyOptions
{
    public const string SectionName = nameof(MyOptions);

    public string ApplicationName { get; set; } = string.Empty;

    public int MaxRetryCount { get; set; }

    public int TimeoutSeconds { get; set; }

    public bool EnableLogging { get; set; }
}