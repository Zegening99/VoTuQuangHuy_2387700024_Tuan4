var builder = WebApplication.CreateBuilder(args);

// Đăng ký dịch vụ MVC (Controllers + Views)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Cấu hình HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

// Route mặc định: trỏ về CongViec/Index (Danh sách công việc)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CongViec}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
