# Pages

Calm and clear. A visitor books on a phone, often in a hurry.

## Look

| Name | Colour | For |
|------|--------|-----|
| Background | `#FAF9F5` | the page |
| Surface | `#FFFFFF` | cards |
| Text | `#1F1E1D` | everything you read |
| Muted | `#6B6862` | less important text |
| Accent | `#B4532F` | main button, links, chosen seat |
| Line | `#E3DFD3` | borders |

- Define the colours once, as CSS variables in `wwwroot/app.css`. No CSS framework.
- One font family: the system font. Body text 16 px or larger.
- Spacing in steps of 8 px. Corners of 8 px.
- One main button per page.

## Behaviour

- Works from 390 px wide. No sideways scrolling, except inside the seat map.
- Every page has a title, one `h1`, and a way back.
- While data loads, say so. When there is nothing to show, say why and what to do.
- An error says what happened and what to do now, in normal words.
- A button that is working cannot be pressed twice.

## For everyone

- Everything works with a keyboard, and you can see where the focus is.
- Every input has a label.
- Never use only colour to tell something. A taken seat also has a cross.

## Format

- Date `Fri 14 March`, time `19:30`, price `€12.00`, duration `1 h 45 min`.
