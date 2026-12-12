using FluentWebApplication.Data;
using FluentWebApplication.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Serilog;

namespace FluentWebApplication.Pages;
public class IndexModel(Context context, IOptions<MyOptions> options) : PageModel
{


    public MyOptions Settings { get; } = options.Value;

    public void OnGet()
    {
        Log.Information("Application Name: {ApplicationName}, " +
                        "Max Retry Count: {MaxRetryCount}, " +
                        "Timeout Seconds: {TimeoutSeconds}, " +
                        "Enable Logging: {EnableLogging}", 
            Settings.ApplicationName, 
            Settings.MaxRetryCount, 
            Settings.TimeoutSeconds, 
            Settings.EnableLogging);
    }

    private void UpdateEmailAddresses()
    {
        var people = context.Person.ToList();
        foreach (var (index, person) in people.Index())
        {
            person.EmailAddress = index % 2 == 0 ? 
                $"{person.LastName}{person.FirstName}@gmail.com" : 
                $"{person.FirstName}{person.LastName}@yahoo.com";
        }

        var count = context.SaveChanges();
    }
}
