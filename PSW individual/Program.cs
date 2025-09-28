using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using PSW_individual.Configuration;
using PSW_individual.EventSourcing.Application.BuisnessUseCases;
using PSW_individual.Model;
using PSW_individual.Repository;
using PSW_individual.Service;
using PSW_individual.Service.Interface;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = false;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidAudience = builder.Configuration["ProjectConfiguration:Jwt:Audience"],
        ValidIssuer = builder.Configuration["ProjectConfiguration:Jwt:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["ProjectConfiguration:Jwt:Key"]))
    };
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("Authentication failed: " + context.Exception.Message);
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine("Challenge error: " + context.ErrorDescription);
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("TourAuthor", policy => policy.RequireRole("TourAuthor"));
    options.AddPolicy("Tourist", policy => policy.RequireRole("Tourist"));
});

builder.Services.AddCors(o => o.AddPolicy("MyPolicy", builder =>
{
    builder.AllowAnyMethod()
                   .AllowAnyHeader()
                   .WithOrigins("http://localhost:5173") 
                   .AllowCredentials(); 
}
));


builder.Services.AddDbContext<ApplicationContext>(optionsBuilder =>
{
    optionsBuilder.UseNpgsql(builder.Configuration["ProjectConfiguration:DatabaseConfiguration:ConnectionString"]);
    optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
});

ProjectConfiguration config = new ProjectConfiguration();
builder.Configuration.Bind("ProjectConfiguration", config);
builder.Services.AddSingleton(config);


builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<TourRepository>();
builder.Services.AddScoped<ITourService, TourService>();
builder.Services.AddScoped<TourCategoryRepository>();
builder.Services.AddScoped<ITourCategoryService, TourCategoryService>();
builder.Services.AddScoped<KeyPointRepository>();
builder.Services.AddScoped<PurchaseRepository>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<GradeRepository>();
builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<ProblemRepository>();
builder.Services.AddScoped<CreateProblem>();
builder.Services.AddScoped<SolveProblem>();
builder.Services.AddScoped<SendOnRevision>();
builder.Services.AddScoped<RejectProblem>();
builder.Services.AddScoped<ReturnProblem>();
builder.Services.AddScoped<ProblemService>();


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddHangfire(x => x.UsePostgreSqlStorage(builder.Configuration["ProjectConfiguration:DatabaseConfiguration:ConnectionString"]));
builder.Services.AddHangfireServer();

var app = builder.Build();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
           Path.Combine(builder.Environment.ContentRootPath, "static")),
    RequestPath = "/static"
});


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseCors("MyPolicy");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseHangfireDashboard();
app.UseHangfireServer();    //http://localhost:5052/hangfire

RecurringJob.AddOrUpdate<IJobService>("Monthly reports", x => x.SendMonthlyReports(), Cron.Monthly);


app.MapControllers();

app.Run();

public partial class Program { }

