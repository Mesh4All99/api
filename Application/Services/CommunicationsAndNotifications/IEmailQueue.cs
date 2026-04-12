using Domain_Layer.Entities;

namespace Application_Layer.Services;

public interface IEmailQueue {
    void Enqueue(Func<IServiceProvider, Task> workItem);
    Task<Func<IServiceProvider, Task>> DequeueAsync(CancellationToken cancellationToken);
}