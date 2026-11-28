using System.Threading;
using Xunit;

namespace AdaskoTheBeAsT.Dapper.NodaTime.IntegrationTests.Common
{
    internal static class TestCancellation
    {
        internal static CancellationToken Token => TestContext.Current.CancellationToken;
    }
}
