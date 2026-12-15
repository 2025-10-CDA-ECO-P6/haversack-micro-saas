using FluentValidation;
using Haversack.Application.Core.Common.Results;
using Haversack.Application.Core.Common.UseCases;
using Mediator;

namespace Haversack.Application.Auth.UnitTests.TestDoubles;

internal sealed class ValidatedHandler<TMessage, TResponse>(
    MessageHandlerDelegate<TMessage, TResponse> handler,
    IValidator<TMessage> validator)
    where TMessage : notnull, IMessage
    where TResponse : IFailable<TResponse>
{
    public ValueTask<TResponse> Handle(TMessage message, CancellationToken cancellationToken) =>
        new ValidationBehaviour<TMessage, TResponse>([validator]).Handle(message, handler, cancellationToken);
}
