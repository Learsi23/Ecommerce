using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Repositorios.DBContext
{
    public class DbecommerceFactory : IDesignTimeDbContextFactory<DbecommerceContext>
    {
        public DbecommerceContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DbecommerceContext>();
            optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\lears.ISRA\\source\\repos\\Ecommerce\\Ecommerce.Repositorios\\Data\\ecommerc_DB.mdf;Integrated Security=True");

            return new DbecommerceContext(optionsBuilder.Options);
        }
    }
}
