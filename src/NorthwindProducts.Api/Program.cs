using Microsoft.EntityFrameworkCore;
using NorthwindProducts.Api.Data;
using NorthwindProducts.Api.Infrastructure;
using NorthwindProducts.Api.Repositories;
using NorthwindProducts.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== 註冊服務（依賴注入） =====
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 依設定切換資料存取方式：EfCore（預設）或 Dapper
var dataAccessProvider = builder.Configuration["DataAccess:Provider"] ?? "EfCore";

if (dataAccessProvider.Equals("Dapper", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddScoped<IProductRepository, DapperProductRepository>();
else
    builder.Services.AddScoped<IProductRepository, EfProductRepository>();

// Scoped：每個 HTTP 請求一份，和 DbContext 的生命週期一致
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.Logger.LogInformation("資料存取方式：{Provider}", dataAccessProvider);

// 啟動時自動套用 migration：資料庫不存在就建立，並寫入種子資料
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ===== 請求管線（middleware，順序很重要） =====
// 例外處理放最前面，才能接住後面所有環節的錯誤
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // OpenAPI 規格文件：/openapi/v1.json（Swagger 頁面會讀取這個檔案）
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 提供 wwwroot 裡的靜態檔案（swagger.html）
app.UseStaticFiles();

app.UseAuthorization();
app.MapControllers();

app.Run();