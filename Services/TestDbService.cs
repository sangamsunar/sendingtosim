namespace lume_app.Services
{
    public class TestDbService : DatabaseService
    {
        private bool _initialized;

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            // Just test table creation
            await _db.ExecuteAsync(
                "CREATE TABLE IF NOT EXISTS Test (Id INTEGER PRIMARY KEY)"
            );

            Console.WriteLine("Database initialized successfully");
            _initialized = true;
        }
    }
}
