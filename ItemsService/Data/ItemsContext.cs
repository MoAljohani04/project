using Microsoft.EntityFrameworkCore;
using ItemsService.Models;

namespace ItemsService.Data
{
    public class ItemsContext : DbContext
    {
        public ItemsContext(DbContextOptions<ItemsContext> options)
            : base(options)
        {
        }

        public DbSet<Item> Items { get; set; }
    }
}
