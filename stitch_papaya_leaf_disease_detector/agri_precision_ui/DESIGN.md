---
name: Agri-Precision UI
colors:
  surface: '#f7f9fb'
  surface-dim: '#d8dadc'
  surface-bright: '#f7f9fb'
  surface-container-lowest: '#ffffff'
  surface-container-low: '#f2f4f6'
  surface-container: '#eceef0'
  surface-container-high: '#e6e8ea'
  surface-container-highest: '#e0e3e5'
  on-surface: '#191c1e'
  on-surface-variant: '#404943'
  inverse-surface: '#2d3133'
  inverse-on-surface: '#eff1f3'
  outline: '#707973'
  outline-variant: '#bfc9c1'
  surface-tint: '#2c694e'
  primary: '#0f5238'
  on-primary: '#ffffff'
  primary-container: '#2d6a4f'
  on-primary-container: '#a8e7c5'
  inverse-primary: '#95d4b3'
  secondary: '#0e6c4a'
  on-secondary: '#ffffff'
  secondary-container: '#a0f4c8'
  on-secondary-container: '#19724f'
  tertiary: '#3d485b'
  on-tertiary: '#ffffff'
  tertiary-container: '#556073'
  on-tertiary-container: '#cfdbf2'
  error: '#ba1a1a'
  on-error: '#ffffff'
  error-container: '#ffdad6'
  on-error-container: '#93000a'
  primary-fixed: '#b1f0ce'
  primary-fixed-dim: '#95d4b3'
  on-primary-fixed: '#002114'
  on-primary-fixed-variant: '#0e5138'
  secondary-fixed: '#a0f4c8'
  secondary-fixed-dim: '#85d7ad'
  on-secondary-fixed: '#002113'
  on-secondary-fixed-variant: '#005236'
  tertiary-fixed: '#d8e3fa'
  tertiary-fixed-dim: '#bcc7dd'
  on-tertiary-fixed: '#111c2c'
  on-tertiary-fixed-variant: '#3c475a'
  background: '#f7f9fb'
  on-background: '#191c1e'
  surface-variant: '#e0e3e5'
typography:
  display:
    fontFamily: Inter
    fontSize: 40px
    fontWeight: '600'
    lineHeight: 52px
    letterSpacing: -0.02em
  headline-lg:
    fontFamily: Inter
    fontSize: 32px
    fontWeight: '600'
    lineHeight: 40px
  headline-lg-mobile:
    fontFamily: Inter
    fontSize: 24px
    fontWeight: '600'
    lineHeight: 32px
  title-md:
    fontFamily: Inter
    fontSize: 20px
    fontWeight: '500'
    lineHeight: 28px
  body-sm:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '400'
    lineHeight: 20px
  label-xs:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: '500'
    lineHeight: 16px
    letterSpacing: 0.05em
rounded:
  sm: 0.25rem
  DEFAULT: 0.5rem
  md: 0.75rem
  lg: 1rem
  xl: 1.5rem
  full: 9999px
spacing:
  unit: 4px
  gutter: 16px
  margin-page: 32px
  margin-mobile: 16px
  container-max: 1440px
---

## Brand & Style
This design system is built for agricultural precision and scientific reliability. It adapts the **WinUI 3 (Fluent Design)** language to the context of plant pathology and AI diagnostics. The aesthetic is clean, professional, and technical, prioritizing legibility in high-stakes environments like research labs or sun-drenched fields.

The style leverages **Corporate Modernism** with a specific focus on "Layered Depth"—using subtle shadows and material effects to separate diagnostic data from administrative controls. It aims to evoke a sense of trust and accuracy, positioning the AI not just as a tool, but as a dependable expert partner for farmers and researchers.

## Colors
The palette is rooted in botanical reality. The **Primary Green (#2D6A4F)** represents healthy foliage and growth, serving as the main action color for primary buttons and active states. The **Secondary Green (#74C69D)** is used for success indicators and highlights within diagnostic charts.

**Slate Grays** provide a technical foundation for text and iconography, ensuring high contrast against **Clean Whites**. 
- **Mica Material:** A semi-transparent surface used for the main application window background to create a sense of place.
- **Acrylic Material:** Used for transient surfaces like flyouts and menus to maintain context with the layers beneath.
- **Signal Colors:** Used sparingly—Red for "Disease Detected," Amber for "Nutrient Deficiency," and Primary Green for "Healthy."

## Typography
We utilize **Inter** as a functional alternative to Segoe UI, ensuring a systematic and legible experience across both Windows desktop and mobile web views. 

The type hierarchy is designed for data density. **Display** and **Headline** roles are reserved for diagnostic summaries and dashboard titles. **Body-sm** is the workhorse for leaf analysis reports and metadata. All labels use a slightly tighter weight or uppercase styling to distinguish data headers from user-generated content. For mobile views, typography scales down to prevent horizontal scrolling in data-heavy tables.

## Elevation & Depth
Depth is communicated through **Tonal Layers** and WinUI-specific materials rather than heavy shadows.

- **Level 0 (Mica):** The foundation layer. It is opaque and tinted with the desktop wallpaper colors.
- **Level 1 (Card):** White surfaces with a 1px "Smoke" border (#E2E8F0) to define boundaries. Used for individual data points.
- **Level 2 (Command Bar):** Slightly elevated with a soft 4px blur shadow to indicate interactivity.
- **Level 3 (Acrylic Flyouts):** High-blur translucency for modals and menus, creating a physical sense of being "above" the content.

## Shapes
In accordance with WinUI 3 guidelines, this design system uses an **8px (Level 2)** corner radius for most UI elements. This strikes a balance between the precision of scientific software and the approachability of a modern app.

- **Standard Elements:** 8px for cards, input fields, and buttons.
- **Inner Elements:** Nested components (like images inside a card) use a 4px radius to maintain visual harmony.
- **Specialty Shapes:** Data points on graphs may use circles (fully rounded) to denote specific AI confidence nodes.

## Components
Consistent styling of WinUI-inspired elements:

- **Buttons:** Primary buttons use a solid botanical green fill with white text. Secondary buttons use a slate gray outline. Both feature the 8px radius and a subtle "down" press animation.
- **Diagnostic Cards:** Feature a top-aligned image slot with the AI detection overlay (bounding boxes), followed by a metadata section using `label-xs`.
- **Command Bar:** Anchored at the top or bottom of the screen, utilizing Acrylic backgrounds and Fluent icons for "Scan," "Export," and "History."
- **Input Fields:** Bottom-aligned border style when inactive, shifting to a 2px botanical green border when focused.
- **Chips/Status Tags:** Rounded pills used for disease categories (e.g., "Fungal," "Viral," "Healthy").
- **Fluent Icons:** Use the "Regular" weight for icons at 20px or 24px to ensure clarity on high-DPI screens.