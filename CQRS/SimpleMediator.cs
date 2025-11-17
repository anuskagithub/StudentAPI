using System;

namespace StudentAPI.CQRS;

public class SimpleMediator : IMediator
{
    private readonly IServiceProvider _provider;

    public SimpleMediator(IServiceProvider provider)
    {
        _provider = provider;
    }

    public TResult Send<TRequest, TResult>(TRequest request) where TRequest : class
    {
        if (request is ICommand<TResult>)
        {
            var handlerType = typeof(ICommandHandler<,>).MakeGenericType(request.GetType(), typeof(TResult));
            var handler = _provider.GetService(handlerType);
            var method = handlerType.GetMethod("Handle");
            return (TResult)method!.Invoke(handler, new object[] { request })!;
        }

        if (request is IQuery<TResult>)
        {
            var handlerType = typeof(IQueryHandler<,>).MakeGenericType(request.GetType(), typeof(TResult));
            var handler = _provider.GetService(handlerType);
            var method = handlerType.GetMethod("Handle");
            return (TResult)method!.Invoke(handler, new object[] { request })!;
        }

        throw new Exception("Unknown request type");
    }
}
