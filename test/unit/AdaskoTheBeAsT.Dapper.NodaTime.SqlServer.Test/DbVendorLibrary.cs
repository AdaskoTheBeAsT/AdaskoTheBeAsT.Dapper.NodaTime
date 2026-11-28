namespace AdaskoTheBeAsT.Dapper.NodaTime.SqlServer.Test
{
    public enum DbVendorLibrary
    {
        MicrosoftSqlServer,
#if NET472_OR_GREATER
        SystemSqlServer,
#endif
    }
}
