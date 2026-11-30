using Microsoft.VisualStudio.TestTools.UnitTesting;
using TicketApp;

namespace TicketApp.Tests
{
	[TestClass]
	public class PasswordHelperTests
	{
		[TestMethod]
		public void GetSalt_ReturnsNonEmptySalt()
		{
			string salt = PasswordHelper.GetSalt();

			Assert.IsFalse(string.IsNullOrEmpty(salt));
			Assert.AreEqual(64, salt.Length);
		}

		[TestMethod]
		public void Verify_ReturnsTrueForCorrectPassword()
		{
			string password = "TestPassword123";
			string salt = PasswordHelper.GetSalt();
			string hash = PasswordHelper.HashPassword(password, salt);

			Assert.IsTrue(
				PasswordHelper.Verify(password, salt, hash)
			);
		}

		[TestMethod]
		public void Verify_ReturnsFalseForIncorrectPassword()
		{
			string password = "TestPassword123";
			string salt = PasswordHelper.GetSalt();
			string hash = PasswordHelper.HashPassword(password, salt);

			Assert.IsFalse(
				PasswordHelper.Verify("WrongPassword", salt, hash)
			);
		}
	}
}