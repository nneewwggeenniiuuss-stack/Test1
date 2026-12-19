using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Entities
{
    public class DailyLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual AppUser User { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime LogDate { get; set; }

        [Display(Name = "Hours of Sleep")]
        [Range(0, 24, ErrorMessage = "Sleep must be between 0 and 24 hours.")]
        public double? SleepDurationHours { get; set; }

        [Display(Name = "Sleep Quality (1-5)")]
        [Range(1, 5)]
        public int? SleepQualityRating { get; set; }

        [Display(Name = "Had Breakfast")]
        public bool AteBreakfast { get; set; }

        [Display(Name = "Had Lunch")]
        public bool AteLunch { get; set; }

        [Display(Name = "Had Dinner")]
        public bool AteDinner { get; set; }

        [Display(Name = "Stayed Hydrated")]
        public bool StayedHydrated { get; set; }

        [Display(Name = "Minutes of Activity")]
        [Range(0, 1440)]
        public int? ActivityDurationMinutes { get; set; }

        [Display(Name = "Activity Intensity (1-3)")]
        [Range(1, 3)]
        public int? ActivityIntensityRating { get; set; }

        [Display(Name = "Connected with Someone")]
        public bool HadSocialInteraction { get; set; }

        [Display(Name = "Minutes of Mindfulness (Journal, Meditate, etc.)")]
        [Range(0, 1440)]
        public int? MinutesOfMindfulness { get; set; }

        [Display(Name = "Took Prescribed Medication")]
        public bool? TookMedication { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Mood rating must be between 1 and 5.")]
        public int MoodRating { get; set; }

        [NotMapped]
        public int WellnessScore => CalculateWellnessScore();

        private int CalculateWellnessScore()
        {
            double totalScore = 0;
            double maxScore = 0;

            if (SleepDurationHours.HasValue && SleepQualityRating.HasValue)
            {
                maxScore += 15;
                double durationScore = Math.Min(SleepDurationHours.Value, 8) * (10.0 / 8.0);
                totalScore += durationScore + SleepQualityRating.Value;
            }

            maxScore += 8;
            if (AteBreakfast) totalScore += 2;
            if (AteLunch) totalScore += 2;
            if (AteDinner) totalScore += 2;
            if (StayedHydrated) totalScore += 2;

            if (ActivityDurationMinutes.HasValue && ActivityIntensityRating.HasValue)
            {
                maxScore += 12;
                double durationScore = Math.Min(ActivityDurationMinutes.Value, 60) * (6.0 / 60.0);
                double intensityScore = ActivityIntensityRating.Value * 2;
                totalScore += durationScore + intensityScore;
            }

            maxScore += 10;
            if (HadSocialInteraction) totalScore += 5;
            if (MinutesOfMindfulness.HasValue && MinutesOfMindfulness > 0) totalScore += 5;

            if (TookMedication.HasValue)
            {
                maxScore += 5;
                if (TookMedication.Value) totalScore += 5;
            }

            maxScore += 10; 
            totalScore += MoodRating * 2; 


            if (maxScore == 0) return 0; 

            return (int)Math.Round((totalScore / maxScore) * 100);
        }
    }
}