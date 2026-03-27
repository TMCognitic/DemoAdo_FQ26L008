using System.Collections;
using System.Data;
using System.Data.Common;
using System.Reflection;

namespace Tools.Databases
{
    public static class DbConnectionExtensions
    {
        extension(DbConnection dbConnection)
        {
            private void EnsureValidConnection()
            {
                if (dbConnection is null)
                    throw new InvalidOperationException("the connection is null");

                if(dbConnection.State is not ConnectionState.Open)
                    throw new InvalidOperationException("the connection is closed");
            }

            private DbCommand CreateCommand(string query, bool isStoredProcedure, object? parameters)
            {
                dbConnection.EnsureValidConnection();

                DbCommand dbCommand = dbConnection.CreateCommand();
                dbCommand.CommandText = query;

                if (isStoredProcedure)
                    dbCommand.CommandType = CommandType.StoredProcedure;

                if (parameters is not null)
                {
                    Type type = parameters.GetType();

                    foreach (PropertyInfo property in type.GetProperties().Where(p => p.CanRead))
                    {
                        DbParameter dbParameter = dbCommand.CreateParameter();
                        dbParameter.ParameterName = property.Name;
                        dbParameter.Value = property.GetValue(parameters) ?? DBNull.Value;
                        dbCommand.Parameters.Add(dbParameter);
                    }
                }

                return dbCommand;
            }

            public int ExecuteNonQuery(string query, bool isStoredProcedure = false, object? parameters = null)
            {
                using DbCommand dbCommand = dbConnection.CreateCommand(query, isStoredProcedure, parameters);
                return dbCommand.ExecuteNonQuery();
            }

            public object? ExecuteScalar(string query, bool isStoredProcedure = false, object? parameters = null)
            {
                using DbCommand dbCommand = dbConnection.CreateCommand(query, isStoredProcedure, parameters);

                object? result = dbCommand.ExecuteScalar();
                return result is DBNull ? null : result;
            }

            public IEnumerable<TResult> ExecuteReader<TResult>(string query, Func<IDataRecord, TResult> mapper, bool isStoredProcedure = false, object? parameters = null)
            {
                using DbCommand dbCommand = dbConnection.CreateCommand(query, isStoredProcedure, parameters);
                using DbDataReader reader = dbCommand.ExecuteReader();

                while (reader.Read())
                {
                    yield return mapper(reader);
                }
            }
        }
    }
}
