using Xunit;

namespace AdaskoTheBeAsT.Dapper.NodaTime.MySqlConnector.IntegrationTest
{
    [CollectionDefinition("mysql")]
    public sealed class MySqlCollection
        : ICollectionFixture<MySqlFixture>;
}
