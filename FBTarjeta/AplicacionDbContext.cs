using Microsoft.EntityFrameworkCore;
using FBTarjeta.Models;

namespace FBTarjeta.Data
{
	public class AplicacionDbContext : DbContext
	{
		public AplicacionDbContext(DbContextOptions<AplicacionDbContext> options)
			: base(options)
		{
		}

		public DbSet<TarjetaCredito> TarjetasCredito { get; set; }
	}
}