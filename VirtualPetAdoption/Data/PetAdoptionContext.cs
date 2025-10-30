using Microsoft.EntityFrameworkCore;
using VirtualPetAdoption.Models;

namespace VirtualPetAdoption.Data
{
    public class PetAdoptionContext : DbContext
    {
        //Constructor for PetAdoptionContext
        public PetAdoptionContext(DbContextOptions<PetAdoptionContext> options)
            : base(options)
        {
            
        }

        // Attributes for PetAdoptionContext
        public DbSet<Pet> Pets { get; set; }

        // Method for building new data model for each pet and populating with data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Use the model builder to create a group of new pets
            modelBuilder.Entity<Pet>().HasData(
                new Pet
                {
                    Id = 1,
                    Name = "Fluffy",
                    Species = "Cat",
                    Description = "A calm and relaxed cat who enjoys naps.",
                    ImageUrl = "/images/cat.png",
                    EnergyLevel = 2
                },
                new Pet
                {
                    Id = 2,
                    Name = "Rex",
                    Species = "Dog",
                    Description = "A high-energy dog who loves to play fetch.",
                    ImageUrl = "/images/dog.png",
                    EnergyLevel = 5
                },
                new Pet
                {
                    Id = 3,
                    Name = "Nibbles",
                    Species = "Rabbit",
                    Description = "A friendly rabbit with moderate energy.",
                    ImageUrl = "/images/rabbit.png",
                    EnergyLevel = 3
                }
            );
        }
    }
}