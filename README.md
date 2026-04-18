# BÁO CÁO BÀI KIỂM TRA SỐ 3 - API VÀ ỨNG DỤNG
## Đề tài: Xây dựng chuyên trang quản lý Facebook Fanpage qua Graph API

---

### 1. THÔNG TIN SINH VIÊN
* **Họ và tên:** [Họ tên sinh viên]
* **Mã sinh viên:** [Mã sinh viên]
* **Lớp:** [Lớp sinh viên]
* **Học phần:** Phát triển API và Ứng dụng

---

### 2. GIỚI THIỆU DỰ ÁN
Dự án tập trung vào việc áp dụng các kiến thức về ASP.NET Core Web API để kết nối và lập trình tương tác với Facebook Graph API. Hệ thống cho phép quản trị viên fanpage thực hiện các tác vụ quản lý bài viết, theo dõi tương tác và phân tích dữ liệu tăng trưởng của trang một cách tự động thông qua các giao thức HTTP.

---

### 3. CÔNG NGHỆ VÀ MÔ HÌNH KIẾN TRÚC
* **Backend Framework:** .NET 9.0 (ASP.NET Core Web API)
* **Kiến trúc:** Controller-Service Pattern nhằm tách biệt logic xử lý và tầng giao thức.
* **Thư viện chính:**
    * `HttpClient`: Kết nối và gửi request đến Facebook Graph API.
    * `System.Text.Json.Nodes`: Xử lý dữ liệu JSON linh hoạt từ Facebook.
    * `Options Pattern`: Quản lý cấu hình Access Token và API Version tập trung.
* **Tài liệu API:** Tích hợp Swagger OpenAPI để đặc tả và thử nghiệm trực tiếp các Endpoint.

---

### 4. DANH SÁCH CÁC CHỨC NĂNG ĐÃ HOÀN THÀNH
Hệ thống đã thực hiện đầy đủ các yêu cầu của bài thực hành số 3:

| STT | Chức năng | Phương thức | Endpoint |
| :--- | :--- | :--- | :--- |
| 1 | Truy xuất thông tin cơ bản của Page | `GET` | `/api/page/{pageId}` |
| 2 | Lấy danh sách toàn bộ bài viết trên Page | `GET` | `/api/page/{pageId}/posts` |
| 3 | Đăng bài viết (status/link) mới lên Page | `POST` | `/api/page/{pageId}/posts` |
| 4 | Xóa bài viết trên Page theo ID | `DELETE` | `/api/page/post/{postId}` |
| 5 | Truy xuất danh sách bình luận (Comments) | `GET` | `/api/page/post/{postId}/comments` |
| 6 | Truy xuất danh sách lượt thích (Likes) | `GET` | `/api/page/post/{postId}/likes` |
| 7 | Xem chỉ số tăng trưởng (Insights) | `GET` | `/api/page/{pageId}/insights` |

---

### 5. HƯỚNG DẪN KIỂM TRÁ (VERIFICATION GUIDE)

#### Đối với Giảng viên chấm bài:
1. **Cấu hình:** Cập nhật PageAccessToken hợp lệ tại file `appsettings.json`.
2. **Khởi chạy:** Mở Terminal tại thư mục `/BaiKT3.Api` và thực hiện lệnh `dotnet run`.
3. **Giao diện thử nghiệm:** 
   * Truy cập: **`http://localhost:5261/swagger/index.html`** để thực hiện các yêu cầu trực tiếp từ trình duyệt.
   * Giao diện đã được thiết lập sẵn các tham số đầu vào tương ứng với từng chức năng để thuận tiện cho việc kiểm soát.
4. **Kiểm tra luồng (REST Client):** Có thể sử dụng file `BaiKT3.Api.http` đi kèm trong source code để chạy các kịch bản kiểm tra đã được viết sẵn cho từng endpoint.

---

### 6. KẾT QUẢ VÀ ĐÁNH GIÁ
* Ứng dụng xử lý tốt các trường hợp lỗi từ Facebook Graph API (Token hết hạn, sai ID, thiếu quyền) và trả về thông báo lỗi chi tiết cho client.
* Đảm bảo tính nhất quán của dữ liệu khi đăng và xóa nội dung.
* Đáp ứng đầy đủ các tiêu chuẩn về thiết kế API RESTful.
