using SQLite;

namespace lume.Models
{
    public class JournalEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
        public DateTime Date { get; set; } // Only one entry per day

        public string Content { get; set; } = string.Empty;

        // Foreign Key to Mood
        public int PrimaryMoodId { get; set; }
        
        // Storing multiple IDs as comma-separated strings for simplicity in this coursework context
        public string SecondaryMoodIds { get; set; } = string.Empty; 
        
        // Storing Tag IDs as comma-separated strings
        public string TagIds { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
