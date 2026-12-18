namespace LibraryOOP.Interfaces;

// INTERFACE: chỉ khai báo "hợp đồng" (cần làm gì), không có cách làm.
// Service phụ thuộc vào interface này, không phụ thuộc vào cách lưu cụ thể
// (nguyên lý Dependency Inversion trong SOLID).
public interface IRepository<T> where T : class
{
    void Add(T item);
    IReadOnlyList<T> GetAll();
    T? FindBy(Func<T, bool> predicate);
}
