using Haversack.Application.Core.Common.Ports;
using Microsoft.EntityFrameworkCore;

namespace Haversack.Infrastructure.Core.Common.Saving;

public interface IContextUnitOfWork<TContext> : IUnitOfWork
    where TContext : DbContext;
