# ZhongMode Design System - Quick Reference Card

## 🎨 Core Colors

```
Primary Background:     #0A0C10  (Deep charcoal-blue)
Accent Color:           #6ECFE6  (Bright cyan)
Primary Text:           #F5F7FB  (Warm white)
Secondary Text:         #D1D5E0  (Medium gray)
Muted Text:             #8B95A8  (Dark gray)
```

## 🔷 Key Brushes (Copy to Resources)

```xaml
<!-- Accent -->
<SolidColorBrush x:Key="AccentBrush" Color="#6ECFE6"/>

<!-- Text -->
<SolidColorBrush x:Key="MutedBrush" Color="#8B95A8"/>
<SolidColorBrush x:Key="TextPrimaryBrush" Color="#F5F7FB"/>

<!-- Glass Surfaces -->
<LinearGradientBrush x:Key="SurfaceBrush" StartPoint="0,0" EndPoint="1,1">
    <GradientStop Color="#D31B232F" Offset="0"/>
    <GradientStop Color="#B9141B26" Offset="1"/>
</LinearGradientBrush>

<LinearGradientBrush x:Key="InsetSurfaceBrush" StartPoint="0,0" EndPoint="1,1">
    <GradientStop Color="#8C192230" Offset="0"/>
    <GradientStop Color="#6E141B25" Offset="1"/>
</LinearGradientBrush>

<!-- Border Lighting -->
<LinearGradientBrush x:Key="GlassEdgeBrush" StartPoint="0,0" EndPoint="1,1">
    <GradientStop Color="#506ECFE6" Offset="0"/>
    <GradientStop Color="#20FFFFFF" Offset="0.4"/>
    <GradientStop Color="#15FFFFFF" Offset="1"/>
</LinearGradientBrush>

<!-- Shadow -->
<DropShadowEffect x:Key="GlassShadow" Color="#000000" 
                  BlurRadius="24" ShadowDepth="8" Opacity="0.32"/>
```

## 📦 Component Styles (Copy to Resources)

### Glass Panel Container
```xaml
<Style x:Key="GlassPanel" TargetType="Border">
    <Setter Property="Background" Value="{StaticResource SurfaceBrush}"/>
    <Setter Property="BorderBrush" Value="{StaticResource GlassEdgeBrush}"/>
    <Setter Property="BorderThickness" Value="1"/>
    <Setter Property="CornerRadius" Value="16"/>
    <Setter Property="Effect" Value="{StaticResource GlassShadow}"/>
</Style>
```

### Inset Panel (Nested Content)
```xaml
<Style x:Key="InsetGlassPanel" TargetType="Border">
    <Setter Property="Background" Value="{StaticResource InsetSurfaceBrush}"/>
    <Setter Property="BorderBrush" Value="#30FFFFFF"/>
    <Setter Property="BorderThickness" Value="1"/>
    <Setter Property="CornerRadius" Value="10"/>
</Style>
```

### Accent Button (Primary Action)
```xaml
<Style x:Key="AccentButton" TargetType="Button">
    <Setter Property="Background" Value="#D26ECFE6"/>
    <Setter Property="Foreground" Value="#071319"/>
    <Setter Property="BorderBrush" Value="#70FFFFFF"/>
    <Setter Property="BorderThickness" Value="1"/>
    <Setter Property="Padding" Value="18,12"/>
    <!-- Template with hover states in MainWindow.xaml -->
</Style>
```

### Text Input
```xaml
<Style x:Key="SurfaceTextBox" TargetType="TextBox">
    <Setter Property="Background" Value="#A5141B25"/>
    <Setter Property="BorderBrush" Value="#385B7A8E"/>
    <Setter Property="CaretBrush" Value="#6ECFE6"/>
    <!-- Focus template in MainWindow.xaml -->
</Style>
```

## 🎯 Usage Examples

### Add a New Glass Panel
```xaml
<Border Style="{StaticResource GlassPanel}" Padding="20" Margin="0,0,0,20">
    <StackPanel>
        <TextBlock Text="Your Title" FontSize="20" FontWeight="Bold"/>
        <TextBlock Text="Your content..." Foreground="{StaticResource MutedBrush}"/>
    </StackPanel>
</Border>
```

### Add a List of Items
```xaml
<Border Style="{StaticResource GlassPanel}" Padding="20">
    <ItemsControl x:Name="MyList">
        <ItemsControl.ItemTemplate>
            <DataTemplate>
                <Border Style="{StaticResource InsetGlassPanel}" Padding="12" Margin="0,5,0,0">
                    <StackPanel>
                        <TextBlock Text="{Binding Title}" Foreground="{StaticResource AccentBrush}"/>
                        <TextBlock Text="{Binding Description}" Foreground="{StaticResource MutedBrush}"/>
                    </StackPanel>
                </Border>
            </DataTemplate>
        </ItemsControl.ItemTemplate>
    </ItemsControl>
</Border>
```

### Add a Primary Action Button
```xaml
<Button Content="Save Changes" 
        Style="{StaticResource AccentButton}" 
        Click="OnSaveClick"/>
```

### Add a Text Input
```xaml
<TextBox x:Name="SearchInput"
         Style="{StaticResource SurfaceTextBox}"
         ToolTip="Enter search term"/>
```

## 🔄 Text Color Quick Map

```
Very Important (Titles):        #F5F7FB (TextPrimaryBrush)
Important (Secondary):          #D1D5E0 (TextSecondaryBrush)
Normal (Body):                  #F5F7FB (TextPrimaryBrush)
De-emphasized (Labels):         #8B95A8 (MutedBrush)
Interactive (Buttons, Links):   #6ECFE6 (AccentBrush)
Disabled / Inactive:            #6B7A8E (Faded)
```

## 🎨 Rounded Corners Convention

```
Small interactive elements (buttons):     CornerRadius="10"
Main containers (panels):                 CornerRadius="16"
Inset content (nested panels):            CornerRadius="10"
```

## ✨ Shadow Convention

```
Main floating panels:   GlassShadow (24px blur, 8px depth, 32% opacity)
Sidebar:               Custom (20px blur, 0 depth, 40% opacity)
Nested content:        No shadow (contained within parent)
Floating popup:        Enhanced (28px blur, 10px depth, 38% opacity)
```

## 🎭 State Changes

### Button Hover
```xaml
<Trigger Property="IsMouseOver" Value="True">
    <Setter TargetName="ButtonBorder" Property="Background" Value="#E25EC8E0"/>
    <Setter TargetName="ButtonBorder" Property="BorderBrush" Value="#B3D8F4FF"/>
</Trigger>
```

### Input Focus
```xaml
<Trigger Property="IsKeyboardFocused" Value="True">
    <Setter TargetName="TextBoxBorder" Property="BorderBrush" Value="#806ECFE6"/>
    <Setter TargetName="TextBoxBorder" Property="Background" Value="#B41C2436"/>
</Trigger>
```

## 🚫 DON'T

- ❌ Use warm gold (#E6B85C) - old accent color
- ❌ Use flat solid colors for panels
- ❌ Mix rounded corners (use 10 or 16, not random values)
- ❌ Create custom shadows (use GlassShadow)
- ❌ Add blur effects (use gradient opacity instead)
- ❌ Create panels without borders
- ❌ Use light backgrounds (maintain dark theme)
- ❌ Change fonts from "Segoe UI"

## ✅ DO

- ✅ Use cyan accent (#6ECFE6) for all interactive elements
- ✅ Use glass gradients for panel backgrounds
- ✅ Apply GlassPanel or InsetGlassPanel styles
- ✅ Use MutedBrush for secondary text
- ✅ Use TextPrimaryBrush for main content
- ✅ Maintain dark background (#0A0C10)
- ✅ Apply drop shadows to floating elements
- ✅ Use white for primary text (#F5F7FB)

## 🔧 Modify Theme Colors

To change the accent color throughout the app:
1. Find: `<SolidColorBrush x:Key="AccentBrush" Color="#6ECFE6"/>`
2. Change hex value
3. Update GlassEdgeBrush to use new color: `<GradientStop Color="#50[NEW_COLOR]" ...`

To darken/lighten surfaces:
1. Find: `<LinearGradientBrush x:Key="SurfaceBrush">`
2. Adjust alpha channel in first color (D3 = 83% opacity, try B9 = 73% for darker)
3. Adjust second color similarly

## 📊 Opacity Reference

```
100% opacity     = FF (solid)
90% opacity      = E6
82% opacity      = D2
81% opacity      = CF
71% opacity      = B6
70% opacity      = B3
65% opacity      = A5
50% opacity      = 80
48% opacity      = 7A
44% opacity      = 70
40% opacity      = 66
38% opacity      = 61
32% opacity      = 52
30% opacity      = 4D
20% opacity      = 33
15% opacity      = 26
```

Format: `#[AA]RRGGBB` where AA is opacity

## 📱 Responsive Notes

- Min window size: 900×620px
- Sidebar width: 238px fixed
- Main content: Flexible with 38px margins
- ScrollViewer handles overflow
- Floating window: 380px width, flexible height (max 570px)

## 🎓 Design Philosophy

This design system creates a **premium, modern desktop application** by combining:
- **Dark backgrounds** for reduced eye strain
- **Frosted glass surfaces** for depth and sophistication
- **Cyan accents** for modern, technical feel
- **Subtle shadows** for elevation hierarchy
- **Clear typography** for readability

Result: ZhongMode feels like a high-quality, professionally-designed application.

---

**Keep this card handy when adding new UI elements!**
