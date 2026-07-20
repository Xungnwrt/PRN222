# FUNewsManagement — PRN222 Group Project

Hệ thống quản lý tin tức & quy trình duyệt bài (University Newsroom).

## Cấu trúc thư mục

```
FUNewsManagement_PRN222/
├── Docs/
│   └── PRN222_DeTai_Newsroom.docx     # Đề bài + phân công 3 thành viên
├── Database/
│   └── FUNewsManagement_Complete.sql  # Script tạo DB + seed data
├── src/
│   ├── FUNewsManagement_PRN222.sln
│   ├── FUNewsManagement.Models/       # Entities, Enums
│   ├── FUNewsManagement.DataAccess/   # DbContext, DAO, Repository
│   ├── FUNewsManagement.BusinessLogic/# Services
│   └── FUNewsManagement.Web/          # ASP.NET Core MVC
├── README.md
└── .gitignore
```

## Yêu cầu môi trường

- Visual Studio 2022 hoặc VS Code + .NET 8 SDK
- MS SQL Server 2019+ hoặc LocalDB
- Git

## Clone & chạy lần đầu

```bash
git clone <URL_REPO>
cd FUNewsManagement_PRN222
```

### 1. Tạo database

Mở SQL Server Management Studio (hoặc `sqlcmd`) và chạy:

`Database/FUNewsManagement_Complete.sql`

### 2. Kiểm tra connection string

File: `src/FUNewsManagement.Web/appsettings.json`

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FUNewsManagement;Trusted_Connection=True;TrustServerCertificate=True;"
```

Đổi `Server=...` nếu dùng SQL Server thật (ví dụ `localhost` hoặc `.\\SQLEXPRESS`).

### 3. Build & run

```bash
cd src
dotnet restore
dotnet build
dotnet run --project FUNewsManagement.Web
```

Hoặc mở `src/FUNewsManagement_PRN222.sln` bằng Visual Studio → Set Startup Project = `FUNewsManagement.Web` → F5.

### Tài khoản mẫu

| Role | Email | Password |
|------|-------|----------|
| Admin (appsettings) | admin@FUNewsManagementSystem.org | @@abc123@@ |
| Staff | emma.staff@funews.local | @@abc123@@ |
| Editor | isabella.editor@funews.local | @@abc123@@ |
| Lecturer | michael.lecturer@funews.local | @@abc123@@ |

> Đã có Auth (TV1). Dùng các tài khoản trên để test theo role.

## Phân công nhanh (chi tiết trong Docs)

| TV | Module | Trạng thái |
|----|--------|------------|
| TV1 | Auth, Account CRUD, Admin Report | Done |
| TV2 | Category/Tag/News + workflow duyệt | Done |
| TV3 | Public News, Dashboard, SignalR | Done |

## Nhánh Git gợi ý

- `main` — code ổn định
- `Xungnwrt` — nhánh thành viên (push feature tại đây)

## Kiến trúc

```
Web (MVC Controllers/Views + SignalR Hub)
        ↓
BusinessLogic (Services)
        ↓
DataAccess (Repository / Singleton DAO + EF Core DbContext)
        ↓
SQL Server (FUNewsManagement)
```

**Quy tắc:** Controller không truy cập DbContext trực tiếp.

## Trạng thái module

- **TV1 (Auth/Admin): HOÀN THÀNH** — Login/Logout cookie, CRUD Account, Profile, Report theo khoảng ngày.
- **TV2 (News Workflow): HOÀN THÀNH** — Category/Tag/News CRUD, Submit/Approve/Reject/Publish, ArticleApproval.
- **TV3 (UI/Realtime): HOÀN THÀNH** — Public News + paging, Dashboard Chart.js, SignalR refresh list tin.

