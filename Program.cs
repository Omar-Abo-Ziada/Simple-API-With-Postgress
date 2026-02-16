using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

using WebApplication1.Extensions;

namespace WebApplication1;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        _ = builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        _ = builder.Services.AddOpenApi(static options =>
        options.AddDocumentTransformer(async (OpenApiDocument document, OpenApiDocumentTransformerContext request, CancellationToken cancellationToken) =>
            {
                // Customize the OpenAPI document here if needed
                document.Info.Title = "Books API";
                document.Info.Description = "An API for managing books.";
                document.Info.Version = "v1";
                await Task.CompletedTask;
            }));

        _ = builder.Services.AddEndpointsApiExplorer();
        _ = builder.Services.AddSwaggerGen();

        _ = builder.Services.RegisterContext(builder);

        WebApplication? app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            // Show detailed exception page in Development so errors are visible when calling endpoints
            _ = app.UseDeveloperExceptionPage();
            _ = app.MapOpenApi();
            _ = app.UseSwaggerUI(options =>
            {
                options.SwaggerDocumentUrlsPath = "/swagger/v1/swagger.json";
                options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
                options.DocumentTitle = "Books API Documentation";
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Books API V1");
            });
        }

        _ = app.UseSwagger();
        _ = app.UseSwaggerUI();

        _ = app.UseHttpsRedirection();

        _ = app.UseAuthorization();


        _ = app.MapControllers();

        app.Run();
    }
}
