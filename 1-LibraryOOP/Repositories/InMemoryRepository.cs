using LibraryOOP.Interfaces;

namespace LibraryOOP.Repositories;

// Triển khai cụ thể của IRepository bằng List trong bộ nhớ.
// Sau này có thể viết FileRepository hoặc SqlRepository mà KHÔNG phải sửa LibraryService.
public class InMemoryRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    // Trả về bản chỉ đọc để bên ngoài không sửa được danh sách gốc
    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public T? FindBy(Func<T, bool> predicate) => _items.FirstOrDefault(predicate);
}
