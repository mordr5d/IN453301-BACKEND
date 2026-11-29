# Lệnh kiểm thử API bằng curl (mục 3.1)

Chạy trên Windows cmd (dấu nháy kép, thoát bằng `\"`). Trên Bash/Git Bash thay `-d "{\"memberId\": 5}"` bằng `-d '{"memberId": 5}'`.
Địa chỉ API: `http://localhost:5000`. Dữ liệu theo `sql/02-seed.sql` (7 phiếu có sẵn, phiếu mới tạo sẽ có `id = 8`).

| # | Chức năng | Lệnh curl | Mã dự kiến |
|---|-----------|-----------|-----------|
| 1 | Xem danh sách đăng ký của khoá 2 | `curl -i http://localhost:5000/api/v1/courses/2/registrations` | 200 OK |
| 2 | Tạo đăng ký (thành viên 5, khoá 4) | `curl -i -X POST http://localhost:5000/api/v1/courses/4/registrations -H "Content-Type: application/json" -d "{\"memberId\": 5}"` | 201 Created |
| 3 | Xác nhận phiếu 8 | `curl -i -X PATCH http://localhost:5000/api/v1/registrations/8 -H "Content-Type: application/json" -d "{\"status\": \"confirmed\"}"` | 200 OK |
| 4 | Huỷ phiếu 8 | `curl -i -X DELETE http://localhost:5000/api/v1/registrations/8` | 204 No Content |

Các ca lỗi để kiểm tra thêm:

| Tình huống | Lệnh curl | Mã dự kiến |
|-----------|-----------|-----------|
| Đăng ký trùng (thành viên 3 đã có phiếu ở khoá 2) | `curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations -H "Content-Type: application/json" -d "{\"memberId\": 3}"` | 409 Conflict |
| Khoá học không tồn tại | `curl -i http://localhost:5000/api/v1/courses/99/registrations` | 404 Not Found |
| Thiếu `memberId` | `curl -i -X POST http://localhost:5000/api/v1/courses/4/registrations -H "Content-Type: application/json" -d "{}"` | 400 Bad Request |

Ghi chú: trong `src/` hiện cài đặt endpoint 1 và 2 (mục 3.2). Lệnh 3 và 4 là mã dự kiến theo thiết kế trong `docs/api.md`, chưa cài đặt.
