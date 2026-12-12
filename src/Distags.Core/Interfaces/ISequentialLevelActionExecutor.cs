namespace Distags.Core.Interfaces;

public interface ISequentialLevelActionExecutor
{
    Task ExecuteSequentialForLevelAsync(long levelId, Func<Task> action, CancellationToken cancellationToken = default);

    Task<TResult> ExecuteSequentialForLevelAsync<TResult>(
        long levelId, Func<Task<TResult>> action, CancellationToken cancellationToken = default);
}
