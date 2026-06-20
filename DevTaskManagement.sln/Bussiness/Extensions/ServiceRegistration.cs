using Bussiness.Abstract;
using Bussiness.Concrete;
using DataAccess.Abstract;
using DataAccess.Concrete;
using Core.Time;
using Microsoft.Extensions.DependencyInjection;

namespace Bussiness.Extensions;

public static class ServiceRegistration
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<ITaskValidator, TaskValidator>();
        services.AddScoped<ITaskService, TaskService>();

        return services;
    }
}
