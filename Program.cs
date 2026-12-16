// Program.cs - this is where the web application starts.
// It registers services and sets up the request pipeline.

var builder = WebApplication.CreateBuilder(args);

// Register the services used by the app.
builder.Services.AddControllersWithViews(); // enable MVC (controllers + views)
builder.Services.AddSession(); // enable session (kept simple for this project)
builder.Services.AddScoped<ExpenseTrackSystem.Data.DbConnectionFactory>(); // database connection helper

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

// Default route: open Home/Index when the app starts.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
