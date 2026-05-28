# AuditNow Permission Architecture Documentation

## Overview

This document provides a comprehensive guide to understanding how permissions are managed in the AuditNow application. The system uses a role-based access control (RBAC) model combined with permission codes to control what users can do throughout the application. Permissions are tied to menus and actions (Create, Read, Edit, Delete, View), stored in a database, and enforced at the API level.

---

## Table of Contents

1. [System Architecture Overview](#system-architecture-overview)
2. [Database Schema](#database-schema)
3. [Core Components](#core-components)
4. [Permission Flow](#permission-flow)
5. [How to Use Permissions in Controllers](#how-to-use-permissions-in-controllers)
6. [User Interface Integration](#user-interface-integration)
7. [Menu Access Matrix and CRUD Linking](#menu-access-matrix-and-crud-linking)
8. [Common Workflows](#common-workflows)
9. [Best Practices](#best-practices)

---

## System Architecture Overview

The permission system in AuditNow follows these principles:

1. **Users** belong to one or more **Roles** (e.g., Admin, Manager, Auditor)
2. **Roles** are granted **Permissions** and access to **Menu Items**
3. **Permissions** represent specific actions (View, Create, Edit, Delete)
4. **Menu Items** are UI navigation elements that require permission checks
5. Permission codes follow a naming convention: `ResourceName.ActionType` (e.g., `MenuAccess.View`, `User.Create`)

### High-Level Flow

```
User (AspNetUsers)
  ↓
User Roles (AspNetUserRoles)
  ↓
Role (AspNetRoles)
  ↓
├─→ Role Permissions (RolePermissions) → Permissions (Permissions table)
├─→ Role Menu Items (RoleMenuItems) → Menu Items (MenuItems table)
  ↓
API Authorization Checks
  ↓
UI Rendering (Menus and Features)
```

---

## Database Schema

### Core Tables

#### 1. **AspNetUsers** (Built-in ASP.NET Identity)
Stores user account information.

```csharp
Id (Guid)           // Primary Key
UserName            // Login name
Email               // Email address
PasswordHash        // Hashed password
FirstName           // Custom field
LastName            // Custom field
IsVerified          // Email verification status
LegacyUserId        // For legacy system compatibility
```

#### 2. **AspNetRoles** (Built-in ASP.NET Identity)
Stores role definitions.

```csharp
Id (Guid)           // Primary Key
Name                // Role name (Admin, Manager, Auditor, Member, ReadOnly)
```

#### 3. **AspNetUserRoles** (Built-in ASP.NET Identity)
Maps users to roles (many-to-many junction table).

```csharp
UserId (Guid)       // FK to AspNetUsers
RoleId (Guid)       // FK to AspNetRoles
```

#### 4. **MenuItem** (Custom)
Defines navigation menu structure and hierarchy.

```csharp
Id (Guid)                // Primary Key
ParentId (Guid?)         // Foreign Key to MenuItem (for hierarchical menus)
DisplayName (string)     // Text shown in UI
Controller (string)      // MVC Controller name
Action (string)          // MVC Action name
Area (string?)           // MVC Area name
IconClass (string?)      // CSS class for icon
SortOrder (int)          // Display order in menu
IsEnabled (bool)         // Toggle visibility
Children (List<MenuItem>)// Recursive navigation property
```

**Example Menu Items:**
- "Dashboard" → Dashboard Controller
- "Users" → User Controller
  - "Add User" → User Controller, Create action
  - "Edit User" → User Controller, Edit action

#### 5. **Permission** (Custom)
Represents specific actions users can perform.

```csharp
Id (Guid)                // Primary Key
Code (string)            // Unique permission code (e.g., "User.Create")
Name (string)            // Display name
Description (string)     // Human-readable description
Category (string)        // Grouping category (e.g., "User Management")
MenuItemId (Guid?)       // Link to MenuItem (which resource this permission applies to)
```

**Example Permissions:**
- `User.View` - Can view users
- `User.Create` - Can create new users
- `User.Edit` - Can edit users
- `User.Delete` - Can delete users
- `MenuAccess.View` - Can view menu configuration
- `MenuAccess.Edit` - Can edit menu and permission assignments

#### 6. **RolePermission** (Custom)
Maps roles to permissions (many-to-many junction table).

```csharp
Id (Guid)                // Primary Key
RoleId (Guid)            // Foreign Key to AspNetRoles
PermissionsId (Guid)     // Foreign Key to Permission
Permission (Permission)  // Navigation property
```

**Example:**
- Admin Role → All Permissions
- Manager Role → User.View, User.Edit, Audit.View, Audit.Edit
- ReadOnly Role → User.View, Audit.View

#### 7. **RoleMenuItem** (Custom)
Maps roles to menu items (many-to-many junction table).

```csharp
Id (Guid)                // Primary Key
RoleId (Guid)            // Foreign Key to AspNetRoles
MenuItemId (Guid)        // Foreign Key to MenuItem
MenuItem (MenuItem)      // Navigation property
```

**Example:**
- Admin Role → All Menu Items
- Manager Role → Dashboard, Users, Audits menus
- ReadOnly Role → Dashboard (only view capability)

---

## Core Components

### 1. ApplicationUser (Identity/User/ApplicationUser.cs)
Extends ASP.NET Identity's IdentityUser with custom fields.

```csharp
public class ApplicationUser : IdentityUser<Guid>
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? VerificationCode { get; set; }
    public DateTime? VerificationCodeExpiry { get; set; }
    public bool IsVerified { get; set; }
    public int LegacyUserId { get; set; }
}
```

### 2. AuditNowIdentityDbContext (Data/AuditNowIdentityDbContext.cs)
Entity Framework DbContext that manages all identity-related tables.

```csharp
public class AuditNowIdentityDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<RoleMenuItem> RoleMenuItems { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
}
```

### 3. IUserAuthorizationService (IUserAuthorizationService.cs)
Core service interface that retrieves user menus and permissions.

```csharp
public interface IUserAuthorizationService
{
    Task<List<MenuItemDto>> GetMenuTreeAsync(ClaimsPrincipal user);
    Task<HashSet<string>> GetPermissionsAsync(ClaimsPrincipal user);
}
```

#### Implementation: UserAuthorizationService (Services/Security/UserAuthorizationService.cs)

**GetPermissionsAsync Method:**
1. Gets user ID from claims principal
2. Fetches all role IDs assigned to the user
3. Queries RolePermissions to find all permissions for those roles
4. Returns a HashSet of permission codes (strings like "User.Create")

```csharp
public async Task<HashSet<string>> GetPermissionsAsync(ClaimsPrincipal user)
{
    var userId = mUserManager.GetUserId(user);
    if(!Guid.TryParse(userId, out var userGuid))
        return new HashSet<string>();

    // Get user's role IDs
    var roleIds = await mIdentityDbContext.UserRoles
        .Where(ur => ur.UserId == userGuid)
        .Select(ur => ur.RoleId)
        .ToListAsync();

    // Get permissions for those roles
    var tPermissions = await mIdentityDbContext.RolePermissions
        .Where(rp => roleIds.Contains(rp.RoleId))
        .Select(rp => rp.Permission.Code)
        .Distinct()
        .ToListAsync();

    return tPermissions.ToHashSet();
}
```

**GetMenuTreeAsync Method:**
1. Gets user ID from claims principal
2. Fetches all role IDs assigned to the user
3. Queries RoleMenuItems to find menu items accessible to those roles
4. Builds a hierarchical menu tree, hiding inaccessible items
5. Returns MenuItemDto objects representing the navigable menu

```csharp
public async Task<List<MenuItemDto>> GetMenuTreeAsync(ClaimsPrincipal user)
{
    var tUserId = mUserManager.GetUserId(user);
    if(string.IsNullOrEmpty(tUserId))
        return [];

    // Get user's role IDs
    var tRoleIds = await mIdentityDbContext.UserRoles
        .Where(x => x.UserId == tUserGuid)
        .Select(x => x.RoleId)
        .ToListAsync();

    // Get accessible menu IDs
    var tAllowedMenuIds = await mIdentityDbContext.RoleMenuItems
        .Where(x => tRoleIds.Contains(x.RoleId))
        .Select(x => x.MenuItemId)
        .Distinct()
        .ToListAsync();

    // Build hierarchical tree
    return BuildMenuTree(tAllMenus, tAllowedMenuIds, null);
}
```

### 4. Permission Attribute (Security/PermissionAttribute.cs)
Declarative attribute to protect controller actions.

```csharp
public class PermissionAttribute : AuthorizeAttribute
{
    public PermissionAttribute(string permission)
    {
        Policy = $"Permission:{permission}";
    }
}
```

**Usage in Controllers:**
```csharp
[HttpGet]
[Permission("User.View")]
public IActionResult GetUsers() { }

[HttpPost]
[Permission("User.Create")]
public IActionResult CreateUser([FromBody] CreateUserRequest request) { }
```

### 5. Authorization Flow Components

Implementation note:
- `PermissionRequirement`, `PermissionPolicyProvider`, and `PermissionHandler` are implemented in the API layer under `AuditNow.Services.API/Security/Authorization/`.
- `PermissionAttribute` remains in `AuditNow.CrossCutting.Identity/Security/` so it can be reused where needed.

#### a) PermissionRequirement (AuditNow.Services.API/Security/Authorization/PermissionRequirement.cs)
Represents an authorization requirement for a specific permission.

```csharp
public class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}
```

#### b) PermissionPolicyProvider (AuditNow.Services.API/Security/Authorization/PermissionPolicyProvider.cs)
Dynamically creates authorization policies on-the-fly when permission codes are used.

```csharp
public class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        // Intercepts policy names like "Permission:User.Create"
        if(policyName.StartsWith("Permission:"))
        {
            var permission = policyName.Split(':')[1];  // Extract "User.Create"
            
            var policy = new AuthorizationPolicyBuilder()
                .AddRequirements(new PermissionRequirement(permission))
                .Build();

            return policy;
        }

        return await base.GetPolicyAsync(policyName);
    }
}
```

#### c) PermissionHandler (AuditNow.Services.API/Security/Authorization/PermissionHandler.cs)
Handles the authorization requirement by checking if the user has the permission.

```csharp
public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IUserAuthorizationService mUserAuthService;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, 
        PermissionRequirement requirement)
    {
        var tUser = context.User;
        if(tUser == null || !tUser.Identity!.IsAuthenticated)
            return;

        // Get user's permissions
        var tPermissions = await mUserAuthService.GetPermissionsAsync(tUser);

        // Check if user has the required permission
        if(tPermissions.Contains(requirement.Permission))
        {
            context.Succeed(requirement);
        }
    }
}
```

### 6. UserContextController (Controllers/UserContextController.cs)
API endpoint that serves user context data to the frontend.

```csharp
[ApiController]
[Route("api/usercontext")]
[Authorize]
public class UserContextController : ControllerBase
{
    private readonly IUserAuthorizationService mUserAuthService;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var menus = await mUserAuthService.GetMenuTreeAsync(User);
        var tPermissions = await mUserAuthService.GetPermissionsAsync(User);

        var result = new UserContextDto
        {
            Menus = menus,
            Permissions = tPermissions.ToList()
        };

        return Ok(result);
    }
}
```

Returns a `UserContextDto` containing:
- **Menus**: Hierarchical menu structure the user can access
- **Permissions**: List of permission codes (strings)

### 7. JWT Authentication (Configurations/AspNetIdentityConfig.cs)
Configures JWT Bearer token authentication.

```csharp
private static WebApplicationBuilder AddJwtSupport(this WebApplicationBuilder builder)
{
    var tAppJwtSettings = builder.Configuration.GetSection("AppJwtSettings");
    
    var tKey = Encoding.ASCII.GetBytes(tAppSettings.SecretKey);

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(tKey),
            ValidateIssuer = true,
            ValidateAudience = true,
            RequireExpirationTime = true,
            ValidAudience = tAppSettings.Audience,
            ValidIssuer = tAppSettings.Issuer,
            ClockSkew = TimeSpan.Zero
        };
    });
}
```

---

## Permission Flow

### Step-by-Step Authorization Flow

#### 1. **User Login**
- User provides credentials
- `TokenService` validates credentials and generates JWT token
- JWT contains user ID and claims

#### 2. **API Request with JWT**
- Client sends HTTP request with `Authorization: Bearer {JWT_TOKEN}` header
- `JwtBearerDefaults.AuthenticationScheme` validates the JWT
- Claims are extracted and attached to `HttpContext.User` (ClaimsPrincipal)

#### 3. **Action Method Decorated with [Permission("Code")]**
- When controller action is decorated with `[Permission("User.Create")]`:
  1. The `PermissionPolicyProvider` intercepts the policy name `"Permission:User.Create"`
  2. It extracts the permission code `"User.Create"`
  3. Creates a `PermissionRequirement` with that code
  4. Builds an authorization policy

#### 4. **Authorization Handler Executes**
- The `PermissionHandler` is invoked
- Calls `mUserAuthService.GetPermissionsAsync(User)`:
  1. Extracts user ID from claims
  2. Queries `AspNetUserRoles` for user's role IDs
  3. Queries `RolePermissions` to get all permissions for those roles
  4. Returns HashSet of permission codes

#### 5. **Permission Check**
- Checks if user's permissions contain the required permission code
- If YES: `context.Succeed(requirement)` → Request proceeds
- If NO: Authorization fails → HTTP 403 Forbidden response

#### 6. **Request Processing**
- If authorized, controller action executes normally
- User can perform the requested operation

### Example Flow: Creating a User

```
1. User clicks "Add User" in UI
2. UI calls POST /api/user (with JWT token)
3. Header: Authorization: Bearer eyJhbGc...
4. Controller action:
   [HttpPost]
   [Permission("User.Create")]
   public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
   
5. Authorization check:
   - PolicyProvider sees "Permission:User.Create"
   - Handler calls GetPermissionsAsync(User)
   - Service queries:
     * User roles: [Manager, Admin]
     * RolePermissions where RoleId in [Manager, Admin]
     * Gets all permissions for these roles
     * Returns: ["User.View", "User.Create", "User.Edit", ...]
   - Checks if "User.Create" is in returned list
   - YES → Proceed with action
   
6. Action executes and creates user in database
7. Returns 200 OK with created user data
```

---

## How to Use Permissions in Controllers

### Basic Permission Check

```csharp
[ApiController]
[Route("api/users")]
[Authorize]
public class UserController : ControllerBase
{
    [HttpGet]
    [Permission("User.View")]
    public async Task<IActionResult> GetAll()
    {
        // This action only executes if user has "User.View" permission
        return Ok(await _userService.GetAllAsync());
    }

    [HttpPost]
    [Permission("User.Create")]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        // This action only executes if user has "User.Create" permission
        return Ok(await _userService.CreateAsync(request));
    }

    [HttpPut("{id}")]
    [Permission("User.Edit")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request)
    {
        return Ok(await _userService.UpdateAsync(id, request));
    }

    [HttpDelete("{id}")]
    [Permission("User.Delete")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Ok(await _userService.DeleteAsync(id));
    }
}
```

### Adding New Permissions

**Step 1:** Define permission codes (typically in the Permission table):
- Code: `User.Create`
- Name: "Create User"
- Description: "Allows user to create new users"
- Category: "User Management"
- MenuItemId: (link to User menu item if applicable)

**Step 2:** Assign to roles (in RolePermission table):
- Manager Role → User.View, User.Edit
- ReadOnly Role → User.View
- Admin Role → User.View, User.Create, User.Edit, User.Delete

**Step 3:** Use in controller:
```csharp
[Permission("User.Create")]
public async Task<IActionResult> Create([FromBody] CreateUserRequest request) { }
```

### Permission Naming Convention

Follow this pattern for consistency:
```
{ResourceName}.{Action}
```

Examples:
- `User.View` - View user list/details
- `User.Create` - Create new user
- `User.Edit` - Modify user
- `User.Delete` - Remove user
- `Audit.View` - View audits
- `Audit.Create` - Create audit
- `MenuAccess.View` - View menu configuration
- `MenuAccess.Edit` - Modify menu and permission assignments

---

## User Interface Integration

### Frontend Flow (MVC Client)

#### 1. **User Context Service Call**
```csharp
// UserContextApiClient.cs (AuditNow.Web)
public class UserContextApiClient : IUserContextApiClient
{
    public async Task<UserContextDto?> GetAsync()
    {
        // Get JWT token from session
        var token = await mHttpContextAccessor.HttpContext!
            .GetTokenAsync("access_token");

        // Add to Authorization header
        mHttpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Call API
        var response = await mHttpClient.GetAsync("api/usercontext");
        
        return await response.Content.ReadFromJsonAsync<UserContextDto>();
    }
}
```

#### 2. **UserContextDto Structure**
```csharp
public class UserContextDto
{
    public List<MenuItemDto> Menus { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}

public class MenuItemDto
{
    public Guid Id { get; set; }
    public string? DisplayName { get; set; }
    public string? Controller { get; set; }
    public string? Action { get; set; }
    public string? Area { get; set; }
    public string? IconClass { get; set; }
    public int SortOrder { get; set; }
    public List<MenuItemDto> Children { get; set; } = new();
}
```

#### 3. **View Usage (Razor)**
```html
<!-- Views/Shared/Navigation.cshtml -->
@model UserContextDto

<nav class="navbar">
    @foreach (var menu in Model.Menus.Where(m => m.Children.Count == 0))
    {
        <a href="@menu.Controller/@menu.Action">
            <i class="@menu.IconClass"></i>
            @menu.DisplayName
        </a>
    }
</nav>

<!-- Conditional rendering based on permissions -->
@if (Model.Permissions.Contains("User.Create"))
{
    <button onclick="location.href='/User/Create'">Add User</button>
}

@if (Model.Permissions.Contains("User.Delete"))
{
    <button onclick="deleteUser()">Delete User</button>
}
```

#### 4. **JavaScript Usage**
```javascript
// In View or JavaScript file
var userContext = @Html.Raw(Json.Serialize(Model));

function hasPermission(permissionCode) {
    return userContext.Permissions.includes(permissionCode);
}

if (hasPermission("User.Create")) {
    document.getElementById("addUserBtn").style.display = "block";
}

function buildMenu() {
    userContext.Menus.forEach(menu => {
        // Build menu UI from menu items
        addMenuItemToNav(menu);
    });
}
```

---

## Menu Access Matrix and CRUD Linking

This section documents the role x menu x permission matrix used by the Menu Access feature and how the current GrandNode-style UI works end-to-end.

### Purpose

The Menu Access page manages two related assignments at once:

1. Menu visibility per role (RoleMenuItems)
2. Action permissions per role (RolePermissions)

This allows a role to both see a menu and be granted the specific actions for that menu.

In practice, the UI is a matrix where:

- Rows are menu nodes and their grouped permissions
- Columns are roles
- A checked box means the role owns that menu or permission
- Save persists the final selected set back to the database

### End-to-End Flow

#### 1. API gets the raw security graph

The API endpoint `GET api/menuaccess` returns a `MenuAccessDto` payload containing:

- Roles
- Menus
- AssignedMenus
- AssignedPermissions
- Permissions

Example payload shape:

```json
{
    "roles": [
        { "roleId": "...", "roleName": "Admin" }
    ],
    "menus": [
        { "id": "...", "displayName": "Contacts" }
    ],
    "assignedMenus": [
        "role-guid_menu-guid"
    ],
    "assignedPermissions": [
        "role-guid_permission-guid"
    ],
    "permissions": [
        {
            "id": "permission-guid",
            "code": "Contacts.Create",
            "description": "Create contact",
            "category": "Contacts",
            "menuItemId": "menu-guid",
            "resourceName": "Contacts",
            "actionName": "Create"
        }
    ]
}
```

#### 2. MVC controller reshapes the payload for the view

The MVC controller groups permissions by `MenuItemId`:

```csharp
var tPermissionsByMenu = tMenuData.Permissions
        .Where(p => !string.IsNullOrWhiteSpace(p.MenuItemId))
        .GroupBy(p => p.MenuItemId)
        .ToDictionary(g => g.Key, g => g.ToList());
```

That means each menu row can quickly find its permissions without extra queries.

#### 3. Razor renders a hierarchical matrix

The partial view renders:

- Menu row with role checkboxes
- Optional permission group headers by `ResourceName`
- Compact permission rows using `ActionName`
- Tooltips showing full permission code and description

#### 4. JavaScript handles UI interactions

The current UI behavior includes:

- Parent menu deselect cascades down to child menus and permissions
- Child or permission selection bubbles upward to parent menus
- Group-level All | None buttons act on one resource group at a time
- Role-wide All | None buttons act on all permissions for a single role
- Menu checkboxes can enter an indeterminate state when only some children are selected

This is the part that makes the screen feel closer to GrandNode: it is a dense but readable admin matrix with quick operations and visual grouping.

#### 5. Save posts the final selection set

The form posts two arrays:

- `selectedMenus`
- `selectedPermissions`

Example values:

```text
selectedMenus = [
    "role-guid_menu-guid",
    "role-guid_child-menu-guid"
]

selectedPermissions = [
    "role-guid_permission-guid-1",
    "role-guid_permission-guid-2"
]
```

The backend rebuilds `RoleMenuItems` and `RolePermissions` from those values.

### Data Contract Used by the Menu Access API

The GET endpoint returns:

1. AssignedMenus as keys in this format:
    - RoleId_MenuItemId
2. AssignedPermissions as keys in this format:
    - RoleId_PermissionId
3. Permissions where each permission includes MenuItemId

Key rule:
- A permission must have Permissions.MenuItemId populated to appear under its menu row in the matrix.

Related rule:
- A permission with `MenuItemId = null` still exists in the system, but it will not be rendered under a menu group in this screen.

### CRUD Permission Attachment to Menus

CRUD permissions are menu-linked by storing the related menu ID in Permissions.MenuItemId.

Expected pattern per actionable menu:

1. Resource.Create
2. Resource.View
3. Resource.Edit
4. Resource.Delete

Example:

- MenuItem: Contacts (Id = X)
- Permissions:
  - Contacts.Create (MenuItemId = X)
  - Contacts.View (MenuItemId = X)
  - Contacts.Edit (MenuItemId = X)
  - Contacts.Delete (MenuItemId = X)

If MenuItemId is null or mismatched, the permission exists in the system but will not be grouped under that menu in the matrix.

This is the same linkage the UI uses to decide where to show a permission block, and it is the same linkage that lets the screen keep the visible label short while still binding the full permission identity in the hidden checkbox value.

### View Layer Structure

The current view is split into two pieces:

1. `Index.cshtml`
    - Builds the table shell
    - Adds search, collapse, and cascade logic
    - Adds role-wide and menu-wide quick actions
2. `_MenuMatrixRow.cshtml`
    - Renders one menu node
    - Renders permission groups under that node
    - Recursively renders child menu nodes

That partial is what gives the hierarchy its depth, because each child row is rendered by recursively calling the same partial.

### MVC Grouping and Rendering Logic

The MVC client groups API permissions by MenuItemId and passes that dictionary to the row partial.

Rendering behavior:

1. Menu checkbox row renders for each role
2. Permission rows render under each menu when a grouped permission list exists
3. Leaf menus that have permissions also render an expand toggle so permission rows are reachable

Important implementation detail:
- Permission rows are keyed by the parent menu ID and are shown/hidden by the same expand/collapse mechanism used for child menu rows.
- Resource groups are keyed by a menu ID plus resource name, so each group can collapse independently inside the menu.

### UI Examples

#### Example 1: Menu visibility only

- Admin has access to `Contacts`
- Admin does not yet have `Contacts.Create`
- The Contacts menu row is checked
- The permission group may still show unchecked actions until they are selected

#### Example 2: Child permission forces parent menu

- User checks `LanguageProfiles.Create`
- The UI checks the `Language Profiles` menu
- The UI then checks `Application Settings`
- The UI continues upward until the root `Admin` menu is checked

#### Example 3: Parent deselect clears descendants

- User unchecks `Admin`
- The UI clears child menus recursively
- The UI clears permissions under each child menu recursively
- The final state contains no checked descendants under that branch

#### Example 4: Resource group actions

- User clicks `All` on the `Contacts` group for `Admin`
- All permissions in that group are checked for `Admin`
- User clicks `None`
- Only that group is cleared for `Admin`

### Backend Save Semantics

The save endpoint is intentionally simple:

1. Receive selected menu keys
2. Receive selected permission keys
3. Parse keys into `Guid` pairs
4. Delete existing role-menu and role-permission rows
5. Insert the new selections
6. Commit in a transaction

That design makes the save idempotent from the UI perspective: the final checkbox state is what gets persisted, not an incremental diff.

### API Save Example

Request body to `POST api/menuaccess/save`:

```json
{
    "selectedMenus": [
        "4ec6f8e1-2b67-4f71-a8cb-9c3f48d51a1a-4fd7d6f8-88a1-4f62-8ea9-97f2f5a8d0f1"
    ],
    "selectedPermissions": [
        "4ec6f8e1-2b67-4f71-a8cb-9c3f48d51a1a-9e3531fd-7f36-4b9e-8b64-5d37f7a3f6fd"
    ]
}
```

After that, the backend writes:

- `RoleMenuItems(RoleId, MenuItemId)`
- `RolePermissions(RoleId, PermissionsId)`

### Why the Current Layout Works Well

The current layout is strong because it balances density and comprehension:

- Short labels keep columns narrow
- Tooltips preserve full meaning
- Group headers separate resource areas visually
- Quick actions reduce click fatigue
- Tri-state indicators help diagnose partial selection

That combination is what gives it the more enterprise admin feel you asked for.

### Save Payload Contract

POST save accepts two arrays:

1. selected (menu selections)
    - Each entry: RoleId_MenuItemId
2. selectedPermissions (permission selections)
    - Each entry: RoleId_PermissionId

The API parses these keys and rebuilds RoleMenuItems and RolePermissions.

Note:
- The current MVC form uses `selectedMenus` as the posted field name, and the MVC controller forwards that to the API client. The API contract uses the `SelectedMenus` property on `MenuAccessUpdateDto`.

### Operational Notes

1. Menu access and permission access are independent data sets.
    - A role can be assigned a permission without menu visibility.
    - A role can be assigned menu visibility without the required API permission.
2. For a complete user experience and secure backend behavior, assign both menu visibility and required action permissions.
3. API authorization still enforces permission attributes even if a menu is visible in UI.

### Troubleshooting Checklist (Matrix View)

If CRUD rows are missing under a menu:

1. Verify permission records exist for that menu
2. Verify Permissions.MenuItemId equals MenuItems.Id
3. Verify permissions are included in GET api/menuaccess response
4. Verify grouped dictionary contains that MenuItemId key
5. Verify row has expand toggle (children or attached permissions)

If checkboxes appear but are not pre-checked:

1. Verify AssignedMenus keys are RoleId_MenuItemId
2. Verify AssignedPermissions keys are RoleId_PermissionId
3. Verify key casing normalization is consistent (typically compared in lowercase)

Recommended SQL validation query:

```sql
SELECT m.Id, m.DisplayName, p.Id AS PermissionId, p.Code, p.MenuItemId
FROM MenuItems m
LEFT JOIN Permissions p ON p.MenuItemId = m.Id
ORDER BY m.DisplayName, p.Code;
```

This quickly highlights menus that have no linked permissions and permissions that are not linked to any menu.

### Additional SQL Examples

Find permissions grouped by menu and resource:

```sql
SELECT
    m.DisplayName AS MenuName,
    p.Category,
    p.Code,
    p.Description,
    p.MenuItemId
FROM MenuItems m
LEFT JOIN Permissions p ON p.MenuItemId = m.Id
ORDER BY m.DisplayName, p.Category, p.Code;
```

Find role assignments for a specific role:

```sql
SELECT
    r.Name AS RoleName,
    mi.DisplayName AS MenuName,
    p.Code AS PermissionCode
FROM AspNetRoles r
LEFT JOIN RoleMenuItems rmi ON rmi.RoleId = r.Id
LEFT JOIN MenuItems mi ON mi.Id = rmi.MenuItemId
LEFT JOIN RolePermissions rp ON rp.RoleId = r.Id
LEFT JOIN Permissions p ON p.Id = rp.PermissionsId
WHERE r.Name = 'Admin'
ORDER BY mi.DisplayName, p.Code;
```

---

## Common Workflows

### Production Identity Seeder Pipeline (Current)

The current production bootstrap process for identity permissions is implemented as ordered SQL scripts in `SQL/Seeder Production`.

1. `01_Reset_AuditNowIdentity_Data.sql`
- Resets identity permission data with FK-aware ordering and constraint disable/enable safety.

2. `02_Seed_Minimal_SystemSettings_Security_User_AdminOnly.sql`
- Seeds baseline roles only (Admin, Supervisor, Manager, Auditor, User).

3. `03_Seed_Minimal_SystemSettings_Security_UserRoles_Permission_AdminOnly.sql`
- Seeds authoritative Security branch:
    - System Settings
    - Security
    - Permissions
    - User Roles
- Enforces Admin-only assignment for this branch and MenuAccess permissions.

4. `04_Map_Current_User_To_Admin.sql`
- Maps current/latest user to Admin role for initial system access.

5. `05_Seed_Rest_Menus_Admin_Only.sql`
- Seeds remaining menu topology (excluding already authoritative Security path) and applies Admin-only menu/permission assignments.

### Security Branch Policy

- The Security branch source of truth is script 03 above to prevent duplicate menu/permission rows.
- `MenuAccess.View` and `MenuAccess.Edit` are intentionally Admin-only in default production seed.
- Menu access matrix updates persist to `RoleMenuItems` and `RolePermissions` as usual; initial seed policy keeps the system locked down until explicit role grants are made.

**Reference execution order (production)**:
```sql
-- From SQL/Seeder Production
:r .\01_Reset_AuditNowIdentity_Data.sql
:r .\02_Seed_Minimal_SystemSettings_Security_User_AdminOnly.sql
:r .\03_Seed_Minimal_SystemSettings_Security_UserRoles_Permission_AdminOnly.sql
:r .\04_Map_Current_User_To_Admin.sql
:r .\05_Seed_Rest_Menus_Admin_Only.sql
```

**Reference verification query (Security branch + MenuAccess permissions)**:
```sql
SELECT
        r.Name AS RoleName,
        mi.DisplayName AS MenuItem,
        p.Code AS PermissionCode
FROM AspNetRoles r
LEFT JOIN RoleMenuItems rmi ON rmi.RoleId = r.Id
LEFT JOIN MenuItems mi ON mi.Id = rmi.MenuItemId
LEFT JOIN RolePermissions rp ON rp.RoleId = r.Id
LEFT JOIN Permissions p ON p.Id = rp.PermissionsId
WHERE mi.DisplayName IN ('System Settings', 'Security', 'Permissions', 'User Roles')
     OR p.Code IN ('MenuAccess.View', 'MenuAccess.Edit')
ORDER BY r.Name, mi.DisplayName, p.Code;
```

Expected baseline after fresh seed:
1. Admin has Security branch menu entries.
2. Admin has `MenuAccess.View` and `MenuAccess.Edit`.
3. Non-admin roles exist but have no Security branch grants until explicitly assigned.

**Reference save payload format (menu matrix)**:
```json
{
    "selectedMenus": [
        "{RoleId}_{MenuItemId}",
        "{RoleId}_{MenuItemId}"
    ],
    "selectedPermissions": [
        "{RoleId}_{PermissionId}",
        "{RoleId}_{PermissionId}"
    ]
}
```

**Reference parse behavior (controller/API boundary)**:
```csharp
var parsedMenus = model.SelectedMenus
        .Select(x => x.Split('_'))
        .Select(parts => new RoleMenuItem
        {
                RoleId = Guid.Parse(parts[0]),
                MenuItemId = Guid.Parse(parts[1])
        });

var parsedPerms = model.SelectedPermissions
        .Select(x => x.Split('_'))
        .Select(parts => new RolePermission
        {
                RoleId = Guid.Parse(parts[0]),
                PermissionsId = Guid.Parse(parts[1])
        });
```

        ### Quick Reference (Permissions Pipeline)

        | Stage | Inputs | Outputs | Endpoints / Scripts | Failure Modes |
        |---|---|---|---|---|
        | Reset Identity Permission Data | Existing rows in `MenuItems`, `Permissions`, `RoleMenuItems`, `RolePermissions`; FK graph | Clean baseline state for reseed | `SQL/Seeder Production/01_Reset_AuditNowIdentity_Data.sql` | FK conflict when constraints are not handled, partial reset if script interrupted |
        | Seed Roles Baseline | Empty or partial `AspNetRoles` | Standard role set: Admin, Supervisor, Manager, Auditor, User | `SQL/Seeder Production/02_Seed_Minimal_SystemSettings_Security_User_AdminOnly.sql` | Missing roles causing downstream admin mapping failures |
        | Seed Security Branch Authority | Role IDs + target menu/permission topology | Authoritative `System Settings -> Security -> Permissions/User Roles` + Admin-only grants | `SQL/Seeder Production/03_Seed_Minimal_SystemSettings_Security_UserRoles_Permission_AdminOnly.sql` | Duplicate rows if alternate script also seeds same branch |
        | Map Bootstrap Admin User | Current/latest `AspNetUsers` row + Admin role ID | `AspNetUserRoles` mapping to Admin | `SQL/Seeder Production/04_Map_Current_User_To_Admin.sql` | No user rows available to map, Admin role not found |
        | Seed Remaining Menus | Existing authoritative Security path + remaining menu definitions | Rest-of-system menu/permission baseline, Admin-only by default | `SQL/Seeder Production/05_Seed_Rest_Menus_Admin_Only.sql` | Overlapping inserts if exclusion rules are changed incorrectly |
        | Read Effective User Access | Authenticated principal claims (`UserId`, role IDs) | Menu tree + permission hash set | `GET api/usercontext`, service calls in `IUserAuthorizationService` | Stale claims, missing joins, empty menu tree for valid user |
        | Persist Matrix Changes | `selectedMenus[]`, `selectedPermissions[]` payload keys | Rebuilt `RoleMenuItems` and `RolePermissions` assignments | `POST api/menuaccess/save` (via MVC `MenuAccessController.Save`) | Malformed `{RoleId}_{EntityId}` keys, non-Guid parse errors, accidental privilege escalation |
        | Enforce API Action Authorization | `Permission("Resource.Action")` attributes + current user permissions | `200/2xx` when granted, `403` when denied | API controllers + `PermissionPolicyProvider` + `PermissionHandler` | Missing attribute, incorrect permission code, handler not registered |

### Workflow 1: Granting Permissions to a Role

**Scenario:** Manager should be able to create and edit audits.

**Steps:**
1. Create permission records in the `Permission` table (if they don't exist):
   - `Audit.Create`
   - `Audit.Edit`

2. In the `MenuAccessController.Save()` endpoint:
   - Submit `model.SelectedPermissions` with values like `"{RoleId}_{PermissionId}"`
   - Example: `"a1b2c3d4-e5f6-7890-abcd-ef1234567890_x1y2z3w4-u5v6-7890-ijkl-mn1234567890"`

3. Controller updates `RolePermission` records:
   ```csharp
   var tParsePermissions = model.SelectedPermissions
       .Select(x => x.Split('_'))
       .Select(parts => new RolePermission 
       { 
           RoleId = Guid.Parse(parts[0]),
           PermissionsId = Guid.Parse(parts[1])
       });
   mIdentityDbContext.RolePermissions.AddRange(tParsePermissions);
   await mIdentityDbContext.SaveChangesAsync();
   ```

### Workflow 2: Granting Menu Access to a Role

**Scenario:** Auditor role should see the "Audits" and "Dashboard" menu items.

**Steps:**
1. In `MenuAccessController.Save()` endpoint:
   - Submit `model.SelectedMenus` with values like `"{RoleId}_{MenuItemId}"`

2. Controller updates `RoleMenuItem` records:
   ```csharp
   var tParseMenuItems = model.SelectedMenus
       .Select(x => x.Split('_'))
       .Select(parts => new RoleMenuItem 
       { 
           RoleId = Guid.Parse(parts[0]),
           MenuItemId = Guid.Parse(parts[1])
       });
   mIdentityDbContext.RoleMenuItems.AddRange(tParseMenuItems);
   await mIdentityDbContext.SaveChangesAsync();
   ```

3. Next time user logs in, `GetMenuTreeAsync()` returns only accessible menus

### Workflow 3: User Initiates Action

**Scenario:** User clicks "Delete User" button in UI.

**Steps:**
1. **UI Check:**
   - JavaScript checks if user has `User.Delete` permission
   - If yes, shows button; if no, hides button

2. **API Call:**
   - User clicks button → POST /api/user/{id}/delete with JWT token

3. **Backend Authorization:**
   - `[Permission("User.Delete")]` attribute triggers
   - `PermissionHandler` checks user's permissions
   - If user doesn't have `User.Delete`, returns 403 Forbidden
   - If user has permission, action executes

4. **Response:**
   - User is deleted from database
   - Returns 200 OK

### Workflow 4: Initialize Roles and Permissions on First Run

**In Program.cs (Development):**
```csharp
using var tScope = app.Services.CreateScope();
var tRoleManager = tScope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

// Create roles
if (!tRoleManager.Roles.Any())
{
    tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.Admin }).GetAwaiter().GetResult();
    tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.Member }).GetAwaiter().GetResult();
    tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.Manager }).GetAwaiter().GetResult();
    tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.Auditor }).GetAwaiter().GetResult();
    tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.ReadOnly }).GetAwaiter().GetResult();
}
```

Then seed permissions and role assignments via database migrations or seed methods.

---

## Best Practices

### 1. **Permission Naming Convention**
```
✓ Good:     User.Create, Audit.View, Report.Export
✗ Bad:      UserCreate, audit_view, ReportExport
```
- Use PascalCase: `ResourceName.ActionType`
- Clearly indicate the resource and action
- Keep codes short and memorable

### 2. **Always Use Permission Codes on APIs**
```csharp
✓ Good:
[Permission("User.View")]
public IActionResult GetUsers() { }

✗ Bad:
[Authorize(Roles = "Admin")]
public IActionResult GetUsers() { }  // Role-based only, doesn't use permission system
```
- Permission-based is more flexible and granular
- Can combine multiple permissions per user
- Easier to audit and manage

### 3. **Secure Both UI and API**
```
✓ Good:
Frontend:  Check permission before showing button
API:       Check permission in [Permission()] attribute

✗ Bad:
Frontend:  Don't show button if no permission
API:       No permission check (trusts frontend)
```
- Never trust frontend-only checks
- Always validate permissions on the backend
- Frontend checks improve UX, backend checks ensure security

### 4. **Organize Permissions by Resource**
```
User Permissions:       User.View, User.Create, User.Edit, User.Delete
Audit Permissions:      Audit.View, Audit.Create, Audit.Edit, Audit.Delete
Report Permissions:     Report.View, Report.Export, Report.Archive
MenuAccess Permissions: MenuAccess.View, MenuAccess.Edit
```
- Group related permissions
- Makes it easier to assign to roles
- Clearer intent and responsibility

### 5. **Test Permission Logic**
```csharp
// Unit test example
[Fact]
public async Task UserWithoutPermission_ShouldGet403()
{
    // Arrange
    var user = CreateUserWithRoles(new[] { "ReadOnly" });  // No User.Create
    
    // Act
    var result = await _controller.Create(new CreateUserRequest());
    
    // Assert
    Assert.Equal(403, (result as StatusCodeResult)?.StatusCode);
}

[Fact]
public async Task UserWithPermission_ShouldSucceed()
{
    // Arrange
    var user = CreateUserWithRoles(new[] { "Admin" });  // Has User.Create
    
    // Act
    var result = await _controller.Create(new CreateUserRequest());
    
    // Assert
    Assert.NotNull((result as OkObjectResult)?.Value);
}
```

### 6. **Permissions and Menus Together**
- If a menu item requires a permission, assign that permission to roles that can access the menu
- If a user can access a menu but doesn't have the required permission, they get 403 on the API call
- Keeps UI and API in sync

### 7. **Document Permission Requirements**
```csharp
/// <summary>
/// Retrieves all active users in the system.
/// </summary>
/// <remarks>
/// Requires: User.View permission
/// Returns paginated results with user details.
/// </remarks>
[HttpGet("GetUsersPaged/{skip:int?}/{take:int?}")]
[Permission("User.View")]
public async Task<IActionResult> GetUsersPaged(int skip = 0, int take = 10) { }
```
- Add XML comments documenting required permissions
- Helps developers understand what's needed
- Useful for API documentation

### 8. **Avoid Over-Permissioning**
```
✓ Good:  Admin has permissions for admin operations
         Manager has permissions for their team's operations
         ReadOnly has only view permissions

✗ Bad:   Everyone gets all permissions
         Permissions don't restrict anything
```
- Apply principle of least privilege
- Users should have minimum permissions needed for their role
- Regular audit of who has what permissions

### 9. **Handle Permission Denied Gracefully**
```csharp
// In middleware or exception handler
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        if (context.Response.StatusCode == 403)
        {
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new 
            { 
                error = "Access Denied",
                message = "You don't have permission to perform this action"
            });
        }
    });
});
```
- Provide helpful error messages
- Don't expose sensitive information
- Log authorization failures for auditing

### 10. **Permission Caching (Optional)**
For high-traffic applications, consider caching user permissions:

```csharp
public async Task<HashSet<string>> GetPermissionsAsync(ClaimsPrincipal user)
{
    var userId = mUserManager.GetUserId(user);
    var cacheKey = $"permissions_{userId}";
    
    if (_cache.TryGetValue(cacheKey, out HashSet<string> permissions))
        return permissions;
    
    // ... fetch from database ...
    
    _cache.Set(cacheKey, permissions, TimeSpan.FromHours(1));
    return permissions;
}
```
- Cache improves performance
- Invalidate cache when role/permission assignments change
- Consider consistency vs. performance trade-offs

---

## Architecture Diagram

```mermaid
flowchart LR
    U[User / Admin] --> W[AuditNow.Web\nMenu Access Matrix]
    W --> C[MenuAccessController\nMVC]
    C --> A[api/menuaccess\nGET / Save]
    A --> D[(AuditNowIdentityDbContext)]

    D --> RM[RoleMenuItems]
    D --> RP[RolePermissions]
    D --> P[Permissions\nMenuItemId + Code]
    D --> M[MenuItems\nHierarchy]

    P --> G[Group by MenuItemId\n+ResourceName / ActionName]
    G --> W

    W --> JS[JavaScript cascade\nParent/child/group actions]
    JS --> W

    A --> AUTH[PermissionAttribute\n+PermissionHandler]
    AUTH --> D
```

The diagram shows the full round trip:

1. The user opens the MVC menu matrix.
2. The MVC controller fetches data from the API.
3. The API reads roles, menus, permissions, and assignments from the identity database.
4. Permissions are grouped by `MenuItemId` and `ResourceName` for display.
5. JavaScript handles cascading, bulk actions, and tri-state visual state.
6. Save posts the final selection back through the API and persists `RoleMenuItems` and `RolePermissions`.

---

## Summary

The AuditNow permission system is built on these core concepts:

1. **Users** have **Roles**
2. **Roles** have **Permissions** and **Menu Access**
3. **Permissions** are checked via `[Permission()]` attributes on API actions
4. **Authorization Handler** validates permissions by querying the database
5. **Frontend** retrieves user context (menus + permissions) via `api/usercontext`
6. **UI** renders menus and features based on user's permissions

### Key Files to Remember

| File | Purpose |
|------|---------|
| `Models/Permission.cs` | Permission definition |
| `Models/MenuItem.cs` | Menu structure |
| `Models/RolePermission.cs` | Role-Permission mapping |
| `Models/RoleMenuItem.cs` | Role-MenuItem mapping |
| `Security/PermissionAttribute.cs` | Decorator for securing actions |
| `Security/Authorization/PermissionHandler.cs` | Validation logic |
| `Services/UserAuthorizationService.cs` | Service for getting menus/permissions |
| `Controllers/UserContextController.cs` | API endpoint for frontend context |
| `Configurations/AspNetIdentityConfig.cs` | JWT configuration |

---

## Questions?

If something is unclear:
1. Check the `MenuAccessController` for an end-to-end example
2. Review the database schema and relationships
3. Trace a request through `PermissionHandler` → `UserAuthorizationService`
4. Look at `UserContextController` for frontend integration example
