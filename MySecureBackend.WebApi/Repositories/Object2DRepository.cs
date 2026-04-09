
using Dapper;
using Microsoft.Data.SqlClient;
using MySecureBackend.WebApi.Models;

namespace MySecureBackend.WebApi.Repositories
{
    public class Object2DRepository : IObject2DRepository
    {
        private readonly string _connectionString;

        public Object2DRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<IEnumerable<Object2D>> GetByEnvironmentId(int environmentId, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT object.* 
                FROM Object2D object
                INNER JOIN Environment2D environment ON object.EnvironmentId = environment.Id
                WHERE object.EnvironmentId = @EnvironmentId AND environment.UserId = @UserId";
            return await connection.QueryAsync<Object2D>(sql, new {EnvironmentId = environmentId, UserId = userId } );
        }
        public async Task<Object2D> Create(Object2D obj)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            INSERT INTO Object2D (EnvironmentId, PrefabId, PositionX, PositionY, ScaleX, ScaleY, RotationZ, SortingLayer)
            VALUES (@EnvironmentId, @PrefabId, @PositionX, @PositionY, @ScaleX, @ScaleY, @RotationZ, @SortingLayer);
            SELECT CAST(SCOPE_IDENTITY() as int)"; // krijgt genereerde ID terug

            var id = await connection.ExecuteScalarAsync<int>(sql, obj);
            obj.Id = id;
            return obj;
        }
        public async Task<bool> Delete(int id, string userId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
            DELETE object
            FROM Object2D object
            INNER JOIN Environment2D environment ON object.EnvironmentId = environment.Id
            WHERE object.Id = @Id AND environment.UserId = @UserId";

            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, UserId = userId }); // retourneert het aantal verwijderde rijen
            return rowsAffected > 0;

        }

    }
}
