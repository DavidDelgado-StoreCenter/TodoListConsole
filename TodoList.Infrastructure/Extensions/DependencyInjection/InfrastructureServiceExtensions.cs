using Microsoft.Extensions.DependencyInjection;
using TodoList.Domain.Interfaces;
using TodoList.Domain.Repositories;
using TodoList.Infrastructure.Repositories;

namespace TodoList.Infrastructure.Extensions.DependencyInjection
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Repo in-memory as singleton (shared in-memory store)
            services.AddSingleton<ITodoListRepository, InMemoryTodoListRepository>();

            // Domain aggregate as transient to avoid shared mutable state across resolutions
            services.AddTransient<ITodoList, TodoList.Domain.Aggregates.TodoList>();

            return services;
        }
    }
}