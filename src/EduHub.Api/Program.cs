using Npgsql;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5000");

// Chuỗi kết nối lấy từ biến môi trường ConnectionStrings__EduHub (không ghi mật khẩu vào mã nguồn).
var connectionString = builder.Configuration.GetConnectionString("EduHub")
    ?? throw new InvalidOperationException("Chưa đặt biến môi trường ConnectionStrings__EduHub.");
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));

var app = builder.Build();

// 1) GET /api/v1/courses/{courseId}/registrations — xem danh sách đăng ký của một khoá học
app.MapGet("/api/v1/courses/{courseId:int}/registrations",
    async (int courseId, HttpContext http, NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();

    await using (var check = new NpgsqlCommand("SELECT 1 FROM courses WHERE id = @courseId", conn))
    {
        check.Parameters.AddWithValue("courseId", courseId);
        if (await check.ExecuteScalarAsync() is null)
            return ProblemResult(http, 404, "course-not-found", "Không tìm thấy khoá học",
                $"Khoá học {courseId} không tồn tại.");
    }

    var list = new List<RegistrationDto>();
    await using var cmd = new NpgsqlCommand(
        "SELECT id, member_id, course_id, status FROM registrations WHERE course_id = @courseId ORDER BY id", conn);
    cmd.Parameters.AddWithValue("courseId", courseId);
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
        list.Add(new RegistrationDto(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetString(3)));

    return Results.Ok(list);
});

// 2) POST /api/v1/courses/{courseId}/registrations — tạo đăng ký mới
app.MapPost("/api/v1/courses/{courseId:int}/registrations",
    async (int courseId, CreateRegistrationRequest body, HttpContext http, NpgsqlDataSource db) =>
{
    if (body.MemberId is null or <= 0)
        return ProblemResult(http, 400, "invalid-request", "Dữ liệu không hợp lệ",
            "Cần gửi memberId là số nguyên dương.");

    await using var conn = await db.OpenConnectionAsync();

    // Khoá học có tồn tại không? Lấy luôn sức chứa.
    int capacity;
    await using (var cap = new NpgsqlCommand("SELECT capacity FROM courses WHERE id = @courseId", conn))
    {
        cap.Parameters.AddWithValue("courseId", courseId);
        if (await cap.ExecuteScalarAsync() is not int c)
            return ProblemResult(http, 404, "course-not-found", "Không tìm thấy khoá học",
                $"Khoá học {courseId} không tồn tại.");
        capacity = c;
    }

    // Khoá còn chỗ không? (không tính phiếu đã huỷ)
    await using (var cnt = new NpgsqlCommand(
        "SELECT COUNT(*) FROM registrations WHERE course_id = @courseId AND status <> 'cancelled'", conn))
    {
        cnt.Parameters.AddWithValue("courseId", courseId);
        var used = Convert.ToInt32(await cnt.ExecuteScalarAsync());
        if (used >= capacity)
            return ProblemResult(http, 409, "course-full", "Khoá học đã hết chỗ",
                $"Khoá học {courseId} đã đủ {capacity} người.");
    }

    try
    {
        await using var ins = new NpgsqlCommand(
            "INSERT INTO registrations (member_id, course_id) VALUES (@memberId, @courseId) RETURNING id, status", conn);
        ins.Parameters.AddWithValue("memberId", body.MemberId.Value);
        ins.Parameters.AddWithValue("courseId", courseId);
        await using var reader = await ins.ExecuteReaderAsync();
        await reader.ReadAsync();
        var dto = new RegistrationDto(reader.GetInt32(0), body.MemberId.Value, courseId, reader.GetString(1));
        return Results.Created($"/api/v1/registrations/{dto.Id}", dto);
    }
    catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
    {
        return ProblemResult(http, 409, "duplicate-registration", "Đăng ký trùng",
            $"Thành viên {body.MemberId} đã đăng ký khoá học {courseId}.");
    }
    catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
    {
        return ProblemResult(http, 404, "member-not-found", "Không tìm thấy thành viên",
            $"Thành viên {body.MemberId} không tồn tại.");
    }
});

app.Run();

// Trả lỗi theo Problem Details (RFC 9457), Content-Type: application/problem+json
static IResult ProblemResult(HttpContext http, int status, string slug, string title, string detail) =>
    Results.Problem(
        detail: detail,
        instance: http.Request.Path,
        statusCode: status,
        title: title,
        type: $"https://eduhub.example/problems/{slug}");

record RegistrationDto(int Id, int MemberId, int CourseId, string Status);
record CreateRegistrationRequest(int? MemberId);
