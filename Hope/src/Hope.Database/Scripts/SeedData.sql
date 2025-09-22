-- =====================================================================================
-- Seed data script for Hope SaaS Platform database
-- This script contains basic reference data for the application
-- 
-- ORGANIZATION DEFAULT VALUES INCLUDED:
-- - ContactPhone: Phone numbers for support/demo purposes
-- - BillingEmail: Separate billing contact emails
-- - Website: Organization websites
-- - LogoUrl: Logo image URLs (NULL for system, sample for demo)
-- - Address fields: Complete address information
-- - Settings: JSON configuration with theme, notifications, security settings
-- - Features: JSON feature flags appropriate for each organization type
-- - TrialEndDate: Set to 14 days from creation for demo organization
-- =====================================================================================
GO
-- Insert default subscription plans
IF NOT EXISTS (SELECT 1 FROM [SaaS].[SubscriptionPlan] WHERE [Name] = 'starter')
BEGIN
    INSERT INTO [SaaS].[SubscriptionPlan] (
        [Id], [Name], [DisplayName], [Description], [BillingPeriod], [Price], [Currency], 
        [TrialPeriodDays], [MaxHotels], [MaxRooms], [MaxUsers], [MaxEvents], [Features], 
        [IsActive], [IsPublic], [SortOrder]
    ) VALUES 
        (NEWID(), 'starter', 'Starter Plan', 'Perfect for small hotels getting started', 1, 99.00, 'USD', 14, 1, 50, 5, 10, 
         '{"analytics": false, "events": true, "inventory": false, "multiHotel": false}', 1, 1, 1),
        (NEWID(), 'professional', 'Professional Plan', 'Ideal for growing hotel businesses', 1, 299.00, 'USD', 14, 3, 200, 15, 50, 
         '{"analytics": true, "events": true, "inventory": true, "multiHotel": true}', 1, 1, 2),
        (NEWID(), 'enterprise', 'Enterprise Plan', 'Complete solution for hotel chains', 1, 799.00, 'USD', 30, NULL, NULL, NULL, NULL, 
         '{"analytics": true, "events": true, "inventory": true, "multiHotel": true, "customReports": true}', 1, 1, 3);
END
GO

-- Create System Organization if not exists
IF NOT EXISTS (SELECT 1 FROM [SaaS].[Organization] WHERE [Name] = 'System')
BEGIN
    INSERT INTO [SaaS].[Organization] (
        [Id], [Name], [DisplayName], [Description], [ContactEmail], [ContactPhone], 
        [BillingEmail], [Website], [LogoUrl], [Address], [City], [State], [Country], 
        [PostalCode], [TimeZone], [Currency], [Language], [Status], [SubscriptionId], 
        [TrialEndDate], [Settings], [Features], [CreatedAt], [UpdatedAt], [IsDeleted]
    ) VALUES (
        NEWID(), 'System', 'Hope SaaS Platform', 
        'System organization for platform administrators and global users',
        'admin@hopesaas.com', '+1-555-HOPE-SYS',
        'billing@hopesaas.com', 'https://hopesaas.com', NULL,
        '123 SaaS Platform Street', 'Tech City', 'California', 'United States',
        '90210', 'UTC', 'USD', 'en-US', 1, NULL,
        NULL, '{"theme": "default", "notifications": {"email": true, "sms": false}, "security": {"mfa_required": true}}', 
        '{"analytics": true, "events": true, "inventory": true, "multiHotel": true, "customReports": true, "apiAccess": true, "systemAdmin": true}',
        GETUTCDATE(), GETUTCDATE(), 0
    );
END
GO

-- Create Demo Organization for testing/development if not exists
IF NOT EXISTS (SELECT 1 FROM [SaaS].[Organization] WHERE [Name] = 'demo-hotel-chain')
BEGIN
    INSERT INTO [SaaS].[Organization] (
        [Id], [Name], [DisplayName], [Description], [ContactEmail], [ContactPhone], 
        [BillingEmail], [Website], [LogoUrl], [Address], [City], [State], [Country], 
        [PostalCode], [TimeZone], [Currency], [Language], [Status], [SubscriptionId], 
        [TrialEndDate], [Settings], [Features], [CreatedAt], [UpdatedAt], [IsDeleted]
    ) VALUES (
        NEWID(), 'demo-hotel-chain', 'Demo Hotel Chain', 
        'Demo organization for testing and development purposes',
        'demo@demohotelchain.com', '+1-555-DEMO-HTL',
        'billing@demohotelchain.com', 'https://demohotelchain.com', 
        'https://demohotelchain.com/logo.png',
        '456 Demo Hotel Avenue', 'Demo City', 'Demo State', 'Demo Country',
        '12345', 'America/New_York', 'USD', 'en-US', 1, NULL,
        DATEADD(DAY, 14, GETUTCDATE()), -- 14-day trial
        '{"theme": "modern", "notifications": {"email": true, "sms": true}, "dateFormat": "MM/dd/yyyy", "timeFormat": "12h"}', 
        '{"analytics": true, "events": true, "inventory": false, "multiHotel": true}',
        GETUTCDATE(), GETUTCDATE(), 0
    );
    
    PRINT 'Created Demo Hotel Chain organization for testing/development';
END
GO

-- Insert default roles if they don't exist
IF NOT EXISTS (SELECT 1 FROM [SaaS].[Role] WHERE [Name] = 'SuperAdmin')
BEGIN
    INSERT INTO [SaaS].[Role] ([Id], [Name], [DisplayName], [Description], [IsSystemRole], [IsActive]) VALUES 
        (NEWID(), 'SuperAdmin', 'Super Administrator', 'Global system administrator with full access to all features and organizations', 1, 1),
        (NEWID(), 'PlatformAdmin', 'Platform Administrator', 'Platform administrator with system management capabilities', 1, 1),
        (NEWID(), 'OrganizationAdmin', 'Organization Administrator', 'Administrator with full access within their organization', 1, 1),
        (NEWID(), 'HotelManager', 'Hotel Manager', 'Manager with access to hotel operations and staff management', 1, 1),
        (NEWID(), 'FrontDesk', 'Front Desk Staff', 'Front desk staff with reservation and guest management access', 1, 1),
        (NEWID(), 'EventManager', 'Event Manager', 'Event manager with full event planning and management access', 1, 1),
        (NEWID(), 'Viewer', 'Viewer', 'Read-only access to reports and basic information', 1, 1);
END
GO

-- Insert comprehensive permissions if they don't exist
IF NOT EXISTS (SELECT 1 FROM [SaaS].[Permission] WHERE [Name] = 'system.administration')
BEGIN
    INSERT INTO [SaaS].[Permission] ([Id], [Name], [DisplayName], [Description], [Category], [IsActive])
    VALUES 
        -- System Administration Permissions
        (NEWID(), 'system.administration', 'System Administration', 'Full system administration access', 'System', 1),
        (NEWID(), 'system.maintenance', 'System Maintenance', 'Access to system maintenance functions', 'System', 1),
        (NEWID(), 'system.monitoring', 'System Monitoring', 'Access to system monitoring and health checks', 'System', 1),
        (NEWID(), 'system.backup', 'System Backup', 'Access to backup and restore functions', 'System', 1),
        (NEWID(), 'system.configuration', 'System Configuration', 'Modify system-wide configuration', 'System', 1),
        
        -- Organization Management Permissions
        (NEWID(), 'organization.create', 'Create Organizations', 'Create new organizations', 'Organizations', 1),
        (NEWID(), 'organization.read', 'View Organizations', 'View organization details', 'Organizations', 1),
        (NEWID(), 'organization.update', 'Update Organizations', 'Update organization information', 'Organizations', 1),
        (NEWID(), 'organization.delete', 'Delete Organizations', 'Delete organizations', 'Organizations', 1),
        (NEWID(), 'organization.manage', 'Manage Organizations', 'Full organization management', 'Organizations', 1),
        (NEWID(), 'organization.suspend', 'Suspend Organizations', 'Suspend organization access', 'Organizations', 1),
        (NEWID(), 'organization.activate', 'Activate Organizations', 'Activate suspended organizations', 'Organizations', 1),
        
        -- User Management Permissions
        (NEWID(), 'user.create', 'Create Users', 'Create new users', 'Users', 1),
        (NEWID(), 'user.read', 'View Users', 'View user details', 'Users', 1),
        (NEWID(), 'user.update', 'Update Users', 'Update user information', 'Users', 1),
        (NEWID(), 'user.delete', 'Delete Users', 'Delete users', 'Users', 1),
        (NEWID(), 'user.manage', 'Manage Users', 'Full user management within organization', 'Users', 1),
        (NEWID(), 'user.impersonate', 'Impersonate Users', 'Log in as other users', 'Users', 1),
        (NEWID(), 'user.reset_password', 'Reset User Passwords', 'Reset passwords for users', 'Users', 1),
        (NEWID(), 'user.assign_roles', 'Assign User Roles', 'Assign roles to users', 'Users', 1),
        
        -- Role and Permission Management
        (NEWID(), 'role.create', 'Create Roles', 'Create new roles', 'RBAC', 1),
        (NEWID(), 'role.read', 'View Roles', 'View role details', 'RBAC', 1),
        (NEWID(), 'role.update', 'Update Roles', 'Update role information', 'RBAC', 1),
        (NEWID(), 'role.delete', 'Delete Roles', 'Delete roles', 'RBAC', 1),
        (NEWID(), 'permission.read', 'View Permissions', 'View system permissions', 'RBAC', 1),
        (NEWID(), 'permission.assign', 'Assign Permissions', 'Assign permissions to roles', 'RBAC', 1),
        
        -- Hotel Management Permissions
        (NEWID(), 'hotel.create', 'Create Hotels', 'Create new hotel properties', 'Hotels', 1),
        (NEWID(), 'hotel.read', 'View Hotels', 'View hotel details', 'Hotels', 1),
        (NEWID(), 'hotel.update', 'Update Hotels', 'Update hotel information', 'Hotels', 1),
        (NEWID(), 'hotel.delete', 'Delete Hotels', 'Delete hotel properties', 'Hotels', 1),
        (NEWID(), 'hotel.manage', 'Manage Hotels', 'Full hotel management', 'Hotels', 1),
        
        -- Reservation Management Permissions
        (NEWID(), 'reservation.create', 'Create Reservations', 'Create new reservations', 'Reservations', 1),
        (NEWID(), 'reservation.read', 'View Reservations', 'View reservation details', 'Reservations', 1),
        (NEWID(), 'reservation.update', 'Update Reservations', 'Modify reservations', 'Reservations', 1),
        (NEWID(), 'reservation.delete', 'Delete Reservations', 'Cancel/delete reservations', 'Reservations', 1),
        (NEWID(), 'reservation.checkin', 'Check-in Guests', 'Process guest check-ins', 'Reservations', 1),
        (NEWID(), 'reservation.checkout', 'Check-out Guests', 'Process guest check-outs', 'Reservations', 1),
        
        -- Event Management Permissions
        (NEWID(), 'event.create', 'Create Events', 'Create new events', 'Events', 1),
        (NEWID(), 'event.read', 'View Events', 'View event details', 'Events', 1),
        (NEWID(), 'event.update', 'Update Events', 'Modify event information', 'Events', 1),
        (NEWID(), 'event.delete', 'Delete Events', 'Cancel/delete events', 'Events', 1),
        (NEWID(), 'event.manage', 'Manage Events', 'Full event management', 'Events', 1),
        
        -- Reporting Permissions
        (NEWID(), 'report.view', 'View Reports', 'Access reporting dashboard', 'Reports', 1),
        (NEWID(), 'report.generate', 'Generate Reports', 'Generate custom reports', 'Reports', 1),
        (NEWID(), 'report.export', 'Export Reports', 'Export reports to various formats', 'Reports', 1),
        (NEWID(), 'report.schedule', 'Schedule Reports', 'Schedule automated reports', 'Reports', 1),
        
        -- Financial Permissions
        (NEWID(), 'finance.view', 'View Financial Data', 'Access financial information', 'Finance', 1),
        (NEWID(), 'finance.manage', 'Manage Finances', 'Full financial management', 'Finance', 1),
        (NEWID(), 'invoice.create', 'Create Invoices', 'Generate invoices', 'Finance', 1),
        (NEWID(), 'payment.process', 'Process Payments', 'Handle payment processing', 'Finance', 1);
END
GO

-- Create default Super Admin user - All in one batch to avoid variable scope issues
DECLARE @SystemOrgId UNIQUEIDENTIFIER;
DECLARE @DemoOrgId UNIQUEIDENTIFIER;
DECLARE @SuperAdminRoleId UNIQUEIDENTIFIER;
DECLARE @OrgAdminRoleId UNIQUEIDENTIFIER;
DECLARE @SuperAdminUserId UNIQUEIDENTIFIER;
DECLARE @DemoAdminUserId UNIQUEIDENTIFIER;

-- Get the System Organization ID
SELECT @SystemOrgId = [Id] FROM [SaaS].[Organization] WHERE [Name] = 'System';

-- Get the Demo Organization ID
SELECT @DemoOrgId = [Id] FROM [SaaS].[Organization] WHERE [Name] = 'demo-hotel-chain';

-- Get the Role IDs
SELECT @SuperAdminRoleId = [Id] FROM [SaaS].[Role] WHERE [Name] = 'SuperAdmin';
SELECT @OrgAdminRoleId = [Id] FROM [SaaS].[Role] WHERE [Name] = 'OrganizationAdmin';

-- Create Super Admin user if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM [SaaS].[User] WHERE [Email] = 'admin@hopesaas.com')
BEGIN
    SET @SuperAdminUserId = NEWID();
    
    INSERT INTO [SaaS].[User] (
        [Id], [OrganizationId], [Email], [FirstName], [LastName], [PasswordHash], 
        [EmailConfirmed], [TwoFactorEnabled], [Status], [TimeZone], [Language],
        [CreatedAt], [UpdatedAt], [IsDeleted], [PasswordChangedAt]
    ) VALUES (
        @SuperAdminUserId, @SystemOrgId, 'admin@hopesaas.com', 'System', 'Administrator',
        -- Password hash for 'HopeAdmin123!' (BCrypt with work factor 12)
        '$2y$12$NAEXjy/h/Rdx1s2vslyOqOcc0zZZFQk4TOPIx7uf3pMrP2/uQyoyO',
        1, 0, 1, 'UTC', 'en-US',
        GETUTCDATE(), GETUTCDATE(), 0, GETUTCDATE()
    );
    
    PRINT 'Created Super Admin user: admin@hopesaas.com with password: HopeAdmin123!';
END
ELSE
BEGIN
    SELECT @SuperAdminUserId = [Id] FROM [SaaS].[User] WHERE [Email] = 'admin@hopesaas.com';
    PRINT 'Super Admin user already exists: admin@hopesaas.com';
END

-- Create Demo Organization Admin user if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM [SaaS].[User] WHERE [Email] = 'demo@demohotelchain.com') AND @DemoOrgId IS NOT NULL
BEGIN
    SET @DemoAdminUserId = NEWID();
    
    INSERT INTO [SaaS].[User] (
        [Id], [OrganizationId], [Email], [FirstName], [LastName], [PasswordHash], 
        [EmailConfirmed], [TwoFactorEnabled], [Status], [TimeZone], [Language],
        [CreatedAt], [UpdatedAt], [IsDeleted], [PasswordChangedAt]
    ) VALUES (
        @DemoAdminUserId, @DemoOrgId, 'demo@demohotelchain.com', 'Demo', 'Administrator',
        -- Password hash for 'DemoAdmin123!' (BCrypt with work factor 12)
        '$2a$12$OTBRXOCB6A5XpYCL9vdOyuxiM/afJGqUH3BlwmPPdVhpzbQvtT3GW',
        1, 0, 1, 'America/New_York', 'en-US',
        GETUTCDATE(), GETUTCDATE(), 0, GETUTCDATE()
    );
    
    PRINT 'Created Demo Admin user: demo@demohotelchain.com with password: DemoAdmin123!';
END
ELSE IF @DemoOrgId IS NOT NULL
BEGIN
    SELECT @DemoAdminUserId = [Id] FROM [SaaS].[User] WHERE [Email] = 'demo@demohotelchain.com';
    PRINT 'Demo Admin user already exists: demo@demohotelchain.com';
END

-- Assign SuperAdmin role to the Super Admin user
IF NOT EXISTS (SELECT 1 FROM [SaaS].[UserRole] WHERE [UserId] = @SuperAdminUserId AND [RoleId] = @SuperAdminRoleId)
BEGIN
    INSERT INTO [SaaS].[UserRole] ([Id], [UserId], [RoleId], [CreatedAt], [UpdatedAt])
    VALUES (NEWID(), @SuperAdminUserId, @SuperAdminRoleId, GETUTCDATE(), GETUTCDATE());
    
    PRINT 'Assigned SuperAdmin role to system user';
END
ELSE
BEGIN
    PRINT 'SuperAdmin role already assigned to system user';
END

-- Assign OrganizationAdmin role to the Demo Admin user
IF @DemoAdminUserId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM [SaaS].[UserRole] WHERE [UserId] = @DemoAdminUserId AND [RoleId] = @OrgAdminRoleId)
BEGIN
    INSERT INTO [SaaS].[UserRole] ([Id], [UserId], [RoleId], [CreatedAt], [UpdatedAt])
    VALUES (NEWID(), @DemoAdminUserId, @OrgAdminRoleId, GETUTCDATE(), GETUTCDATE());
    
    PRINT 'Assigned OrganizationAdmin role to demo user';
END
ELSE IF @DemoAdminUserId IS NOT NULL
BEGIN
    PRINT 'OrganizationAdmin role already assigned to demo user';
END

PRINT '=================================================================================================';
PRINT 'Global seed data has been successfully inserted.';
PRINT '=================================================================================================';
PRINT 'SUPER ADMIN LOGIN CREDENTIALS:';
PRINT 'Email: admin@hopesaas.com';
PRINT 'Password: HopeAdmin123!';
PRINT '';
PRINT 'DEMO ORGANIZATION ADMIN CREDENTIALS:';
PRINT 'Email: demo@demohotelchain.com';
PRINT 'Password: DemoAdmin123!';
PRINT 'Organization: Demo Hotel Chain';
PRINT '=================================================================================================';
PRINT 'IMPORTANT: Please change the default passwords after first login for security!';
PRINT '=================================================================================================';
PRINT 'Demo organization includes:';
PRINT '- 14-day trial period';
PRINT '- Complete address information';
PRINT '- Default settings and features configured';
PRINT '- Ready for hotel setup and testing';
PRINT '=================================================================================================';
PRINT 'Hotel-specific data should be created when hotels are established by organizations.';
PRINT '=================================================================================================';
GO

-- =====================================================================================
-- NOTE: Hotel-specific data (RoomTypes, Departments, Services) has been removed
-- from the global seed data as these should be created when hotels are established
-- by organizations. This data is hotel-specific and should not be seeded globally.
-- 
-- Template data for RoomTypes, Departments, and Services should be created through:
-- 1. Hotel setup wizards in the application
-- 2. Organization-specific seed scripts
-- 3. Import functionality for hotel chains
-- =====================================================================================
