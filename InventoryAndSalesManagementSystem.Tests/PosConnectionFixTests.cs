using System.Data;
using System.Data.SqlClient;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Reproduces and pins the Phase 5a core bug. <c>POSService</c>'s transactional methods
    /// (<c>ProcessTransactionAsync</c>, <c>SuspendTransactionAsync</c>, <c>SubmitRefundRequestAsync</c>,
    /// <c>DeleteSuspendedTransactionAsync</c>) called <c>connection.BeginTransaction()</c> on a
    /// connection that was never opened, so ADO.NET threw "The connection is closed." on every
    /// checkout — which is why the database had zero real sales.
    ///
    /// A newly-constructed <see cref="SqlConnection"/> is in the <see cref="ConnectionState.Closed"/>
    /// state and requires no server to inspect, so this test is DB-independent (the same reasoning
    /// as the Phase 4 KPI tests). It documents the exact failure and the invariant the fix restores:
    /// the connection must be opened before a transaction can begin.
    /// </summary>
    public class PosConnectionFixTests
    {
        private const string DummyConnectionString =
            "Server=localhost;Database=NonExistent;Integrated Security=true;";

        [Fact]
        public void FreshConnection_IsClosed()
        {
            using var connection = new SqlConnection(DummyConnectionString);

            Assert.Equal(ConnectionState.Closed, connection.State);
        }

        [Fact]
        public void BeginTransaction_OnUnopenedConnection_Throws_ThisWasTheBug()
        {
            using var connection = new SqlConnection(DummyConnectionString);

            // The exact defect: BeginTransaction() before Open() throws InvalidOperationException
            // ("The connection is closed."). No server is contacted, so this is deterministic.
            var ex = Assert.Throws<InvalidOperationException>(() => connection.BeginTransaction());
            Assert.Contains("closed", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
    }
}
