using BlazorPrerenderingSample.Models;

namespace BlazorPrerenderingSample.Services;

public interface ITodoService
{
    Task<List<Todo>> GetTodosAsync();
}
