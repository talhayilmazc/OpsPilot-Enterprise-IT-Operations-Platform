namespace OpsPilot.Application.Contracts;

public interface IClock
{
  DateTime UtcNow { get; }
}
