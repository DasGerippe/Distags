using Distags.Core.Commands;
using Distags.Core.Queries;

namespace Distags.Core;

public interface IRequestDispatcher
{
    Task<TResult> DispatchAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default);

    Task DispatchAsync(ICommand command, CancellationToken cancellationToken = default);

    Task<TResult> DispatchAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);
}
