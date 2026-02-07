using TodoApi.Models;

namespace TodoApi.Services
{
    public interface ITodoService
    {
        IEnumerable<TodoItem> GetAll();
        TodoItem? GetById(int id);
        TodoItem Create(string title);
        bool Update(int id, string title, bool isCompleted);
        bool Delete(int id);
    }
}
