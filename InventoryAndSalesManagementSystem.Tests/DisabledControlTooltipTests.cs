using System.Drawing;
using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem.Tests
{
    /// <summary>
    /// Phase 9 (Task 0): pins the pure hit-test that decides whether the manual tooltip for a
    /// disabled control should be visible. The on-screen hover itself is confirmed visually; this
    /// nails the decision logic — the tip shows only while the control is disabled AND the pointer is
    /// inside its bounds.
    /// </summary>
    public class DisabledControlTooltipTests
    {
        private static readonly Rectangle Bounds = new(10, 10, 100, 30); // x=10..110, y=10..40

        [Fact]
        public void ShouldShow_True_WhenDisabledAndPointerInsideBounds()
        {
            Assert.True(DisabledControlTooltip.ShouldShow(controlEnabled: false, Bounds, new Point(50, 20)));
        }

        [Fact]
        public void ShouldShow_False_WhenControlIsEnabled()
        {
            // Enabled controls show their tooltip the normal way; the manual fallback must stay off.
            Assert.False(DisabledControlTooltip.ShouldShow(controlEnabled: true, Bounds, new Point(50, 20)));
        }

        [Fact]
        public void ShouldShow_False_WhenPointerOutsideBounds()
        {
            Assert.False(DisabledControlTooltip.ShouldShow(controlEnabled: false, Bounds, new Point(200, 200)));
        }

        [Fact]
        public void ShouldShow_True_OnTopLeftCorner_AndFalseJustOutside()
        {
            Assert.True(DisabledControlTooltip.ShouldShow(false, Bounds, new Point(10, 10)));   // inclusive corner
            Assert.False(DisabledControlTooltip.ShouldShow(false, Bounds, new Point(9, 9)));    // one pixel outside
        }
    }
}
