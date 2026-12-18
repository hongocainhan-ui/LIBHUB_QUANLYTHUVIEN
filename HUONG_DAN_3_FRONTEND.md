# PHẦN 3: FRONTEND – HTML, CSS, JAVASCRIPT

## 1. Mục tiêu

- Viết HTML có cấu trúc ngữ nghĩa, form và bảng dữ liệu.
- Dùng CSS để bố cục bằng **Flexbox**, tạo kiểu nút, bảng, thông báo.
- Dùng JavaScript để thao tác **DOM**, xử lý **sự kiện**.
- Gọi API bất đồng bộ bằng **fetch + async/await**.
- Hiểu và phòng tránh **XSS** khi hiển thị dữ liệu.

## 2. Kiến thức nền tảng

### 2.1. HTML
- Cấu trúc: `<header>`, `<main>`, `<section>`, `<form>`, `<table>`.
- Thuộc tính `id` để JS tìm phần tử, `class` để CSS tạo kiểu, `data-*` để lưu dữ liệu phụ (ví dụ `data-section`).
- `required`, `type="email"`: trình duyệt tự kiểm tra cơ bản trước khi gửi.

### 2.2. CSS
- **Flexbox** (`display: flex`): sắp xếp phần tử theo một hàng hoặc một cột. Dùng cho thanh điều hướng và form.
- **Class ẩn/hiện**: `.section { display: none }` và `.section.active { display: block }`. JS chỉ cần đổi class.
- **Box model**: `box-sizing: border-box` giúp tính kích thước dễ hơn.

### 2.3. JavaScript
- **DOM**: `document.getElementById`, `querySelectorAll`, `innerHTML`, `classList`.
- **Sự kiện**: `addEventListener('click' | 'submit' | 'input', ...)`.
- **Hàm mũi tên** `() => ...` và **template literal** `` `Xin chào ${ten}` ``.
- **map + join**: biến mảng dữ liệu thành chuỗi HTML.
- **fetch**: gửi HTTP request, trả về `Promise`.
- **async/await**: viết code bất đồng bộ như code tuần tự.
- **Promise.all**: chạy nhiều request song song rồi chờ tất cả.

### 2.4. Luồng hoạt động của toàn hệ thống

```mermaid
sequenceDiagram
    participant U as Người dùng
    participant H as index.html + app.js
    participant A as api.js (apiRequest)
    participant B as Backend (localhost:5000)
    participant D as SQLite
    U->>H: Bấm "Mượn sách"
    H->>A: loanApi.borrow(bookId, memberId)
    A->>B: POST /api/loans/borrow (JSON)
    B->>D: Kiểm tra và ghi phiếu mượn
    D-->>B: OK
    B-->>A: 200 OK (Loan)
    A-->>H: Trả dữ liệu
    H->>U: Thông báo thành công, tải lại bảng
```

### 2.5. Bảo mật: XSS (Cross-Site Scripting)
Nếu tên sách là `<img src=x onerror=alert(1)>` và ta chèn thẳng vào `innerHTML`, đoạn mã sẽ chạy trên trình duyệt của người khác.

Hàm `escapeHtml()` trong `app.js` dùng `textContent` để biến ký tự `<` thành văn bản, nên dữ liệu được hiển thị như chữ thường.

### 2.6. CORS
Frontend chạy ở một địa chỉ (ví dụ `http://127.0.0.1:5500`) khác backend (`http://localhost:5000`), trình duyệt sẽ chặn nếu backend không cho phép. Backend đã bật `AllowAnyOrigin()` để việc học không gặp lỗi này.

## 3. Cấu trúc thư mục

```
3-LibraryWeb/
├── index.html       # Cấu trúc trang: thanh điều hướng + 3 phần (Sách, Độc giả, Mượn/Trả)
├── css/
│   └── style.css    # Giao diện
└── js/
    ├── api.js       # Tầng gọi API: apiRequest, bookApi, memberApi, loanApi
    └── app.js       # Tầng giao diện: hiển thị, sự kiện, xử lý form
```

**Nguyên tắc tách file:** `api.js` chỉ lo việc gọi mạng, `app.js` chỉ lo việc hiển thị. Nhờ vậy khi đổi API, bạn chỉ sửa `api.js`.

## 4. Các bước thực hiện

**Bước 1. Chạy backend trước** (project 2): `dotnet run` và đảm bảo `http://localhost:5000/api/books` có dữ liệu.

**Bước 2. Mở frontend**, có hai cách:
- Cách 1: Nhấp đúp `index.html` (đơn giản nhất).
- Cách 2: Dùng extension **Live Server** trong VS Code, hoặc chạy:
  ```bash
  cd 3-LibraryWeb
  python -m http.server 8080
  ```
  Rồi mở `http://localhost:8080`.

**Bước 3. Đọc `index.html`**: tìm các `<section>`, `<form>`, `<table>`. Ghi chú: `id` nào được JS dùng.

**Bước 4. Đọc `api.js`**: giải thích tại sao `apiRequest` tự động đọc lỗi từ backend (`data.message`).

**Bước 5. Đọc `app.js`** theo từng phần: Điều hướng → Sách → Độc giả → Mượn/Trả → Khởi động.

**Bước 6. Thực hành**: thử thêm sách, tìm kiếm, mượn, trả. Quan sát tab **Network** (F12) để thấy request và response.

## 5. Kịch bản kiểm thử

| # | Thao tác | Kết quả mong đợi |
|---|----------|------------------|
| 1 | Mở trang | Hiện danh sách 4 sách, tab "Sách" đang active |
| 2 | Gõ "Cơ sở" vào ô tìm kiếm | Chỉ còn sách "Cơ sở dữ liệu" |
| 3 | Thêm sách với ISBN đã có | Thông báo lỗi màu đỏ |
| 4 | Xóa sách có trạng thái "Còn" | Hộp thoại xác nhận, sách biến mất |
| 5 | Thêm độc giả với email trùng | Thông báo lỗi "Email này đã được đăng ký" |
| 6 | Mượn sách, bảng phiếu mượn cập nhật | Thông báo xanh, sách chuyển thành "Đang mượn" |
| 7 | Mượn cuốn thứ 4 của sinh viên | Thông báo lỗi vượt hạn mức |
| 8 | Trả sách | Trạng thái chuyển thành "Đã trả" |
| 9 | Tắt backend rồi thao tác | Thông báo lỗi kết nối (không bị treo) |
| 10 | Nhập tên sách có `<b>abc</b>` | Hiển thị đúng chữ, không in đậm |

## 6. Câu hỏi ôn tập

1. Vì sao `<form>` cần `e.preventDefault()`? Chuyện gì xảy ra nếu bỏ dòng này?
2. Phân biệt `id`, `class` và `data-*`. Mỗi loại dùng khi nào?
3. Flexbox giải quyết vấn đề gì? Thuộc tính `flex-wrap` có tác dụng gì trong `.card-form`?
4. `async` và `await` giúp gì so với viết `.then()` lồng nhau?
5. `Promise.all` khác gì khi gọi `await` lần lượt ba API?
6. `map(...).join('')` làm gì? Vì sao không dùng vòng `for` cộng dồn chuỗi?
7. Hàm `escapeHtml` ngăn điều gì? Vì sao `textContent` an toàn hơn `innerHTML`?
8. Vì sao `deleteBook` được gắn bằng `onclick="deleteBook(...)"` mà không dùng `addEventListener`? Khi nào nên dùng cách nào?
9. CORS là gì? Nếu backend không bật CORS, thông báo lỗi trên trình duyệt sẽ thế nào?
10. Vì sao `api.js` được tải trước `app.js` trong `index.html`?

**Gợi ý đáp án ngắn:**
1. Ngăn trình duyệt tải lại trang khi gửi form, để JS xử lý bằng fetch.
2. `id`: duy nhất, dùng để tìm phần tử; `class`: dùng chung cho nhiều phần tử, để tạo kiểu; `data-*`: lưu dữ liệu phụ, ví dụ `data-section`.
3. Sắp xếp phần tử linh hoạt theo hàng hoặc cột; `flex-wrap` cho phép xuống dòng khi hết chỗ.
4. Code bất đồng bộ dễ đọc và xử lý lỗi bằng `try/catch`.
5. `Promise.all` gọi song song, nhanh hơn; gọi `await` lần lượt phải chờ từng cái.
6. Tạo ra mảng chuỗi HTML rồi ghép lại. Cách này gọn và ít lỗi hơn.
7. Ngăn mã độc chạy trên trình duyệt. `textContent` coi dữ liệu là chữ thuần.
8. Thuộc tính `onclick` gọi hàm toàn cục, tiện khi tạo lại bảng bằng `innerHTML`. `addEventListener` tốt hơn khi cần kiểm soát chặt hơn hoặc tránh hàm toàn cục.
9. CORS là cơ chế bảo mật của trình duyệt, chặn trang web khác nguồn gọi API. Nếu không bật, trình duyệt báo lỗi CORS và không lấy được dữ liệu.
10. Vì `app.js` dùng hàm `apiRequest`, `bookApi`... được định nghĩa trong `api.js`.

## 7. Bài tập mở rộng

1. **Sửa sách**: thêm nút "Sửa" và form điền sẵn dữ liệu, gọi `PUT /api/books/{id}`.
2. **Hộp thoại (modal)**: thay `confirm()` bằng một hộp thoại tự làm bằng HTML/CSS.
3. **Phân trang**: hiển thị 5 dòng mỗi trang, có nút "Trước" và "Sau".
4. **Thống kê**: thêm thẻ (card) hiển thị tổng số sách, số đang mượn, số quá hạn.
5. **Chế độ tối**: dùng CSS variables và nút chuyển đổi.
6. **Tìm kiếm độc giả**: thêm ô tìm kiếm giống phần sách.
7. **Responsive**: dùng `@media (max-width: 600px)` để bảng và form hiển thị tốt trên điện thoại.
