---
name: radzen-blazor-guidelines
description: >
  Enforce Radzen-first Blazor UI implementation for YoloPilot. Use this whenever
  creating or modifying Razor components/pages/layouts to avoid native HTML controls
  when an equivalent Radzen component exists.
---

# Radzen Blazor Guidelines for YoloPilot

## Rules
1. Always prefer Radzen components over native HTML form controls.
2. Use `RadzenTheme` and Radzen theme names (`material`, `material-dark`) for appearance switching.
3. Use Radzen layout/navigation components (`RadzenLayout`, `RadzenSidebar`, `RadzenPanelMenu`, `RadzenHeader`, `RadzenBody`) for shell and menu behavior.
4. Keep interactions in C#/Blazor; avoid custom JavaScript for UI behavior.
5. Keep pages mobile-friendly using `RadzenStack`, `RadzenRow`, and `RadzenColumn`.
6. Avoid page-level `@rendermode` on routed pages when the app already sets interactivity at `Routes` level.
7. For Radzen button/menu events, prefer direct method-group handlers with Radzen-compatible signatures (`Task Handler(MouseEventArgs e)` or `void Handler(MouseEventArgs e)`).
8. For row-context actions (e.g., DataGrid buttons), use typed lambdas that pass both `MouseEventArgs` and row model to a strongly-typed handler.

## Component Mapping
- `input[type=text]` -> `RadzenTextBox`
- `textarea` -> `RadzenTextArea`
- `select` -> `RadzenDropDown`
- `input[type=checkbox]` -> `RadzenSwitch` (or `RadzenCheckBox` when needed)
- `button` -> `RadzenButton`
- raw alerts/messages -> `RadzenAlert`
- raw tables -> `RadzenDataGrid`
- ad-hoc list cards -> `RadzenDataList` + `RadzenCard`

## Theme Handling
- Render theme with `<RadzenTheme Theme="material|material-dark" />`.
- Store theme preference in settings persistence.
- Update UI via a shared state service and trigger rerender in root app component.

## Hamburger/Menu Behavior
- Sidebar should collapse after menu item selection.
- Use Radzen menu click events and `EventCallback` to notify layout.
- Handle sidebar close event for responsive behavior.

## Event Binding Pattern (Required)
- Buttons:
  - `Click="SaveAsync"` with `Task SaveAsync(MouseEventArgs e)`
- Row actions:
  - `Click="@(e => Edit(e, row))"` with `void Edit(MouseEventArgs e, TRow row)`
  - `Click="@(e => DeleteAsync(e, row.Id))"` with `Task DeleteAsync(MouseEventArgs e, string id)`
- Avoid `Click="@(_ => SomeAsync())"` when direct typed handlers can be used.

## Implementation Notes for YoloPilot
- Keep page titles with `PageTitle`.
- Use `RadzenCard` sections for page structure.
- Use `RadzenStack` for spacing instead of custom margin-heavy markup.
- For status displays, use `RadzenDataList` or `RadzenAlert`.
