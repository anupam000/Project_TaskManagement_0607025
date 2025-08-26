using BusinessLayer.Implementation;
using BusinessLayer.Interface;
using DataLayer.DLModel;
using DataLayer.Implementation;
using DataLayer.Interface;
using DataLayer.Repository;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.Configure<ConnectionString>(
    builder.Configuration.GetSection("MyConnectionStrings"));

builder.Services.AddScoped<ISqlHelper, SqlHelper>();
builder.Services.AddScoped<IRegistrationBL, RegistrationBL>();
builder.Services.AddScoped<IRegistrationDL, RegistrationDL>();
builder.Services.AddScoped<ILogInBl, LogInBL>();
builder.Services.AddScoped<ILogInDL, LogInDL>();
builder.Services.AddScoped<ITaskBL, TaskBL>();
builder.Services.AddScoped<ITaskDL, TaskDL>();
builder.Services.AddScoped<IProjectBL, ProjectBL>();
builder.Services.AddScoped<IProjectDL, ProjectDL>();
builder.Services.AddScoped<IUserBL, UserBL>();
builder.Services.AddScoped<IUserDL, UserDL>();

builder.Services.AddHttpClient();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20); // Set session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
//app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Registration}/{action=Index}/{id?}");

app.Run();
