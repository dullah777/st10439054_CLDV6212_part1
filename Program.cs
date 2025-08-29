using ABC.Retail.StorageApp.Options;
using ABC.Retail.StorageApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AzureStorageOptions>(builder.Configuration.GetSection("AzureStorage"));
var opt = builder.Configuration.GetSection("AzureStorage").Get<AzureStorageOptions>()!;
builder.Services.AddSingleton(opt);

builder.Services.AddSingleton<TableStorageService>();
builder.Services.AddSingleton<BlobStorageService>();
builder.Services.AddSingleton<QueueStorageService>();
builder.Services.AddSingleton<FileShareService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();
app.UseStaticFiles();
app.MapDefaultControllerRoute();
app.Run();
