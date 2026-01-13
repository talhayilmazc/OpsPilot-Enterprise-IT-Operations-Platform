using OpsPilot.Application.Contracts;
using System.Security.Cryptography;

namespace OpsPilot.Infrastructure.Security;

public sealed class PasswordHasher : IPasswordHasher
{
  public (byte[] Hash, byte[] Salt) HashPassword(string password)
  {
    var salt = RandomNumberGenerator.GetBytes(16);
    var hash = Rfc2898DeriveBytes.Pbkdf2(
      password: password,
      salt: salt,
      iterations: 100_000,
      hashAlgorithm: HashAlgorithmName.SHA256,
      outputLength: 32);

    return (hash, salt);
  }

  public bool Verify(string password, byte[] hash, byte[] salt)
  {
    var computed = Rfc2898DeriveBytes.Pbkdf2(
      password: password,
      salt: salt,
      iterations: 100_000,
      hashAlgorithm: HashAlgorithmName.SHA256,
      outputLength: 32);

    return CryptographicOperations.FixedTimeEquals(computed, hash);
  }
}
