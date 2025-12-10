using KestrelServiceDemo.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using KestrelServiceDemo.Models.Hid;

namespace KestrelServiceDemo.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
		}

		public DbSet<CommandStatus> CommandStatuses => Set<CommandStatus>();
		public DbSet<IdReport> IdReports => Set<IdReport>();
		public DbSet<Diagnostic> Diagnostics => Set<Diagnostic>();
		public DbSet<CommStatus> CommStatuses => Set<CommStatus>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
