namespace SpaIssue;

using Microsoft.Extensions.FileProviders;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();


        var app = builder.Build();

        // Configure the HTTP request pipeline.

        app.UseHttpsRedirection();

        app.UseSpa(spa =>
        {
            spa.Options.DefaultPageStaticFileOptions = new StaticFileOptions()
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(Environment.CurrentDirectory, "ClientApp"))
            };
        });

        app.Run();
    }
}
