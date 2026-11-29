# Thiết kế REST API — EduHub mini (registrations)

Tiền tố chung: `/api/v1`. Dữ liệu trao đổi bằng JSON (`Content-Type: application/json`).
Lỗi trả về theo Problem Details RFC 9457 (`application/problem+json`).

## 1. Bảng thiết kế (mục 2.1)

| # | Chức năng | Method | URI | Mã thành công | Mã lỗi có thể gặp |
|---|-----------|--------|-----|---------------|-------------------|
| 1 | Xem danh sách đăng ký của một khoá học | GET | `/api/v1/courses/{courseId}/registrations` | 200 OK | 400 (courseId không hợp lệ), 404 (khoá học không tồn tại) |
| 2 | Tạo đăng ký | POST | `/api/v1/courses/{courseId}/registrations` | 201 Created (kèm header `Location`) | 400 (thiếu hoặc sai `memberId`), 404 (khoá học hoặc thành viên không tồn tại), 409 (thành viên đã đăng ký khoá này; khoá đã hết chỗ) |
| 3 | Xác nhận đăng ký | PATCH | `/api/v1/registrations/{id}` (body `{"status":"confirmed"}`) | 200 OK | 400 (status không hợp lệ), 404 (phiếu không tồn tại), 409 (phiếu đã huỷ nên không xác nhận được) |
| 4 | Huỷ đăng ký | DELETE | `/api/v1/registrations/{id}` | 204 No Content | 404 (phiếu không tồn tại), 409 (phiếu đã huỷ trước đó) |

Ghi chú thiết kế:
- URI chỉ dùng danh từ số nhiều (`courses`, `registrations`), không chứa động từ; hành động nằm ở method HTTP.
- Phiếu đăng ký thuộc một khoá học nên tạo và xem danh sách đi theo URI lồng nhau `/courses/{courseId}/registrations`; thao tác trên một phiếu cụ thể dùng `/registrations/{id}`.
- Xác nhận dùng PATCH vì chỉ sửa một phần (trường `status`).
- Huỷ dùng DELETE nhưng là xoá mềm: phiếu vẫn còn trong CSDL với `status = 'cancelled'`, nên mã thành công là 204 và không có body.
- Mã 409 dùng cho xung đột trạng thái (đăng ký trùng, khoá đầy, chuyển trạng thái không hợp lệ); mã 400 dùng cho dữ liệu gửi lên sai định dạng.

## 2. JSON mẫu cho "Tạo đăng ký" (mục 2.2)

Dữ liệu mẫu bám theo `sql/02-seed.sql`: thành viên 5 (Võ Em) chưa đăng ký khoá nào, khoá 4 chưa có phiếu nào; thành viên 3 đã đăng ký khoá 2.

### 2.1. Thành công: 201 Created

Request:

```http
POST /api/v1/courses/4/registrations
Content-Type: application/json

{ "memberId": 5 }
```

Response:

```http
HTTP/1.1 201 Created
Location: /api/v1/registrations/8
Content-Type: application/json

{
  "id": 8,
  "memberId": 5,
  "courseId": 4,
  "status": "pending"
}
```

### 2.2. Lỗi trùng đăng ký: 409 Conflict (Problem Details)

Request (thành viên 3 đã có phiếu ở khoá 2):

```http
POST /api/v1/courses/2/registrations
Content-Type: application/json

{ "memberId": 3 }
```

Response:

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://eduhub.example/problems/duplicate-registration",
  "title": "Đăng ký trùng",
  "status": 409,
  "detail": "Thành viên 3 đã đăng ký khoá học 2.",
  "instance": "/api/v1/courses/2/registrations"
}
```

Ý nghĩa các trường: `type` là địa chỉ định danh loại lỗi, `title` là tóm tắt ngắn không đổi theo từng lần lỗi, `status` lặp lại mã HTTP, `detail` mô tả riêng cho lần lỗi này, `instance` là đường dẫn của yêu cầu gây lỗi.
