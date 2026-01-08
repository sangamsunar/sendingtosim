using SQLite;
using lume.Models;

namespace lume.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        private const string DbName = "lume_coursework.db";

        public DatabaseService()
        {
        }

        private async Task Init()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DbName);
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<JournalEntry>();
            await _database.CreateTableAsync<Mood>();
            await _database.CreateTableAsync<Tag>();

            await SeedDataAsync();
        }

        private async Task SeedDataAsync()
        {
            var moodCount = await _database.Table<Mood>().CountAsync();
            if (moodCount == 0)
            {
                var moods = new List<Mood>
                {
                    // Positive
                    new Mood { Name = "Happy", Icon = "😊", Category = MoodCategory.Positive },
                    new Mood { Name = "Excited", Icon = "🤩", Category = MoodCategory.Positive },
                    new Mood { Name = "Relaxed", Icon = "😌", Category = MoodCategory.Positive },
                    new Mood { Name = "Grateful", Icon = "🙏", Category = MoodCategory.Positive },
                    new Mood { Name = "Confident", Icon = "😎", Category = MoodCategory.Positive },
                    // Neutral
                    new Mood { Name = "Calm", Icon = "😐", Category = MoodCategory.Neutral },
                    new Mood { Name = "Thoughtful", Icon = "🤔", Category = MoodCategory.Neutral },
                    new Mood { Name = "Curious", Icon = "🧐", Category = MoodCategory.Neutral },
                    new Mood { Name = "Nostalgic", Icon = "🥺", Category = MoodCategory.Neutral },
                    new Mood { Name = "Bored", Icon = "🥱", Category = MoodCategory.Neutral },
                    // Negative
                    new Mood { Name = "Sad", Icon = "😔", Category = MoodCategory.Negative },
                    new Mood { Name = "Angry", Icon = "😠", Category = MoodCategory.Negative },
                    new Mood { Name = "Stressed", Icon = "😫", Category = MoodCategory.Negative },
                    new Mood { Name = "Lonely", Icon = "🙍", Category = MoodCategory.Negative },
                    new Mood { Name = "Anxious", Icon = "😰", Category = MoodCategory.Negative }
                };
                await _database.InsertAllAsync(moods);
            }

            var tagCount = await _database.Table<Tag>().CountAsync();
            if (tagCount == 0)
            {
                var tags = new List<Tag>
                {
                    new Tag { Text = "Work", Category = "Life" },
                    new Tag { Text = "Study", Category = "Life" },
                    new Tag { Text = "Family", Category = "Social" },
                    new Tag { Text = "Friends", Category = "Social" },
                    new Tag { Text = "Health", Category = "Wellness" },
                    new Tag { Text = "Fitness", Category = "Wellness" },
                    new Tag { Text = "Travel", Category = "Hobbies" },
                    new Tag { Text = "Nature", Category = "Hobbies" },
                    new Tag { Text = "Project", Category = "Work" },
                };
                await _database.InsertAllAsync(tags);
            }
        }

        // --- Moods & Tags ---
        public async Task<List<Mood>> GetMoodsAsync()
        {
            await Init();
            return await _database.Table<Mood>().ToListAsync();
        }

        public async Task<List<Tag>> GetTagsAsync()
        {
            await Init();
            return await _database.Table<Tag>().ToListAsync();
        }

        public async Task<int> SaveTagAsync(Tag tag)
        {
            await Init();
            // Simple check to avoid duplicates
            var existing = await _database.Table<Tag>().Where(t => t.Text == tag.Text).FirstOrDefaultAsync();
            if (existing != null)
                return existing.Id;

            return await _database.InsertAsync(tag);
        }

        // --- Journal Entries ---
        public async Task<List<JournalEntry>> GetEntriesAsync()
        {
            await Init();
            return await _database.Table<JournalEntry>().OrderByDescending(x => x.Date).ToListAsync();
        }

        public async Task<JournalEntry> GetEntryByDateAsync(DateTime date)
        {
            await Init();
            // Normalize to start of day for comparison
            var dayStart = date.Date;
            var dayEnd = date.Date.AddDays(1).AddTicks(-1);
            
            // SQLite store ticks, so we can check range or if we stored strict Date. 
            // Since we set Date property, let's assume we store strictly the Date component or handle it here.
            // Best practice: Store Date as Ticks or String in SQLite, or match ranges.
            // Let's iterate or query efficiently.
            
            // Note: SQLite-net-pcl handles DateTime.
            // But 'Date' property in JournalEntry should ideally be normalized to Midnight when saving.
            
            // Let's try to find an exact match first
             var entry = await _database.Table<JournalEntry>()
                            .Where(e => e.Date == dayStart)
                            .FirstOrDefaultAsync();
             return entry;
        }

        public async Task<int> SaveEntryAsync(JournalEntry entry)
        {
            await Init();
            entry.UpdatedAt = DateTime.Now;
            if (entry.Id != 0)
            {
                return await _database.UpdateAsync(entry);
            }
            else
            {
                entry.CreatedAt = DateTime.Now;
                return await _database.InsertAsync(entry);
            }
        }

        public async Task<int> DeleteEntryAsync(JournalEntry entry)
        {
            await Init();
            return await _database.DeleteAsync(entry);
        }
    }
}
