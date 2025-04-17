using System.ComponentModel.DataAnnotations;

namespace AuthenticationSystem.Models;

public class User
{
	[Key]
	public Guid    Id         { get; set; } = Guid.NewGuid();
	public string? Name       { get; set; }
	public string? Email      { get; set; }
	public string? Password   { get; set; }
	public string? TwoAuthKey { get; set; }
}