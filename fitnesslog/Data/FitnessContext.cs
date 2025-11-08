using FitnessLog.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FitnessLog.Data
{
    public class FitnessContext : DbContext
    {
        public FitnessContext(DbContextOptions<FitnessContext> options) : base(options) { }
        public DbSet<Workout> Workouts => Set<Workout>();
    }
}
