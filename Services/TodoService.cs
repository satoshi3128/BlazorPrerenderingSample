using BlazorPrerenderingSample.Models;

namespace BlazorPrerenderingSample.Services;

public class TodoService : ITodoService
{
    private readonly ILogger<TodoService> _logger;

    public TodoService(ILogger<TodoService> logger)
    {
        _logger = logger;
    }

    public async Task<List<Todo>> GetTodosAsync()
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");

        _logger.LogInformation("[{Timestamp}] GetTodosAsync called", timestamp);
        Console.WriteLine($"[{timestamp}] 🔵 GetTodosAsync called");

        // 2秒待機してAPI呼び出しをシミュレート（わかりやすくするため長めに設定）
        await Task.Delay(2000);

        return new List<Todo>
        {
            new Todo { Id = 1, Title = "Blazorの記事を書く", IsCompleted = false },
            new Todo { Id = 2, Title = "プレレンダリングを理解する", IsCompleted = true },
            new Todo { Id = 3, Title = "PersistentComponentStateを使う", IsCompleted = false }
        };
    }
}
