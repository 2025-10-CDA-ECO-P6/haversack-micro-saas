using Microsoft.EntityFrameworkCore;

namespace Haversack.Infrastructure.Core.Common.Saving.Tracking;

public interface IStagedOnContext
{
    bool IsStagedOn(DbContext context);
}
