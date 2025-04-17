using AuthenticationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationSystem.DataBase;

public class UserDataContext : DbContext
{
	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		optionsBuilder.UseSqlite("Data Source = DataBase.db");
	}

	public DbSet<User> Users { get; set; }
}