using System;
using System.Data;
using System.Data.Common;

namespace DeepExtensions
{
    public static class DeepDbExtensions
    {
        //private const string dateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        //private const string dateTimeFormat = "yyyy-MM-dd HH-mm-ss";

        public static void AddParameter(this DbCommand command, string name, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        public static void AddBlob(this DbCommand command, string name, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.DbType = DbType.Binary;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        /*
        public static bool GetBool(this DbDataReader reader, string columnName)
        { 
           return reader[columnName] is DBNull ? false : (long)reader[columnName] != 0;
        }

        public static int GetInt(this DbDataReader reader, string columnName)
        { 
            return reader[columnName] is DBNull ? 0 : (int)(long)reader[columnName];
        }

        public static long GetLong(this DbDataReader reader, string columnName)
        { 
            return reader[columnName] is DBNull ? 0 : (long)reader[columnName];
        }

        public static string GetString(this DbDataReader reader, string columnName)
        { 
            return reader[columnName] is DBNull ? "" : (string)reader[columnName];
        }

        public static Guid GetGuid(this DbDataReader reader, string columnName)
        { 
            return reader[columnName] is DBNull ? Guid.Empty : (Guid)reader[columnName];
        }

        public static Guid? GetNullableGuid(this DbDataReader reader, string columnName)
        { 
            return reader[columnName] is DBNull ? null : (Guid)reader[columnName];
        }

        public static string? GetNullableString(this DbDataReader reader, string columnName)
        { 
            return reader[columnName] is DBNull ? null : (string)reader[columnName];
        }

        public static byte[]? GetNullableByteArray(this DbDataReader reader, string columnName)
        { 
            return reader[columnName] is DBNull ? null : (byte[])reader[columnName];
        }

        public static DateTime? GetNullableDateTime(this DbDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
        }   
        */
    }
}
