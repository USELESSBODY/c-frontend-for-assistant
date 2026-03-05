var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// سرویس‌ها
// ---------------------------
builder.Services.AddRazorPages();

// HttpClient عمومی برای استفاده در صفحات
builder.Services.AddHttpClient();

// HTTPS
builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = 7056;
});

var app = builder.Build();

// ---------------------------
// Middleware
// ---------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// ---------------------------
// Map Razor Pages
// ---------------------------
app.MapRazorPages();

// ---------------------------
// اجرای برنامه
// ---------------------------
app.Run();
