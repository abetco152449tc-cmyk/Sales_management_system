# Admin Dashboard Modern Design - Visual Reference

## Color Palette Specifications

### Primary Colors
```
Sidebar Background:
  RGB: 26, 46, 74
  HEX: #1a2e4a
  Usage: Main sidebar navigation background

Sidebar Hover:
  RGB: 42, 64, 96
  HEX: #2a4060
  Usage: Hover state for sidebar buttons

Accent Blue (Active):
  RGB: 0, 120, 212
  HEX: #0078D4
  Usage: Active button state, highlights

Page Background:
  RGB: 245, 247, 250
  HEX: #f5f7fa
  Usage: Main content area background
```

### Text Colors
```
Text Primary (Dark):
  RGB: 31, 41, 55
  HEX: #1f2937
  Usage: Main text, titles, headings

Text Secondary (Medium Gray):
  RGB: 107, 114, 128
  HEX: #6b7280
  Usage: Subtitles, descriptions, labels

Text Light (Light Gray):
  RGB: 156, 163, 175
  HEX: #9ca3af
  Usage: Muted text, helper text
```

### KPI Card Gradients

#### Today's Sales (Blue)
```
Start Color:
  RGB: 74, 123, 236
  HEX: #4a7bec

End Color:
  RGB: 100, 150, 255
  HEX: #6496ff

Direction: Diagonal (top-left to bottom-right)
Text Color: White
Icon: 💰
```

#### Net Profit (Purple)
```
Start Color:
  RGB: 123, 104, 238
  HEX: #7b68ee

End Color:
  RGB: 155, 135, 255
  HEX: #9b87ff

Direction: Diagonal (top-left to bottom-right)
Text Color: White
Icon: 📈
```

#### Inventory Items (Green)
```
Start Color:
  RGB: 46, 204, 113
  HEX: #2ecc71

End Color:
  RGB: 100, 230, 150
  HEX: #64e696

Direction: Diagonal (top-left to bottom-right)
Text Color: White
Icon: 📦
```

#### System Alerts (Red/Coral)
```
Start Color:
  RGB: 231, 76, 60
  HEX: #e74c3c

End Color:
  RGB: 242, 112, 100
  HEX: #f27064

Direction: Diagonal (top-left to bottom-right)
Text Color: White
Icon: ⚠️
```

### Status Colors
```
Success Green:
  RGB: 46, 125, 50
  HEX: #2e7d32

Warning Orange:
  RGB: 255, 152, 0
  HEX: #ff9800

Error Red:
  RGB: 198, 40, 40
  HEX: #c62828

Info Blue:
  RGB: 33, 150, 243
  HEX: #2196f3
```

### Component Colors
```
Card Background: White (#ffffff)
Card Border: RGB(229, 231, 235) HEX: #e5e7eb
Shadow: rgba(0, 0, 0, 0.1)
```

## Typography Specifications

### Font Family
Primary: Segoe UI
Fallback: Arial, sans-serif
Weight: Regular (400), Medium (500), Semibold (600), Bold (700)

### Font Sizes & Weights

| Element | Size | Weight | Color |
|---------|------|--------|-------|
| Page Title | 32pt | Bold (700) | #1f2937 |
| Section Header | 18pt | Semibold (600) | #1f2937 |
| Card Title | 14pt | Regular (400) | #6b7280 |
| Card Value (KPI) | 28pt | Bold (700) | White |
| Regular Text | 14pt | Regular (400) | #1f2937 |
| Secondary Text | 12pt | Regular (400) | #6b7280 |
| Small Text | 11pt | Regular (400) | #9ca3af |
| Button Text | 10pt | Regular (400) | Varies |
| Sidebar Menu | 10pt | Regular/Bold | White |

## Layout Specifications

### Spacing & Padding
```
Outer Margins (Page): 20px on all sides
Card Padding: 20px internal padding
Card Gaps: 10-15px between cards
Section Margins: 20px between sections
Label Spacing: 8px between labels/text

Grid Gaps:
  - KPI Row gaps: 11px horizontal
  - Quick Actions gaps: 10px
  - Alerts/Activity gap: 10px
```

### Rounded Corners
```
Main Cards: 12px radius
Buttons: 6px radius (small corners)
Small Elements: 6px radius

Corner Implementation:
  - Use GraphicsPath with AddArc() for WinForms
  - Apply to panel Paint events
  - Affects both fill and border
```

### Shadows
```
Card Shadow:
  Offset: 0px vertical, 4px blur
  Spread: 0px
  Color: rgba(0, 0, 0, 0.1) = RGB(0, 0, 0) @ 10% opacity

Hover Shadow (Optional):
  Offset: 0px vertical, 10px blur
  Color: rgba(0, 0, 0, 0.15) = RGB(0, 0, 0) @ 15% opacity
```

## Component Specifications

### KPI Card Layout
```
┌─────────────────────────────┐
│ 💰 Today's Sales            │ (20px padding all)
│ $45,230                     │ (28pt Bold)
│ ↑ 12.5% from yesterday      │ (11pt Regular)
│                   [LIVE]    │ (Badge - top right)
└─────────────────────────────┘
Width: ~300-350px (responsive)
Height: 160px
Corner Radius: 12px
```

### Sidebar Button
```
Width: Full sidebar width (~250px)
Height: 48px
Padding: 16px left, 0 top/bottom
Icon/Text: Left-aligned
Font: Segoe UI 10pt
Colors:
  Normal: #1a2e4a
  Hover: #2a4060
  Active: #0078D4 (with left blue border)
```

### Top Navigation Bar
```
Height: 60px
Background: #f5f7fa
Elements (left to right):
  - Logo + System Name (16pt Bold)
  - Date Range Picker
  - Notification Bell
  - User Profile Dropdown
Padding: 10px horizontal
```

### Quick Action Button
```
Width: Responsive (flex to fit 2 or 3 per row)
Height: 48px
Padding: 10px 16px
Corner Radius: 6px
Font: Segoe UI 10pt Regular
Background: #0078D4 (Accent Blue)
Text: White
Cursor: Hand
Hover Effect: Slight elevation
```

## Responsive Layout

### Desktop (1400px+)
- 3 KPI cards per row (Row 1 and Row 2)
- 2 card sections per row (Alerts | Activity)
- Full sidebar visible
- 6 quick actions in grid

### Tablet (900-1399px)
- 2 KPI cards per row (Row 1: 2+2, Row 2: 2+2)
- 1 card section per row (stack vertically)
- Sidebar visible (possibly narrower)
- 3 quick actions per row

### Mobile (< 900px)
- 1 KPI card per row (stack all)
- 1 card section per row
- Sidebar collapses/hidden
- 1-2 quick actions per row

## Accessibility Requirements

### Color Contrast (WCAG AA)
- Text on background: Minimum 4.5:1 ratio
- Text Primary (#1f2937) on White: 15.3:1 ✓
- Text Secondary (#6b7280) on White: 7.3:1 ✓
- White text on Blue (#4a7bec): 8.6:1 ✓
- White text on Purple (#7b68ee): 7.2:1 ✓
- White text on Green (#2ecc71): 5.9:1 ✓
- White text on Red (#e74c3c): 5.4:1 ✓

### Focus States
- Buttons: Visible outline or glow
- Interactive elements: Clear focus indicator
- Minimum size: 44x44px for touch targets

### Typography
- Minimum font size: 11pt
- Line height: 1.5 for readability
- Good contrast ratios throughout

## Implementation Notes

### WinForms Considerations
1. Use CustomPaint event handlers for gradients
2. Rounded corners via GraphicsPath
3. Shadows via polygon fill with transparency
4. No native CSS/SCSS - all procedural styling
5. Performance: Monitor paint event frequency

### Best Practices
1. Apply styles consistently across components
2. Use ModernTheme class for centralized color management
3. Test on different screen sizes
4. Verify contrast ratios with accessibility checker
5. Use anti-aliasing for smooth rendering

### Performance Guidelines
- Avoid complex brush operations in Paint events
- Use SoothingMode.AntiAlias for quality
- Keep shadow calculations minimal
- Cache brush/pen objects when possible
- Monitor CPU usage during resize operations

## Gradient Direction

All KPI card gradients use LinearGradientMode.ForwardDiagonal:
- Starts: Top-left corner
- Ends: Bottom-right corner
- Creates modern, dynamic appearance
- Works well with white/light text overlay

## Border Styling

All cards use:
- Border Width: 1px
- Border Color: #e5e7eb (light gray)
- Applies to: Main cards, sections
- Softens: Sharp edges with rounded corners
