using Microsoft.EntityFrameworkCore;

namespace Haversack.Infrastructure.Core.Common.Saving.Tracking;

public interface IAggregateFlusher : IStagedOnContext
{
    void FlushTo(DbContext context);

    void RefreshFromStore();

    void Clear();
}
