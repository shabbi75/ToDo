using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Services
{
    public class InMemoryTodoRepository : ITodoRepository
    {
        private readonly ConcurrentDictionary<Guid, TodoItem> _store = new();

        public Task<IEnumerable<TodoItem>> GetAllAsync()
        {
            var items = _store.Values.OrderBy(t => t.CreatedAt).ToList();
            return Task.FromResult((IEnumerable<TodoItem>)items);
        }

        public Task<TodoItem> AddAsync(string title)
        {
            var item = new TodoItem { Title = title };
            _store[item.Id] = item;
            return Task.FromResult(item);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            return Task.FromResult(_store.TryRemove(id, out _));
        }
    }
}
