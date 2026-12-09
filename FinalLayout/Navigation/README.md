# Navigation Developer Guide

The `Navigation` folder defines a **single, code-first navigation model** for the app. Menus, breadcrumbs, the home page tiles and hub pages are all driven from one immutable tree built at startup.

## 1. Files at a glance

| File | Responsibility |
|---|---|
| `NavNodeKind.cs` | Enum: `Group`, `Hub`, `Page` |
| `NavNode.cs` | A node in the tree (key, text, route, icon, children, parent, actions) |
| `NavAction.cs` | Extra action link (`Text`, `Route`, `Icon`) shown on a page tile |
| `NavKeys.cs` | Constants for node keys (lowercase dotted) |
| `Routes.cs` | Constants for URL routes + `Routes.Hub(key)` helper |
| `NavigationBuilder.cs` | Fluent builder + **validation** |
| `AppNavigation.cs` | The actual app menu definition (`Build()`) |
| `NavigationTree.cs` | Immutable, indexed tree with lookups |
| `NavigationContext.cs` | Scoped service tracking the *current* node/path as the URL changes |

## 2. Node model

```mermaid
graph TD
    Root["Root level"] --> P1["Page (Home, Dashboard)"]
    Root --> G["Group (e.g. People)"]
    G --> P2["Page"]
    G --> H["Hub (route: /hub/{key})"]
    H --> P3["Page"]
```

Rules enforced by `NavigationBuilder.Validate`:

| Kind | Allowed location | Route | Children |
|---|---|---|---|
| **Group** | Root only | Must **not** have one | ≥ 1 (Pages or Hubs) |
| **Hub** | Root or in a Group | Auto-generated `/hub/{key}` | ≥ 1, **Pages only** |
| **Page** | Root, Group or Hub | Required, root-relative (`/…`) | None |

Additional rules for all nodes:
- Key must match `^[a-z0-9]+(-[a-z0-9]+)*(\.[a-z0-9]+(-[a-z0-9]+)*)*$` (e.g. `people.my-people`).
- Keys are unique (ordinal); routes are unique (case-insensitive, normalised).
- Text is required; routable nodes (Page/Hub) require an icon.

Validation failures throw `InvalidOperationException` at startup, so mistakes are caught immediately.

The builder only exposes methods that make sense at each level:

```mermaid
classDiagram
    class NavigationBuilder { +Page() +Hub() +Group() +Build() NavigationTree }
    class GroupBuilder { +Page() +Hub() }
    class HubBuilder { +Page() }
    NavigationBuilder ..> GroupBuilder : Group(configure)
    NavigationBuilder ..> HubBuilder : Hub(configure)
    GroupBuilder ..> HubBuilder : Hub(configure)
```

## 3. Startup flow

```mermaid
sequenceDiagram
    participant P as Program.cs
    participant A as AppNavigation.Build()
    participant B as NavigationBuilder
    participant T as NavigationTree
    P->>A: AddSingleton(AppNavigation.Build())
    A->>B: .Page/.Group/.Hub chain
    B->>B: Validate (keys, routes, kinds), set Parent
    B->>T: new NavigationTree(roots)
    T->>T: Index by key, by route, build prefix list
    P->>P: AddScoped<NavigationContext>()
```

- `NavigationTree` is a **singleton** (shared, immutable).
- `NavigationContext` is **scoped** (per user circuit/session) because it tracks the current URL.

## 4. Tree indexing and lookups

`NavigationTree` builds three structures:

| Structure | Purpose |
|---|---|
| `_byKey` | `Find(key)` / `TryFind(key, out node)` |
| `_byRoute` | Exact URL match (case-insensitive, normalised) |
| `_prefixRoutes` | Routes sorted **longest first**, excluding `/`, for prefix matching |

### URL → node resolution (`FindByUrl`)

```mermaid
flowchart TD
    A[uri] --> B{null or whitespace?}
    B -- yes --> N[return null]
    B -- no --> C[NormalizePath]
    C --> D{Exact match in _byRoute?}
    D -- yes --> R[return node]
    D -- no --> E[Iterate _prefixRoutes, longest first]
    E --> F{path starts with prefix AND<br/>next char is '/' or end?}
    F -- yes --> R
    F -- no --> G{more prefixes?}
    G -- yes --> E
    G -- no --> N
```

Prefix matching lets sub-routes (e.g. `/people/my-people/42`) still resolve to the `My People` node, so breadcrumbs and highlighting keep working on detail pages. The boundary check prevents `/payrolls-old` matching `/payrolls`. Note that `/` only matches exactly.

### `NormalizePath`
Strips scheme/host (absolute URIs), query string and fragment, ensures a leading `/`, and trims trailing `/` (except for the root).

### `PathTo(node)`
Walks `Parent` links upward and returns root→node order, **excluding Groups** (groups are not navigable, so they're omitted from breadcrumbs).

Example: `people.roles-and-positions.roles` → `[Roles & Positions (hub), Roles]`.

## 5. Tracking the current location

```mermaid
sequenceDiagram
    participant U as User
    participant NM as NavigationManager
    participant NC as NavigationContext
    participant T as NavigationTree
    participant UI as Breadcrumbs / Layout
    Note over NC: ctor: Update(NavigationManager.Uri)
    U->>NM: Click link / NavigateTo
    NM-->>NC: LocationChanged
    NC->>T: FindByUrl(location)
    NC->>T: PathTo(node)
    NC-->>UI: Changed event
    UI->>UI: StateHasChanged
```

`NavigationContext` exposes `CurrentNode`, `CurrentPath` and a `Changed` event. It unsubscribes in `Dispose()`; components that subscribe to `Changed` must also unsubscribe.

## 6. Consumers

```mermaid
graph LR
    Tree[(NavigationTree<br/>singleton)] --> ML[MainLayout<br/>menu]
    Tree --> Home[Home.razor<br/>group tiles]
    Tree --> Hub[Hub.razor<br/>/hub/key page]
    Tree --> BC[NavBreadcrumbs]
    Ctx[NavigationContext<br/>scoped] --> ML
    Ctx --> BC
    Hub --> Grid[NavTileGrid<br/>shows node.Actions]
```

- **Hub page** uses `Routes.HubTemplate` (`/hub/{Key}`) and looks up the node by key to render its children as tiles.
- **NavTileGrid** renders each node's `Actions` (extra buttons) when present.

## 7. Example hierarchy (from `AppNavigation`)

```mermaid
graph LR
    Home[Home /]
    Dash[Dashboard /dashboard]
    PeopleG{{Group: People}} --> PH[[Hub: People]] --> MP[My People] & ON[Onboard] & PP[People Parameters]
    PeopleG --> OS[Organisation Structure]
    PeopleG --> CF[Custom Fields]
    PeopleG --> RH[[Hub: Roles & Positions]] --> RO[Roles] & PO[Positions]
    AttG{{Group: Attendance & Time}} --> AD[Dashboard] & CL[Clockings] & TS[Timesheets] & AB[Absence]
    SchG{{Group: Scheduling}} --> PCH[[Hub: Patterns & Classifications]] --> WP[Working Patterns] & WT[Templates] & WPC[Pattern Classifications] & WDC[Day Classifications]
    SchG --> FS[Flexitime Schemes]
    SchG --> CR[Calculation Rules]
    PayG{{Group: Pay & Rules}} --> PR[Payrolls] & RG[Rounding and Gracing]
```

## 8. How-to

### Add a page to an existing group
1. Add a key in `NavKeys.cs` (e.g. `public const string Leave = "attendance.leave";`).
2. Add a route in `Routes.cs` (`public const string AttendanceLeave = "/attendance-leave";`).
3. Add `.Page(NavKeys.Attendance.Leave, "Leave", Routes.AttendanceLeave, SvgIcon.Plane, "Description")` inside the group in `AppNavigation.cs`.
4. Create the `.razor` page with `@page "/attendance-leave"` (use the `Routes` constant, e.g. `@page Routes.AttendanceLeave`).

### Add a hub
Use `.Hub(key, text, icon, h => h.Page(...), description)`. Do **not** supply a route—it becomes `/hub/{Uri.EscapeDataString(key)}` automatically. Hubs may only contain pages.

### Add a new group
`.Group(NavKeys.X.Group, "Text", g => g.Page(...).Hub(...))`. Groups must be at the root, have no route and contain at least one child.

### Add tile actions to a page
Pass `actions: [new NavAction("Add", Routes.Onboard, SvgIcon.Plus)]` to `Page(...)`.

### Link to a page from code
```csharp
var node = navigationTree.Find(NavKeys.People.MyPeople);   // throws if missing
navigationManager.NavigateTo(node.Route!);
```

## 9. Gotchas

- Hub keys double as URL segments; keep them lowercase/dotted.
- A route not registered in the tree (e.g. `/not-found`) resolves to `CurrentNode == null` and an empty `CurrentPath`.
- Prefix matching means a detail route needs no registration, but its parent route must be a real node route.
- Nodes are immutable after `Build()`; `Parent` is set only during validation (`internal set`).
- Route uniqueness is case-insensitive.
