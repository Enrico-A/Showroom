namespace Showroom.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseShowroomApi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseCors(ServiceCollectionExtensions.GetLocalFrontendCorsPolicyName());
        app.UseAuthorization();

        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }
}
