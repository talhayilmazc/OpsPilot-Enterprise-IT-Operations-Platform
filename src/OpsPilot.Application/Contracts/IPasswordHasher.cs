namespace OpsPilot.Application.Contracts;

public interface IPasswordHasher
{
  (byte[] Hash, byte[] Salt) HashPassword(string password);
  bool Verify(string password, byte[] hash, byte[] salt);
}
