-- sql/03-queries.sql

-- (a) Họ tên thành viên và tên khoá học của các phiếu confirmed, sắp xếp theo họ tên.
SELECT m.full_name, c.title
FROM registrations r
JOIN members m ON m.id = r.member_id
JOIN courses c ON c.id = r.course_id
WHERE r.status = 'confirmed'
ORDER BY m.full_name;

-- (b) Số phiếu đăng ký của từng khoá học, kể cả khoá chưa có phiếu nào.
-- Dùng LEFT JOIN để giữ khoá không có phiếu (JOIN thường sẽ loại khoá đó);
-- COUNT(r.id) chỉ đếm hàng có phiếu nên khoá rỗng cho kết quả 0.
SELECT c.title, COUNT(r.id) AS so_dang_ky
FROM courses c
LEFT JOIN registrations r ON r.course_id = c.id
GROUP BY c.id, c.title
ORDER BY c.id;

-- (c) Các thành viên chưa đăng ký khoá nào.
-- LEFT JOIN rồi giữ hàng không khớp (r.id IS NULL).
SELECT m.id, m.full_name, m.email
FROM members m
LEFT JOIN registrations r ON r.member_id = m.id
WHERE r.id IS NULL;
