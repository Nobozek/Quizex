using SQLite;
using Quizex.Models;

namespace Quizex.Services
{
	// odpowiadanie za otwieranie bazy SQLite i tworzenie potrzebnych tabel
	public class DatabaseService
	{
		private SQLiteAsyncConnection? database;

		// przygotowywanie połączenia z bazą danych przy pierwszym wywołaniu
		private async Task InitializeAsync()
		{
			if (database is not null)
				return;

			var databasePath = Path.Combine(FileSystem.AppDataDirectory, "quizex.db3");
			database = new SQLiteAsyncConnection(databasePath);

			await database.CreateTableAsync<User>();
			await database.CreateTableAsync<Quiz>();
			await database.CreateTableAsync<Question>();
			await database.CreateTableAsync<RankingEntry>();
		}

		// udostępnianie gotowego połączenia innym serwisom
		public async Task<SQLiteAsyncConnection> GetConnectionAsync()
		{
			await InitializeAsync();

			return database!;
		}
	}
}
