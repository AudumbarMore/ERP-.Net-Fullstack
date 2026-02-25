using Core_ProjectServices.Implementation;
using Core_ProjectServices.Interface;
using ERPProject_Services.Implementations;
using ERPProject_Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.AddTransient<ICourseService, CourseService>();
builder.Services.AddTransient<ICourseFeesService, CourseFeesService>();
builder.Services.AddTransient<ITopicService, TopicService>();
builder.Services.AddTransient<ITopicContentService, TopicContentService>();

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
sssapp.UseRouting();

app.UseAuthorization();

app.MapAreaControllerRoute(
    name: "Developer",
    areaName: "Developer",
    pattern: "{area:exists}/{controller=Course}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Course}/{action=Index}/{id?}");
   // defaults: new { area = "Developer" }); 



app.Run();
