using System.Data.Entity;
using WebService.Models;

namespace WebService
{
    class AppContext : DbContext
    {
        public AppContext() : base("name=DefaultConnection")
        {

        }
        public DbSet<FuelOil> FuelOils { get; set; }
        public DbSet<FuelOilDetail> FuelOilDetails { get; set; }
        public DbSet<FuelOilSubDetail> FuelOilSubDetails { get; set; }
        public DbSet<NoSeries> NoSeries { get; set; }

        public DbSet<BSmartShift> BSmartShifts { get; set; }
        public DbSet<BSmartEquipment> BSmartEquipments { get; set; }
        public DbSet<BSmartItem> BSmartItems { get; set; }
        public DbSet<BSmartError> BSmartErrors { get; set; }
        public DbSet<LubeTruck> LubeTrucks { get; set; }
        public DbSet<Dispenser> Dispensers { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Component> Components { get; set; }

    }
}
