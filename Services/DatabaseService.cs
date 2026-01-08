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
                    new Mood { Name = "Happy", Icon = "😊", Category = MoodCategory.Positive },
                    new Mood { Name = "Excited", Icon = "🤩", Category = MoodCategory.Positive },
                    new Mood { Name = "Relaxed", Icon = "😌", Category = MoodCategory.Positive },
                    new Mood { Name = "Calm", Icon = "😐", Category = MoodCategory.Neutral },
                    new Mood { Name = "Bored", Icon = "🥱", Category = MoodCategory.Neutral },
                    new Mood { Name = "Sad", Icon = "😔", Category = MoodCategory.Negative },
                    new Mood { Name = "Stress", Icon = "😫", Category = MoodCategory.Negative },
                };
                await _database.InsertAllAsync(moods);
            }

            var tagCount = await _database.Table<Tag>().CountAsync();
            if (tagCount == 0)
            {
                var tags = new List<Tag>
                {
                    new Tag { Text = "Work", Category = "Life" },
                    new Tag { Text = "Family", Category = "Social" },
                    new Tag { Text = "Health", Category = "Wellness" },
                    new Tag { Text = "Travel", Category = "Hobbies" },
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
            var existing = await _database.Table<Tag>().Where(t => t.Text == tag.Text).FirstOrDefaultAsync();
            if (existing != null) return existing.Id;
            return await _database.InsertAsync(tag);
        }

        // --- Journal Entries ---
        public async Task<List<JournalEntry>> GetEntriesAsync()
        {
            await Init();
            return await _database.Table<JournalEntry>().OrderByDescending(x => x.Date).ToListAsync();
        }

        public async Task<JournalEntry> GetEntryByIdAsync(int id)
        {
            await Init();
            return await _database.Table<JournalEntry>().Where(e => e.Id == id).FirstOrDefaultAsync();
        }
        
        public async Task<List<JournalEntry>> GetEntriesForDateAsync(DateTime date)
        {
             await Init();
             // Simple date matching (ignoring time for comparison if needed, but here assuming we store full date)
             // Ideally we query range or modify model to store Date component only. 
             // Implementing range check for "Day"
             var start = date.Date;
             var end = start.AddDays(1);
             return await _database.Table<JournalEntry>()
                            .Where(e => e.Date >= start && e.Date < end)
                            .ToListAsync();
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
