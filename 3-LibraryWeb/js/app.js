// ===== LOGIC GIAO DIỆN (DOM, sự kiện, hiển thị dữ liệu) =====

// ---------- Tiện ích ----------

// Chống XSS: chuyển ký tự đặc biệt (<, >, &...) thành văn bản thường.
// textContent gán dữ liệu như chữ thuần, không để trình duyệt hiểu thành HTML.
function escapeHtml(text) {
  const div = document.createElement('div');
  div.textContent = text ?? '';
  return div.innerHTML;
}

// Lấy giá trị đã cắt khoảng trắng của một ô trong form
function fieldValue(form, name) {
  return form.elements[name].value.trim();
}

// Hiển thị thông báo, tự ẩn sau 3 giây
function showMessage(text, type = 'success') {
  const box = document.getElementById('message');
  box.textContent = text;
  box.className = 'message ' + type;
  setTimeout(() => box.classList.add('hidden'), 3000);
}

// Bắt lỗi chung cho các thao tác bất đồng bộ
function handleError(err) {
  showMessage(err.message, 'error');
}

// ---------- Điều hướng giữa các phần ----------

document.querySelectorAll('.nav-btn').forEach(btn => {
  btn.addEventListener('click', () => showSection(btn.dataset.section));
});

function showSection(name) {
  document.querySelectorAll('.nav-btn')
    .forEach(b => b.classList.toggle('active', b.dataset.section === name));
  document.querySelectorAll('.section')
    .forEach(s => s.classList.toggle('active', s.id === name));
  refreshSection(name);
}

async function refreshSection(name) {
  try {
    if (name === 'books') await loadBooks();
    if (name === 'members') await loadMembers();
    if (name === 'loans') await loadLoans();
  } catch (err) {
    handleError(err);
  }
}

// ---------- PHẦN SÁCH ----------

async function loadBooks() {
  const keyword = document.getElementById('book-search').value.trim();
  const books = await bookApi.list(keyword);

  // map: biến mảng dữ liệu thành mảng chuỗi HTML; join: ghép thành một chuỗi
  document.getElementById('book-table').innerHTML = books.map(b => `
    <tr>
      <td>${b.id}</td>
      <td>${escapeHtml(b.title)}</td>
      <td>${escapeHtml(b.author)}</td>
      <td>${escapeHtml(b.isbn)}</td>
      <td><span class="badge ${b.isAvailable ? 'ok' : 'busy'}">
        ${b.isAvailable ? 'Còn' : 'Đang mượn'}</span></td>
      <td><button class="danger" onclick="deleteBook(${b.id})">Xóa</button></td>
    </tr>`).join('');
}

document.getElementById('book-form').addEventListener('submit', async (e) => {
  e.preventDefault();   // chặn hành vi mặc định: tải lại trang khi submit
  const form = e.target;
  try {
    await bookApi.create({
      title: fieldValue(form, 'title'),
      author: fieldValue(form, 'author'),
      isbn: fieldValue(form, 'isbn')
    });
    form.reset();
    showMessage('Đã thêm sách.');
    await loadBooks();
  } catch (err) {
    handleError(err);
  }
});

// Tìm kiếm: tải lại danh sách mỗi khi người dùng gõ
document.getElementById('book-search').addEventListener('input', () => {
  loadBooks().catch(handleError);
});

// Hàm gắn vào onclick trong HTML nên phải là hàm toàn cục (global)
async function deleteBook(id) {
  if (!confirm('Bạn có chắc muốn xóa sách này?')) return;
  try {
    await bookApi.remove(id);
    showMessage('Đã xóa sách.');
    await loadBooks();
  } catch (err) {
    handleError(err);
  }
}

// ---------- PHẦN ĐỘC GIẢ ----------

async function loadMembers() {
  const members = await memberApi.list();
  document.getElementById('member-table').innerHTML = members.map(m => `
    <tr>
      <td>${m.id}</td>
      <td>${escapeHtml(m.fullName)}</td>
      <td>${escapeHtml(m.email)}</td>
      <td>${m.type === 'Teacher' ? 'Giảng viên' : 'Sinh viên'}</td>
      <td>${escapeHtml(m.info)}</td>
      <td><button class="danger" onclick="deleteMember(${m.id})">Xóa</button></td>
    </tr>`).join('');
}

document.getElementById('member-form').addEventListener('submit', async (e) => {
  e.preventDefault();
  const form = e.target;
  try {
    await memberApi.create({
      fullName: fieldValue(form, 'fullName'),
      email: fieldValue(form, 'email'),
      type: fieldValue(form, 'type'),
      info: fieldValue(form, 'info')
    });
    form.reset();
    showMessage('Đã thêm độc giả.');
    await loadMembers();
  } catch (err) {
    handleError(err);
  }
});

async function deleteMember(id) {
  if (!confirm('Bạn có chắc muốn xóa độc giả này?')) return;
  try {
    await memberApi.remove(id);
    showMessage('Đã xóa độc giả.');
    await loadMembers();
  } catch (err) {
    handleError(err);
  }
}

// ---------- PHẦN MƯỢN / TRẢ ----------

async function loadLoans() {
  // Promise.all: gọi song song ba API rồi chờ tất cả xong
  const [books, members, loans] = await Promise.all([
    bookApi.list(),
    memberApi.list(),
    loanApi.list()
  ]);

  // Chỉ đưa vào ô chọn những sách còn trong kho
  document.getElementById('loan-book').innerHTML = books
    .filter(b => b.isAvailable)
    .map(b => `<option value="${b.id}">${escapeHtml(b.title)}</option>`)
    .join('');

  document.getElementById('loan-member').innerHTML = members
    .map(m => `<option value="${m.id}">${escapeHtml(m.fullName)}</option>`)
    .join('');

  const today = new Date().toISOString().slice(0, 10);   // dạng yyyy-mm-dd

  document.getElementById('loan-table').innerHTML = loans.map(l => {
    // So sánh chuỗi ngày theo định dạng yyyy-mm-dd là đúng thứ tự thời gian
    const overdue = !l.returnDate && l.dueDate.slice(0, 10) < today;
    const status = l.returnDate ? 'Đã trả' : (overdue ? 'Quá hạn' : 'Đang mượn');
    const action = l.returnDate
      ? ''
      : `<button onclick="returnBook(${l.id})">Trả sách</button>`;

    return `
    <tr>
      <td>${escapeHtml(l.book.title)}</td>
      <td>${escapeHtml(l.member.fullName)}</td>
      <td>${l.borrowDate.slice(0, 10)}</td>
      <td>${l.dueDate.slice(0, 10)}</td>
      <td>${status}</td>
      <td>${action}</td>
    </tr>`;
  }).join('');
}

document.getElementById('loan-form').addEventListener('submit', async (e) => {
  e.preventDefault();
  const bookId = Number(document.getElementById('loan-book').value);
  const memberId = Number(document.getElementById('loan-member').value);

  if (!bookId || !memberId) {
    showMessage('Vui lòng chọn sách và độc giả.', 'error');
    return;
  }
  try {
    await loanApi.borrow(bookId, memberId);
    showMessage('Mượn sách thành công.');
    await loadLoans();
  } catch (err) {
    handleError(err);
  }
});

async function returnBook(loanId) {
  try {
    await loanApi.giveBack(loanId);
    showMessage('Trả sách thành công.');
    await loadLoans();
  } catch (err) {
    handleError(err);
  }
}

// ---------- KHỞI ĐỘNG ----------
showSection('books');
