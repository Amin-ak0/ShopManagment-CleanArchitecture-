using Application.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Infrastructure.DapperServices
{
    public class DapperService : IDapperService
    {
        private readonly string _connectionString;

        public DapperService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);

        public async Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<T>(sql, param, commandType: commandType);
        }

        public async Task<T?> QuerySingleAsync<T>(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<T>(
                sql, param, commandType: commandType);
        }

        public async Task<int> ExecuteAsync(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = CreateConnection();
            return await connection.ExecuteAsync(
                sql, param, commandType: commandType);
        }
    }
}
