using System.Drawing;
using System.Windows.Forms;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Shows a <see cref="ToolTip"/> when the mouse hovers over a control that is *disabled*.
    ///
    /// WinForms does not deliver mouse messages to a disabled control, so the hover events that
    /// <see cref="ToolTip.SetToolTip(Control, string)"/> relies on never fire for it — the tip
    /// simply never appears. This was the Phase 8 QA finding for the role-gated buttons
    /// (POS "Quick Add", suspended-sale "Delete"): the buttons were correctly disabled and had a
    /// tooltip set, but the tooltip could not be seen.
    ///
    /// The fix watches the disabled control's *parent* — which does receive the mouse messages that
    /// fall through the disabled child — hit-tests the pointer against the child's bounds, and shows
    /// or hides the tip manually via <see cref="ToolTip.Show(string, IWin32Window, int, int, int)"/>.
    ///
    /// The hit-test (<see cref="ShouldShow"/>) is a pure function so it can be unit-tested without a
    /// live form; the final on-screen confirmation of the hover is visual.
    /// </summary>
    public static class DisabledControlTooltip
    {
        // How long the manually-shown tip stays up (ms). Long enough to read; it is re-shown each
        // time the pointer re-enters the control's bounds.
        private const int DisplayMilliseconds = 30000;

        /// <summary>
        /// True when the tip should currently be visible: only while the control is disabled and the
        /// pointer (expressed in the parent's client coordinates) is inside the control's bounds.
        /// </summary>
        public static bool ShouldShow(bool controlEnabled, Rectangle controlBounds, Point pointerInParent)
            => !controlEnabled && controlBounds.Contains(pointerInParent);

        /// <summary>
        /// Wires <paramref name="tooltip"/> to appear over <paramref name="control"/> while it is
        /// disabled. Call once, after the control has been added to its parent. Showing is debounced
        /// (a single show per hover) so the tip does not flicker as the mouse moves within the
        /// control. No-op if the control has no parent.
        /// </summary>
        public static void Attach(ToolTip tooltip, Control control, string text)
        {
            var parent = control.Parent;
            if (parent == null) return;

            bool visible = false;

            void Hide()
            {
                if (!visible) return;
                tooltip.Hide(parent);
                visible = false;
            }

            parent.MouseMove += (_, e) =>
            {
                if (ShouldShow(control.Enabled, control.Bounds, e.Location))
                {
                    if (!visible)
                    {
                        // Position just under the control, in the parent's client coordinates.
                        tooltip.Show(text, parent, control.Left, control.Bottom + 2, DisplayMilliseconds);
                        visible = true;
                    }
                }
                else
                {
                    Hide();
                }
            };

            parent.MouseLeave += (_, _) => Hide();
        }
    }
}
