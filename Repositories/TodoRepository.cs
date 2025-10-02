using System.Xml.Linq;
using TodoApi.Models;

namespace TodoApi.Repositories
{

    public static class TodoRepository
    {
        // In-memory data store
        private static List<TodoItem> _todos = new List<TodoItem>
        {
            new TodoItem { Id = 1, Title = "Learn ASP.NET Core", IsCompleted = false },
            new TodoItem { Id = 2, Title = "Build To-Do API", IsCompleted = true },
            new TodoItem { Id = 3, Title = "Test API with Postman", IsCompleted = false }
        };

        public static List<TodoItem> GetAll() => _todos;

        public static TodoItem? GetById(int id) => _todos.FirstOrDefault(t => t.Id == id);

        public static void Add(TodoItem todo)
        {
            todo.Id = _todos.Any() ? _todos.Max(t => t.Id) + 1 : 1;
            _todos.Add(todo);
        }

        public static void Update(TodoItem todo)
        {
            var existing = GetById(todo.Id);
            if (existing != null)
            {
                existing.Title = todo.Title;
                existing.IsCompleted = todo.IsCompleted;
            }
        }

        public static void Delete(int id)
        {
            var todo = GetById(id);
            if (todo != null)
            {
                _todos.Remove(todo);
            }
        }
    }
}
