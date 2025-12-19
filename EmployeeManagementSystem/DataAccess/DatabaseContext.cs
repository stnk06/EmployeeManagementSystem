using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks; // Добавлено для поддержки async/await

namespace EmployeeManagementSystem.DataAccess
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с базой данных EmployeeDB.
    /// Отвечает за управление подключением к БД и выполнение SQL-запросов.
    /// </summary>
    public class DatabaseContext
    {
        private readonly string _connectionString;

        public DatabaseContext()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["EmployeeDBConnection"].ConnectionString;
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException("Строка подключения 'EmployeeDBConnection' не найдена в файле App.config.");
            }
        }

        private SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Асинхронное получение открытого подключения к БД.
        /// </summary>
        private async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }

        #region Synchronous Methods

        public List<T> ExecuteQuery<T>(string query, Dictionary<string, object> parameters, Func<SqlDataReader, T> mapFunction)
        {
            List<T> result = new List<T>();
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(mapFunction(reader));
                    }
                }
            }
            return result;
        }

        public DataTable ExecuteQueryForDataTable(string query, Dictionary<string, object> parameters)
        {
            var dataTable = new DataTable();
            using (var connection = GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                using (var adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }

        public int ExecuteNonQuery(string commandText, Dictionary<string, object> parameters)
        {
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                return command.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(string commandText, Dictionary<string, object> parameters)
        {
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                return command.ExecuteScalar();
            }
        }

        #endregion

        #region Asynchronous Methods

        /// <summary>
        /// Асинхронно выполняет SQL-запрос и возвращает список объектов.
        /// </summary>
        public async Task<List<T>> ExecuteQueryAsync<T>(string query, Dictionary<string, object> parameters, Func<SqlDataReader, T> mapFunction)
        {
            List<T> result = new List<T>();
            using (SqlConnection connection = await GetConnectionAsync())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(mapFunction(reader));
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Асинхронно выполняет SQL-команду (INSERT, UPDATE, DELETE).
        /// </summary>
        public async Task<int> ExecuteNonQueryAsync(string commandText, Dictionary<string, object> parameters)
        {
            using (SqlConnection connection = await GetConnectionAsync())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                return await command.ExecuteNonQueryAsync();
            }
        }

        /// <summary>
        /// Асинхронно возвращает скалярное значение (первый столбец первой строки).
        /// </summary>
        public async Task<object> ExecuteScalarAsync(string commandText, Dictionary<string, object> parameters)
        {
            using (SqlConnection connection = await GetConnectionAsync())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                return await command.ExecuteScalarAsync();
            }
        }

        /// <summary>
        /// Асинхронно выполняет запрос и возвращает DataTable (для отчетов).
        /// </summary>
        public async Task<DataTable> ExecuteQueryForDataTableAsync(string query, Dictionary<string, object> parameters)
        {
            var dataTable = new DataTable();
            using (var connection = await GetConnectionAsync())
            using (var command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                // SqlDataAdapter не имеет метода FillAsync, поэтому используем Reader
                using (var reader = await command.ExecuteReaderAsync())
                {
                    dataTable.Load(reader);
                }
            }
            return dataTable;
        }

        #endregion
    }
}