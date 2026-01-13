using OpsPilot.Application.Contracts;

namespace OpsPilot.Infrastructure.Clock;

public sealed class SystemClock : IClock
{
  public DateTime UtcNow => DateTime.UtcNow;
}
