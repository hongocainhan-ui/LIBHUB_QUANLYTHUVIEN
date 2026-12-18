// ===== LỚP GỌI API (tầng giao tiếp với backend) =====

// Địa chỉ gốc của Web API (project 2 chạy ở cổng 5000)
const API_BASE = 'http://localhost:5000/api';

// Hàm dùng chung cho mọi request: đặt header JSON, xử lý lỗi thống nhất
async function apiRequest(path, options = {}) {
  const response = await fetch(API_BASE + path, {
    headers: { 'Content-Type': 'application/json' },
    ...options
  });

  // 204 No Content: thành công nhưng không có dữ liệu trả về
  if (response.status === 204) return null;

  // Đọc body dạng JSON; nếu không đọc được thì coi như null
  const data = await response.json().catch(() => null);

  if (!response.ok) {
    // Backend trả { message: "..." } khi tự kiểm soát lỗi,
    // hoặc { title: "..." } khi lỗi kiểm tra dữ liệu tự động
    const msg = (data && (data.message || data.title)) || `Lỗi HTTP ${response.status}`;
    throw new Error(msg);
  }
  return data;
}

// Nhóm hàm gọi API theo từng thực thể
const bookApi = {
  list: (keyword = '') =>
    apiRequest('/books' + (keyword ? '?keyword=' + encodeURIComponent(keyword) : '')),
  create: (book) =>
    apiRequest('/books', { method: 'POST', body: JSON.stringify(book) }),
  remove: (id) =>
    apiRequest(`/books/${id}`, { method: 'DELETE' })
};

const memberApi = {
  list: () => apiRequest('/members'),
  create: (member) =>
    apiRequest('/members', { method: 'POST', body: JSON.stringify(member) }),
  remove: (id) =>
    apiRequest(`/members/${id}`, { method: 'DELETE' })
};

const loanApi = {
  list: () => apiRequest('/loans'),
  borrow: (bookId, memberId) =>
    apiRequest('/loans/borrow', { method: 'POST', body: JSON.stringify({ bookId, memberId }) }),
  giveBack: (loanId) =>
    apiRequest(`/loans/${loanId}/return`, { method: 'POST' })
};
