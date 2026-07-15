using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace WebArgel_v9.Helpers
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Dictionary<string, object>> ExecuteQuery(string sql, Dictionary<string, object> parameters)
        {
            var results = new List<Dictionary<string, object>>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            
            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                }
            }

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.GetValue(i);
                }
                results.Add(row);
            }

            return results;
        }
        public async Task SaveToDatabaseAsync(string tableName, DataTable dataTable)
        {
            string connectionString = _connectionString;
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            foreach (DataRow row in dataTable.Rows)
            {
                try
                {
                    using var bulkCopy = new SqlBulkCopy(connection);

                    bulkCopy.DestinationTableName = tableName;

                    DataTable singleRowTable = dataTable.Clone();

                    singleRowTable.ImportRow(row);

                    await bulkCopy.WriteToServerAsync(singleRowTable);
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    continue;
                }
            }
        }
    }
}
