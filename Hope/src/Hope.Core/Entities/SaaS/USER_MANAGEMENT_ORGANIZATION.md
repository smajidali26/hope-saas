# User Management Entities - File Organization

## ?? **Reorganized File Structure**

The user management and RBAC entities have been divided into separate files for better maintainability and clear separation of concerns:

### **Before (Single File):**
```
src/Hope.Core/Entities/SaaS/
??? UserManagement.cs (Contains 6 entities in one file)
    ??? Role
    ??? Permission
    ??? UserRole
    ??? RolePermission
    ??? UserPermission
    ??? UserSession
```

### **After (Multiple Files):**
```
src/Hope.Core/Entities/SaaS/
??? Role.cs              # Core RBAC entities (Role & Permission)
??? UserRole.cs          # RBAC relationship entities
??? UserSession.cs       # Session management
```

---

## ??? **Entity Breakdown**

### **1. Role.cs** - Core RBAC Entities
**Purpose:** Defines roles and permissions for access control

```csharp
/// <summary>
/// Role entity for role-based access control (RBAC)
/// </summary>
public class Role : AuditableEntity
{
    public string Name { get; set; }           // "Administrator", "Manager", "User"
    public string DisplayName { get; set; }    // "System Administrator"
    public string Description { get; set; }    // Role description
    public bool IsSystemRole { get; set; }     // Cannot be deleted
    public bool IsActive { get; set; }         // Can be disabled
    
    // Navigation properties
    public ICollection<UserRole> UserRoles { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; }
}

/// <summary>
/// Permission entity for granular access control
/// </summary>
public class Permission : AuditableEntity
{
    public string Name { get; set; }           // "hotel.create", "user.delete"
    public string DisplayName { get; set; }    // "Create Hotels"
    public string Description { get; set; }    // Permission description
    public string Category { get; set; }       // "Hotels", "Users", "Reports"
    public bool IsActive { get; set; }         // Can be disabled
    
    // Navigation properties
    public ICollection<RolePermission> RolePermissions { get; set; }
    public ICollection<UserPermission> UserPermissions { get; set; }
}
```

### **2. UserRole.cs** - RBAC Relationships
**Purpose:** Manages relationships between users, roles, and permissions

```csharp
/// <summary>
/// User-Role relationship - Associates users with roles
/// </summary>
public class UserRole : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime? ExpiresAt { get; set; }   // Optional expiration
    
    // Navigation properties
    public User User { get; set; }
    public Role Role { get; set; }
}

/// <summary>
/// Role-Permission relationship - Associates roles with permissions
/// </summary>
public class RolePermission : AuditableEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    
    // Navigation properties
    public Role Role { get; set; }
    public Permission Permission { get; set; }
}

/// <summary>
/// User-Permission relationship - Direct user permissions (overrides)
/// </summary>
public class UserPermission : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid PermissionId { get; set; }
    public bool IsGranted { get; set; }        // Grant or deny permission
    public DateTime? ExpiresAt { get; set; }   // Optional expiration
    
    // Navigation properties
    public User User { get; set; }
    public Permission Permission { get; set; }
}
```

### **3. UserSession.cs** - Session Management
**Purpose:** Tracks user login sessions and activity

```csharp
/// <summary>
/// User session - Tracks user login sessions and activity
/// </summary>
public class UserSession : AuditableEntity
{
    public Guid UserId { get; set; }
    public string SessionToken { get; set; }   // JWT or session identifier
    public string IpAddress { get; set; }      // User's IP address
    public string UserAgent { get; set; }      // Browser/device info
    public DateTime ExpiresAt { get; set; }    // Session expiration
    public DateTime? LastActivityAt { get; set; } // Last activity timestamp
    public bool IsActive { get; set; }         // Session status
    
    // Navigation properties
    public User User { get; set; }
}
```

---

## ?? **RBAC Architecture**

### **Permission Hierarchy:**
```
User ? UserRole ? Role ? RolePermission ? Permission
User ? UserPermission (Direct permissions - overrides role permissions)
```

### **Permission Resolution Logic:**
1. **Role Permissions**: Inherited from assigned roles
2. **Direct Permissions**: User-specific permissions (can grant or deny)
3. **Priority**: Direct permissions override role permissions

### **Example Permission Flow:**
```csharp
// Check if user has permission
bool hasPermission = 
    // Check direct permissions first (overrides)
    userPermissions.Any(up => up.PermissionId == permissionId && up.IsGranted) ||
    // If no direct permission, check role permissions
    (!userPermissions.Any(up => up.PermissionId == permissionId) &&
     userRoles.Any(ur => ur.Role.RolePermissions.Any(rp => rp.PermissionId == permissionId)));
```

---

## ? **Benefits of This Organization**

### **1. Single Responsibility Principle**
- **Role.cs**: Core RBAC entities and definitions
- **UserRole.cs**: Relationship management and associations
- **UserSession.cs**: Session lifecycle and tracking

### **2. Clear Domain Boundaries**
- **Authorization**: Roles, permissions, and relationships
- **Authentication**: Session management and tracking
- **Audit**: All entities inherit audit capabilities

### **3. Maintainability Improvements**
- Easier to locate specific RBAC functionality
- Clear separation between static definitions and dynamic relationships
- Session management isolated from authorization logic

### **4. Security Benefits**
- Clear permission model with role inheritance
- Direct permission overrides for fine-grained control
- Session tracking for security auditing

### **5. Team Collaboration**
- Different developers can work on authorization vs. session features
- Reduced merge conflicts when working on user management
- Clear ownership of different security aspects

---

## ?? **Security Features**

### **Role-Based Access Control (RBAC)**
- **Hierarchical Permissions**: Roles contain multiple permissions
- **User Assignment**: Users can have multiple roles
- **Direct Permissions**: Override or supplement role permissions
- **Expiring Assignments**: Time-based role and permission assignments

### **Session Management**
- **Multi-Session Support**: Users can have multiple active sessions
- **Activity Tracking**: Last activity timestamps for security
- **Device Tracking**: IP address and user agent logging
- **Session Expiration**: Automatic session timeout handling

### **Audit Trail**
- **Change Tracking**: All entities inherit audit properties
- **Permission History**: Track when permissions were granted/revoked
- **Session History**: Complete session activity logs

---

## ?? **Usage Examples**

### **Create Role with Permissions**
```csharp
// Create role
var adminRole = new Role 
{
    Name = "Administrator",
    DisplayName = "System Administrator",
    Description = "Full system access",
    IsSystemRole = true
};

// Create permissions
var createHotelPermission = new Permission 
{
    Name = "hotel.create",
    DisplayName = "Create Hotels",
    Category = "Hotels"
};

// Associate role with permission
var rolePermission = new RolePermission 
{
    RoleId = adminRole.Id,
    PermissionId = createHotelPermission.Id
};
```

### **Assign User to Role**
```csharp
var userRole = new UserRole 
{
    UserId = user.Id,
    RoleId = adminRole.Id,
    ExpiresAt = DateTime.UtcNow.AddYears(1) // Optional expiration
};
```

### **Grant Direct Permission**
```csharp
var userPermission = new UserPermission 
{
    UserId = user.Id,
    PermissionId = specialPermission.Id,
    IsGranted = true, // Grant permission
    ExpiresAt = DateTime.UtcNow.AddDays(30)
};
```

### **Create User Session**
```csharp
var session = new UserSession 
{
    UserId = user.Id,
    SessionToken = jwtToken,
    IpAddress = "192.168.1.100",
    UserAgent = "Mozilla/5.0...",
    ExpiresAt = DateTime.UtcNow.AddHours(8),
    IsActive = true
};
```

---

## ?? **Impact Assessment**

### **? Improved Areas:**
- **Code Organization**: Clear separation of RBAC and session concerns
- **Maintainability**: Easier to locate and modify specific functionality
- **Security**: Better organization of authorization and authentication
- **Team Productivity**: Parallel development of different security features
- **Testing**: Focused unit tests for each security aspect

### **? Maintained Features:**
- **Database Schema**: No changes to existing relationships
- **Service Layer**: Existing services continue to work
- **RBAC Logic**: Permission resolution logic unchanged
- **Clean Architecture**: Proper dependency flow maintained

This reorganization enhances the security architecture structure while maintaining all existing RBAC and session management functionality! ??