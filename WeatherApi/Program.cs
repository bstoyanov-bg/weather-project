namespace WeatherApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddHttpClient();

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontends", policy =>
                {
                    policy.WithOrigins(
                        "http://localhost:5173", // React dev server
                        "http://localhost:4200"  // Angular dev server
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();
            //app.UseAuthorization();
            app.UseCors("AllowFrontends");
            app.MapControllers();

            // Health endpoint (for test)
            app.MapGet("/health", () => "OK");

            app.Run();
        }
    }
}
