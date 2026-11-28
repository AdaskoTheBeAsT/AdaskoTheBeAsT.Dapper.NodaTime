using NodaTime;

namespace AdaskoTheBeAsT.Dapper.NodaTime.MySqlConnector
{
    public static class MySqlConnectorDapperNodaTimeSetup
    {
        public static void Register(IDateTimeZoneProvider provider)
        {
            DapperNodaTimeSetup.Register(provider, new MySqlConnectorNodaTimeConfiguration());
        }
    }
}
