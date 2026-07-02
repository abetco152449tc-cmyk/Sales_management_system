using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Regression tests for <see cref="KpiMapping.ToTransactionCount"/>.
    ///
    /// These lock in the Phase 4 KPI fix. The dashboard's "transactions today" figure comes
    /// from <c>vw_TodaysSales</c>, whose <c>COUNT_BIG(*)</c> column is SQL <c>bigint</c> and
    /// arrives from Dapper as a boxed C# <see cref="long"/>. The old code assigned that long
    /// straight into an <see cref="int"/> field, which threw and was silently swallowed —
    /// zeroing every KPI card. The mapping helper must accept a boxed long (and other numeric
    /// shapes, plus null / DBNull) without throwing.
    ///
    /// This is deliberately the narrowest durable unit to test. A full DB integration test
    /// would depend on same-day seed rows (the seed data is dated relative to GETDATE() at seed
    /// time while the view filters query-time "today"), so it would only pass on the seed day
    /// and give no lasting protection against the regression. Testing the type-mapping logic in
    /// isolation is DB-independent and pins the exact behaviour that broke.
    /// </summary>
    public class KpiMappingTests
    {
        [Fact]
        public void BoxedLong_FromCountBig_IsConvertedWithoutThrowing()
        {
            // The exact shape that broke the dashboard: COUNT_BIG(*) -> bigint -> boxed long.
            object raw = 42L;

            var result = KpiMapping.ToTransactionCount(raw);

            Assert.Equal(42, result);
        }

        [Fact]
        public void BoxedInt_IsPassedThrough()
        {
            object raw = 7;

            Assert.Equal(7, KpiMapping.ToTransactionCount(raw));
        }

        [Fact]
        public void BoxedDecimal_IsConverted()
        {
            // ISNULL(..., 0) can surface the count as a decimal depending on the query plan.
            object raw = 5m;

            Assert.Equal(5, KpiMapping.ToTransactionCount(raw));
        }

        [Fact]
        public void Null_MapsToZero()
        {
            Assert.Equal(0, KpiMapping.ToTransactionCount(null));
        }

        [Fact]
        public void DbNull_MapsToZero()
        {
            Assert.Equal(0, KpiMapping.ToTransactionCount(DBNull.Value));
        }

        [Fact]
        public void LargeLong_WithinIntRange_IsConverted()
        {
            object raw = 1_000_000L;

            Assert.Equal(1_000_000, KpiMapping.ToTransactionCount(raw));
        }

        [Fact]
        public void OriginalDynamicNarrowing_Throws_ButTheHelperDoesNot()
        {
            // Reproduces the exact defect. Dapper hands back the COUNT_BIG(*) column through a
            // 'dynamic' row as a boxed long; assigning that straight into an int (as the old
            // object initializer did) is a narrowing conversion the runtime binder refuses,
            // throwing RuntimeBinderException — which the dashboard's catch then swallowed.
            dynamic rawFromDapper = 7L;
            Assert.ThrowsAny<Microsoft.CSharp.RuntimeBinder.RuntimeBinderException>(() =>
            {
                int _ = rawFromDapper; // long -> int with no cast: throws, just like before
            });

            // The helper accepts the identical value cleanly, which is the fix.
            Assert.Equal(7, KpiMapping.ToTransactionCount((object)rawFromDapper));
        }
    }
}
