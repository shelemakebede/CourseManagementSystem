using System.Security.Cryptography;
namespace CourseManagement.Api.Services;
public interface IPasswordService { string Hash(string password); bool Verify(string password,string hash); }
public sealed class PasswordService : IPasswordService
{
 public string Hash(string password) { var salt=RandomNumberGenerator.GetBytes(16); var derived=Rfc2898DeriveBytes.Pbkdf2(password,salt,210000,HashAlgorithmName.SHA256,32); return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(derived)}"; }
 public bool Verify(string password,string hash) { try { var p=hash.Split(':'); if(p.Length!=2)return false; var salt=Convert.FromBase64String(p[0]); var expected=Convert.FromBase64String(p[1]); var actual=Rfc2898DeriveBytes.Pbkdf2(password,salt,210000,HashAlgorithmName.SHA256,32); return CryptographicOperations.FixedTimeEquals(actual,expected); } catch { return false; } }
}
