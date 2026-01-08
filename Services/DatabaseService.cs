using SQLite;

namespace lume_app.Services
{
    public abstract class DatabaseService
    {
        protected readonly SQLiteAsyncConnection _db;

        protected DatabaseService()
        {
            var dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "lume.db3"
            );

            Console.WriteLine($"DB Path: {dbPath}");

            _db = new SQLiteAsyncConnection(dbPath);
        }
    }
}
