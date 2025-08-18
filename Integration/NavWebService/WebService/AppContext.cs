using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebService.Models;

namespace WebService
{
    class AppContext : DbContext
    {
        public AppContext() : base("name=DefaultConnection")
        {

        }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Item> Items { get; set; }
    }
}
