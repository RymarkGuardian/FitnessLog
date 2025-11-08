// File: Models/Workout.cs
namespace FitnessLog.Models
{
    public class Workout
    {
        public int Id { get; set; }

        public string ExerciseName { get; set; } = string.Empty;

        public int Reps { get; set; }

        public int DurationMinutes { get; set; }
    }
}
