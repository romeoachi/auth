/* ==========================================================
   Script SQL – Identity avec AspNetUser & AspNetRole
   ========================================================== */

-- ================================================
-- 1️⃣ AspNetRoles
-- ================================================
CREATE TABLE [dbo].[AspNetRoles] (
    [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(256) NULL,
    [NormalizedName] NVARCHAR(256) NULL,
    [Description] NVARCHAR(MAX) NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME(),
    [ExpiresAt] DATETIMEOFFSET NULL,
    [ConcurrencyStamp] NVARCHAR(MAX) NULL,
    [UpdatedByEmail] NVARCHAR(256) NULL
);

-- ================================================
-- 2️⃣ AspNetUsers
-- ================================================
CREATE TABLE [dbo].[AspNetUsers] (
    [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
    [UserName] NVARCHAR(256) NULL,
    [NormalizedUserName] NVARCHAR(256) NULL,
    [Email] NVARCHAR(256) NULL,
    [NormalizedEmail] NVARCHAR(256) NULL,
    [EmailConfirmed] BIT NOT NULL DEFAULT 0,
    [PasswordHash] NVARCHAR(MAX) NULL,
    [SecurityStamp] NVARCHAR(MAX) NULL,
    [ConcurrencyStamp] NVARCHAR(MAX) NULL,
    [PhoneNumber] NVARCHAR(MAX) NULL,
    [PhoneNumberConfirmed] BIT NOT NULL DEFAULT 0,
    [TwoFactorEnabled] BIT NOT NULL DEFAULT 0,
    [LockoutEnd] DATETIMEOFFSET NULL,
    [LockoutEnabled] BIT NOT NULL DEFAULT 1,
    [AccessFailedCount] INT NOT NULL DEFAULT 0,
    [IsRoot] BIT NOT NULL DEFAULT 0,
    [TwoFactorEnabledByEmail] BIT NOT NULL DEFAULT 1,
    [FullName] NVARCHAR(256) NOT NULL DEFAULT '',
    [IsSuspended] BIT NOT NULL DEFAULT 0,
    [IsDeactivated] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedAt] DATETIMEOFFSET NULL,
    [UpdatedByEmail] NVARCHAR(256) NULL
);

-- ================================================
-- 3️⃣ AspNetUserRoles
-- ================================================
CREATE TABLE [dbo].[AspNetUserRoles] (
    [UserId] NVARCHAR(450) NOT NULL,
    [RoleId] NVARCHAR(450) NOT NULL,
    PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId) REFERENCES AspNetRoles(Id) ON DELETE CASCADE
);

-- ================================================
-- 4️⃣ AspNetUserClaims
-- ================================================
CREATE TABLE [dbo].[AspNetUserClaims] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [UserId] NVARCHAR(450) NOT NULL,
    [ClaimType] NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    CONSTRAINT FK_UserClaims_Users FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
);

-- ================================================
-- 5️⃣ AspNetRoleClaims
-- ================================================
CREATE TABLE [dbo].[AspNetRoleClaims] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [RoleId] NVARCHAR(450) NOT NULL,
    [ClaimType] NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    CONSTRAINT FK_RoleClaims_Roles FOREIGN KEY (RoleId) REFERENCES AspNetRoles(Id) ON DELETE CASCADE
);

-- ================================================
-- 6️⃣ AspNetUserLogins
-- ================================================
CREATE TABLE [dbo].[AspNetUserLogins] (
    [LoginProvider] NVARCHAR(450) NOT NULL,
    [ProviderKey] NVARCHAR(450) NOT NULL,
    [ProviderDisplayName] NVARCHAR(MAX) NULL,
    [UserId] NVARCHAR(450) NOT NULL,
    PRIMARY KEY (LoginProvider, ProviderKey),
    CONSTRAINT FK_UserLogins_Users FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
);

-- ================================================
-- 7️⃣ AspNetUserTokens
-- ================================================
CREATE TABLE [dbo].[AspNetUserTokens] (
    [UserId] NVARCHAR(450) NOT NULL,
    [LoginProvider] NVARCHAR(450) NOT NULL,
    [Name] NVARCHAR(450) NOT NULL,
    [Value] NVARCHAR(MAX) NULL,
    PRIMARY KEY (UserId, LoginProvider, Name),
    CONSTRAINT FK_UserTokens_Users FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
);

-- ================================================
-- 8️⃣ AspNetUserRefreshTokens
-- ================================================
CREATE TABLE [dbo].[AspNetUserRefreshTokens] (
    [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
    [UserId] NVARCHAR(450) NOT NULL,
    [Token] NVARCHAR(MAX) NOT NULL,
    [JwtId] NVARCHAR(MAX) NOT NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME(),
    [ExpiresAt] DATETIMEOFFSET NOT NULL,
    [Used] BIT NOT NULL DEFAULT 0,
    [Invalidated] BIT NOT NULL DEFAULT 0,
    [UpdatedByEmail] NVARCHAR(256) NULL,
    CONSTRAINT FK_RefreshTokens_User FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE CASCADE
);

-- ================================================
-- 9️⃣ AppSettings
-- ================================================
CREATE TABLE [dbo].[AppSettings] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Category] NVARCHAR(100) NOT NULL,
    [Key] NVARCHAR(100) NOT NULL,
    [Value] NVARCHAR(MAX) NOT NULL,
    [Encrypted] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedAt] DATETIMEOFFSET NULL
);

-- Unique constraint to avoid duplicates
CREATE UNIQUE INDEX IX_AppSettings_Category_Key ON AppSettings(Category, Key);



-- ================================================
-- 8️⃣ Table [JobTypes] pour exemple.
-- ================================================
CREATE TABLE [dbo].[JobTypes] (
    [Id] NVARCHAR(450) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(256) NOT NULL,
    [CreatedByEmail] NVARCHAR(256) NULL,
    [UpdatedByEmail] NVARCHAR(256) NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedAt] DATETIMEOFFSET NULL
);

-- ================================================
-- 9️⃣ Création d'un utilisateur root
-- ================================================
DECLARE @RootUserId NVARCHAR(450) = NEWID();
INSERT INTO AspNetUsers
(Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, IsRoot, FullName)
VALUES
(@RootUserId, 'root', 'ROOT', 'root@example.com', 'ROOT@EXAMPLE.COM', 1, 'VOTRE_HASH_MDP_ICI', NEWID(), NEWID(), 1, 'Root User');

-- ================================================
-- 10️⃣ Création des rôles par défaut
-- ================================================
DECLARE @RoleSuperAdminId NVARCHAR(450) = NEWID();
DECLARE @RoleAdminId NVARCHAR(450) = NEWID();
DECLARE @RoleUserId NVARCHAR(450) = NEWID();

INSERT INTO AspNetRoles (Id, Name, NormalizedName, CreatedAt)
VALUES
(@RoleSuperAdminId, 'SuperAdmin', 'SUPERADMIN', SYSUTCDATETIME()),
(@RoleAdminId, 'Admin', 'ADMIN', SYSUTCDATETIME()),
(@RoleUserId, 'User', 'USER', SYSUTCDATETIME());

-- Attribution du rôle SuperAdmin à root
INSERT INTO AspNetUserRoles (UserId, RoleId)
VALUES (@RootUserId, @RoleSuperAdminId);
