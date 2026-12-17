# NorthwindProducts

以 Northwind 商品資料為範例的 ASP.NET Core Web API，提供商品與分類的查詢、新增、修改與下架功能。
採 Controller / Service / Repository 分層，資料存取可在 **EF Core** 與 **Dapper** 之間透過設定切換。

## 技術棧

| 項目 | 使用技術 |
| --- | --- |
| 框架 | .NET 10、ASP.NET Core Web API（Controllers） |
| 資料庫 | SQL Server（預設 LocalDB） |
| 資料存取 | Entity Framework Core 10（含 Migration、種子資料）、Dapper |
| API 文件 | Microsoft.AspNetCore.OpenApi + Swagger UI（`wwwroot/swagger.html`） |
| 錯誤處理 | `IExceptionHandler` + ProblemDetails（RFC 7807） |
| 測試 | xUnit、Moq、coverlet |
| CI | GitHub Actions |

## 專案結構

```text
NorthwindProducts/
├── .github/workflows/build.yml      # CI：還原、建置、測試、發佈
├── NorthwindProducts.sln
├── src/NorthwindProducts.Api/
│   ├── Controllers/                 # API 端點（Products、Categories）
│   ├── Services/                    # 商業邏輯（ProductService）
│   ├── Repositories/                # 資料存取（IProductRepository + EF / Dapper 兩種實作）
│   ├── Data/                        # AppDbContext、種子資料
│   ├── Migrations/                  # EF Core Migration
│   ├── Models/                      # 資料表實體（Product、Category）
│   ├── Dtos/                        # 請求 / 回應物件、查詢參數、分頁結果
│   ├── Exceptions/                  # BusinessRuleException
│   ├── Infrastructure/              # GlobalExceptionHandler
│   ├── wwwroot/swagger.html         # Swagger UI 測試頁
│   └── Program.cs                   # DI 註冊與 middleware 管線
└── tests/NorthwindProducts.Tests/   # 單元測試
```

## 架構

```text
HTTP 請求
   │
   ▼
Controller      ── 接收請求、模型驗證（DataAnnotations）、回傳 HTTP 狀態碼
   │
   ▼
Service         ── 商業規則（例如：分類必須存在、名稱去除前後空白）
   │
   ▼
IProductRepository
   ├── EfProductRepository      （EF Core，LINQ 查詢）
   └── DapperProductRepository  （Dapper，手寫參數化 SQL）
   │
   ▼
SQL Server
```

- **依賴注入**：Repository 與 Service 皆註冊為 Scoped，和 `DbContext` 的生命週期一致。
- **Service 只依賴介面**：不知道底層是 EF Core 還是 Dapper，也因此可以用 Moq 進行單元測試。
- **啟動時自動 Migration**：`Program.cs` 啟動時會執行 `Database.Migrate()`，資料庫不存在會自動建立並寫入種子資料（8 個分類、12 項商品）。

## 主要功能

- **分頁查詢**：`page`（預設 1）、`pageSize`（預設 10，上限 100），回傳 `items`、`totalCount`、`totalPages`。
- **篩選**：依 `categoryId` 篩選、依 `keyword` 模糊搜尋商品名稱。
- **軟刪除**：`DELETE` 不會真的刪除資料，而是把 `Discontinued` 設為 `true`；查詢預設不顯示已下架商品，可用 `includeDiscontinued=true` 一併列出。
- **輸入驗證**：DTO 使用 DataAnnotations（必填、長度、價格與庫存範圍），驗證失敗自動回傳 400 與各欄位錯誤訊息。
- **統一錯誤格式**：`GlobalExceptionHandler` 將例外轉成 ProblemDetails：
  - `BusinessRuleException` → 400，`detail` 帶出錯誤原因（例如「分類 99 不存在」）
  - 其他例外 → 500，只記錄在 log，不對外回傳內部細節
  - 回應都附上 `traceId` 方便對照 log

## API 端點

| 方法 | 路徑 | 說明 | 成功回應 |
| --- | --- | --- | --- |
| GET | `/api/products` | 分頁查詢商品 | 200 |
| GET | `/api/products/{id}` | 取得單一商品 | 200 / 404 |
| POST | `/api/products` | 新增商品 | 201（附 `Location` header） |
| PUT | `/api/products/{id}` | 修改商品 | 204 / 404 |
| DELETE | `/api/products/{id}` | 下架商品（軟刪除） | 204 / 404 |
| GET | `/api/categories` | 取得所有分類 | 200 |

查詢範例：

```http
GET /api/products?page=1&pageSize=10&categoryId=2&keyword=chef&includeDiscontinued=false
```

新增範例：

```http
POST /api/products
Content-Type: application/json

{
  "productName": "Test Tea",
  "categoryId": 1,
  "quantityPerUnit": "10 boxes",
  "unitPrice": 12.5,
  "unitsInStock": 100
}
```

`src/NorthwindProducts.Api/NorthwindProducts.Api.http` 可直接在 VS Code / Visual Studio 中發送請求。

## 開始使用

### 需求

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server（Windows 可用 LocalDB；macOS / Linux 可用 Docker 執行 SQL Server）

### 設定連線字串

預設連線字串在 `appsettings.json`，使用 LocalDB：

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=NorthwindProductsDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

非 Windows 環境可用 Docker 啟動 SQL Server，並以 User Secrets 覆寫連線字串（避免把密碼寫進版控）：

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<YourStrong!Passw0rd>" \
  -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest

cd src/NorthwindProducts.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,1433;Database=NorthwindProductsDb;User Id=sa;Password=<YourStrong!Passw0rd>;TrustServerCertificate=True"
```

### 切換資料存取方式

在 `appsettings.json` 修改 `DataAccess:Provider`，可設為 `EfCore`（預設）或 `Dapper`：

```json
"DataAccess": {
  "Provider": "Dapper"
}
```

也可以用環境變數覆寫：`DataAccess__Provider=Dapper`。啟動時 log 會顯示目前使用的方式。

### 執行

```bash
dotnet run --project src/NorthwindProducts.Api
```

開發環境啟動後會自動開啟 Swagger UI：

- Swagger UI：<http://localhost:5233/swagger.html>
- OpenAPI 規格：<http://localhost:5233/openapi/v1.json>（僅 Development 環境提供）

使用 `https` profile 時網址為 <https://localhost:7084>。

### 資料庫 Migration

應用程式啟動時會自動套用 Migration。修改 Model 後新增 Migration：

```bash
dotnet tool install --global dotnet-ef   # 第一次使用需安裝
dotnet ef migrations add <MigrationName> --project src/NorthwindProducts.Api
```

## 測試

```bash
dotnet test
```

單元測試以 Moq 模擬 Repository 與 Service，不需要資料庫，涵蓋：

- `ProductServiceTests`：分類不存在時拋出例外、名稱去除空白、更新不存在的商品、下架使用軟刪除
- `ProductsControllerTests`：404 / 200 / 201（`CreatedAtAction`）等回應
- `CreateProductDtoValidationTests`：DataAnnotations 驗證規則

## CI

`.github/workflows/build.yml` 在推送到 `main`、對 `main` 開 Pull Request 或手動觸發時執行：

1. 安裝 .NET 10 並快取 NuGet 套件
2. `dotnet restore` → `dotnet build`（Release）
3. `dotnet test`，產生測試報告與覆蓋率，上傳為 `test-results` artifact
4. `dotnet publish` API 專案，上傳為 `northwind-products-api` artifact
