using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace ComputerInventory
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=DatabaseHelper")
        {
        }

        public virtual DbSet<Departments> Departments { get; set; }
        public virtual DbSet<Devices> Devices { get; set; }
        public virtual DbSet<DeviceStatuses> DeviceStatuses { get; set; }
        public virtual DbSet<DeviceTypes> DeviceTypes { get; set; }
        public virtual DbSet<Employees> Employees { get; set; }
        public virtual DbSet<Positions> Positions { get; set; }
        public virtual DbSet<TransferHistory> TransferHistory { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employees>()
                .HasMany(e => e.Devices)
                .WithOptional(e => e.Employees)
                .HasForeignKey(e => e.CurrentEmployeeID);

            modelBuilder.Entity<Employees>()
                .HasMany(e => e.TransferHistory)
                .WithOptional(e => e.Employees)
                .HasForeignKey(e => e.FromEmployeeID);

            modelBuilder.Entity<Employees>()
                .HasMany(e => e.TransferHistory1)
                .WithOptional(e => e.Employees1)
                .HasForeignKey(e => e.ToEmployeeID);
        }
    }
}
