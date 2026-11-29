# IN4533-BT02 — EduHub mini

- Họ tên: Trịnh Quang Duy
- MSSV: 0024418667

## Cách cài PostgreSQL (mục 1.1)

Cài bằng Docker (ảnh chụp kết nối: `docs/images/01-ket-noi.png`):

```bash
docker run --name eduhub-pg -e POSTGRES_PASSWORD=MAT_KHAU_CUA_BAN -e POSTGRES_DB=eduhub -p 5433:5432 -d postgres:17
docker exec -it eduhub-pg psql -U postgres -d eduhub
```

Dùng cổng 5433 trên máy (cổng 5432 của máy tác giả đã có một PostgreSQL khác chiếm). Mật khẩu chỉ dùng trên máy cá nhân, không ghi mật khẩu thật vào kho GitHub.

## Cách chạy ba tệp SQL

Chạy từ thư mục gốc của kho (dùng được trên PowerShell, Bash, Git Bash; copy tệp vào container rồi chạy bằng `-f` để không lỗi font tiếng Việt):

```bash
docker cp sql/01-schema.sql  eduhub-pg:/tmp/01-schema.sql
docker cp sql/02-seed.sql    eduhub-pg:/tmp/02-seed.sql
docker cp sql/03-queries.sql eduhub-pg:/tmp/03-queries.sql

docker exec eduhub-pg psql -U postgres -d eduhub -f /tmp/01-schema.sql
docker exec eduhub-pg psql -U postgres -d eduhub -f /tmp/02-seed.sql
docker exec eduhub-pg psql -U postgres -d eduhub -f /tmp/03-queries.sql
```

## Cách chạy API (mục 3.2)

Yêu cầu: .NET SDK, container PostgreSQL đang chạy và đã chạy xong ba tệp SQL. Thay `MAT_KHAU_CUA_BAN` bằng mật khẩu bạn đã đặt cho PostgreSQL.

```bash
cd src/EduHub.Api
dotnet restore
```

Đặt chuỗi kết nối bằng biến môi trường (không ghi mật khẩu vào mã nguồn), ví dụ trên cmd:

```
set "ConnectionStrings__EduHub=Host=localhost;Port=5433;Database=eduhub;Username=postgres;Password=MAT_KHAU_CUA_BAN"
dotnet run
```

API chạy tại `http://localhost:5000`. Lệnh thử xem `docs/requests.md`.
