using System.DirectoryServices;
using BCrypt.Net;
using MVCBankingSystem.Data;
namespace MVCBankingSystem
{
	public class DataSeeder
	{
		public static void SeedAdmin(ApplicationDbContext db)
		{
			if (!db.Users.Any(u => u.Role == "Admin"))
			{
				db.Users.Add(new Models.User
				{
					Email = "Admin@gmail.com",
					Password = "Admin@123",
					Role = "Admin",
					HashPassword = BCrypt.Net.BCrypt.HashPassword("Admin@123")
				});
				db.SaveChanges();
			}
		}
	}
}
