using SQLite;

namespace lume.Models
{
    public class Tag
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Text { get; set; } = string.Empty;
        public string Category { get; set; } = "General"; // e.g., Hobbies, Work
        public bool IsCustom { get; set; } = false;
    }
}
