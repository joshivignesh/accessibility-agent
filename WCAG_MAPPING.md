# WCAG 2.2 Rule Mapping

This document maps WCAG 2.2 success criteria to the detections implemented in the Accessibility Agent.

## Perceivable (1.x)

### 1.1 Text Alternatives

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 1.1.1 Non-text Content | ✅ Implemented | HTML, React | Images must have alt text |

### 1.3 Adaptable

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 1.3.1 Info and Relationships | ✅ Implemented | HTML | Semantic structure conveys meaning |

### 1.4 Distinguishable

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 1.4.3 Contrast (Minimum) | 🔄 Partial | CSS | 4.5:1 normal text, 3:1 large text |
| 1.4.4 Resize Text | 🔄 Partial | CSS | Text resizable without loss |

## Operable (2.x)

### 2.1 Keyboard Accessible

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 2.1.1 Keyboard | ✅ Implemented | React, JS | All functionality available via keyboard |
| 2.1.2 No Keyboard Trap | ⏳ Planned | JS | Focus can move away from elements |

### 2.4 Navigable

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 2.4.3 Focus Order | ⏳ Planned | HTML | Logical focus sequence |
| 2.4.7 Focus Visible | ✅ Implemented | CSS | Keyboard focus indicator visible |

### 2.5 Input Modalities

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 2.5.1 Pointer Gestures | 🔄 Partial | React | Alternatives to complex gestures |
| 2.5.5 Target Size | ⏳ Planned | CSS | 44x44 CSS pixels minimum |

## Understandable (3.x)

### 3.1 Readable

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 3.1.1 Language of Page | ✅ Implemented | HTML | Lang attribute on <html> |

### 3.3 Input Assistance

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 3.3.1 Error Identification | ⏳ Planned | HTML, React | Errors identified clearly |
| 3.3.2 Labels or Instructions | ✅ Implemented | HTML, React | Form fields have labels |
| 3.3.3 Error Suggestion | ⏳ Planned | HTML | Error messages suggest fixes |

## Robust (4.x)

### 4.1 Compatible

| Criterion | Status | Detector | Description |
|-----------|--------|----------|-------------|
| 4.1.2 Name, Role, Value | ✅ Implemented | React | Components have accessible names |
| 4.1.3 Status Messages | ⏳ Planned | React | Status updates announced |

---

## Status Legend

- ✅ **Implemented** - Fully working detection and fix
- 🔄 **Partial** - Partially implemented, may have limitations
- ⏳ **Planned** - In development queue
- ❌ **Not Planned** - Out of scope for now

## Examples

### 1.1.1 - Non-text Content (Images)

**Issue Detected:**
```html
<img src="logo.png" />
```

**Fix Applied:**
```html
<img src="logo.png" alt="Company logo" />
```

### 3.3.2 - Labels or Instructions (Form Fields)

**Issue Detected:**
```jsx
<input type="email" id="email-field" placeholder="Email" />
```

**Fix Applied:**
```jsx
<label htmlFor="email-field">Email Address</label>
<input type="email" id="email-field" placeholder="Email" />
```

### 4.1.2 - Name, Role, Value (Icon Buttons)

**Issue Detected:**
```jsx
<button><MenuIcon /></button>
```

**Fix Applied:**
```jsx
<button aria-label="Open menu" aria-expanded="false">
  <MenuIcon />
</button>
```

### 2.4.7 - Focus Visible (CSS)

**Issue Detected:**
```css
button {
  outline: none;
}
```

**Fix Applied:**
```css
button {
  outline: none;
}
button:focus {
  box-shadow: 0 0 0 3px rgba(0, 112, 224, 0.25);
}
```

---

For complete WCAG 2.2 guidelines, visit: https://www.w3.org/TR/WCAG22/
