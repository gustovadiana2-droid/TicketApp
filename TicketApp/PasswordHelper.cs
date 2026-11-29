using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TicketApp
{
	internal class PasswordHelper
	{
		public static string GetSalt(int size = 32)
		{
			byte[] buf = new byte[size];
			using (var rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(buf);
			}
			return BitConverter.ToString(buf).Replace("-", "");
		}

		public static string HashPassword(string password, string salt)
		{
			using (var sha = SHA256.Create())
			{
				byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
				return BitConverter.ToString(bytes).Replace("-", "");
			}
		}

		public static bool Verify(string password, string salt, string hashFromDb)
		{
			string newHash = HashPassword(password, salt);
			return newHash.Equals(hashFromDb);
		}
	}
}
