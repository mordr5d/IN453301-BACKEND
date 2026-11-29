-- sql/02-seed.sql: dữ liệu mẫu (chạy sau 01-schema.sql)
INSERT INTO members (full_name, email) VALUES
    ('Nguyễn An',   'an@dthu.edu.vn'),
    ('Trần Bình',   'binh@dthu.edu.vn'),
    ('Lê Cường',    'cuong@dthu.edu.vn'),
    ('Phạm Dung',   'dung@dthu.edu.vn'),
    ('Võ Em',       'em@dthu.edu.vn');   -- Võ Em chưa đăng ký khoá nào

INSERT INTO courses (title, capacity) VALUES
    ('Lập trình Web',      40),
    ('Cơ sở dữ liệu',      30),
    ('Lập trình Back End', 25),
    ('Trí tuệ nhân tạo',   20);          -- chưa có phiếu nào

INSERT INTO registrations (member_id, course_id, status) VALUES
    (1, 1, 'confirmed'),
    (1, 2, 'pending'),
    (2, 1, 'confirmed'),
    (2, 3, 'cancelled'),
    (3, 2, 'confirmed'),
    (4, 3, 'pending'),
    (4, 1, 'cancelled');
