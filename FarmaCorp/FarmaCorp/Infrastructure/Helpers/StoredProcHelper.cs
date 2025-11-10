using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace FarmaCorp.Infrastructure.Helpers
{
    public static class StoredProcHelper
    {
        public static async Task<Dictionary<string, object?>> ExecuteStoredProcedureAsync(DbConnection connection, string procName, Dictionary<string, object?> parameters)
        {
            var result = new Dictionary<string, object?>();
            bool opened = connection.State != ConnectionState.Open;
            if (opened) await connection.OpenAsync();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = procName;
            cmd.CommandType = CommandType.StoredProcedure;

            foreach (var kv in parameters)
            {
                var name = kv.Key.StartsWith("@") ? kv.Key : "@" + kv.Key;
                var val = kv.Value ?? DBNull.Value;
                var p = new SqlParameter(name, val);
                if (kv.Value is SqlParameter spParam)
                {
                    cmd.Parameters.Add(spParam);
                }
                else
                {
                    cmd.Parameters.Add(p);
                }
            }

            using var reader = await cmd.ExecuteReaderAsync();

            foreach (DbParameter p in cmd.Parameters)
            {
                if (p.Direction == ParameterDirection.Output || p.Direction == ParameterDirection.InputOutput || p.Direction == ParameterDirection.ReturnValue)
                {
                    result[p.ParameterName] = p.Value == DBNull.Value ? null : p.Value;
                }
            }

            if (opened) connection.Close();
            return result;
        }
    }
}
