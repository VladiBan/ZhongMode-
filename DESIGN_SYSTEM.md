# ZhongMode Dark Liquid Glass Design System

## Overview
ZhongMode has been redesigned with a **Dark Liquid Glass aesthetic** inspired by Apple's Liquid Glass and modern glassmorphism interfaces. The new design emphasizes depth, transparency, and refined surfaces while maintaining excellent readability and performance on Windows 10.

## Design Philosophy

### Core Principles
- **Depth over Flatness**: Layered surfaces with subtle shadows create visual hierarchy
- **Transparency & Frosting**: Glass-like panels with controlled opacity provide a premium feel
- **Lighting**: Subtle cyan/blue accents and gentle light reflections guide focus
- **Performance**: No excessive blur or glow effects that would impact performance
- **Readability**: Chinese characters and Pinyin remain crystal clear at all times
- **Consistency**: Unified design language across all UI surfaces

## Color Palette

### Background Colors
- **Deep Background**: `#0A0C10` - Near-black base for the main window
- **Surface Dark**: `#12151F` - Deeper surface for subtle contrast

### Glass Surface Gradients
- **Primary Surface**: Gradient from `#D31B232F` to `#B9141B26` (subtle two-tone frosted glass)
- **Inset Surface**: Gradient from `#8C192230` to `#6E141B25` (deeper recessed panels)

### Accent Colors
- **Cyan Accent**: `#6ECFE6` - Primary interactive element color
- **Cyan Alt**: `#4DB8D9` - Secondary accent tone

### Text Colors
- **Primary Text**: `#F5F7FB` - Main readable text
- **Secondary Text**: `#D1D5E0` - Supporting text
- **Muted Text**: `#8B95A8` - Disabled/subtle text
- **Labels**: `#6B7A8E` - Small caps and hints

## Border & Edge Effects

### Glass Edge Gradient (Subtle Light Reflection)
A refined gradient used on panel borders:
- Starts with `#506ECFE6` (cyan tint)
- Transitions through `#20FFFFFF` (subtle white highlight)
- Ends with `#15FFFFFF` (almost invisible fade)

This creates the illusion of a light reflection on glass without being harsh or distracting.

### Border Opacity Variations
- **Accent Buttons**: `#70FFFFFF` - Prominent light border on interactive elements
- **Text Input Focus**: `#806ECFE6` - Cyan glow when focused
- **Quiet Buttons**: Transparent by default, hover shows `#1A2634` background

## Shadow Effects

### Glass Shadow (Primary)
- **Blur Radius**: 24px - Soft, diffused
- **Shadow Depth**: 8px - Moderate elevation
- **Opacity**: 32% - Restrained to avoid harshness
- **Color**: Pure black `#000000`

Applied to: Main glass panels, floating lookup window

### Sidebar Shadow
- **Blur Radius**: 20px
- **Shadow Depth**: 0px (vertical, no displacement)
- **Opacity**: 40% - Slightly more prominent due to sidebar position

## Component Styles

### Glass Panel (Main Surface)
- Background: Primary surface gradient
- Border: Glass edge gradient
- BorderThickness: 1px
- CornerRadius: 16px
- Effect: Glass shadow

Used for: Section containers, feature panels

### Inset Glass Panel (Recessed Surface)
- Background: Inset surface gradient
- Border: `#30FFFFFF` (soft white)
- BorderThickness: 1px
- CornerRadius: 10px
- No shadow (sits within parent container)

Used for: Result displays, item lists, nested content

### Navigation Button
- Base: Transparent background
- Hover: `#1E2A3A` with `#536ECFE6` border
- Pressed: `#213340` background
- BorderRadius: 10px

### Text Input
- Background: `#A5141B25` (semi-transparent glass)
- Border: `#385B7A8E` (muted blue)
- Focus Border: `#806ECFE6` (cyan glow)
- Focus Background: `#B41C2436` (slightly more opaque)
- CornerRadius: 10px
- Caret: Cyan accent color
- Selection: Cyan with 45% opacity

### Accent Button (Cyan)
- Background: `#D26ECFE6` (bright cyan, 82% opacity)
- Foreground: `#071319` (dark navy for contrast)
- Border: `#70FFFFFF` (light edge)
- BorderRadius: 10px
- Hover: `#E25EC8E0` (lighter cyan)
- Pressed: 82% opacity reduction
- Disabled: 48% opacity

## Sidebar Design

### Background
- Gradient from `#D8151D2B` to `#C8101620`
- Shadow effect: 20px blur, 40% opacity
- Logo accent: Cyan color `#6ECFE6`

### Separator Lines
- Main divider: Gradient line fading from white to transparent
- Sub-divider: `#15FFFFFF` (nearly invisible white line)
- Purpose: Subtle visual separation without breaking the glass aesthetic

## Floating Lookup Popup

The floating lookup window is styled as a **small hovering glass panel**:

- Size: 380px width, flexible height (max 570px)
- Background: Same glass surface gradient as main panels
- Border: Glass edge gradient (1px)
- CornerRadius: 16px
- Shadow: 28px blur, 10px depth, 38% opacity (pronounced for floating effect)
- Effect: Appears to hover above the current application

### Accent Dot
- Small 8×8px circle in cyan accent color
- Positioned in the title bar to indicate interactivity

### Panel Details Section
- Inset surface gradient background
- Light white border for depth
- CornerRadius: 10px
- Scroll area with max height constraint

## Typography

### Font Family
- **Primary**: Segoe UI (system font for Windows)
- **Sizes**: 10px (labels) through 32px (emphasis)
- **Weights**: Regular, SemiBold, Bold

### Text Hierarchy
1. **Page Titles**: 30px Bold in primary text color
2. **Section Headers**: 20px Bold
3. **Card Titles**: 16-19px Bold or SemiBold
4. **Body Text**: 14-16px Regular
5. **Labels & Hints**: 10-12px SemiBold in muted color

## Transitions & Interactions

### Hover Effects
- **Navigation Buttons**: Smooth background and border color transition
- **Text Inputs**: Border color shift to cyan on focus
- **Accent Buttons**: Background lightens, border brightens
- **Quiet Buttons**: Background appears, text color shifts to cyan

### Opacity Modulation
- Buttons use opacity changes (not just color) for pressed state
- Maintains glass aesthetic while providing feedback
- Disabled states reduce opacity to 50-48%

## Accessibility & Readability

### Contrast
- All text meets WCAG AA standards for contrast
- Primary text (`#F5F7FB`) on glass backgrounds provides >8:1 contrast ratio
- Accent color (#6ECFE6) is bright enough for visibility while comfortable for extended viewing

### No Excessive Effects
- Blur is intentional gradient-based opacity, not CSS blur
- No blur effects on text areas (maintains readability)
- Shadows are subtle and serve structural purpose only

### Chinese Text
- Clear, unobstructed presentation
- Adequate spacing and sizing
- Accent color applied only to metadata, not content

## Technical Implementation

### XAML Techniques
1. **LinearGradientBrush**: Creates frosted glass appearance
2. **DropShadowEffect**: Provides elevation and depth
3. **Custom ControlTemplates**: For consistent button and input styling
4. **Transparent Window**: Floating popup uses transparency for layering
5. **Dynamic Brush Resources**: Easy theme adjustment in future

### No External Dependencies
- Pure WPF capabilities
- No third-party UI frameworks
- Compatible with Windows 10 and later

### Performance Considerations
- Gradients compiled at startup
- Shadow effects limited to key surfaces
- No real-time blur processing
- Transitions via built-in WPF capabilities

## Component Locations

| Component | File | Key Elements |
|-----------|------|--------------|
| Main Window | `MainWindow.xaml` | Sidebar, navigation, content pages |
| Home Page | `MainWindow.xaml` | Glass panels, feature cards |
| Dictionary Page | `MainWindow.xaml` | Search box, result display, sentence analysis |
| Vocabulary Page | `MainWindow.xaml` | Saved words list in glass containers |
| Settings Page | `MainWindow.xaml` | Configuration options in glass panel |
| Floating Lookup | `FloatingLookupWindow.xaml` | Hover popup with word details |

## Future Customization

### Theme Variables (All in Window.Resources)
To adjust the design, modify these key brushes:
- `BackgroundDarkBrush`: Main window background
- `SurfaceBrush`: Primary surface gradient
- `AccentBrush`: Interactive element color
- `MutedBrush`: Secondary text color
- `GlassShadow`: Elevation shadow effect

### Design Consistency
When adding new UI elements:
1. Use `SurfaceBrush` for panel backgrounds
2. Apply `GlassShadow` for depth on main surfaces
3. Use `AccentBrush` for interactive elements (buttons, focus states)
4. Maintain minimum border radius of 10px
5. Use cyan for all highlights and focus states

## Color Reference Quick Guide

| Use Case | Color | XAML |
|----------|-------|------|
| Window Background | Very dark charcoal | `#0A0C10` |
| Panel Surface | Dark frosted glass | Gradient `#D31B232F` → `#B9141B26` |
| Panel Inset | Recessed glass | Gradient `#8C192230` → `#6E141B25` |
| Primary Text | Light gray-blue | `#F5F7FB` |
| Secondary Text | Medium gray | `#D1D5E0` |
| Interactive (Accent) | Bright cyan | `#6ECFE6` |
| Muted/Disabled | Dark gray | `#8B95A8` |
| Button Hover | Deep teal | `#1E2A3A` |
| Border Accent | Cyan | `#536ECFE6` - `#806ECFE6` |

## Summary

The Dark Liquid Glass design transforms ZhongMode into a **premium, polished desktop application** that feels modern and refined. The careful balance of transparency, lighting, and depth creates an interface that is both visually engaging and functionally clear—essential for a language learning tool where readability is paramount.
