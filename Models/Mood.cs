using SQLite;

namespace lume.Models
{
    public enum MoodCategory
    {
        Positive,
        Neutral,
        Negative
    }

    public class Mood
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty; // Emoji
        public MoodCategory Category { get; set; }
    }
}
