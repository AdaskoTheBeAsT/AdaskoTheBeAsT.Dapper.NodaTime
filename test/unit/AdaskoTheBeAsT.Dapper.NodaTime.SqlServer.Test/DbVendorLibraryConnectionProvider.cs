using System;
using System.Data;
#if NET472_OR_GREATER
using System.Data.Common;
#endif

namespace AdaskoTheBeAsT.Dapper.NodaTime.SqlServer.Test
{
    public static class DbVendorLibraryConnectionProvider
    {
        public static IDbConnection Provide(DbVendorLibrary vendorLibrary, string connectionString)
        {
            return vendorLibrary switch
            {
                DbVendorLibrary.MicrosoftSqlServer => new Microsoft.Data.SqlClient.SqlConnection(connectionString),
#if NET472_OR_GREATER
                DbVendorLibrary.SystemSqlServer => new System.Data.SqlClient.SqlConnection(NormalizeLegacyConnectionString(connectionString)),
#endif
                _ => throw new ArgumentOutOfRangeException(nameof(vendorLibrary), "Vendor library unknown"),
            };
        }

#if NET472_OR_GREATER
        private static string NormalizeLegacyConnectionString(string connectionString)
        {
            // Microsoft.Data.SqlClient emits the spaced keyword, which System.Data.SqlClient rejects.
            var builder = new DbConnectionStringBuilder { ConnectionString = connectionString };
            if (!builder.TryGetValue("Trust Server Certificate", out var trustServerCertificate))
            {
                return connectionString;
            }

            builder.Remove("Trust Server Certificate");
            builder["TrustServerCertificate"] = trustServerCertificate;
            return builder.ConnectionString;
        }
#endif
    }
}
