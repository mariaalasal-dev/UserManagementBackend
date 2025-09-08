using Microsoft.EntityFrameworkCore;
using UserManagementBackend.Models;

namespace UserManagementBackend.Data
{
    //Luo tietokantauhteys
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        /// <summary>
        /// Metodi varmistaa, että monimutkaiset kentät (Address, Geo, Company) tallennetaan käyttäjän tietueeseen, eivätkä ne muodosta erillisiä tauluja tietokantaan. 
        /// Tämä helpottaa tietorakenteen hallintaa ja yksinkertaistaa SQL-rakennetta.
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Määritellään, että nämä ovat "owned entityjä"
            modelBuilder.Entity<User>().OwnsOne(u => u.Address, a =>
            {
                a.OwnsOne(g => g.Geo); // Geo on osa Addressia
            });

            modelBuilder.Entity<User>().OwnsOne(u => u.Company);
        }
    }
}
