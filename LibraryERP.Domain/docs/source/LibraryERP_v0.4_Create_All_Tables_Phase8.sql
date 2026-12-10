/*
LibraryERP Central Database — v0.4 consolidated fresh-deployment script
Includes the frozen v0.3 schema baseline plus approved Phase 1 through Phase 8 changes.

IMPORTANT:
- Run in a NEW, EMPTY database only. Do not run against an existing LibraryERP database.
- The script does not CREATE DATABASE; create an empty database in SSMS and select it.
- This is a fresh-deployment script, not a data-preserving migration.
- The original v0.3 source is preserved separately and is not modified.
- Phase 2 DDL statements referencing newly-added columns run in separate
  sp_executesql batches to avoid SQL Server Msg 207 compilation errors.
- The base schema and Phases 1–7 run inside one outer transaction. Any error is
  rethrown and rolled back; the final success message appears only after all phases
  and final metadata checks succeed.
- Phase 5 enforces invoice/payment/refund currency consistency. FX conversion and
  cross-currency aggregation are not implemented by this schema.
- Phase 6 adds messaging, notification, facility, device, evidence and file metadata checks.
- Phase 7 adds audit event metadata integrity checks. Phase 8 finalizes fixed code dictionaries and database-level allowed-value constraints.
- Storage-key uniqueness is deliberately deferred until the storage namespace (provider/account/bucket/container) is defined.

SQL Server session options required for filtered indexes are enabled below.
*/
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
SET XACT_ABORT ON;

/* Never create application schemas inside a SQL Server system database. */
IF DB_NAME() IN (N'master', N'model', N'msdb', N'tempdb')
    THROW 51501, 'LibraryERP creation stopped: select a dedicated user database, not a SQL Server system database.', 1;

/* Fail before creating anything if this is not an empty LibraryERP database. */
IF EXISTS (
    SELECT 1 FROM sys.schemas
    WHERE name IN (
        N'platform', N'organization', N'identity', N'security', N'staff',
        N'crm', N'messaging', N'catalog', N'circulation', N'membership',
        N'inventory', N'shop', N'finance', N'facilities', N'devices',
        N'notifications', N'files', N'audit'
    )
)
    THROW 51500, 'LibraryERP creation stopped: one or more application schemas already exist. Select a new empty database.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    /* ======================================================================
       V0.3 BASE SCHEMA — original GO-delimited batches executed separately.
       Each batch remains separate to preserve CREATE SCHEMA / CREATE TABLE
       batch semantics, while one outer transaction makes the full build atomic.
       ====================================================================== */
    EXEC sys.sp_executesql N'/* 00 - Schemas */
CREATE SCHEMA platform;';

    EXEC sys.sp_executesql N'CREATE SCHEMA organization;';

    EXEC sys.sp_executesql N'CREATE SCHEMA [identity];';

    EXEC sys.sp_executesql N'CREATE SCHEMA security;';

    EXEC sys.sp_executesql N'CREATE SCHEMA staff;';

    EXEC sys.sp_executesql N'CREATE SCHEMA crm;';

    EXEC sys.sp_executesql N'CREATE SCHEMA messaging;';

    EXEC sys.sp_executesql N'CREATE SCHEMA catalog;';

    EXEC sys.sp_executesql N'CREATE SCHEMA circulation;';

    EXEC sys.sp_executesql N'CREATE SCHEMA membership;';

    EXEC sys.sp_executesql N'CREATE SCHEMA inventory;';

    EXEC sys.sp_executesql N'CREATE SCHEMA shop;';

    EXEC sys.sp_executesql N'CREATE SCHEMA finance;';

    EXEC sys.sp_executesql N'CREATE SCHEMA facilities;';

    EXEC sys.sp_executesql N'CREATE SCHEMA devices;';

    EXEC sys.sp_executesql N'CREATE SCHEMA notifications;';

    EXEC sys.sp_executesql N'CREATE SCHEMA files;';

    EXEC sys.sp_executesql N'CREATE SCHEMA audit;';

    EXEC sys.sp_executesql N'/* 01 - Platform and organization */
CREATE TABLE platform.Tenants (
    TenantId uniqueidentifier NOT NULL CONSTRAINT DF_Tenants_Id DEFAULT NEWSEQUENTIALID(),
    TenantCode nvarchar(50) NOT NULL,
    Name nvarchar(200) NOT NULL,
    LegalName nvarchar(250) NULL,
    CountryCode char(2) NOT NULL,
    DefaultCurrency char(3) NOT NULL CONSTRAINT DF_Tenants_Currency DEFAULT ''IRR'',
    DefaultTimeZoneId nvarchar(100) NOT NULL CONSTRAINT DF_Tenants_TimeZone DEFAULT ''Asia/Tehran'',
    Status tinyint NOT NULL CONSTRAINT DF_Tenants_Status DEFAULT 1,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Tenants_Created DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc datetime2(3) NULL,
    IsDeleted bit NOT NULL CONSTRAINT DF_Tenants_Deleted DEFAULT 0,
    CONSTRAINT PK_Tenants PRIMARY KEY (TenantId),
    CONSTRAINT UQ_Tenants_Code UNIQUE (TenantCode),
    CONSTRAINT CK_Tenants_Status CHECK (Status IN (1,2,3,4))
);';

    EXEC sys.sp_executesql N'CREATE TABLE platform.PlatformPlans (
    PlatformPlanId bigint IDENTITY(1,1) NOT NULL,
    Code nvarchar(50) NOT NULL,
    Name nvarchar(150) NOT NULL,
    Description nvarchar(1000) NULL,
    IsActive bit NOT NULL CONSTRAINT DF_PlatformPlans_Active DEFAULT 1,
    CONSTRAINT PK_PlatformPlans PRIMARY KEY (PlatformPlanId),
    CONSTRAINT UQ_PlatformPlans_Code UNIQUE (Code)
);';

    EXEC sys.sp_executesql N'CREATE TABLE platform.TenantSubscriptions (
    TenantSubscriptionId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    PlatformPlanId bigint NOT NULL,
    StartsAtUtc datetime2(3) NOT NULL,
    EndsAtUtc datetime2(3) NULL,
    Status tinyint NOT NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_TenantSubs_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_TenantSubscriptions PRIMARY KEY (TenantSubscriptionId),
    CONSTRAINT FK_TenantSubs_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_TenantSubs_Plan FOREIGN KEY (PlatformPlanId) REFERENCES platform.PlatformPlans(PlatformPlanId),
    CONSTRAINT UQ_TenantSubs_TenantId UNIQUE (TenantId, TenantSubscriptionId),
    CONSTRAINT CK_TenantSubs_Dates CHECK (EndsAtUtc IS NULL OR EndsAtUtc > StartsAtUtc)
);';

    EXEC sys.sp_executesql N'CREATE TABLE organization.Branches (
    BranchId uniqueidentifier NOT NULL CONSTRAINT DF_Branches_Id DEFAULT NEWSEQUENTIALID(),
    TenantId uniqueidentifier NOT NULL,
    BranchCode nvarchar(50) NOT NULL,
    Name nvarchar(200) NOT NULL,
    AddressLine nvarchar(500) NULL,
    City nvarchar(100) NULL,
    Region nvarchar(100) NULL,
    PostalCode nvarchar(30) NULL,
    CountryCode char(2) NOT NULL,
    Latitude decimal(9,6) NULL,
    Longitude decimal(9,6) NULL,
    TimeZoneId nvarchar(100) NULL,
    Phone nvarchar(40) NULL,
    Email nvarchar(254) NULL,
    IsPublic bit NOT NULL CONSTRAINT DF_Branches_Public DEFAULT 0,
    IsActive bit NOT NULL CONSTRAINT DF_Branches_Active DEFAULT 1,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Branches_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Branches PRIMARY KEY (BranchId),
    CONSTRAINT UQ_Branches_Tenant_Branch UNIQUE (TenantId, BranchId),
    CONSTRAINT UQ_Branches_Code UNIQUE (TenantId, BranchCode),
    CONSTRAINT FK_Branches_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT CK_Branches_Lat CHECK (Latitude IS NULL OR Latitude BETWEEN -90 AND 90),
    CONSTRAINT CK_Branches_Lon CHECK (Longitude IS NULL OR Longitude BETWEEN -180 AND 180)
);';

    EXEC sys.sp_executesql N'CREATE TABLE organization.TenantSettings (
    TenantSettingId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    SettingKey nvarchar(150) NOT NULL,
    SettingValue nvarchar(max) NULL,
    UpdatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_TenantSettings_Updated DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_TenantSettings PRIMARY KEY (TenantSettingId),
    CONSTRAINT UQ_TenantSettings_Key UNIQUE (TenantId, SettingKey),
    CONSTRAINT FK_TenantSettings_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE organization.BranchServices (
    BranchServiceId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NOT NULL,
    ServiceCode nvarchar(60) NOT NULL,
    IsEnabled bit NOT NULL CONSTRAINT DF_BranchServices_Enabled DEFAULT 1,
    ConfigurationJson nvarchar(max) NULL,
    CONSTRAINT PK_BranchServices PRIMARY KEY (BranchServiceId),
    CONSTRAINT UQ_BranchServices UNIQUE (TenantId, BranchId, ServiceCode),
    CONSTRAINT FK_BranchServices_Branch FOREIGN KEY (TenantId, BranchId)
        REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT CK_BranchServices_Json CHECK (ConfigurationJson IS NULL OR ISJSON(ConfigurationJson)=1)
);';

    EXEC sys.sp_executesql N'/* 02 - Identity, security and staff */
CREATE TABLE [identity].Users (
    UserId uniqueidentifier NOT NULL CONSTRAINT DF_Users_Id DEFAULT NEWSEQUENTIALID(),
    Email nvarchar(254) NULL,
    PhoneNumber nvarchar(40) NULL,
    UserName nvarchar(100) NOT NULL,
    PasswordHash nvarchar(500) NULL,
    EmailConfirmed bit NOT NULL CONSTRAINT DF_Users_EmailConfirmed DEFAULT 0,
    PhoneConfirmed bit NOT NULL CONSTRAINT DF_Users_PhoneConfirmed DEFAULT 0,
    IsActive bit NOT NULL CONSTRAINT DF_Users_Active DEFAULT 1,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Users_Created DEFAULT SYSUTCDATETIME(),
    LastLoginAtUtc datetime2(3) NULL,
    RowVersion rowversion NOT NULL,
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_UserName UNIQUE (UserName)
);';

    EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_Users_Email_NotNull ON [identity].Users(Email) WHERE Email IS NOT NULL;
CREATE UNIQUE INDEX UX_Users_Phone_NotNull ON [identity].Users(PhoneNumber) WHERE PhoneNumber IS NOT NULL;';

    EXEC sys.sp_executesql N'CREATE TABLE security.Roles (
    RoleId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NULL,
    Code nvarchar(80) NOT NULL,
    Name nvarchar(150) NOT NULL,
    Description nvarchar(500) NULL,
    IsSystemRole bit NOT NULL CONSTRAINT DF_Roles_System DEFAULT 0,
    CONSTRAINT PK_Roles PRIMARY KEY (RoleId),
    CONSTRAINT UQ_Roles_Tenant_Code UNIQUE (TenantId, Code)
);';

    EXEC sys.sp_executesql N'CREATE TABLE security.Permissions (
    PermissionId bigint IDENTITY(1,1) NOT NULL,
    Code nvarchar(150) NOT NULL,
    Description nvarchar(500) NULL,
    CONSTRAINT PK_Permissions PRIMARY KEY (PermissionId),
    CONSTRAINT UQ_Permissions_Code UNIQUE (Code)
);';

    EXEC sys.sp_executesql N'CREATE TABLE security.RolePermissions (
    RoleId bigint NOT NULL,
    PermissionId bigint NOT NULL,
    CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId),
    CONSTRAINT FK_RolePermissions_Role FOREIGN KEY (RoleId) REFERENCES security.Roles(RoleId),
    CONSTRAINT FK_RolePermissions_Permission FOREIGN KEY (PermissionId) REFERENCES security.Permissions(PermissionId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE security.UserTenantAccess (
    UserTenantAccessId bigint IDENTITY(1,1) NOT NULL,
    UserId uniqueidentifier NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_UserTenantAccess_Active DEFAULT 1,
    JoinedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_UserTenantAccess_Joined DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_UserTenantAccess PRIMARY KEY (UserTenantAccessId),
    CONSTRAINT UQ_UserTenantAccess UNIQUE (UserId, TenantId),
    CONSTRAINT FK_UserTenantAccess_User FOREIGN KEY (UserId) REFERENCES [identity].Users(UserId),
    CONSTRAINT FK_UserTenantAccess_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE security.UserRoleAssignments (
    UserRoleAssignmentId bigint IDENTITY(1,1) NOT NULL,
    UserId uniqueidentifier NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NULL,
    RoleId bigint NOT NULL,
    AssignedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_UserRoleAssignments_Assigned DEFAULT SYSUTCDATETIME(),
    ExpiresAtUtc datetime2(3) NULL,
    CONSTRAINT PK_UserRoleAssignments PRIMARY KEY (UserRoleAssignmentId),
    CONSTRAINT FK_UserRoleAssignments_User FOREIGN KEY (UserId) REFERENCES [identity].Users(UserId),
    CONSTRAINT FK_UserRoleAssignments_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_UserRoleAssignments_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT FK_UserRoleAssignments_Role FOREIGN KEY (RoleId) REFERENCES security.Roles(RoleId),
    CONSTRAINT CK_UserRoleAssignments_Expiry CHECK (ExpiresAtUtc IS NULL OR ExpiresAtUtc > AssignedAtUtc)
);';

    EXEC sys.sp_executesql N'CREATE TABLE staff.EmployeeProfiles (
    EmployeeProfileId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    EmployeeNumber nvarchar(60) NOT NULL,
    FirstName nvarchar(100) NOT NULL,
    LastName nvarchar(100) NOT NULL,
    EmploymentStatus tinyint NOT NULL CONSTRAINT DF_EmployeeProfiles_Status DEFAULT 1,
    HireDate date NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_EmployeeProfiles_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_EmployeeProfiles PRIMARY KEY (EmployeeProfileId),
    CONSTRAINT UQ_EmployeeProfiles_Tenant_Id UNIQUE (TenantId, EmployeeProfileId),
    CONSTRAINT UQ_EmployeeProfiles_Number UNIQUE (TenantId, EmployeeNumber),
    CONSTRAINT UQ_EmployeeProfiles_User UNIQUE (TenantId, UserId),
    CONSTRAINT FK_EmployeeProfiles_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_EmployeeProfiles_User FOREIGN KEY (UserId) REFERENCES [identity].Users(UserId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE staff.EmployeeBranchAssignments (
    EmployeeBranchAssignmentId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    EmployeeProfileId bigint NOT NULL,
    BranchId uniqueidentifier NOT NULL,
    StartsOn date NOT NULL,
    EndsOn date NULL,
    IsPrimary bit NOT NULL CONSTRAINT DF_EmployeeBranch_Primary DEFAULT 0,
    CONSTRAINT PK_EmployeeBranchAssignments PRIMARY KEY (EmployeeBranchAssignmentId),
    CONSTRAINT FK_EmployeeBranch_Employee FOREIGN KEY (TenantId, EmployeeProfileId)
        REFERENCES staff.EmployeeProfiles(TenantId, EmployeeProfileId),
    CONSTRAINT FK_EmployeeBranch_Branch FOREIGN KEY (TenantId, BranchId)
        REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT CK_EmployeeBranch_Dates CHECK (EndsOn IS NULL OR EndsOn >= StartsOn)
);';

    EXEC sys.sp_executesql N'/* 03 - CRM */
CREATE TABLE crm.CustomerProfiles (
    CustomerProfileId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NULL,
    CustomerNumber nvarchar(60) NOT NULL,
    FirstName nvarchar(100) NOT NULL,
    LastName nvarchar(100) NOT NULL,
    DateOfBirth date NULL,
    PreferredLanguageCode nvarchar(10) NULL,
    Status tinyint NOT NULL CONSTRAINT DF_CustomerProfiles_Status DEFAULT 1,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_CustomerProfiles_Created DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc datetime2(3) NULL,
    IsDeleted bit NOT NULL CONSTRAINT DF_CustomerProfiles_Deleted DEFAULT 0,
    RowVersion rowversion NOT NULL,
    CONSTRAINT PK_CustomerProfiles PRIMARY KEY (CustomerProfileId),
    CONSTRAINT UQ_CustomerProfiles_Tenant_Id UNIQUE (TenantId, CustomerProfileId),
    CONSTRAINT UQ_CustomerProfiles_Number UNIQUE (TenantId, CustomerNumber),
    CONSTRAINT FK_CustomerProfiles_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_CustomerProfiles_User FOREIGN KEY (UserId) REFERENCES [identity].Users(UserId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE crm.CustomerContacts (
    CustomerContactId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    CustomerProfileId bigint NOT NULL,
    ContactType tinyint NOT NULL,
    ContactValue nvarchar(300) NOT NULL,
    IsPrimary bit NOT NULL CONSTRAINT DF_CustomerContacts_Primary DEFAULT 0,
    IsVerified bit NOT NULL CONSTRAINT DF_CustomerContacts_Verified DEFAULT 0,
    CONSTRAINT PK_CustomerContacts PRIMARY KEY (CustomerContactId),
    CONSTRAINT FK_CustomerContacts_Customer FOREIGN KEY (TenantId, CustomerProfileId)
        REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE crm.CustomerAddresses (
    CustomerAddressId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    CustomerProfileId bigint NOT NULL,
    AddressLabel nvarchar(80) NULL,
    AddressLine nvarchar(500) NOT NULL,
    City nvarchar(100) NOT NULL,
    Region nvarchar(100) NULL,
    PostalCode nvarchar(30) NULL,
    CountryCode char(2) NOT NULL,
    IsDefault bit NOT NULL CONSTRAINT DF_CustomerAddresses_Default DEFAULT 0,
    CONSTRAINT PK_CustomerAddresses PRIMARY KEY (CustomerAddressId),
    CONSTRAINT FK_CustomerAddresses_Customer FOREIGN KEY (TenantId, CustomerProfileId)
        REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE crm.CustomerTags (
    CustomerTagId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    Name nvarchar(80) NOT NULL,
    ColorHex char(7) NULL,
    CONSTRAINT PK_CustomerTags PRIMARY KEY (CustomerTagId),
    CONSTRAINT UQ_CustomerTags UNIQUE (TenantId, Name),
    CONSTRAINT FK_CustomerTags_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE crm.CustomerTagAssignments (
    CustomerProfileId bigint NOT NULL,
    CustomerTagId bigint NOT NULL,
    CONSTRAINT PK_CustomerTagAssignments PRIMARY KEY (CustomerProfileId, CustomerTagId),
    CONSTRAINT FK_CustomerTagAssignments_Customer FOREIGN KEY (CustomerProfileId) REFERENCES crm.CustomerProfiles(CustomerProfileId),
    CONSTRAINT FK_CustomerTagAssignments_Tag FOREIGN KEY (CustomerTagId) REFERENCES crm.CustomerTags(CustomerTagId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE crm.CustomerInteractions (
    CustomerInteractionId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    CustomerProfileId bigint NOT NULL,
    BranchId uniqueidentifier NULL,
    EmployeeProfileId bigint NULL,
    InteractionType tinyint NOT NULL,
    Subject nvarchar(200) NULL,
    Notes nvarchar(max) NULL,
    OccurredAtUtc datetime2(3) NOT NULL CONSTRAINT DF_CustomerInteractions_Occurred DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_CustomerInteractions PRIMARY KEY (CustomerInteractionId),
    CONSTRAINT FK_CustomerInteractions_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId),
    CONSTRAINT FK_CustomerInteractions_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE crm.ServiceRequests (
    ServiceRequestId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NULL,
    CustomerProfileId bigint NOT NULL,
    AssignedEmployeeProfileId bigint NULL,
    RequestNumber nvarchar(60) NOT NULL,
    Category nvarchar(80) NOT NULL,
    Subject nvarchar(200) NOT NULL,
    Description nvarchar(max) NULL,
    Priority tinyint NOT NULL CONSTRAINT DF_ServiceRequests_Priority DEFAULT 2,
    Status tinyint NOT NULL CONSTRAINT DF_ServiceRequests_Status DEFAULT 1,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_ServiceRequests_Created DEFAULT SYSUTCDATETIME(),
    ClosedAtUtc datetime2(3) NULL,
    RowVersion rowversion NOT NULL,
    CONSTRAINT PK_ServiceRequests PRIMARY KEY (ServiceRequestId),
    CONSTRAINT UQ_ServiceRequests_Number UNIQUE (TenantId, RequestNumber),
    CONSTRAINT FK_ServiceRequests_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId),
    CONSTRAINT FK_ServiceRequests_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId)
);';

    EXEC sys.sp_executesql N'/* 04 - Catalog, physical copies, circulation and membership */
CREATE TABLE catalog.Publishers (
    PublisherId bigint IDENTITY(1,1) NOT NULL,
    Name nvarchar(200) NOT NULL,
    CountryCode char(2) NULL,
    CONSTRAINT PK_Publishers PRIMARY KEY (PublisherId),
    CONSTRAINT UQ_Publishers_Name UNIQUE (Name)
);';

    EXEC sys.sp_executesql N'CREATE TABLE catalog.Authors (
    AuthorId bigint IDENTITY(1,1) NOT NULL,
    DisplayName nvarchar(200) NOT NULL,
    CONSTRAINT PK_Authors PRIMARY KEY (AuthorId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE catalog.BookWorks (
    BookWorkId bigint IDENTITY(1,1) NOT NULL,
    Title nvarchar(500) NOT NULL,
    Subtitle nvarchar(500) NULL,
    Description nvarchar(max) NULL,
    OriginalLanguageCode nvarchar(10) NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_BookWorks_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_BookWorks PRIMARY KEY (BookWorkId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE catalog.BookWorkAuthors (
    BookWorkId bigint NOT NULL,
    AuthorId bigint NOT NULL,
    AuthorOrder smallint NOT NULL CONSTRAINT DF_BookWorkAuthors_Order DEFAULT 1,
    CONSTRAINT PK_BookWorkAuthors PRIMARY KEY (BookWorkId, AuthorId),
    CONSTRAINT FK_BookWorkAuthors_Work FOREIGN KEY (BookWorkId) REFERENCES catalog.BookWorks(BookWorkId),
    CONSTRAINT FK_BookWorkAuthors_Author FOREIGN KEY (AuthorId) REFERENCES catalog.Authors(AuthorId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE catalog.BookEditions (
    BookEditionId bigint IDENTITY(1,1) NOT NULL,
    BookWorkId bigint NOT NULL,
    PublisherId bigint NULL,
    EditionNumber nvarchar(50) NULL,
    ISBN13 char(13) NULL,
    PublicationYear smallint NULL,
    LanguageCode nvarchar(10) NULL,
    PageCount int NULL,
    CoverFileId bigint NULL,
    CONSTRAINT PK_BookEditions PRIMARY KEY (BookEditionId),
    CONSTRAINT FK_BookEditions_Work FOREIGN KEY (BookWorkId) REFERENCES catalog.BookWorks(BookWorkId),
    CONSTRAINT FK_BookEditions_Publisher FOREIGN KEY (PublisherId) REFERENCES catalog.Publishers(PublisherId),
    CONSTRAINT CK_BookEditions_PageCount CHECK (PageCount IS NULL OR PageCount > 0)
);';

    EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_BookEditions_ISBN13 ON catalog.BookEditions(ISBN13) WHERE ISBN13 IS NOT NULL;';

    EXEC sys.sp_executesql N'CREATE TABLE catalog.Categories (
    CategoryId bigint IDENTITY(1,1) NOT NULL,
    ParentCategoryId bigint NULL,
    Name nvarchar(150) NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryId),
    CONSTRAINT FK_Categories_Parent FOREIGN KEY (ParentCategoryId) REFERENCES catalog.Categories(CategoryId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE catalog.BookEditionCategories (
    BookEditionId bigint NOT NULL,
    CategoryId bigint NOT NULL,
    CONSTRAINT PK_BookEditionCategories PRIMARY KEY (BookEditionId, CategoryId),
    CONSTRAINT FK_BookEditionCategories_Edition FOREIGN KEY (BookEditionId) REFERENCES catalog.BookEditions(BookEditionId),
    CONSTRAINT FK_BookEditionCategories_Category FOREIGN KEY (CategoryId) REFERENCES catalog.Categories(CategoryId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE circulation.BookCopies (
    BookCopyId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NOT NULL,
    BookEditionId bigint NOT NULL,
    Barcode nvarchar(100) NOT NULL,
    AcquisitionDate date NULL,
    AcquisitionCost decimal(19,4) NULL,
    ConditionStatus tinyint NOT NULL CONSTRAINT DF_BookCopies_Condition DEFAULT 1,
    CirculationStatus tinyint NOT NULL CONSTRAINT DF_BookCopies_Status DEFAULT 1,
    IsDeleted bit NOT NULL CONSTRAINT DF_BookCopies_Deleted DEFAULT 0,
    RowVersion rowversion NOT NULL,
    CONSTRAINT PK_BookCopies PRIMARY KEY (BookCopyId),
    CONSTRAINT UQ_BookCopies_Tenant_Id UNIQUE (TenantId, BookCopyId),
    CONSTRAINT UQ_BookCopies_Barcode UNIQUE (TenantId, Barcode),
    CONSTRAINT FK_BookCopies_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT FK_BookCopies_Edition FOREIGN KEY (BookEditionId) REFERENCES catalog.BookEditions(BookEditionId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE membership.MembershipPlans (
    MembershipPlanId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    Name nvarchar(150) NOT NULL,
    Description nvarchar(1000) NULL,
    DurationDays int NOT NULL,
    Price decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_MembershipPlans_Active DEFAULT 1,
    CONSTRAINT PK_MembershipPlans PRIMARY KEY (MembershipPlanId),
    CONSTRAINT UQ_MembershipPlans_Tenant_Id UNIQUE (TenantId, MembershipPlanId),
    CONSTRAINT FK_MembershipPlans_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT CK_MembershipPlans_Duration CHECK (DurationDays > 0),
    CONSTRAINT CK_MembershipPlans_Price CHECK (Price >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE membership.CustomerMemberships (
    CustomerMembershipId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    CustomerProfileId bigint NOT NULL,
    MembershipPlanId bigint NOT NULL,
    StartsAtUtc datetime2(3) NOT NULL,
    EndsAtUtc datetime2(3) NOT NULL,
    Status tinyint NOT NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_CustomerMemberships_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_CustomerMemberships PRIMARY KEY (CustomerMembershipId),
    CONSTRAINT FK_CustomerMemberships_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId),
    CONSTRAINT FK_CustomerMemberships_Plan FOREIGN KEY (TenantId, MembershipPlanId) REFERENCES membership.MembershipPlans(TenantId, MembershipPlanId),
    CONSTRAINT CK_CustomerMemberships_Dates CHECK (EndsAtUtc > StartsAtUtc)
);';

    EXEC sys.sp_executesql N'CREATE TABLE circulation.BorrowingRules (
    BorrowingRuleId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    MembershipPlanId bigint NULL,
    MaxActiveLoans int NOT NULL,
    LoanDurationDays int NOT NULL,
    MaxRenewals int NOT NULL CONSTRAINT DF_BorrowingRules_Renewals DEFAULT 0,
    FinePerDay decimal(19,4) NOT NULL CONSTRAINT DF_BorrowingRules_Fine DEFAULT 0,
    CurrencyCode char(3) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_BorrowingRules_Active DEFAULT 1,
    CONSTRAINT PK_BorrowingRules PRIMARY KEY (BorrowingRuleId),
    CONSTRAINT FK_BorrowingRules_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_BorrowingRules_Plan FOREIGN KEY (TenantId, MembershipPlanId) REFERENCES membership.MembershipPlans(TenantId, MembershipPlanId),
    CONSTRAINT CK_BorrowingRules_Values CHECK (MaxActiveLoans >= 0 AND LoanDurationDays > 0 AND MaxRenewals >= 0 AND FinePerDay >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE circulation.Loans (
    LoanId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NOT NULL,
    BookCopyId bigint NOT NULL,
    CustomerProfileId bigint NOT NULL,
    CheckedOutByEmployeeId bigint NULL,
    CheckedOutAtUtc datetime2(3) NOT NULL,
    DueAtUtc datetime2(3) NOT NULL,
    ReturnedAtUtc datetime2(3) NULL,
    ReturnedToBranchId uniqueidentifier NULL,
    LoanStatus tinyint NOT NULL,
    RowVersion rowversion NOT NULL,
    CONSTRAINT PK_Loans PRIMARY KEY (LoanId),
    CONSTRAINT FK_Loans_Copy FOREIGN KEY (TenantId, BookCopyId) REFERENCES circulation.BookCopies(TenantId, BookCopyId),
    CONSTRAINT FK_Loans_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId),
    CONSTRAINT FK_Loans_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT FK_Loans_ReturnBranch FOREIGN KEY (TenantId, ReturnedToBranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT CK_Loans_Dates CHECK (DueAtUtc > CheckedOutAtUtc AND (ReturnedAtUtc IS NULL OR ReturnedAtUtc >= CheckedOutAtUtc))
);';

    EXEC sys.sp_executesql N'CREATE TABLE circulation.BookReservations (
    BookReservationId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    CustomerProfileId bigint NOT NULL,
    BookEditionId bigint NOT NULL,
    PickupBranchId uniqueidentifier NOT NULL,
    QueuePosition int NULL,
    Status tinyint NOT NULL,
    RequestedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_BookReservations_Requested DEFAULT SYSUTCDATETIME(),
    ExpiresAtUtc datetime2(3) NULL,
    CONSTRAINT PK_BookReservations PRIMARY KEY (BookReservationId),
    CONSTRAINT FK_BookReservations_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId),
    CONSTRAINT FK_BookReservations_Edition FOREIGN KEY (BookEditionId) REFERENCES catalog.BookEditions(BookEditionId),
    CONSTRAINT FK_BookReservations_Branch FOREIGN KEY (TenantId, PickupBranchId) REFERENCES organization.Branches(TenantId, BranchId)
);';

    EXEC sys.sp_executesql N'/* 05 - Inventory and online shop */
CREATE TABLE inventory.Products (
    ProductId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    SKU nvarchar(80) NOT NULL,
    Name nvarchar(200) NOT NULL,
    ProductType tinyint NOT NULL,
    UnitOfMeasure nvarchar(30) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_Products_Active DEFAULT 1,
    CONSTRAINT PK_Products PRIMARY KEY (ProductId),
    CONSTRAINT UQ_Products_Tenant_Id UNIQUE (TenantId, ProductId),
    CONSTRAINT UQ_Products_SKU UNIQUE (TenantId, SKU),
    CONSTRAINT FK_Products_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE inventory.Warehouses (
    WarehouseId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NOT NULL,
    Code nvarchar(50) NOT NULL,
    Name nvarchar(150) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_Warehouses_Active DEFAULT 1,
    CONSTRAINT PK_Warehouses PRIMARY KEY (WarehouseId),
    CONSTRAINT UQ_Warehouses_Tenant_Id UNIQUE (TenantId, WarehouseId),
    CONSTRAINT UQ_Warehouses_Code UNIQUE (TenantId, Code),
    CONSTRAINT FK_Warehouses_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE inventory.StockBalances (
    StockBalanceId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    WarehouseId bigint NOT NULL,
    ProductId bigint NOT NULL,
    QuantityOnHand decimal(19,4) NOT NULL CONSTRAINT DF_StockBalances_Qty DEFAULT 0,
    QuantityReserved decimal(19,4) NOT NULL CONSTRAINT DF_StockBalances_Reserved DEFAULT 0,
    RowVersion rowversion NOT NULL,
    CONSTRAINT PK_StockBalances PRIMARY KEY (StockBalanceId),
    CONSTRAINT UQ_StockBalances UNIQUE (TenantId, WarehouseId, ProductId),
    CONSTRAINT FK_StockBalances_Warehouse FOREIGN KEY (TenantId, WarehouseId) REFERENCES inventory.Warehouses(TenantId, WarehouseId),
    CONSTRAINT FK_StockBalances_Product FOREIGN KEY (TenantId, ProductId) REFERENCES inventory.Products(TenantId, ProductId),
    CONSTRAINT CK_StockBalances_Qty CHECK (QuantityOnHand >= 0 AND QuantityReserved >= 0 AND QuantityReserved <= QuantityOnHand)
);';

    EXEC sys.sp_executesql N'CREATE TABLE inventory.StockMovements (
    StockMovementId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    WarehouseId bigint NOT NULL,
    ProductId bigint NOT NULL,
    MovementType tinyint NOT NULL,
    Quantity decimal(19,4) NOT NULL,
    ReferenceType nvarchar(50) NULL,
    ReferenceId nvarchar(100) NULL,
    OccurredAtUtc datetime2(3) NOT NULL CONSTRAINT DF_StockMovements_Occurred DEFAULT SYSUTCDATETIME(),
    CreatedByUserId uniqueidentifier NULL,
    Notes nvarchar(500) NULL,
    CONSTRAINT PK_StockMovements PRIMARY KEY (StockMovementId),
    CONSTRAINT FK_StockMovements_Warehouse FOREIGN KEY (TenantId, WarehouseId) REFERENCES inventory.Warehouses(TenantId, WarehouseId),
    CONSTRAINT FK_StockMovements_Product FOREIGN KEY (TenantId, ProductId) REFERENCES inventory.Products(TenantId, ProductId),
    CONSTRAINT FK_StockMovements_User FOREIGN KEY (CreatedByUserId) REFERENCES [identity].Users(UserId),
    CONSTRAINT CK_StockMovements_Qty CHECK (Quantity > 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE inventory.Suppliers (
    SupplierId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    Name nvarchar(200) NOT NULL,
    Phone nvarchar(40) NULL,
    Email nvarchar(254) NULL,
    IsActive bit NOT NULL CONSTRAINT DF_Suppliers_Active DEFAULT 1,
    CONSTRAINT PK_Suppliers PRIMARY KEY (SupplierId),
    CONSTRAINT UQ_Suppliers_Tenant_Id UNIQUE (TenantId, SupplierId),
    CONSTRAINT FK_Suppliers_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE shop.Storefronts (
    StorefrontId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    Name nvarchar(150) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_Storefronts_Active DEFAULT 1,
    CONSTRAINT PK_Storefronts PRIMARY KEY (StorefrontId),
    CONSTRAINT UQ_Storefronts_Tenant_Id UNIQUE (TenantId, StorefrontId),
    CONSTRAINT FK_Storefronts_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE shop.ProductListings (
    ProductListingId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    StorefrontId bigint NOT NULL,
    ProductId bigint NULL,
    BookEditionId bigint NULL,
    DisplayName nvarchar(250) NOT NULL,
    Description nvarchar(max) NULL,
    Price decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    IsPublished bit NOT NULL CONSTRAINT DF_ProductListings_Published DEFAULT 0,
    CONSTRAINT PK_ProductListings PRIMARY KEY (ProductListingId),
    CONSTRAINT UQ_ProductListings_Tenant_Id UNIQUE (TenantId, ProductListingId),
    CONSTRAINT FK_ProductListings_Storefront FOREIGN KEY (TenantId, StorefrontId) REFERENCES shop.Storefronts(TenantId, StorefrontId),
    CONSTRAINT FK_ProductListings_Product FOREIGN KEY (TenantId, ProductId) REFERENCES inventory.Products(TenantId, ProductId),
    CONSTRAINT FK_ProductListings_Edition FOREIGN KEY (BookEditionId) REFERENCES catalog.BookEditions(BookEditionId),
    CONSTRAINT CK_ProductListings_OneSource CHECK (
       (CASE WHEN ProductId IS NULL THEN 0 ELSE 1 END) +
       (CASE WHEN BookEditionId IS NULL THEN 0 ELSE 1 END) = 1),
    CONSTRAINT CK_ProductListings_Price CHECK (Price >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE shop.Carts (
    CartId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    CustomerProfileId bigint NOT NULL,
    Status tinyint NOT NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Carts_Created DEFAULT SYSUTCDATETIME(),
    ExpiresAtUtc datetime2(3) NULL,
    CONSTRAINT PK_Carts PRIMARY KEY (CartId),
    CONSTRAINT FK_Carts_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE shop.CartItems (
    CartItemId bigint IDENTITY(1,1) NOT NULL,
    CartId bigint NOT NULL,
    ProductListingId bigint NOT NULL,
    Quantity int NOT NULL,
    UnitPrice decimal(19,4) NOT NULL,
    CONSTRAINT PK_CartItems PRIMARY KEY (CartItemId),
    CONSTRAINT FK_CartItems_Cart FOREIGN KEY (CartId) REFERENCES shop.Carts(CartId),
    CONSTRAINT FK_CartItems_Listing FOREIGN KEY (ProductListingId) REFERENCES shop.ProductListings(ProductListingId),
    CONSTRAINT CK_CartItems_Values CHECK (Quantity > 0 AND UnitPrice >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE shop.Orders (
    OrderId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NULL,
    CustomerProfileId bigint NOT NULL,
    OrderNumber nvarchar(60) NOT NULL,
    FulfillmentMethod tinyint NOT NULL,
    OrderStatus tinyint NOT NULL,
    Subtotal decimal(19,4) NOT NULL,
    DiscountTotal decimal(19,4) NOT NULL CONSTRAINT DF_Orders_Discount DEFAULT 0,
    ShippingTotal decimal(19,4) NOT NULL CONSTRAINT DF_Orders_Shipping DEFAULT 0,
    GrandTotal decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Orders_Created DEFAULT SYSUTCDATETIME(),
    RowVersion rowversion NOT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (OrderId),
    CONSTRAINT UQ_Orders_Tenant_Id UNIQUE (TenantId, OrderId),
    CONSTRAINT UQ_Orders_Number UNIQUE (TenantId, OrderNumber),
    CONSTRAINT FK_Orders_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId),
    CONSTRAINT FK_Orders_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT CK_Orders_Totals CHECK (Subtotal >= 0 AND DiscountTotal >= 0 AND ShippingTotal >= 0 AND GrandTotal >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE shop.OrderItems (
    OrderItemId bigint IDENTITY(1,1) NOT NULL,
    OrderId bigint NOT NULL,
    ProductListingId bigint NOT NULL,
    ItemNameSnapshot nvarchar(250) NOT NULL,
    SKUOrISBN nvarchar(80) NULL,
    Quantity int NOT NULL,
    UnitPrice decimal(19,4) NOT NULL,
    LineTotal decimal(19,4) NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderItemId),
    CONSTRAINT FK_OrderItems_Order FOREIGN KEY (OrderId) REFERENCES shop.Orders(OrderId),
    CONSTRAINT FK_OrderItems_Listing FOREIGN KEY (ProductListingId) REFERENCES shop.ProductListings(ProductListingId),
    CONSTRAINT CK_OrderItems_Values CHECK (Quantity > 0 AND UnitPrice >= 0 AND LineTotal >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE shop.OrderFulfillments (
    OrderFulfillmentId bigint IDENTITY(1,1) NOT NULL,
    OrderId bigint NOT NULL,
    FulfillmentType tinyint NOT NULL,
    BranchId uniqueidentifier NULL,
    RecipientName nvarchar(200) NULL,
    DeliveryAddress nvarchar(1000) NULL,
    TrackingNumber nvarchar(100) NULL,
    Status tinyint NOT NULL,
    DispatchedAtUtc datetime2(3) NULL,
    CompletedAtUtc datetime2(3) NULL,
    CONSTRAINT PK_OrderFulfillments PRIMARY KEY (OrderFulfillmentId),
    CONSTRAINT FK_OrderFulfillments_Order FOREIGN KEY (OrderId) REFERENCES shop.Orders(OrderId),
    CONSTRAINT FK_OrderFulfillments_Branch FOREIGN KEY (BranchId) REFERENCES organization.Branches(BranchId)
);';

    EXEC sys.sp_executesql N'/* 06 - Finance and payroll */
CREATE TABLE finance.Invoices (
    InvoiceId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    CustomerProfileId bigint NULL,
    InvoiceNumber nvarchar(60) NOT NULL,
    InvoiceType tinyint NOT NULL,
    Status tinyint NOT NULL,
    IssuedAtUtc datetime2(3) NOT NULL,
    DueAtUtc datetime2(3) NULL,
    Subtotal decimal(19,4) NOT NULL,
    TaxTotal decimal(19,4) NOT NULL CONSTRAINT DF_Invoices_Tax DEFAULT 0,
    TotalAmount decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    SourceModule nvarchar(50) NULL,
    SourceReference nvarchar(100) NULL,
    CONSTRAINT PK_Invoices PRIMARY KEY (InvoiceId),
    CONSTRAINT UQ_Invoices_Tenant_Id UNIQUE (TenantId, InvoiceId),
    CONSTRAINT UQ_Invoices_Number UNIQUE (TenantId, InvoiceNumber),
    CONSTRAINT FK_Invoices_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_Invoices_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId),
    CONSTRAINT CK_Invoices_Amounts CHECK (Subtotal >= 0 AND TaxTotal >= 0 AND TotalAmount >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE finance.Payments (
    PaymentId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    InvoiceId bigint NULL,
    PaymentMethod tinyint NOT NULL,
    PaymentStatus tinyint NOT NULL,
    Amount decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    ProviderCode nvarchar(80) NULL,
    ProviderTransactionId nvarchar(200) NULL,
    PaidAtUtc datetime2(3) NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Payments_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Payments PRIMARY KEY (PaymentId),
    CONSTRAINT FK_Payments_Invoice FOREIGN KEY (TenantId, InvoiceId) REFERENCES finance.Invoices(TenantId, InvoiceId),
    CONSTRAINT FK_Payments_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE finance.PaymentAttempts (
    PaymentAttemptId bigint IDENTITY(1,1) NOT NULL,
    PaymentId bigint NOT NULL,
    AttemptNumber smallint NOT NULL,
    ProviderCode nvarchar(80) NULL,
    ProviderReference nvarchar(200) NULL,
    Status tinyint NOT NULL,
    RequestedAtUtc datetime2(3) NOT NULL,
    RespondedAtUtc datetime2(3) NULL,
    ResponseCode nvarchar(100) NULL,
    ResponseMessage nvarchar(1000) NULL,
    CONSTRAINT PK_PaymentAttempts PRIMARY KEY (PaymentAttemptId),
    CONSTRAINT UQ_PaymentAttempts UNIQUE (PaymentId, AttemptNumber),
    CONSTRAINT FK_PaymentAttempts_Payment FOREIGN KEY (PaymentId) REFERENCES finance.Payments(PaymentId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE finance.Refunds (
    RefundId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    PaymentId bigint NOT NULL,
    Amount decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    Reason nvarchar(500) NULL,
    Status tinyint NOT NULL,
    RequestedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Refunds_Requested DEFAULT SYSUTCDATETIME(),
    ProcessedAtUtc datetime2(3) NULL,
    CONSTRAINT PK_Refunds PRIMARY KEY (RefundId),
    CONSTRAINT FK_Refunds_Payment FOREIGN KEY (PaymentId) REFERENCES finance.Payments(PaymentId),
    CONSTRAINT FK_Refunds_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT CK_Refunds_Amount CHECK (Amount > 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE finance.Expenses (
    ExpenseId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NULL,
    Description nvarchar(300) NOT NULL,
    Category nvarchar(100) NOT NULL,
    Amount decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    ExpenseDate date NOT NULL,
    RecordedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Expenses_Recorded DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Expenses PRIMARY KEY (ExpenseId),
    CONSTRAINT FK_Expenses_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_Expenses_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT CK_Expenses_Amount CHECK (Amount >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE finance.PayrollPeriods (
    PayrollPeriodId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    PeriodStart date NOT NULL,
    PeriodEnd date NOT NULL,
    Status tinyint NOT NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_PayrollPeriods_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_PayrollPeriods PRIMARY KEY (PayrollPeriodId),
    CONSTRAINT UQ_PayrollPeriods UNIQUE (TenantId, PeriodStart, PeriodEnd),
    CONSTRAINT FK_PayrollPeriods_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT CK_PayrollPeriods_Dates CHECK (PeriodEnd >= PeriodStart)
);';

    EXEC sys.sp_executesql N'CREATE TABLE finance.EmployeeSalaryRecords (
    EmployeeSalaryRecordId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    EmployeeProfileId bigint NOT NULL,
    EffectiveFrom date NOT NULL,
    EffectiveTo date NULL,
    BaseSalary decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_EmployeeSalary_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_EmployeeSalaryRecords PRIMARY KEY (EmployeeSalaryRecordId),
    CONSTRAINT FK_EmployeeSalary_Employee FOREIGN KEY (TenantId, EmployeeProfileId) REFERENCES staff.EmployeeProfiles(TenantId, EmployeeProfileId),
    CONSTRAINT CK_EmployeeSalary_Values CHECK (BaseSalary >= 0 AND (EffectiveTo IS NULL OR EffectiveTo >= EffectiveFrom))
);';

    EXEC sys.sp_executesql N'CREATE TABLE finance.Payslips (
    PayslipId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    PayrollPeriodId bigint NOT NULL,
    EmployeeProfileId bigint NOT NULL,
    GrossPay decimal(19,4) NOT NULL,
    Deductions decimal(19,4) NOT NULL,
    NetPay decimal(19,4) NOT NULL,
    CurrencyCode char(3) NOT NULL,
    Status tinyint NOT NULL,
    PaidAtUtc datetime2(3) NULL,
    CONSTRAINT PK_Payslips PRIMARY KEY (PayslipId),
    CONSTRAINT UQ_Payslips UNIQUE (PayrollPeriodId, EmployeeProfileId),
    CONSTRAINT FK_Payslips_Period FOREIGN KEY (PayrollPeriodId) REFERENCES finance.PayrollPeriods(PayrollPeriodId),
    CONSTRAINT FK_Payslips_Employee FOREIGN KEY (TenantId, EmployeeProfileId) REFERENCES staff.EmployeeProfiles(TenantId, EmployeeProfileId),
    CONSTRAINT CK_Payslips_Amounts CHECK (GrossPay >= 0 AND Deductions >= 0 AND NetPay >= 0)
);';

    EXEC sys.sp_executesql N'/* 07 - Messaging and notifications */
CREATE TABLE messaging.Conversations (
    ConversationId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NULL,
    ConversationType tinyint NOT NULL,
    Subject nvarchar(200) NULL,
    CreatedByUserId uniqueidentifier NOT NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Conversations_Created DEFAULT SYSUTCDATETIME(),
    IsClosed bit NOT NULL CONSTRAINT DF_Conversations_Closed DEFAULT 0,
    CONSTRAINT PK_Conversations PRIMARY KEY (ConversationId),
    CONSTRAINT FK_Conversations_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_Conversations_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT FK_Conversations_Creator FOREIGN KEY (CreatedByUserId) REFERENCES [identity].Users(UserId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE messaging.ConversationParticipants (
    ConversationParticipantId bigint IDENTITY(1,1) NOT NULL,
    ConversationId bigint NOT NULL,
    UserId uniqueidentifier NOT NULL,
    JoinedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_ConversationParticipants_Joined DEFAULT SYSUTCDATETIME(),
    LeftAtUtc datetime2(3) NULL,
    LastReadAtUtc datetime2(3) NULL,
    CONSTRAINT PK_ConversationParticipants PRIMARY KEY (ConversationParticipantId),
    CONSTRAINT UQ_ConversationParticipants UNIQUE (ConversationId, UserId),
    CONSTRAINT FK_ConversationParticipants_Conversation FOREIGN KEY (ConversationId) REFERENCES messaging.Conversations(ConversationId),
    CONSTRAINT FK_ConversationParticipants_User FOREIGN KEY (UserId) REFERENCES [identity].Users(UserId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE messaging.Messages (
    MessageId bigint IDENTITY(1,1) NOT NULL,
    ConversationId bigint NOT NULL,
    SenderUserId uniqueidentifier NOT NULL,
    MessageType tinyint NOT NULL,
    Body nvarchar(max) NULL,
    SentAtUtc datetime2(3) NOT NULL CONSTRAINT DF_Messages_Sent DEFAULT SYSUTCDATETIME(),
    EditedAtUtc datetime2(3) NULL,
    DeletedAtUtc datetime2(3) NULL,
    CONSTRAINT PK_Messages PRIMARY KEY (MessageId),
    CONSTRAINT FK_Messages_Conversation FOREIGN KEY (ConversationId) REFERENCES messaging.Conversations(ConversationId),
    CONSTRAINT FK_Messages_Sender FOREIGN KEY (SenderUserId) REFERENCES [identity].Users(UserId)
);';

    EXEC sys.sp_executesql N'CREATE INDEX IX_Messages_Conversation_Sent ON messaging.Messages(ConversationId, SentAtUtc DESC, MessageId DESC);';

    EXEC sys.sp_executesql N'CREATE TABLE notifications.UserNotifications (
    UserNotificationId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    NotificationType nvarchar(80) NOT NULL,
    Title nvarchar(200) NOT NULL,
    Body nvarchar(1000) NULL,
    PayloadJson nvarchar(max) NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_UserNotifications_Created DEFAULT SYSUTCDATETIME(),
    ReadAtUtc datetime2(3) NULL,
    CONSTRAINT PK_UserNotifications PRIMARY KEY (UserNotificationId),
    CONSTRAINT FK_UserNotifications_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_UserNotifications_User FOREIGN KEY (UserId) REFERENCES [identity].Users(UserId),
    CONSTRAINT CK_UserNotifications_Json CHECK (PayloadJson IS NULL OR ISJSON(PayloadJson)=1)
);';

    EXEC sys.sp_executesql N'/* 08 - Files, devices, facilities and audit */
CREATE TABLE files.FileAssets (
    FileAssetId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NULL,
    StorageProvider nvarchar(50) NOT NULL,
    StorageKey nvarchar(1000) NOT NULL,
    OriginalFileName nvarchar(255) NOT NULL,
    ContentType nvarchar(150) NOT NULL,
    SizeBytes bigint NOT NULL,
    Sha256Hash char(64) NULL,
    Classification tinyint NOT NULL,
    UploadedByUserId uniqueidentifier NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_FileAssets_Created DEFAULT SYSUTCDATETIME(),
    IsDeleted bit NOT NULL CONSTRAINT DF_FileAssets_Deleted DEFAULT 0,
    CONSTRAINT PK_FileAssets PRIMARY KEY (FileAssetId),
    CONSTRAINT FK_FileAssets_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_FileAssets_Uploader FOREIGN KEY (UploadedByUserId) REFERENCES [identity].Users(UserId),
    CONSTRAINT CK_FileAssets_Size CHECK (SizeBytes >= 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE devices.Devices (
    DeviceId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NOT NULL,
    DeviceCode nvarchar(80) NOT NULL,
    Name nvarchar(200) NOT NULL,
    DeviceType nvarchar(80) NOT NULL,
    Manufacturer nvarchar(100) NULL,
    Model nvarchar(100) NULL,
    SerialNumber nvarchar(150) NULL,
    Status tinyint NOT NULL,
    InstalledAtUtc datetime2(3) NULL,
    LastSeenAtUtc datetime2(3) NULL,
    CONSTRAINT PK_Devices PRIMARY KEY (DeviceId),
    CONSTRAINT UQ_Devices_Tenant_Id UNIQUE (TenantId, DeviceId),
    CONSTRAINT UQ_Devices_Code UNIQUE (TenantId, DeviceCode),
    CONSTRAINT FK_Devices_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE devices.Cameras (
    CameraId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    DeviceId bigint NOT NULL,
    StreamReference nvarchar(1000) NULL,
    Protocol nvarchar(50) NULL,
    IsRecordingEnabled bit NOT NULL CONSTRAINT DF_Cameras_Recording DEFAULT 0,
    CONSTRAINT PK_Cameras PRIMARY KEY (CameraId),
    CONSTRAINT UQ_Cameras_Device UNIQUE (DeviceId),
    CONSTRAINT FK_Cameras_Device FOREIGN KEY (TenantId, DeviceId) REFERENCES devices.Devices(TenantId, DeviceId)
);';

    EXEC sys.sp_executesql N'CREATE TABLE devices.DeviceCommands (
    DeviceCommandId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    DeviceId bigint NOT NULL,
    RequestedByUserId uniqueidentifier NOT NULL,
    CommandCode nvarchar(100) NOT NULL,
    ParametersJson nvarchar(max) NULL,
    Status tinyint NOT NULL,
    RequestedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_DeviceCommands_Requested DEFAULT SYSUTCDATETIME(),
    CompletedAtUtc datetime2(3) NULL,
    ResultJson nvarchar(max) NULL,
    CONSTRAINT PK_DeviceCommands PRIMARY KEY (DeviceCommandId),
    CONSTRAINT FK_DeviceCommands_Device FOREIGN KEY (TenantId, DeviceId) REFERENCES devices.Devices(TenantId, DeviceId),
    CONSTRAINT FK_DeviceCommands_User FOREIGN KEY (RequestedByUserId) REFERENCES [identity].Users(UserId),
    CONSTRAINT CK_DeviceCommands_Params CHECK (ParametersJson IS NULL OR ISJSON(ParametersJson)=1),
    CONSTRAINT CK_DeviceCommands_Result CHECK (ResultJson IS NULL OR ISJSON(ResultJson)=1)
);';

    EXEC sys.sp_executesql N'CREATE TABLE devices.SecurityIncidents (
    SecurityIncidentId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NOT NULL,
    CameraId bigint NULL,
    IncidentType nvarchar(100) NOT NULL,
    DetectionSource tinyint NOT NULL,
    DetectedAtUtc datetime2(3) NOT NULL,
    Confidence decimal(5,2) NULL,
    Status tinyint NOT NULL,
    ReviewedByUserId uniqueidentifier NULL,
    ReviewedAtUtc datetime2(3) NULL,
    Description nvarchar(1000) NULL,
    CONSTRAINT PK_SecurityIncidents PRIMARY KEY (SecurityIncidentId),
    CONSTRAINT FK_SecurityIncidents_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT FK_SecurityIncidents_Camera FOREIGN KEY (CameraId) REFERENCES devices.Cameras(CameraId),
    CONSTRAINT FK_SecurityIncidents_Reviewer FOREIGN KEY (ReviewedByUserId) REFERENCES [identity].Users(UserId),
    CONSTRAINT CK_SecurityIncidents_Confidence CHECK (Confidence IS NULL OR Confidence BETWEEN 0 AND 100)
);';

    EXEC sys.sp_executesql N'CREATE TABLE devices.VideoEvidenceClips (
    VideoEvidenceClipId bigint IDENTITY(1,1) NOT NULL,
    SecurityIncidentId bigint NOT NULL,
    FileAssetId bigint NOT NULL,
    ClipStartUtc datetime2(3) NOT NULL,
    ClipEndUtc datetime2(3) NOT NULL,
    RetainUntilUtc datetime2(3) NULL,
    LegalHold bit NOT NULL CONSTRAINT DF_VideoEvidence_LegalHold DEFAULT 0,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_VideoEvidence_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_VideoEvidenceClips PRIMARY KEY (VideoEvidenceClipId),
    CONSTRAINT FK_VideoEvidence_Incident FOREIGN KEY (SecurityIncidentId) REFERENCES devices.SecurityIncidents(SecurityIncidentId),
    CONSTRAINT FK_VideoEvidence_File FOREIGN KEY (FileAssetId) REFERENCES files.FileAssets(FileAssetId),
    CONSTRAINT CK_VideoEvidence_Duration CHECK (ClipEndUtc > ClipStartUtc)
);';

    EXEC sys.sp_executesql N'CREATE TABLE facilities.Resources (
    ResourceId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    BranchId uniqueidentifier NOT NULL,
    ResourceType nvarchar(80) NOT NULL,
    ResourceCode nvarchar(80) NOT NULL,
    Name nvarchar(150) NOT NULL,
    Capacity int NULL,
    IsReservable bit NOT NULL CONSTRAINT DF_Resources_Reservable DEFAULT 1,
    IsActive bit NOT NULL CONSTRAINT DF_Resources_Active DEFAULT 1,
    CONSTRAINT PK_Resources PRIMARY KEY (ResourceId),
    CONSTRAINT UQ_Resources_Tenant_Id UNIQUE (TenantId, ResourceId),
    CONSTRAINT UQ_Resources_Code UNIQUE (TenantId, BranchId, ResourceCode),
    CONSTRAINT FK_Resources_Branch FOREIGN KEY (TenantId, BranchId) REFERENCES organization.Branches(TenantId, BranchId),
    CONSTRAINT CK_Resources_Capacity CHECK (Capacity IS NULL OR Capacity > 0)
);';

    EXEC sys.sp_executesql N'CREATE TABLE facilities.ResourceReservations (
    ResourceReservationId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NOT NULL,
    ResourceId bigint NOT NULL,
    CustomerProfileId bigint NOT NULL,
    StartsAtUtc datetime2(3) NOT NULL,
    EndsAtUtc datetime2(3) NOT NULL,
    Status tinyint NOT NULL,
    CreatedAtUtc datetime2(3) NOT NULL CONSTRAINT DF_ResourceReservations_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_ResourceReservations PRIMARY KEY (ResourceReservationId),
    CONSTRAINT FK_ResourceReservations_Resource FOREIGN KEY (TenantId, ResourceId) REFERENCES facilities.Resources(TenantId, ResourceId),
    CONSTRAINT FK_ResourceReservations_Customer FOREIGN KEY (TenantId, CustomerProfileId) REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId),
    CONSTRAINT CK_ResourceReservations_Dates CHECK (EndsAtUtc > StartsAtUtc)
);';

    EXEC sys.sp_executesql N'CREATE TABLE audit.ActivityEvents (
    ActivityEventId bigint IDENTITY(1,1) NOT NULL,
    TenantId uniqueidentifier NULL,
    UserId uniqueidentifier NULL,
    EventType nvarchar(100) NOT NULL,
    EntitySchema nvarchar(128) NULL,
    EntityName nvarchar(128) NULL,
    EntityKey nvarchar(200) NULL,
    OccurredAtUtc datetime2(3) NOT NULL CONSTRAINT DF_ActivityEvents_Occurred DEFAULT SYSUTCDATETIME(),
    IpAddress nvarchar(64) NULL,
    CorrelationId uniqueidentifier NULL,
    DetailsJson nvarchar(max) NULL,
    CONSTRAINT PK_ActivityEvents PRIMARY KEY (ActivityEventId),
    CONSTRAINT FK_ActivityEvents_Tenant FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId),
    CONSTRAINT FK_ActivityEvents_User FOREIGN KEY (UserId) REFERENCES [identity].Users(UserId),
    CONSTRAINT CK_ActivityEvents_Json CHECK (DetailsJson IS NULL OR ISJSON(DetailsJson)=1)
);';

    EXEC sys.sp_executesql N'/* Essential indexes */
CREATE INDEX IX_Branches_Tenant_Active ON organization.Branches(TenantId, IsActive);
CREATE INDEX IX_Customers_Tenant_Name ON crm.CustomerProfiles(TenantId, LastName, FirstName) WHERE IsDeleted = 0;
CREATE INDEX IX_BookCopies_Branch_Status ON circulation.BookCopies(TenantId, BranchId, CirculationStatus) WHERE IsDeleted = 0;
CREATE INDEX IX_Loans_Tenant_Customer_Due ON circulation.Loans(TenantId, CustomerProfileId, DueAtUtc) INCLUDE (LoanStatus, ReturnedAtUtc);
CREATE INDEX IX_Orders_Tenant_Created ON shop.Orders(TenantId, CreatedAtUtc DESC);
CREATE INDEX IX_Payments_Tenant_Created ON finance.Payments(TenantId, CreatedAtUtc DESC);
CREATE INDEX IX_Incidents_Tenant_Detected ON devices.SecurityIncidents(TenantId, DetectedAtUtc DESC);
CREATE INDEX IX_Notifications_User_Created ON notifications.UserNotifications(UserId, CreatedAtUtc DESC);
CREATE INDEX IX_Audit_Tenant_Occurred ON audit.ActivityEvents(TenantId, OccurredAtUtc DESC);';

    /* ======================================================================
       PHASE 1 — approved tenant ownership and referential-integrity redesign
       ====================================================================== */
/* ============================================================================
   LIBRARYERP v0.4 — PHASE 1: TENANT OWNERSHIP & REFERENTIAL INTEGRITY
   Applied after the v0.3 base tables. All DDL statements are executed separately
   through sp_executesql so new columns are compiled only after they exist.
   ============================================================================ */

/* The baseline must have completed before Phase 1 begins. */
IF (SELECT COUNT(*) FROM sys.schemas WHERE name IN (
        N'platform', N'organization', N'identity', N'security', N'staff',
        N'crm', N'messaging', N'catalog', N'circulation', N'membership',
        N'inventory', N'shop', N'finance', N'facilities', N'devices',
        N'notifications', N'files', N'audit')) <> 18
    THROW 51501, 'v0.4 stopped: expected all 18 baseline application schemas. Check the first error and use a new empty database.', 1;

IF (SELECT COUNT(*) FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
    WHERE s.name IN (
        N'platform', N'organization', N'identity', N'security', N'staff',
        N'crm', N'messaging', N'catalog', N'circulation', N'membership',
        N'inventory', N'shop', N'finance', N'facilities', N'devices',
        N'notifications', N'files', N'audit')) <> 67
    THROW 51502, 'v0.4 stopped: the v0.3 baseline did not create exactly 67 application tables.', 1;

IF (SELECT COUNT(*) FROM sys.foreign_keys fk JOIN sys.tables t ON t.object_id=fk.parent_object_id
    JOIN sys.schemas s ON s.schema_id=t.schema_id
    WHERE s.name IN (
        N'platform', N'organization', N'identity', N'security', N'staff',
        N'crm', N'messaging', N'catalog', N'circulation', N'membership',
        N'inventory', N'shop', N'finance', N'facilities', N'devices',
        N'notifications', N'files', N'audit')) <> 108
    THROW 51503, 'v0.4 stopped: the baseline foreign-key count is not 108.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    /* 1. Tenant ownership for nullable global / tenant-specific roles. */
    EXEC sys.sp_executesql N'
        ALTER TABLE security.Roles
        ADD CONSTRAINT FK_Roles_Tenant
        FOREIGN KEY (TenantId) REFERENCES platform.Tenants(TenantId);';

    /* 2. Require user-to-tenant membership for tenant-scoped assignments. */
    EXEC sys.sp_executesql N'ALTER TABLE security.UserRoleAssignments DROP CONSTRAINT FK_UserRoleAssignments_User;';
    EXEC sys.sp_executesql N'
        ALTER TABLE security.UserRoleAssignments
        ADD CONSTRAINT FK_UserRoleAssignments_TenantAccess
        FOREIGN KEY (UserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    EXEC sys.sp_executesql N'ALTER TABLE staff.EmployeeProfiles DROP CONSTRAINT FK_EmployeeProfiles_User;';
    EXEC sys.sp_executesql N'
        ALTER TABLE staff.EmployeeProfiles
        ADD CONSTRAINT FK_EmployeeProfiles_TenantAccess
        FOREIGN KEY (UserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    EXEC sys.sp_executesql N'ALTER TABLE crm.CustomerProfiles DROP CONSTRAINT FK_CustomerProfiles_User;';
    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerProfiles
        ADD CONSTRAINT FK_CustomerProfiles_TenantAccess
        FOREIGN KEY (UserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    /* 3. Messaging tenant ownership and participant-based sender validation. */
    EXEC sys.sp_executesql N'
        ALTER TABLE messaging.Conversations
        ADD CONSTRAINT UQ_Conversations_Tenant_Id UNIQUE (TenantId, ConversationId);';

    EXEC sys.sp_executesql N'ALTER TABLE messaging.Conversations DROP CONSTRAINT FK_Conversations_Creator;';
    EXEC sys.sp_executesql N'
        ALTER TABLE messaging.Conversations
        ADD CONSTRAINT FK_Conversations_CreatorTenantAccess
        FOREIGN KEY (CreatedByUserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE messaging.ConversationParticipants
        ADD TenantId uniqueidentifier NOT NULL;';

    EXEC sys.sp_executesql N'ALTER TABLE messaging.ConversationParticipants DROP CONSTRAINT FK_ConversationParticipants_Conversation;';
    EXEC sys.sp_executesql N'ALTER TABLE messaging.ConversationParticipants DROP CONSTRAINT FK_ConversationParticipants_User;';

    EXEC sys.sp_executesql N'
        ALTER TABLE messaging.ConversationParticipants
        ADD CONSTRAINT FK_ConversationParticipants_ConversationTenant
        FOREIGN KEY (TenantId, ConversationId)
        REFERENCES messaging.Conversations(TenantId, ConversationId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE messaging.ConversationParticipants
        ADD CONSTRAINT FK_ConversationParticipants_TenantAccess
        FOREIGN KEY (UserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    EXEC sys.sp_executesql N'ALTER TABLE messaging.Messages DROP CONSTRAINT FK_Messages_Conversation;';
    EXEC sys.sp_executesql N'ALTER TABLE messaging.Messages DROP CONSTRAINT FK_Messages_Sender;';
    EXEC sys.sp_executesql N'
        ALTER TABLE messaging.Messages
        ADD CONSTRAINT FK_Messages_ConversationParticipant
        FOREIGN KEY (ConversationId, SenderUserId)
        REFERENCES messaging.ConversationParticipants(ConversationId, UserId);';

    /* 4. Tenant membership for notifications and tenant actions. */
    EXEC sys.sp_executesql N'ALTER TABLE notifications.UserNotifications DROP CONSTRAINT FK_UserNotifications_User;';
    EXEC sys.sp_executesql N'
        ALTER TABLE notifications.UserNotifications
        ADD CONSTRAINT FK_UserNotifications_TenantAccess
        FOREIGN KEY (UserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    EXEC sys.sp_executesql N'ALTER TABLE inventory.StockMovements DROP CONSTRAINT FK_StockMovements_User;';
    EXEC sys.sp_executesql N'
        ALTER TABLE inventory.StockMovements
        ADD CONSTRAINT FK_StockMovements_TenantAccess
        FOREIGN KEY (CreatedByUserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    EXEC sys.sp_executesql N'ALTER TABLE devices.DeviceCommands DROP CONSTRAINT FK_DeviceCommands_User;';
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.DeviceCommands
        ADD CONSTRAINT FK_DeviceCommands_TenantAccess
        FOREIGN KEY (RequestedByUserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    EXEC sys.sp_executesql N'ALTER TABLE devices.SecurityIncidents DROP CONSTRAINT FK_SecurityIncidents_Reviewer;';
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.SecurityIncidents
        ADD CONSTRAINT FK_SecurityIncidents_ReviewerTenantAccess
        FOREIGN KEY (ReviewedByUserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    /* Global file assets may have NULL TenantId; retain the simple Users FK. */
    EXEC sys.sp_executesql N'
        ALTER TABLE files.FileAssets
        ADD CONSTRAINT FK_FileAssets_UploaderTenantAccess
        FOREIGN KEY (UploadedByUserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    /* Global audit events may have NULL TenantId; retain original Users FK. */
    EXEC sys.sp_executesql N'
        ALTER TABLE audit.ActivityEvents
        ADD CONSTRAINT FK_ActivityEvents_UserTenantAccess
        FOREIGN KEY (UserId, TenantId)
        REFERENCES security.UserTenantAccess(UserId, TenantId);';

    /* 5. CRM customer-tag tenant consistency and missing employee FKs. */
    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerTagAssignments
        ADD TenantId uniqueidentifier NOT NULL;';

    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerTags
        ADD CONSTRAINT UQ_CustomerTags_Tenant_Id UNIQUE (TenantId, CustomerTagId);';

    EXEC sys.sp_executesql N'ALTER TABLE crm.CustomerTagAssignments DROP CONSTRAINT FK_CustomerTagAssignments_Customer;';
    EXEC sys.sp_executesql N'ALTER TABLE crm.CustomerTagAssignments DROP CONSTRAINT FK_CustomerTagAssignments_Tag;';

    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerTagAssignments
        ADD CONSTRAINT FK_CustomerTagAssignments_CustomerTenant
        FOREIGN KEY (TenantId, CustomerProfileId)
        REFERENCES crm.CustomerProfiles(TenantId, CustomerProfileId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerTagAssignments
        ADD CONSTRAINT FK_CustomerTagAssignments_TagTenant
        FOREIGN KEY (TenantId, CustomerTagId)
        REFERENCES crm.CustomerTags(TenantId, CustomerTagId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerInteractions
        ADD CONSTRAINT FK_CustomerInteractions_Employee
        FOREIGN KEY (TenantId, EmployeeProfileId)
        REFERENCES staff.EmployeeProfiles(TenantId, EmployeeProfileId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE crm.ServiceRequests
        ADD CONSTRAINT FK_ServiceRequests_AssignedEmployee
        FOREIGN KEY (TenantId, AssignedEmployeeProfileId)
        REFERENCES staff.EmployeeProfiles(TenantId, EmployeeProfileId);';

    /* 6. Catalog / circulation missing references. */
    EXEC sys.sp_executesql N'
        ALTER TABLE catalog.BookEditions
        ADD CONSTRAINT FK_BookEditions_CoverFile
        FOREIGN KEY (CoverFileId) REFERENCES files.FileAssets(FileAssetId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE circulation.Loans
        ADD CONSTRAINT FK_Loans_CheckedOutByEmployee
        FOREIGN KEY (TenantId, CheckedOutByEmployeeId)
        REFERENCES staff.EmployeeProfiles(TenantId, EmployeeProfileId);';

    /* 7. Shop tenant consistency. */
    EXEC sys.sp_executesql N'
        ALTER TABLE shop.Carts
        ADD CONSTRAINT UQ_Carts_Tenant_Id UNIQUE (TenantId, CartId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE shop.CartItems
        ADD TenantId uniqueidentifier NOT NULL;';
    EXEC sys.sp_executesql N'ALTER TABLE shop.CartItems DROP CONSTRAINT FK_CartItems_Cart;';
    EXEC sys.sp_executesql N'ALTER TABLE shop.CartItems DROP CONSTRAINT FK_CartItems_Listing;';
    EXEC sys.sp_executesql N'
        ALTER TABLE shop.CartItems
        ADD CONSTRAINT FK_CartItems_CartTenant
        FOREIGN KEY (TenantId, CartId) REFERENCES shop.Carts(TenantId, CartId);';
    EXEC sys.sp_executesql N'
        ALTER TABLE shop.CartItems
        ADD CONSTRAINT FK_CartItems_ListingTenant
        FOREIGN KEY (TenantId, ProductListingId)
        REFERENCES shop.ProductListings(TenantId, ProductListingId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE shop.OrderItems
        ADD TenantId uniqueidentifier NOT NULL;';
    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderItems DROP CONSTRAINT FK_OrderItems_Order;';
    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderItems DROP CONSTRAINT FK_OrderItems_Listing;';
    EXEC sys.sp_executesql N'
        ALTER TABLE shop.OrderItems
        ADD CONSTRAINT FK_OrderItems_OrderTenant
        FOREIGN KEY (TenantId, OrderId) REFERENCES shop.Orders(TenantId, OrderId);';
    EXEC sys.sp_executesql N'
        ALTER TABLE shop.OrderItems
        ADD CONSTRAINT FK_OrderItems_ListingTenant
        FOREIGN KEY (TenantId, ProductListingId)
        REFERENCES shop.ProductListings(TenantId, ProductListingId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE shop.OrderFulfillments
        ADD TenantId uniqueidentifier NOT NULL;';
    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderFulfillments DROP CONSTRAINT FK_OrderFulfillments_Order;';
    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderFulfillments DROP CONSTRAINT FK_OrderFulfillments_Branch;';
    EXEC sys.sp_executesql N'
        ALTER TABLE shop.OrderFulfillments
        ADD CONSTRAINT FK_OrderFulfillments_OrderTenant
        FOREIGN KEY (TenantId, OrderId) REFERENCES shop.Orders(TenantId, OrderId);';
    EXEC sys.sp_executesql N'
        ALTER TABLE shop.OrderFulfillments
        ADD CONSTRAINT FK_OrderFulfillments_BranchTenant
        FOREIGN KEY (TenantId, BranchId)
        REFERENCES organization.Branches(TenantId, BranchId);';

    /* 8. Finance tenant consistency. */
    EXEC sys.sp_executesql N'
        ALTER TABLE finance.Payments
        ADD CONSTRAINT UQ_Payments_Tenant_Id UNIQUE (TenantId, PaymentId);';
    EXEC sys.sp_executesql N'ALTER TABLE finance.Refunds DROP CONSTRAINT FK_Refunds_Payment;';
    EXEC sys.sp_executesql N'
        ALTER TABLE finance.Refunds
        ADD CONSTRAINT FK_Refunds_PaymentTenant
        FOREIGN KEY (TenantId, PaymentId)
        REFERENCES finance.Payments(TenantId, PaymentId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE finance.PayrollPeriods
        ADD CONSTRAINT UQ_PayrollPeriods_Tenant_Id UNIQUE (TenantId, PayrollPeriodId);';
    EXEC sys.sp_executesql N'ALTER TABLE finance.Payslips DROP CONSTRAINT FK_Payslips_Period;';
    EXEC sys.sp_executesql N'
        ALTER TABLE finance.Payslips
        ADD CONSTRAINT FK_Payslips_PeriodTenant
        FOREIGN KEY (TenantId, PayrollPeriodId)
        REFERENCES finance.PayrollPeriods(TenantId, PayrollPeriodId);';

    /* 9. CCTV: enforce device-camera-branch and incident-camera-branch scope. */
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.Devices
        ADD CONSTRAINT UQ_Devices_Tenant_Device_Branch
        UNIQUE (TenantId, DeviceId, BranchId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE devices.Cameras
        ADD BranchId uniqueidentifier NOT NULL;';
    EXEC sys.sp_executesql N'ALTER TABLE devices.Cameras DROP CONSTRAINT FK_Cameras_Device;';
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.Cameras
        ADD CONSTRAINT FK_Cameras_DeviceBranch
        FOREIGN KEY (TenantId, DeviceId, BranchId)
        REFERENCES devices.Devices(TenantId, DeviceId, BranchId);';
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.Cameras
        ADD CONSTRAINT UQ_Cameras_Tenant_Branch_Id
        UNIQUE (TenantId, BranchId, CameraId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE devices.SecurityIncidents
        ADD CONSTRAINT UQ_SecurityIncidents_Tenant_Id
        UNIQUE (TenantId, SecurityIncidentId);';
    EXEC sys.sp_executesql N'ALTER TABLE devices.SecurityIncidents DROP CONSTRAINT FK_SecurityIncidents_Camera;';
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.SecurityIncidents
        ADD CONSTRAINT FK_SecurityIncidents_CameraBranchTenant
        FOREIGN KEY (TenantId, BranchId, CameraId)
        REFERENCES devices.Cameras(TenantId, BranchId, CameraId);';

    EXEC sys.sp_executesql N'
        ALTER TABLE files.FileAssets
        ADD CONSTRAINT UQ_FileAssets_Tenant_Id UNIQUE (TenantId, FileAssetId);';
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.VideoEvidenceClips
        ADD TenantId uniqueidentifier NOT NULL;';
    EXEC sys.sp_executesql N'ALTER TABLE devices.VideoEvidenceClips DROP CONSTRAINT FK_VideoEvidence_Incident;';
    EXEC sys.sp_executesql N'ALTER TABLE devices.VideoEvidenceClips DROP CONSTRAINT FK_VideoEvidence_File;';
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.VideoEvidenceClips
        ADD CONSTRAINT FK_VideoEvidence_IncidentTenant
        FOREIGN KEY (TenantId, SecurityIncidentId)
        REFERENCES devices.SecurityIncidents(TenantId, SecurityIncidentId);';
    EXEC sys.sp_executesql N'
        ALTER TABLE devices.VideoEvidenceClips
        ADD CONSTRAINT FK_VideoEvidence_FileTenant
        FOREIGN KEY (TenantId, FileAssetId)
        REFERENCES files.FileAssets(TenantId, FileAssetId);';

    /* 10. Geographic coordinate pair validation. */
    EXEC sys.sp_executesql N'
        ALTER TABLE organization.Branches
        ADD CONSTRAINT CK_Branches_Location_Pair
        CHECK (
            (Latitude IS NULL AND Longitude IS NULL)
            OR
            (Latitude IS NOT NULL AND Longitude IS NOT NULL)
        );';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

/* Ensure the complete Phase 1 delta is present before starting Phase 2. */
IF (SELECT COUNT(*) FROM sys.foreign_keys fk JOIN sys.tables t ON t.object_id=fk.parent_object_id
    JOIN sys.schemas s ON s.schema_id=t.schema_id
    WHERE s.name IN (
        N'platform', N'organization', N'identity', N'security', N'staff',
        N'crm', N'messaging', N'catalog', N'circulation', N'membership',
        N'inventory', N'shop', N'finance', N'facilities', N'devices',
        N'notifications', N'files', N'audit')) <> 114
    THROW 51504, 'v0.4 stopped: Phase 1 did not result in exactly 114 foreign keys.', 1;

IF (SELECT COUNT(*) FROM sys.key_constraints kc JOIN sys.tables t ON t.object_id=kc.parent_object_id
    JOIN sys.schemas s ON s.schema_id=t.schema_id
    WHERE s.name IN (
        N'platform', N'organization', N'identity', N'security', N'staff',
        N'crm', N'messaging', N'catalog', N'circulation', N'membership',
        N'inventory', N'shop', N'finance', N'facilities', N'devices',
        N'notifications', N'files', N'audit') AND kc.type=N'UQ') <> 52
    THROW 51505, 'v0.4 stopped: Phase 1 did not result in exactly 52 unique constraints.', 1;

IF (SELECT COUNT(*) FROM sys.check_constraints cc JOIN sys.tables t ON t.object_id=cc.parent_object_id
    JOIN sys.schemas s ON s.schema_id=t.schema_id
    WHERE s.name IN (
        N'platform', N'organization', N'identity', N'security', N'staff',
        N'crm', N'messaging', N'catalog', N'circulation', N'membership',
        N'inventory', N'shop', N'finance', N'facilities', N'devices',
        N'notifications', N'files', N'audit')) <> 37
    THROW 51506, 'v0.4 stopped: Phase 1 did not result in exactly 37 CHECK constraints.', 1;

    /* ======================================================================
       PHASE 2 — approved Identity, Staff and CRM redesign
       ====================================================================== */
/* ============================================================================
   LIBRARYERP v0.4 — PHASE 2: IDENTITY, STAFF & CRM
   Each DDL statement that references newly-added columns runs in its own
   sp_executesql batch. This avoids Msg 207 from same-batch name resolution.
   ============================================================================ */

BEGIN TRY
    BEGIN TRANSACTION;

    /* Preconditions: required Phase 1 objects and expected initial state. */
    IF OBJECT_ID(N'crm.CustomerProfiles', N'U') IS NULL
       OR OBJECT_ID(N'crm.CustomerContacts', N'U') IS NULL
       OR OBJECT_ID(N'crm.CustomerAddresses', N'U') IS NULL
        THROW 51300, 'Phase 2 precondition failed: required CRM tables are missing.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys fk
        JOIN sys.tables t ON t.object_id = fk.parent_object_id
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name = N'crm' AND t.name = N'CustomerProfiles'
          AND fk.name = N'FK_CustomerProfiles_TenantAccess'
    )
        THROW 51301, 'Phase 2 precondition failed: Phase 1 CustomerProfiles tenant-membership FK is missing.', 1;

    IF COL_LENGTH(N'crm.CustomerProfiles', N'NationalIN') IS NOT NULL
       OR COL_LENGTH(N'crm.CustomerProfiles', N'Gender') IS NOT NULL
       OR COL_LENGTH(N'crm.CustomerProfiles', N'Notes') IS NOT NULL
        THROW 51302, 'Phase 2 precondition failed: Phase 2 columns already exist. Use the separate Phase 2 recovery script for a partially upgraded database.', 1;

    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'crm.CustomerProfiles') AND name = N'UX_CustomerProfiles_Tenant_NationalIN')
       OR EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'crm.CustomerContacts') AND name = N'UX_CustomerContacts_OnePrimaryPerType')
       OR EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'crm.CustomerAddresses') AND name = N'UX_CustomerAddresses_OneDefaultPerCustomer')
        THROW 51303, 'Phase 2 precondition failed: one or more Phase 2 indexes already exist.', 1;

    /* Detect duplicates before enforcing the uniqueness rules. */
    IF EXISTS (
        SELECT 1 FROM crm.CustomerContacts
        WHERE IsPrimary = 1
        GROUP BY TenantId, CustomerProfileId, ContactType
        HAVING COUNT_BIG(*) > 1
    )
        THROW 51304, 'Phase 2 blocked: duplicate primary contacts exist for a customer/contact type.', 1;

    IF EXISTS (
        SELECT 1 FROM crm.CustomerAddresses
        WHERE IsDefault = 1
        GROUP BY TenantId, CustomerProfileId
        HAVING COUNT_BIG(*) > 1
    )
        THROW 51305, 'Phase 2 blocked: multiple default addresses exist for a customer.', 1;

    /* Add columns through separate dynamic batches. */
    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerProfiles
        ADD NationalIN nvarchar(100) NULL;';

    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerProfiles
        ADD Gender tinyint NOT NULL
            CONSTRAINT DF_CustomerProfiles_Gender DEFAULT (0) WITH VALUES;';

    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerProfiles
        ADD Notes nvarchar(max) NULL;';

    /* Gender CHECK in a separate compilation batch fixes the previous Msg 207. */
    EXEC sys.sp_executesql N'
        ALTER TABLE crm.CustomerProfiles WITH CHECK
        ADD CONSTRAINT CK_CustomerProfiles_Gender
        CHECK (Gender IN (0, 1, 2, 3));';

    /* Filtered unique indexes are separately compiled after the columns exist. */
    EXEC sys.sp_executesql N'
        CREATE UNIQUE INDEX UX_CustomerProfiles_Tenant_NationalIN
        ON crm.CustomerProfiles(TenantId, NationalIN)
        WHERE NationalIN IS NOT NULL;';

    EXEC sys.sp_executesql N'
        CREATE UNIQUE INDEX UX_CustomerContacts_OnePrimaryPerType
        ON crm.CustomerContacts(TenantId, CustomerProfileId, ContactType)
        WHERE IsPrimary = 1;';

    EXEC sys.sp_executesql N'
        CREATE UNIQUE INDEX UX_CustomerAddresses_OneDefaultPerCustomer
        ON crm.CustomerAddresses(TenantId, CustomerProfileId)
        WHERE IsDefault = 1;';

    /* Verify every Phase 2 object before committing. */
    IF COL_LENGTH(N'crm.CustomerProfiles', N'NationalIN') IS NULL
       OR COL_LENGTH(N'crm.CustomerProfiles', N'Gender') IS NULL
       OR COL_LENGTH(N'crm.CustomerProfiles', N'Notes') IS NULL
        THROW 51306, 'Phase 2 failed: one or more CustomerProfiles columns are missing.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'crm.CustomerProfiles')
          AND name = N'CK_CustomerProfiles_Gender'
          AND is_disabled = 0 AND is_not_trusted = 0
    )
        THROW 51307, 'Phase 2 failed: Gender CHECK constraint is missing, disabled, or untrusted.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'crm.CustomerProfiles')
          AND name = N'UX_CustomerProfiles_Tenant_NationalIN'
          AND is_unique = 1 AND has_filter = 1 AND is_disabled = 0
    )
        THROW 51308, 'Phase 2 failed: NationalIN unique filtered index is missing or invalid.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'crm.CustomerContacts')
          AND name = N'UX_CustomerContacts_OnePrimaryPerType'
          AND is_unique = 1 AND has_filter = 1 AND is_disabled = 0
    )
        THROW 51309, 'Phase 2 failed: primary-contact unique filtered index is missing or invalid.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'crm.CustomerAddresses')
          AND name = N'UX_CustomerAddresses_OneDefaultPerCustomer'
          AND is_unique = 1 AND has_filter = 1 AND is_disabled = 0
    )
        THROW 51310, 'Phase 2 failed: default-address unique filtered index is missing or invalid.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

    /* ======================================================================
       PHASE 3 — approved Catalog, Membership and Circulation refinements
       ====================================================================== */
    /* The inner transaction is nested under the script-wide transaction.
       Any failure is rethrown and the outer CATCH rolls back the entire build. */
    BEGIN TRY
        BEGIN TRANSACTION;

        /* Ensure this is the expected v0.4 schema and Phase 3 has not run. */
        IF OBJECT_ID(N'catalog.BookWorkAuthors', N'U') IS NULL
           OR OBJECT_ID(N'catalog.BookEditions', N'U') IS NULL
           OR OBJECT_ID(N'catalog.Categories', N'U') IS NULL
           OR OBJECT_ID(N'circulation.BookCopies', N'U') IS NULL
           OR OBJECT_ID(N'membership.CustomerMemberships', N'U') IS NULL
           OR OBJECT_ID(N'circulation.BorrowingRules', N'U') IS NULL
           OR OBJECT_ID(N'circulation.Loans', N'U') IS NULL
           OR OBJECT_ID(N'circulation.BookReservations', N'U') IS NULL
            THROW 51600, 'Phase 3 precondition failed: one or more required v0.4 tables are missing.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM sys.default_constraints dc
            JOIN sys.tables t ON t.object_id = dc.parent_object_id
            JOIN sys.schemas s ON s.schema_id = t.schema_id
            JOIN sys.columns c ON c.object_id = t.object_id AND c.column_id = dc.parent_column_id
            WHERE s.name = N'catalog'
              AND t.name = N'BookWorkAuthors'
              AND c.name = N'AuthorOrder'
              AND dc.name = N'DF_BookWorkAuthors_Order'
        )
            THROW 51601, 'Phase 3 precondition failed: expected BookWorkAuthors AuthorOrder default constraint is missing.', 1;

        IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name IN (
            N'CK_BookWorkAuthors_AuthorOrder',
            N'CK_BookEditions_ISBN13_Format',
            N'CK_Categories_NoDirectSelfParent',
            N'CK_BookCopies_AcquisitionCost_NonNegative',
            N'CK_BookReservations_QueuePosition_Positive',
            N'CK_BookReservations_ExpiryAfterRequest'))
            THROW 51602, 'Phase 3 precondition failed: one or more Phase 3 CHECK constraints already exist.', 1;

        IF EXISTS (
            SELECT 1 FROM sys.indexes
            WHERE (object_id = OBJECT_ID(N'circulation.BorrowingRules')
                   AND name IN (N'UX_BorrowingRules_OneActiveRulePerPlan', N'UX_BorrowingRules_OneActiveDefaultRulePerTenant'))
        )
            THROW 51603, 'Phase 3 precondition failed: one or more BorrowingRules indexes already exist.', 1;

        IF EXISTS (
            SELECT 1 FROM sys.key_constraints
            WHERE parent_object_id = OBJECT_ID(N'catalog.BookWorkAuthors')
              AND name = N'UQ_BookWorkAuthors_Work_Order'
        )
            THROW 51614, 'Phase 3 precondition failed: author-order unique constraint already exists.', 1;

        /* Preflight data checks: do not silently repair existing information. */
        IF EXISTS (
            SELECT 1 FROM catalog.BookWorkAuthors
            GROUP BY BookWorkId, AuthorOrder
            HAVING COUNT_BIG(*) > 1
        )
            THROW 51604, 'Phase 3 blocked: duplicate AuthorOrder values exist within a BookWork.', 1;

        IF EXISTS (SELECT 1 FROM catalog.BookWorkAuthors WHERE AuthorOrder <= 0)
            THROW 51605, 'Phase 3 blocked: AuthorOrder contains zero or negative values.', 1;

        IF EXISTS (
            SELECT 1 FROM catalog.BookEditions
            WHERE ISBN13 IS NOT NULL
              AND (LEN(RTRIM(ISBN13)) <> 13 OR RTRIM(ISBN13) LIKE '%[^0-9]%')
        )
            THROW 51606, 'Phase 3 blocked: one or more existing ISBN13 values are not exactly 13 digits.', 1;

        IF EXISTS (SELECT 1 FROM catalog.Categories WHERE ParentCategoryId = CategoryId)
            THROW 51607, 'Phase 3 blocked: one or more categories are their own direct parent.', 1;

        IF EXISTS (SELECT 1 FROM circulation.BookCopies WHERE AcquisitionCost < 0)
            THROW 51608, 'Phase 3 blocked: negative BookCopies AcquisitionCost values exist.', 1;

        IF EXISTS (SELECT 1 FROM circulation.BookReservations WHERE QueuePosition <= 0)
            THROW 51609, 'Phase 3 blocked: QueuePosition contains zero or negative values.', 1;

        IF EXISTS (
            SELECT 1 FROM circulation.BookReservations
            WHERE ExpiresAtUtc IS NOT NULL AND ExpiresAtUtc <= RequestedAtUtc
        )
            THROW 51610, 'Phase 3 blocked: reservation expiry is not later than request time.', 1;

        IF EXISTS (
            SELECT 1 FROM circulation.BorrowingRules
            WHERE IsActive = 1 AND MembershipPlanId IS NOT NULL
            GROUP BY TenantId, MembershipPlanId
            HAVING COUNT_BIG(*) > 1
        )
            THROW 51611, 'Phase 3 blocked: multiple active BorrowingRules exist for the same tenant and membership plan.', 1;

        IF EXISTS (
            SELECT 1 FROM circulation.BorrowingRules
            WHERE IsActive = 1 AND MembershipPlanId IS NULL
            GROUP BY TenantId
            HAVING COUNT_BIG(*) > 1
        )
            THROW 51612, 'Phase 3 blocked: multiple active default BorrowingRules exist for the same tenant.', 1;

        /* P3-CAT-001: explicit positive and unique author order. */
        ALTER TABLE catalog.BookWorkAuthors
            DROP CONSTRAINT DF_BookWorkAuthors_Order;

        ALTER TABLE catalog.BookWorkAuthors WITH CHECK
            ADD CONSTRAINT CK_BookWorkAuthors_AuthorOrder
            CHECK (AuthorOrder > 0);

        ALTER TABLE catalog.BookWorkAuthors
            ADD CONSTRAINT UQ_BookWorkAuthors_Work_Order
            UNIQUE (BookWorkId, AuthorOrder);

        /* P3-CAT-002: ISBN-13 must contain exactly 13 numeric digits.
           ISBN-13 checksum is validated in the Application layer. */
        ALTER TABLE catalog.BookEditions WITH CHECK
            ADD CONSTRAINT CK_BookEditions_ISBN13_Format
            CHECK (
                ISBN13 IS NULL
                OR (LEN(RTRIM(ISBN13)) = 13 AND RTRIM(ISBN13) NOT LIKE '%[^0-9]%')
            );

        /* P3-CAT-003: disallow only direct self-parenting in SQL.
           Longer hierarchy cycles are validated by the category service. */
        ALTER TABLE catalog.Categories WITH CHECK
            ADD CONSTRAINT CK_Categories_NoDirectSelfParent
            CHECK (ParentCategoryId IS NULL OR ParentCategoryId <> CategoryId);

        /* P3-CIRC-001: acquisition cost can be unknown (NULL), but not negative. */
        ALTER TABLE circulation.BookCopies WITH CHECK
            ADD CONSTRAINT CK_BookCopies_AcquisitionCost_NonNegative
            CHECK (AcquisitionCost IS NULL OR AcquisitionCost >= 0);

        /* P3-CIRC-002: queue position is NULL or a positive one-based position. */
        ALTER TABLE circulation.BookReservations WITH CHECK
            ADD CONSTRAINT CK_BookReservations_QueuePosition_Positive
            CHECK (QueuePosition IS NULL OR QueuePosition > 0);

        /* P3-CIRC-003: expiry must be later than request time when supplied. */
        ALTER TABLE circulation.BookReservations WITH CHECK
            ADD CONSTRAINT CK_BookReservations_ExpiryAfterRequest
            CHECK (ExpiresAtUtc IS NULL OR ExpiresAtUtc > RequestedAtUtc);

        /* P3-CIRC-004: one active plan-specific rule per tenant/plan. */
        CREATE UNIQUE INDEX UX_BorrowingRules_OneActiveRulePerPlan
            ON circulation.BorrowingRules(TenantId, MembershipPlanId)
            WHERE IsActive = 1 AND MembershipPlanId IS NOT NULL;

        /* One active default rule per tenant (MembershipPlanId IS NULL). */
        CREATE UNIQUE INDEX UX_BorrowingRules_OneActiveDefaultRulePerTenant
            ON circulation.BorrowingRules(TenantId)
            WHERE IsActive = 1 AND MembershipPlanId IS NULL;

        /* Verify every proposed Phase 3 object before commit. */
        IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'catalog.BookWorkAuthors') AND name = N'CK_BookWorkAuthors_AuthorOrder' AND is_disabled = 0 AND is_not_trusted = 0)
           OR NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id = OBJECT_ID(N'catalog.BookWorkAuthors') AND name = N'UQ_BookWorkAuthors_Work_Order' AND type = N'UQ')
           OR NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'catalog.BookEditions') AND name = N'CK_BookEditions_ISBN13_Format' AND is_disabled = 0 AND is_not_trusted = 0)
           OR NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'catalog.Categories') AND name = N'CK_Categories_NoDirectSelfParent' AND is_disabled = 0 AND is_not_trusted = 0)
           OR NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'circulation.BookCopies') AND name = N'CK_BookCopies_AcquisitionCost_NonNegative' AND is_disabled = 0 AND is_not_trusted = 0)
           OR NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'circulation.BookReservations') AND name = N'CK_BookReservations_QueuePosition_Positive' AND is_disabled = 0 AND is_not_trusted = 0)
           OR NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'circulation.BookReservations') AND name = N'CK_BookReservations_ExpiryAfterRequest' AND is_disabled = 0 AND is_not_trusted = 0)
           OR NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'circulation.BorrowingRules') AND name = N'UX_BorrowingRules_OneActiveRulePerPlan' AND is_unique = 1 AND has_filter = 1 AND is_disabled = 0)
           OR NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'circulation.BorrowingRules') AND name = N'UX_BorrowingRules_OneActiveDefaultRulePerTenant' AND is_unique = 1 AND has_filter = 1 AND is_disabled = 0)
            THROW 51613, 'Phase 3 validation failed: one or more proposed constraints or indexes are missing or invalid.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;

    /* ======================================================================
       PHASE 4 — approved Inventory and Online Shop refinements
       ====================================================================== */
    BEGIN TRY
        BEGIN TRANSACTION;

        /* Verify the required Phase 0-3 schema is present. */
        IF OBJECT_ID(N'inventory.Products', N'U') IS NULL
           OR OBJECT_ID(N'inventory.StockMovements', N'U') IS NULL
           OR OBJECT_ID(N'inventory.StockBalances', N'U') IS NULL
           OR OBJECT_ID(N'shop.Storefronts', N'U') IS NULL
           OR OBJECT_ID(N'shop.ProductListings', N'U') IS NULL
           OR OBJECT_ID(N'shop.Carts', N'U') IS NULL
           OR OBJECT_ID(N'shop.CartItems', N'U') IS NULL
           OR OBJECT_ID(N'shop.Orders', N'U') IS NULL
           OR OBJECT_ID(N'shop.OrderItems', N'U') IS NULL
           OR OBJECT_ID(N'shop.OrderFulfillments', N'U') IS NULL
            THROW 51700, 'Phase 4 precondition failed: one or more required Inventory or Shop tables are missing.', 1;

        /* Guard against re-applying Phase 4 to a schema where it is already present. */
        IF COL_LENGTH(N'inventory.Products', N'BookEditionId') IS NOT NULL
           OR COL_LENGTH(N'shop.Carts', N'StorefrontId') IS NOT NULL
           OR COL_LENGTH(N'shop.Carts', N'CurrencyCode') IS NOT NULL
           OR COL_LENGTH(N'shop.CartItems', N'StorefrontId') IS NOT NULL
           OR COL_LENGTH(N'shop.CartItems', N'CurrencyCode') IS NOT NULL
           OR COL_LENGTH(N'shop.Orders', N'StorefrontId') IS NOT NULL
           OR COL_LENGTH(N'shop.OrderItems', N'StorefrontId') IS NOT NULL
           OR COL_LENGTH(N'shop.OrderItems', N'CurrencyCode') IS NOT NULL
            THROW 51701, 'Phase 4 precondition failed: one or more Phase 4 columns already exist.', 1;

        IF COL_LENGTH(N'shop.ProductListings', N'BookEditionId') IS NULL
           OR COL_LENGTH(N'shop.ProductListings', N'ProductId') IS NULL
            THROW 51702, 'Phase 4 precondition failed: ProductListings does not match the expected Phase 3 source design.', 1;

        IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name IN (
            N'UQ_Storefronts_Tenant_Name',
            N'UQ_ProductListings_Tenant_Storefront_Currency',
            N'UQ_Carts_Tenant_Storefront_Currency',
            N'UQ_CartItems_OneListingPerCart',
            N'UQ_Orders_Tenant_Storefront_Currency'))
           OR EXISTS (SELECT 1 FROM sys.check_constraints WHERE name IN (
            N'CK_Products_UnitOfMeasure_NotBlank',
            N'CK_StockMovements_ReferencePair',
            N'CK_Carts_ExpiryAfterCreation',
            N'CK_OrderFulfillments_CompletedAfterDispatch',
            N'CK_OrderItems_LineTotal'))
           OR EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Products_Tenant_BookEdition')
            THROW 51703, 'Phase 4 precondition failed: one or more Phase 4 constraints or indexes already exist.', 1;

        /* Protect against unexpected data if this block is tested outside a fresh deployment. */
        IF EXISTS (SELECT 1 FROM shop.ProductListings WHERE ProductId IS NULL)
            THROW 51704, 'Phase 4 blocked: ProductListings contains rows without an inventory ProductId. Resolve these before converting book listings to stock-managed Products.', 1;

        IF EXISTS (SELECT 1 FROM shop.Storefronts GROUP BY TenantId, Name HAVING COUNT_BIG(*) > 1)
            THROW 51705, 'Phase 4 blocked: duplicate Storefront names exist within a tenant.', 1;

        IF EXISTS (SELECT 1 FROM shop.CartItems GROUP BY TenantId, CartId, ProductListingId HAVING COUNT_BIG(*) > 1)
            THROW 51706, 'Phase 4 blocked: duplicate listing lines exist in a cart. Consolidate quantities before adding the unique constraint.', 1;

        /* P4-INV-003: saleable book editions use the existing warehouse stock ledger.
           Circulation BookCopies remain separate and are never linked for sale. */
    EXEC sys.sp_executesql N'ALTER TABLE inventory.Products ADD BookEditionId bigint NULL;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.Carts ADD StorefrontId bigint NOT NULL, CurrencyCode char(3) NOT NULL;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.CartItems ADD StorefrontId bigint NOT NULL, CurrencyCode char(3) NOT NULL;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.Orders ADD StorefrontId bigint NOT NULL;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderItems ADD StorefrontId bigint NOT NULL, CurrencyCode char(3) NOT NULL;';


        /* Replace ProductListings' direct BookEdition path with the inventory Product path.
           A tenant's sale SKU may identify a global BookEdition through Products.BookEditionId. */
    EXEC sys.sp_executesql N'ALTER TABLE shop.ProductListings DROP CONSTRAINT FK_ProductListings_Edition;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.ProductListings DROP CONSTRAINT CK_ProductListings_OneSource;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.ProductListings DROP CONSTRAINT FK_ProductListings_Product;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.ProductListings DROP COLUMN BookEditionId;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.ProductListings ALTER COLUMN ProductId bigint NOT NULL;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.ProductListings WITH CHECK ADD CONSTRAINT FK_ProductListings_Product FOREIGN KEY (TenantId, ProductId) REFERENCES inventory.Products(TenantId, ProductId);';


        /* P4-INV-003 continued: each tenant has at most one stock SKU per global edition. */
    EXEC sys.sp_executesql N'ALTER TABLE inventory.Products WITH CHECK ADD CONSTRAINT FK_Products_BookEdition FOREIGN KEY (BookEditionId) REFERENCES catalog.BookEditions(BookEditionId);';

    EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_Products_Tenant_BookEdition ON inventory.Products(TenantId, BookEditionId) WHERE BookEditionId IS NOT NULL;';


        /* P4-SHOP-010: storefront names are unique within a tenant. */
    EXEC sys.sp_executesql N'ALTER TABLE shop.Storefronts ADD CONSTRAINT UQ_Storefronts_Tenant_Name UNIQUE (TenantId, Name);';


        /* Candidate keys let SQL Server enforce the storefront and currency shared by
           carts/orders and each of their lines. Currency is captured on each line. */
    EXEC sys.sp_executesql N'ALTER TABLE shop.ProductListings ADD CONSTRAINT UQ_ProductListings_Tenant_Storefront_Currency UNIQUE (TenantId, StorefrontId, ProductListingId, CurrencyCode);';

    EXEC sys.sp_executesql N'ALTER TABLE shop.Carts ADD CONSTRAINT UQ_Carts_Tenant_Storefront_Currency UNIQUE (TenantId, StorefrontId, CartId, CurrencyCode);';

    EXEC sys.sp_executesql N'ALTER TABLE shop.Orders ADD CONSTRAINT UQ_Orders_Tenant_Storefront_Currency UNIQUE (TenantId, StorefrontId, OrderId, CurrencyCode);';


        /* One Cart belongs to exactly one Storefront. A storefront may list multiple currencies;
           the cart explicitly selects one currency, using the tenant default or customer choice. */
    EXEC sys.sp_executesql N'ALTER TABLE shop.Carts WITH CHECK ADD CONSTRAINT FK_Carts_StorefrontTenant FOREIGN KEY (TenantId, StorefrontId) REFERENCES shop.Storefronts(TenantId, StorefrontId);';

    EXEC sys.sp_executesql N'ALTER TABLE shop.CartItems DROP CONSTRAINT FK_CartItems_CartTenant;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.CartItems DROP CONSTRAINT FK_CartItems_ListingTenant;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.CartItems WITH CHECK ADD CONSTRAINT FK_CartItems_CartStorefrontCurrency FOREIGN KEY (TenantId, StorefrontId, CartId, CurrencyCode) REFERENCES shop.Carts(TenantId, StorefrontId, CartId, CurrencyCode);';

    EXEC sys.sp_executesql N'ALTER TABLE shop.CartItems WITH CHECK ADD CONSTRAINT FK_CartItems_ListingStorefrontCurrency FOREIGN KEY (TenantId, StorefrontId, ProductListingId, CurrencyCode) REFERENCES shop.ProductListings(TenantId, StorefrontId, ProductListingId, CurrencyCode);';

    EXEC sys.sp_executesql N'ALTER TABLE shop.CartItems ADD CONSTRAINT UQ_CartItems_OneListingPerCart UNIQUE (TenantId, CartId, ProductListingId);';


        /* Orders preserve the originating Storefront and one order currency. Each order line
           snapshots StorefrontId and CurrencyCode and must match the order. The existing
           tenant-aware ProductListing FK is retained, but historical lines do not FK against
           mutable listing currency/storefront fields. */
    EXEC sys.sp_executesql N'ALTER TABLE shop.Orders WITH CHECK ADD CONSTRAINT FK_Orders_StorefrontTenant FOREIGN KEY (TenantId, StorefrontId) REFERENCES shop.Storefronts(TenantId, StorefrontId);';

    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderItems DROP CONSTRAINT FK_OrderItems_OrderTenant;';

    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderItems WITH CHECK ADD CONSTRAINT FK_OrderItems_OrderStorefrontCurrency FOREIGN KEY (TenantId, StorefrontId, OrderId, CurrencyCode) REFERENCES shop.Orders(TenantId, StorefrontId, OrderId, CurrencyCode);';


        /* P4-INV-001: UnitOfMeasure must not be empty or spaces only. */
    EXEC sys.sp_executesql N'ALTER TABLE inventory.Products WITH CHECK ADD CONSTRAINT CK_Products_UnitOfMeasure_NotBlank CHECK (LEN(LTRIM(RTRIM(UnitOfMeasure))) > 0);';


        /* P4-INV-002: a polymorphic stock reference is either completely absent or complete. */
    EXEC sys.sp_executesql N'ALTER TABLE inventory.StockMovements WITH CHECK ADD CONSTRAINT CK_StockMovements_ReferencePair CHECK ((ReferenceType IS NULL AND ReferenceId IS NULL) OR (ReferenceType IS NOT NULL AND LEN(LTRIM(RTRIM(ReferenceType))) > 0 AND ReferenceId IS NOT NULL AND LEN(LTRIM(RTRIM(ReferenceId))) > 0));';


        /* P4-SHOP-001: an optional cart expiry must be later than creation. */
    EXEC sys.sp_executesql N'ALTER TABLE shop.Carts WITH CHECK ADD CONSTRAINT CK_Carts_ExpiryAfterCreation CHECK (ExpiresAtUtc IS NULL OR ExpiresAtUtc > CreatedAtUtc);';


        /* P4-SHOP-002: completion cannot predate dispatch. Pickup may have no dispatch time. */
    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderFulfillments WITH CHECK ADD CONSTRAINT CK_OrderFulfillments_CompletedAfterDispatch CHECK (CompletedAtUtc IS NULL OR DispatchedAtUtc IS NULL OR CompletedAtUtc >= DispatchedAtUtc);';


        /* P4-SHOP-006: before order-level discount/shipping/tax treatment, each line total
           equals quantity multiplied by the unit-price snapshot. Tax remains included in
           listing prices for this v0.4 baseline; no TaxTotal column is introduced. */
    EXEC sys.sp_executesql N'ALTER TABLE shop.OrderItems WITH CHECK ADD CONSTRAINT CK_OrderItems_LineTotal CHECK (LineTotal = CONVERT(decimal(19,4), Quantity * UnitPrice));';


        /* Verify all Phase 4 columns and constraints before committing this phase. */
        IF COL_LENGTH(N'inventory.Products', N'BookEditionId') IS NULL
           OR COL_LENGTH(N'shop.Carts', N'StorefrontId') IS NULL
           OR COL_LENGTH(N'shop.Carts', N'CurrencyCode') IS NULL
           OR COL_LENGTH(N'shop.CartItems', N'StorefrontId') IS NULL
           OR COL_LENGTH(N'shop.CartItems', N'CurrencyCode') IS NULL
           OR COL_LENGTH(N'shop.Orders', N'StorefrontId') IS NULL
           OR COL_LENGTH(N'shop.OrderItems', N'StorefrontId') IS NULL
           OR COL_LENGTH(N'shop.OrderItems', N'CurrencyCode') IS NULL
           OR COL_LENGTH(N'shop.ProductListings', N'BookEditionId') IS NOT NULL
            THROW 51707, 'Phase 4 validation failed: one or more Phase 4 columns have an unexpected state.', 1;

        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'FK_ProductListings_Product')
           OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.OrderItems') AND name=N'FK_OrderItems_ListingTenant')
           OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'inventory.Products') AND name=N'FK_Products_BookEdition')
           OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.Carts') AND name=N'FK_Carts_StorefrontTenant')
           OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.CartItems') AND name=N'FK_CartItems_CartStorefrontCurrency')
           OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.CartItems') AND name=N'FK_CartItems_ListingStorefrontCurrency')
           OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.Orders') AND name=N'FK_Orders_StorefrontTenant')
           OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.OrderItems') AND name=N'FK_OrderItems_OrderStorefrontCurrency')
            THROW 51708, 'Phase 4 validation failed: one or more Phase 4 foreign keys are missing.', 1;

        IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'shop.Storefronts') AND name=N'UQ_Storefronts_Tenant_Name' AND type=N'UQ')
           OR NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'UQ_ProductListings_Tenant_Storefront_Currency' AND type=N'UQ')
           OR NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'shop.Carts') AND name=N'UQ_Carts_Tenant_Storefront_Currency' AND type=N'UQ')
           OR NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'shop.Orders') AND name=N'UQ_Orders_Tenant_Storefront_Currency' AND type=N'UQ')
           OR NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'shop.CartItems') AND name=N'UQ_CartItems_OneListingPerCart' AND type=N'UQ')
           OR NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'inventory.Products') AND name=N'UX_Products_Tenant_BookEdition' AND is_unique=1 AND has_filter=1 AND is_disabled=0)
            THROW 51709, 'Phase 4 validation failed: one or more Phase 4 unique keys or indexes are missing.', 1;

        IF (SELECT COUNT(*) FROM sys.check_constraints WHERE name IN (
            N'CK_Products_UnitOfMeasure_NotBlank',
            N'CK_StockMovements_ReferencePair',
            N'CK_Carts_ExpiryAfterCreation',
            N'CK_OrderFulfillments_CompletedAfterDispatch',
            N'CK_OrderItems_LineTotal') AND is_disabled=0 AND is_not_trusted=0) <> 5
            THROW 51710, 'Phase 4 validation failed: one or more Phase 4 CHECK constraints are missing, disabled, or untrusted.', 1;

        IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'FK_ProductListings_Edition')
           OR EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'CK_ProductListings_OneSource')
            THROW 51711, 'Phase 4 validation failed: obsolete direct BookEdition listing relationship remains.', 1;

        IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'ProductId' AND is_nullable=1)
            THROW 51712, 'Phase 4 validation failed: ProductListings.ProductId must be NOT NULL.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;


    /* Verify the expected application schemas. */
    IF (SELECT COUNT(*) FROM sys.schemas WHERE name IN (
        N'platform', N'organization', N'identity', N'security', N'staff',
        N'crm', N'messaging', N'catalog', N'circulation', N'membership',
        N'inventory', N'shop', N'finance', N'facilities', N'devices',
        N'notifications', N'files', N'audit')) <> 18
        THROW 51519, 'v0.4 final validation failed: expected 18 application schemas.', 1;

    IF (SELECT COUNT(*) FROM sys.key_constraints kc
        JOIN sys.tables t ON t.object_id=kc.parent_object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit') AND kc.type=N'PK') <> 67
        THROW 51518, 'v0.4 final validation failed: expected 67 primary keys.', 1;

    IF (SELECT COUNT(*) FROM sys.columns c
        JOIN sys.tables t ON t.object_id=c.object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')
          AND c.system_type_id=189) <> 7
        THROW 51517, 'v0.4 final validation failed: expected 7 rowversion columns.', 1;

    IF (SELECT COUNT(*) FROM sys.indexes i
        JOIN sys.tables t ON t.object_id=i.object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')
          AND i.index_id>0 AND i.is_primary_key=0 AND i.is_unique_constraint=0
          AND i.is_hypothetical=0) <> 19
        THROW 51516, 'v0.4 final validation failed: expected 19 explicit standalone indexes.', 1;

    /* ======================================================================
       PHASE 5 — approved Finance and Payroll integrity refinements
       ====================================================================== */

    /* Currency-aware alternate keys for invoice/payment/refund relationships. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.Invoices
        ADD CONSTRAINT UQ_Invoices_Tenant_Id_Currency
        UNIQUE (TenantId, InvoiceId, CurrencyCode);';

    EXEC sys.sp_executesql N'ALTER TABLE finance.Payments
        ADD CONSTRAINT UQ_Payments_Tenant_Id_Currency
        UNIQUE (TenantId, PaymentId, CurrencyCode);';

    /* A payment linked to an invoice must use that invoice currency.
       InvoiceId is nullable, so standalone payments remain supported. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.Payments
        DROP CONSTRAINT FK_Payments_Invoice;';

    EXEC sys.sp_executesql N'ALTER TABLE finance.Payments WITH CHECK
        ADD CONSTRAINT FK_Payments_InvoiceCurrency
        FOREIGN KEY (TenantId, InvoiceId, CurrencyCode)
        REFERENCES finance.Invoices(TenantId, InvoiceId, CurrencyCode);';

    /* A refund must use the exact currency of the original payment. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.Refunds
        DROP CONSTRAINT FK_Refunds_PaymentTenant;';

    EXEC sys.sp_executesql N'ALTER TABLE finance.Refunds WITH CHECK
        ADD CONSTRAINT FK_Refunds_PaymentCurrency
        FOREIGN KEY (TenantId, PaymentId, CurrencyCode)
        REFERENCES finance.Payments(TenantId, PaymentId, CurrencyCode);';

    /* Payment provider idempotency: unique within tenant/provider namespace. */
    EXEC sys.sp_executesql N'CREATE UNIQUE INDEX UX_Payments_ProviderTransaction
        ON finance.Payments(TenantId, ProviderCode, ProviderTransactionId)
        WHERE ProviderCode IS NOT NULL AND ProviderTransactionId IS NOT NULL;';

    /* P5-001: an optional invoice due date cannot predate invoice issue. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.Invoices WITH CHECK
        ADD CONSTRAINT CK_Invoices_DueAfterIssue
        CHECK (DueAtUtc IS NULL OR DueAtUtc >= IssuedAtUtc);';

    /* P5-002: generic source module and source reference are paired. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.Invoices WITH CHECK
        ADD CONSTRAINT CK_Invoices_SourcePair
        CHECK ((SourceModule IS NULL AND SourceReference IS NULL)
            OR (SourceModule IS NOT NULL AND SourceReference IS NOT NULL));';

    /* P5-009: approved invoice arithmetic: post-discount, pre-tax subtotal plus tax. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.Invoices WITH CHECK
        ADD CONSTRAINT CK_Invoices_Total_Reconciles
        CHECK (TotalAmount = Subtotal + TaxTotal);';

    /* P5-003: payment attempt numbers start at one. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.PaymentAttempts WITH CHECK
        ADD CONSTRAINT CK_PaymentAttempts_Number_Positive
        CHECK (AttemptNumber > 0);';

    /* P5-004: gateway response cannot predate its request. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.PaymentAttempts WITH CHECK
        ADD CONSTRAINT CK_PaymentAttempts_ResponseAfterRequest
        CHECK (RespondedAtUtc IS NULL OR RespondedAtUtc >= RequestedAtUtc);';

    /* P5-005: refund processing cannot predate refund request. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.Refunds WITH CHECK
        ADD CONSTRAINT CK_Refunds_ProcessedAfterRequest
        CHECK (ProcessedAtUtc IS NULL OR ProcessedAtUtc >= RequestedAtUtc);';

    /* P5-010: approved payslip formula; GrossPay includes all earnings. */
    EXEC sys.sp_executesql N'ALTER TABLE finance.Payslips WITH CHECK
        ADD CONSTRAINT CK_Payslips_NetPay_Reconciles
        CHECK (Deductions <= GrossPay AND NetPay = GrossPay - Deductions);';

    /* Phase 5 pre-commit validation. */
    IF NOT EXISTS (SELECT 1 FROM sys.key_constraints
                   WHERE parent_object_id=OBJECT_ID(N'finance.Invoices')
                     AND name=N'UQ_Invoices_Tenant_Id_Currency' AND type=N'UQ')
       OR NOT EXISTS (SELECT 1 FROM sys.key_constraints
                      WHERE parent_object_id=OBJECT_ID(N'finance.Payments')
                        AND name=N'UQ_Payments_Tenant_Id_Currency' AND type=N'UQ')
        THROW 51901, 'Phase 5 validation failed: currency candidate keys are missing.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                   WHERE parent_object_id=OBJECT_ID(N'finance.Payments')
                     AND name=N'FK_Payments_InvoiceCurrency'
                     AND is_disabled=0 AND is_not_trusted=0)
       OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                      WHERE parent_object_id=OBJECT_ID(N'finance.Refunds')
                        AND name=N'FK_Refunds_PaymentCurrency'
                        AND is_disabled=0 AND is_not_trusted=0)
       OR EXISTS (SELECT 1 FROM sys.foreign_keys
                  WHERE (parent_object_id=OBJECT_ID(N'finance.Payments') AND name=N'FK_Payments_Invoice')
                     OR (parent_object_id=OBJECT_ID(N'finance.Refunds') AND name=N'FK_Refunds_PaymentTenant'))
        THROW 51902, 'Phase 5 validation failed: currency-aware payment/refund foreign keys are missing or old keys remain.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
                   WHERE object_id=OBJECT_ID(N'finance.Payments')
                     AND name=N'UX_Payments_ProviderTransaction'
                     AND is_unique=1 AND has_filter=1 AND is_disabled=0)
        THROW 51903, 'Phase 5 validation failed: provider idempotency index is missing.', 1;

    IF (SELECT COUNT(*) FROM sys.check_constraints
        WHERE name IN (
            N'CK_Invoices_DueAfterIssue',
            N'CK_Invoices_SourcePair',
            N'CK_Invoices_Total_Reconciles',
            N'CK_PaymentAttempts_Number_Positive',
            N'CK_PaymentAttempts_ResponseAfterRequest',
            N'CK_Refunds_ProcessedAfterRequest',
            N'CK_Payslips_NetPay_Reconciles')
          AND is_disabled=0 AND is_not_trusted=0) <> 7
        THROW 51904, 'Phase 5 validation failed: one or more Phase 5 CHECK constraints are missing, disabled, or untrusted.', 1;

    /* Final metadata gate: do not report success unless the full v0.4 Phases 0–5 schema exists. */
    IF (SELECT COUNT(*) FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')) <> 67
        THROW 51520, 'v0.4 final validation failed: expected 67 application tables.', 1;

    IF (SELECT COUNT(*) FROM sys.foreign_keys fk JOIN sys.tables t ON t.object_id=fk.parent_object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')) <> 116
        THROW 51521, 'v0.4 final validation failed: expected 116 foreign keys.', 1;

    IF (SELECT COUNT(*) FROM sys.key_constraints kc JOIN sys.tables t ON t.object_id=kc.parent_object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit') AND kc.type=N'UQ') <> 60
        THROW 51522, 'v0.4 final validation failed: expected 60 unique constraints.', 1;

    IF (SELECT COUNT(*) FROM sys.check_constraints cc JOIN sys.tables t ON t.object_id=cc.parent_object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'staff', N'crm', N'security',
            N'messaging', N'catalog', N'circulation', N'membership', N'inventory',
            N'shop', N'finance', N'facilities', N'devices', N'notifications', N'files', N'audit')) <> 55
        THROW 51523, 'v0.4 final validation failed: expected 55 CHECK constraints.', 1;

    IF EXISTS (SELECT 1 FROM sys.foreign_keys fk
               JOIN sys.tables t ON t.object_id=fk.parent_object_id
               JOIN sys.schemas s ON s.schema_id=t.schema_id
               WHERE s.name IN (
                   N'platform', N'organization', N'identity', N'security', N'staff',
                   N'crm', N'messaging', N'catalog', N'circulation', N'membership',
                   N'inventory', N'shop', N'finance', N'facilities', N'devices',
                   N'notifications', N'files', N'audit')
                 AND (fk.is_disabled=1 OR fk.is_not_trusted=1))
        THROW 51515, 'v0.4 final validation failed: an application foreign key is disabled or untrusted.', 1;

    IF EXISTS (SELECT 1 FROM sys.check_constraints cc
               JOIN sys.tables t ON t.object_id=cc.parent_object_id
               JOIN sys.schemas s ON s.schema_id=t.schema_id
               WHERE s.name IN (
                   N'platform', N'organization', N'identity', N'security', N'staff',
                   N'crm', N'messaging', N'catalog', N'circulation', N'membership',
                   N'inventory', N'shop', N'finance', N'facilities', N'devices',
                   N'notifications', N'files', N'audit')
                 AND (cc.is_disabled=1 OR cc.is_not_trusted=1))
        THROW 51514, 'v0.4 final validation failed: an application CHECK constraint is disabled or untrusted.', 1;

    IF COL_LENGTH(N'crm.CustomerProfiles', N'NationalIN') IS NULL
       OR COL_LENGTH(N'crm.CustomerProfiles', N'Gender') IS NULL
       OR COL_LENGTH(N'crm.CustomerProfiles', N'Notes') IS NULL
        THROW 51524, 'v0.4 final validation failed: expected CRM NationalIN, Gender and Notes columns.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
                   WHERE parent_object_id=OBJECT_ID(N'catalog.BookWorkAuthors')
                     AND name=N'CK_BookWorkAuthors_AuthorOrder'
                     AND is_disabled=0 AND is_not_trusted=0)
       OR NOT EXISTS (SELECT 1 FROM sys.key_constraints
                      WHERE parent_object_id=OBJECT_ID(N'catalog.BookWorkAuthors')
                        AND name=N'UQ_BookWorkAuthors_Work_Order' AND type=N'UQ')
       OR NOT EXISTS (SELECT 1 FROM sys.check_constraints
                      WHERE parent_object_id=OBJECT_ID(N'catalog.BookEditions')
                        AND name=N'CK_BookEditions_ISBN13_Format'
                        AND is_disabled=0 AND is_not_trusted=0)
       OR NOT EXISTS (SELECT 1 FROM sys.check_constraints
                      WHERE parent_object_id=OBJECT_ID(N'catalog.Categories')
                        AND name=N'CK_Categories_NoDirectSelfParent'
                        AND is_disabled=0 AND is_not_trusted=0)
       OR NOT EXISTS (SELECT 1 FROM sys.check_constraints
                      WHERE parent_object_id=OBJECT_ID(N'circulation.BookCopies')
                        AND name=N'CK_BookCopies_AcquisitionCost_NonNegative'
                        AND is_disabled=0 AND is_not_trusted=0)
       OR NOT EXISTS (SELECT 1 FROM sys.check_constraints
                      WHERE parent_object_id=OBJECT_ID(N'circulation.BookReservations')
                        AND name=N'CK_BookReservations_QueuePosition_Positive'
                        AND is_disabled=0 AND is_not_trusted=0)
       OR NOT EXISTS (SELECT 1 FROM sys.check_constraints
                      WHERE parent_object_id=OBJECT_ID(N'circulation.BookReservations')
                        AND name=N'CK_BookReservations_ExpiryAfterRequest'
                        AND is_disabled=0 AND is_not_trusted=0)
       OR EXISTS (SELECT 1 FROM sys.default_constraints dc
                  JOIN sys.columns c ON c.default_object_id=dc.object_id
                  WHERE dc.parent_object_id=OBJECT_ID(N'catalog.BookWorkAuthors')
                    AND c.name=N'AuthorOrder')
       OR NOT EXISTS (SELECT 1 FROM sys.indexes
                      WHERE object_id=OBJECT_ID(N'circulation.BorrowingRules')
                        AND name=N'UX_BorrowingRules_OneActiveRulePerPlan'
                        AND is_unique=1 AND has_filter=1 AND is_disabled=0)
       OR NOT EXISTS (SELECT 1 FROM sys.indexes
                      WHERE object_id=OBJECT_ID(N'circulation.BorrowingRules')
                        AND name=N'UX_BorrowingRules_OneActiveDefaultRulePerTenant'
                        AND is_unique=1 AND has_filter=1 AND is_disabled=0)
        THROW 51525, 'v0.4 final validation failed: one or more Phase 3 constraints or indexes are missing, disabled, or invalid.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'inventory.Products') AND name=N'BookEditionId' AND system_type_id=127 AND max_length=8 AND is_nullable=1)
       OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.Carts') AND name=N'StorefrontId' AND system_type_id=127 AND max_length=8 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.Carts') AND name=N'CurrencyCode' AND system_type_id=175 AND max_length=3 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.CartItems') AND name=N'StorefrontId' AND system_type_id=127 AND max_length=8 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.CartItems') AND name=N'CurrencyCode' AND system_type_id=175 AND max_length=3 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.Orders') AND name=N'StorefrontId' AND system_type_id=127 AND max_length=8 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.OrderItems') AND name=N'StorefrontId' AND system_type_id=127 AND max_length=8 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.OrderItems') AND name=N'CurrencyCode' AND system_type_id=175 AND max_length=3 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'ProductId' AND system_type_id=127 AND max_length=8 AND is_nullable=0)
        THROW 51513, 'v0.4 final validation failed: one or more Phase 4 column types/nullability definitions are incorrect.', 1;

    /* Phase 4 final-state checks. */
    IF COL_LENGTH(N'inventory.Products', N'BookEditionId') IS NULL
       OR COL_LENGTH(N'shop.Carts', N'StorefrontId') IS NULL
       OR COL_LENGTH(N'shop.Carts', N'CurrencyCode') IS NULL
       OR COL_LENGTH(N'shop.CartItems', N'StorefrontId') IS NULL
       OR COL_LENGTH(N'shop.CartItems', N'CurrencyCode') IS NULL
       OR COL_LENGTH(N'shop.Orders', N'StorefrontId') IS NULL
       OR COL_LENGTH(N'shop.OrderItems', N'StorefrontId') IS NULL
       OR COL_LENGTH(N'shop.OrderItems', N'CurrencyCode') IS NULL
       OR COL_LENGTH(N'shop.ProductListings', N'BookEditionId') IS NOT NULL
        THROW 51526, 'v0.4 final validation failed: Phase 4 column state is incorrect.', 1;

    IF (SELECT COUNT(*) FROM sys.foreign_keys fk
        JOIN sys.tables t ON t.object_id=fk.parent_object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE (s.name=N'inventory' AND t.name=N'Products' AND fk.name=N'FK_Products_BookEdition')
           OR (s.name=N'shop' AND t.name=N'Carts' AND fk.name IN (N'FK_Carts_StorefrontTenant'))
           OR (s.name=N'shop' AND t.name=N'CartItems' AND fk.name IN (N'FK_CartItems_CartStorefrontCurrency',N'FK_CartItems_ListingStorefrontCurrency'))
           OR (s.name=N'shop' AND t.name=N'Orders' AND fk.name=N'FK_Orders_StorefrontTenant')
           OR (s.name=N'shop' AND t.name=N'OrderItems' AND fk.name IN (N'FK_OrderItems_OrderStorefrontCurrency',N'FK_OrderItems_ListingTenant'))
           OR (s.name=N'shop' AND t.name=N'ProductListings' AND fk.name=N'FK_ProductListings_Product')) <> 8
        THROW 51527, 'v0.4 final validation failed: expected all seven Phase 4 foreign keys and the preserved tenant-safe order-line listing FK.', 1;

    IF (SELECT COUNT(*) FROM sys.key_constraints WHERE name IN (
        N'UQ_Storefronts_Tenant_Name', N'UQ_ProductListings_Tenant_Storefront_Currency',
        N'UQ_Carts_Tenant_Storefront_Currency', N'UQ_Orders_Tenant_Storefront_Currency',
        N'UQ_CartItems_OneListingPerCart') AND type=N'UQ') <> 5
        THROW 51528, 'v0.4 final validation failed: expected all five Phase 4 unique constraints.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'inventory.Products')
                   AND name=N'UX_Products_Tenant_BookEdition' AND is_unique=1
                   AND has_filter=1 AND is_disabled=0)
        THROW 51529, 'v0.4 final validation failed: Product-to-BookEdition filtered unique index is missing.', 1;

    IF (SELECT COUNT(*) FROM sys.check_constraints WHERE name IN (
        N'CK_Products_UnitOfMeasure_NotBlank', N'CK_StockMovements_ReferencePair',
        N'CK_Carts_ExpiryAfterCreation', N'CK_OrderFulfillments_CompletedAfterDispatch',
        N'CK_OrderItems_LineTotal') AND is_disabled=0 AND is_not_trusted=0) <> 5
        THROW 51530, 'v0.4 final validation failed: expected all five trusted Phase 4 CHECK constraints.', 1;

    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'FK_ProductListings_Edition')
       OR EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'CK_ProductListings_OneSource')
       OR EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'BookEditionId')
       OR EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'shop.ProductListings') AND name=N'ProductId' AND is_nullable=1)
        THROW 51531, 'v0.4 final validation failed: obsolete ProductListings direct book source remains or ProductId is nullable.', 1;


    /* Final standalone-index count after Phase 5 (Phase 4's earlier 19-index gate remains unchanged). */
    IF (SELECT COUNT(*) FROM sys.indexes i
        JOIN sys.tables t ON t.object_id=i.object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')
          AND i.index_id>0 AND i.is_primary_key=0 AND i.is_unique_constraint=0
          AND i.is_hypothetical=0) <> 20
        THROW 51909, 'v0.4 final validation failed: expected 20 explicit standalone indexes after Phase 5.', 1;

    /* Phase 5 final-state checks: Finance and Payroll. */
    IF NOT EXISTS (SELECT 1 FROM sys.columns
                   WHERE object_id=OBJECT_ID(N'finance.Invoices')
                     AND name=N'CurrencyCode' AND system_type_id=175
                     AND max_length=3 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns
                      WHERE object_id=OBJECT_ID(N'finance.Payments')
                        AND name=N'CurrencyCode' AND system_type_id=175
                        AND max_length=3 AND is_nullable=0)
       OR NOT EXISTS (SELECT 1 FROM sys.columns
                      WHERE object_id=OBJECT_ID(N'finance.Refunds')
                        AND name=N'CurrencyCode' AND system_type_id=175
                        AND max_length=3 AND is_nullable=0)
        THROW 51910, 'Phase 5 final validation failed: Finance CurrencyCode fields must be NOT NULL char(3).', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.key_constraints
                   WHERE parent_object_id=OBJECT_ID(N'finance.Invoices')
                     AND name=N'UQ_Invoices_Tenant_Id_Currency' AND type=N'UQ')
       OR NOT EXISTS (SELECT 1 FROM sys.key_constraints
                      WHERE parent_object_id=OBJECT_ID(N'finance.Payments')
                        AND name=N'UQ_Payments_Tenant_Id_Currency' AND type=N'UQ')
        THROW 51911, 'Phase 5 final validation failed: currency alternate keys are missing.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                   WHERE parent_object_id=OBJECT_ID(N'finance.Payments')
                     AND name=N'FK_Payments_InvoiceCurrency'
                     AND referenced_object_id=OBJECT_ID(N'finance.Invoices')
                     AND is_disabled=0 AND is_not_trusted=0)
       OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                      WHERE parent_object_id=OBJECT_ID(N'finance.Refunds')
                        AND name=N'FK_Refunds_PaymentCurrency'
                        AND referenced_object_id=OBJECT_ID(N'finance.Payments')
                        AND is_disabled=0 AND is_not_trusted=0)
       OR EXISTS (SELECT 1 FROM sys.foreign_keys
                  WHERE (parent_object_id=OBJECT_ID(N'finance.Payments') AND name=N'FK_Payments_Invoice')
                     OR (parent_object_id=OBJECT_ID(N'finance.Refunds') AND name=N'FK_Refunds_PaymentTenant'))
        THROW 51912, 'Phase 5 final validation failed: expected currency-aware FKs are missing or old FKs remain.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
                   WHERE object_id=OBJECT_ID(N'finance.Payments')
                     AND name=N'UX_Payments_ProviderTransaction'
                     AND is_unique=1 AND has_filter=1 AND is_disabled=0
                     AND filter_definition LIKE N'%ProviderCode%IS NOT NULL%'
                     AND filter_definition LIKE N'%ProviderTransactionId%IS NOT NULL%')
        THROW 51913, 'Phase 5 final validation failed: provider transaction unique index is missing or has the wrong filter.', 1;

    IF (SELECT COUNT(*) FROM sys.check_constraints
        WHERE name IN (
            N'CK_Invoices_DueAfterIssue',
            N'CK_Invoices_SourcePair',
            N'CK_Invoices_Total_Reconciles',
            N'CK_PaymentAttempts_Number_Positive',
            N'CK_PaymentAttempts_ResponseAfterRequest',
            N'CK_Refunds_ProcessedAfterRequest',
            N'CK_Payslips_NetPay_Reconciles')
          AND is_disabled=0 AND is_not_trusted=0) <> 7
        THROW 51914, 'Phase 5 final validation failed: expected all seven trusted Phase 5 CHECK constraints.', 1;

    IF EXISTS (SELECT 1 FROM sys.foreign_keys
               WHERE (parent_object_id=OBJECT_ID(N'finance.Payments') AND name=N'FK_Payments_InvoiceCurrency'
                      AND (is_disabled=1 OR is_not_trusted=1))
                  OR (parent_object_id=OBJECT_ID(N'finance.Refunds') AND name=N'FK_Refunds_PaymentCurrency'
                      AND (is_disabled=1 OR is_not_trusted=1)))
        THROW 51915, 'Phase 5 final validation failed: a currency-aware foreign key is disabled or untrusted.', 1;

    /* ======================================================================
       PHASE 6 — approved Messaging, Facilities, Devices and File integrity
       ====================================================================== */
    BEGIN TRY
        BEGIN TRANSACTION;

        /* Confirm Phase 6 has not already been applied and the expected
           Phase 5 notification index is present before replacing it. */
        IF OBJECT_ID(N'messaging.ConversationParticipants', N'U') IS NULL
           OR OBJECT_ID(N'messaging.Messages', N'U') IS NULL
           OR OBJECT_ID(N'notifications.UserNotifications', N'U') IS NULL
           OR OBJECT_ID(N'facilities.Resources', N'U') IS NULL
           OR OBJECT_ID(N'facilities.ResourceReservations', N'U') IS NULL
           OR OBJECT_ID(N'devices.Devices', N'U') IS NULL
           OR OBJECT_ID(N'devices.DeviceCommands', N'U') IS NULL
           OR OBJECT_ID(N'devices.SecurityIncidents', N'U') IS NULL
           OR OBJECT_ID(N'devices.VideoEvidenceClips', N'U') IS NULL
           OR OBJECT_ID(N'files.FileAssets', N'U') IS NULL
            THROW 52000, 'Phase 6 precondition failed: one or more required tables are missing.', 1;

        IF NOT EXISTS (SELECT 1 FROM sys.indexes
                       WHERE object_id=OBJECT_ID(N'notifications.UserNotifications')
                         AND name=N'IX_Notifications_User_Created'
                         AND is_disabled=0)
            THROW 52001, 'Phase 6 precondition failed: the expected Phase 5 notification index is missing.', 1;

        IF EXISTS (SELECT 1 FROM sys.indexes
                   WHERE (object_id=OBJECT_ID(N'messaging.ConversationParticipants') AND name=N'IX_ConversationParticipants_Tenant_User_Conversation')
                      OR (object_id=OBJECT_ID(N'notifications.UserNotifications') AND name=N'IX_Notifications_Tenant_User_Created')
                      OR (object_id=OBJECT_ID(N'facilities.ResourceReservations') AND name=N'IX_ResourceReservations_Tenant_Resource_Starts')
                      OR (object_id=OBJECT_ID(N'devices.DeviceCommands') AND name=N'IX_DeviceCommands_Tenant_Device_Requested')
                      OR (object_id=OBJECT_ID(N'devices.VideoEvidenceClips') AND name=N'IX_VideoEvidence_Tenant_Incident_ClipStart'))
            THROW 52002, 'Phase 6 precondition failed: one or more Phase 6 indexes already exist.', 1;

        IF EXISTS (SELECT 1 FROM sys.check_constraints
                   WHERE name IN (
                       N'CK_ConversationParticipants_LeftAfterJoin',
                       N'CK_ConversationParticipants_LastReadAfterJoin',
                       N'CK_Messages_LifecycleChronology',
                       N'CK_UserNotifications_ReadAfterCreated',
                       N'CK_UserNotifications_RequiredText',
                       N'CK_Resources_RequiredText',
                       N'CK_Devices_RequiredText',
                       N'CK_Devices_LastSeenAfterInstalled',
                       N'CK_DeviceCommands_CompletedAfterRequested',
                       N'CK_SecurityIncidents_ReviewAfterDetected',
                       N'CK_SecurityIncidents_ReviewPair',
                       N'CK_VideoEvidence_RetainAfterClip',
                       N'CK_FileAssets_RequiredMetadata',
                       N'CK_FileAssets_Sha256_Format'))
            THROW 52003, 'Phase 6 precondition failed: one or more Phase 6 CHECK constraints already exist.', 1;

        /* P6-MSG-001: participant timestamps cannot predate participation. */
        EXEC sys.sp_executesql N'ALTER TABLE messaging.ConversationParticipants WITH CHECK
            ADD CONSTRAINT CK_ConversationParticipants_LeftAfterJoin
            CHECK (LeftAtUtc IS NULL OR LeftAtUtc >= JoinedAtUtc);';

        EXEC sys.sp_executesql N'ALTER TABLE messaging.ConversationParticipants WITH CHECK
            ADD CONSTRAINT CK_ConversationParticipants_LastReadAfterJoin
            CHECK (LastReadAtUtc IS NULL OR LastReadAtUtc >= JoinedAtUtc);';

        /* P6-MSG-002: edit/delete lifecycle chronology. */
        EXEC sys.sp_executesql N'ALTER TABLE messaging.Messages WITH CHECK
            ADD CONSTRAINT CK_Messages_LifecycleChronology
            CHECK (
                (EditedAtUtc IS NULL OR EditedAtUtc >= SentAtUtc)
                AND (DeletedAtUtc IS NULL OR DeletedAtUtc >= SentAtUtc)
                AND (EditedAtUtc IS NULL OR DeletedAtUtc IS NULL OR EditedAtUtc <= DeletedAtUtc)
            );';

        /* P6-MSG-003: tenant-scoped participant inbox access path. */
        EXEC sys.sp_executesql N'CREATE INDEX IX_ConversationParticipants_Tenant_User_Conversation
            ON messaging.ConversationParticipants(TenantId, UserId, ConversationId)
            INCLUDE (LeftAtUtc, LastReadAtUtc);';

        /* P6-NOT-001 and P6-NOT-002: notification timestamps and required text. */
        EXEC sys.sp_executesql N'ALTER TABLE notifications.UserNotifications WITH CHECK
            ADD CONSTRAINT CK_UserNotifications_ReadAfterCreated
            CHECK (ReadAtUtc IS NULL OR ReadAtUtc >= CreatedAtUtc);';

        EXEC sys.sp_executesql N'ALTER TABLE notifications.UserNotifications WITH CHECK
            ADD CONSTRAINT CK_UserNotifications_RequiredText
            CHECK (LEN(LTRIM(RTRIM(NotificationType))) > 0 AND LEN(LTRIM(RTRIM(Title))) > 0);';

        /* P6-NOT-003: replace the old non-tenant-aware inbox index. */
        EXEC sys.sp_executesql N'DROP INDEX IX_Notifications_User_Created ON notifications.UserNotifications;';
        EXEC sys.sp_executesql N'CREATE INDEX IX_Notifications_Tenant_User_Created
            ON notifications.UserNotifications(TenantId, UserId, CreatedAtUtc DESC)
            INCLUDE (ReadAtUtc);';

        /* P6-FAC-001: required resource identity fields cannot be blank. */
        EXEC sys.sp_executesql N'ALTER TABLE facilities.Resources WITH CHECK
            ADD CONSTRAINT CK_Resources_RequiredText
            CHECK (
                LEN(LTRIM(RTRIM(ResourceType))) > 0
                AND LEN(LTRIM(RTRIM(ResourceCode))) > 0
                AND LEN(LTRIM(RTRIM(Name))) > 0
            );';

        /* P6-FAC-003: support tenant/resource reservation calendar queries.
           This index does not itself prevent overlaps. */
        EXEC sys.sp_executesql N'CREATE INDEX IX_ResourceReservations_Tenant_Resource_Starts
            ON facilities.ResourceReservations(TenantId, ResourceId, StartsAtUtc)
            INCLUDE (EndsAtUtc, Status, CustomerProfileId);';

        /* P6-DEV-006: support tenant-scoped device command history retrieval. */
        EXEC sys.sp_executesql N'CREATE INDEX IX_DeviceCommands_Tenant_Device_Requested
            ON devices.DeviceCommands(TenantId, DeviceId, RequestedAtUtc DESC)
            INCLUDE (CommandCode, Status, CompletedAtUtc);';

        /* P6-DEV-007: support tenant-scoped incident evidence retrieval. */
        EXEC sys.sp_executesql N'CREATE INDEX IX_VideoEvidence_Tenant_Incident_ClipStart
            ON devices.VideoEvidenceClips(TenantId, SecurityIncidentId, ClipStartUtc)
            INCLUDE (FileAssetId, ClipEndUtc, RetainUntilUtc, LegalHold);';

        /* P6-DEV-001: required device identity fields cannot be blank. */
        EXEC sys.sp_executesql N'ALTER TABLE devices.Devices WITH CHECK
            ADD CONSTRAINT CK_Devices_RequiredText
            CHECK (
                LEN(LTRIM(RTRIM(DeviceCode))) > 0
                AND LEN(LTRIM(RTRIM(Name))) > 0
                AND LEN(LTRIM(RTRIM(DeviceType))) > 0
            );';

        /* P6-DEV-002: last-seen time cannot predate installation when both exist. */
        EXEC sys.sp_executesql N'ALTER TABLE devices.Devices WITH CHECK
            ADD CONSTRAINT CK_Devices_LastSeenAfterInstalled
            CHECK (InstalledAtUtc IS NULL OR LastSeenAtUtc IS NULL OR LastSeenAtUtc >= InstalledAtUtc);';

        /* P6-DEV-003: device command completion cannot predate its request. */
        EXEC sys.sp_executesql N'ALTER TABLE devices.DeviceCommands WITH CHECK
            ADD CONSTRAINT CK_DeviceCommands_CompletedAfterRequested
            CHECK (CompletedAtUtc IS NULL OR CompletedAtUtc >= RequestedAtUtc);';

        /* P6-DEV-004: human review cannot predate incident detection. */
        EXEC sys.sp_executesql N'ALTER TABLE devices.SecurityIncidents WITH CHECK
            ADD CONSTRAINT CK_SecurityIncidents_ReviewAfterDetected
            CHECK (ReviewedAtUtc IS NULL OR ReviewedAtUtc >= DetectedAtUtc);';

        /* P6-DEV-004: only a human-reviewed incident has both reviewer and time. */
        EXEC sys.sp_executesql N'ALTER TABLE devices.SecurityIncidents WITH CHECK
            ADD CONSTRAINT CK_SecurityIncidents_ReviewPair
            CHECK (
                (ReviewedByUserId IS NULL AND ReviewedAtUtc IS NULL)
                OR (ReviewedByUserId IS NOT NULL AND ReviewedAtUtc IS NOT NULL)
            );';

        /* P6-DEV-005: retention deadline must not predate the clip end. */
        EXEC sys.sp_executesql N'ALTER TABLE devices.VideoEvidenceClips WITH CHECK
            ADD CONSTRAINT CK_VideoEvidence_RetainAfterClip
            CHECK (RetainUntilUtc IS NULL OR RetainUntilUtc >= ClipEndUtc);';

        /* P6-FILE-001: required storage metadata cannot be blank. */
        EXEC sys.sp_executesql N'ALTER TABLE files.FileAssets WITH CHECK
            ADD CONSTRAINT CK_FileAssets_RequiredMetadata
            CHECK (
                LEN(LTRIM(RTRIM(StorageProvider))) > 0
                AND LEN(LTRIM(RTRIM(StorageKey))) > 0
                AND LEN(LTRIM(RTRIM(OriginalFileName))) > 0
                AND LEN(LTRIM(RTRIM(ContentType))) > 0
            );';

        /* P6-FILE-002: optional SHA-256 value must be exactly 64 hex characters.
           FileAssets.Sha256Hash is CHAR(64); RTRIM makes padded CHAR semantics explicit. */
        EXEC sys.sp_executesql N'ALTER TABLE files.FileAssets WITH CHECK
            ADD CONSTRAINT CK_FileAssets_Sha256_Format
            CHECK (
                Sha256Hash IS NULL
                OR (LEN(RTRIM(Sha256Hash)) = 64 AND Sha256Hash NOT LIKE ''%[^0-9A-Fa-f]%'')
            );';

        /* Verify the 14 Phase 6 CHECK constraints are present, enabled and trusted. */
        IF (SELECT COUNT(*) FROM sys.check_constraints
            WHERE name IN (
                N'CK_ConversationParticipants_LeftAfterJoin',
                N'CK_ConversationParticipants_LastReadAfterJoin',
                N'CK_Messages_LifecycleChronology',
                N'CK_UserNotifications_ReadAfterCreated',
                N'CK_UserNotifications_RequiredText',
                N'CK_Resources_RequiredText',
                N'CK_Devices_RequiredText',
                N'CK_Devices_LastSeenAfterInstalled',
                N'CK_DeviceCommands_CompletedAfterRequested',
                N'CK_SecurityIncidents_ReviewAfterDetected',
                N'CK_SecurityIncidents_ReviewPair',
                N'CK_VideoEvidence_RetainAfterClip',
                N'CK_FileAssets_RequiredMetadata',
                N'CK_FileAssets_Sha256_Format')
              AND is_disabled=0 AND is_not_trusted=0) <> 14
            THROW 52004, 'Phase 6 validation failed: one or more Phase 6 CHECK constraints are missing, disabled, or untrusted.', 1;

        /* Verify the four added indexes and the replacement notification index. */
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'messaging.ConversationParticipants') AND name=N'IX_ConversationParticipants_Tenant_User_Conversation' AND is_disabled=0)
           OR NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'notifications.UserNotifications') AND name=N'IX_Notifications_Tenant_User_Created' AND is_disabled=0)
           OR NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'facilities.ResourceReservations') AND name=N'IX_ResourceReservations_Tenant_Resource_Starts' AND is_disabled=0)
           OR NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'devices.DeviceCommands') AND name=N'IX_DeviceCommands_Tenant_Device_Requested' AND is_disabled=0)
           OR NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'devices.VideoEvidenceClips') AND name=N'IX_VideoEvidence_Tenant_Incident_ClipStart' AND is_disabled=0)
           OR EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'notifications.UserNotifications') AND name=N'IX_Notifications_User_Created')
            THROW 52005, 'Phase 6 validation failed: one or more Phase 6 indexes are missing or the old notification index remains.', 1;

        /* Storage-key uniqueness is intentionally not imposed in this phase.
           StorageProvider does not prove the provider account/bucket/container namespace,
           and StorageKey nvarchar(1000) would exceed ordinary index key limits when paired
           directly with StorageProvider. Do not invent a namespace or truncate the key. */

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;


    /* Final Phase 6 metadata gate. Phases 0–5 gates above remain unchanged. */
    IF (SELECT COUNT(*) FROM sys.check_constraints cc
        JOIN sys.tables t ON t.object_id=cc.parent_object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')) <> 69
        THROW 52006, 'v0.4 final validation failed: expected 69 CHECK constraints after Phase 6.', 1;

    IF (SELECT COUNT(*) FROM sys.indexes i
        JOIN sys.tables t ON t.object_id=i.object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')
          AND i.index_id>0 AND i.is_primary_key=0 AND i.is_unique_constraint=0
          AND i.is_hypothetical=0) <> 24
        THROW 52007, 'v0.4 final validation failed: expected 24 explicit standalone indexes after Phase 6.', 1;

    IF (SELECT COUNT(*) FROM sys.foreign_keys fk
        JOIN sys.tables t ON t.object_id=fk.parent_object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')) <> 116
        THROW 52008, 'v0.4 final validation failed: Phase 6 must preserve 116 foreign keys.', 1;

    IF (SELECT COUNT(*) FROM sys.key_constraints kc
        JOIN sys.tables t ON t.object_id=kc.parent_object_id
        JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit') AND kc.type=N'UQ') <> 60
        THROW 52009, 'v0.4 final validation failed: Phase 6 must preserve 60 unique constraints.', 1;

    IF (SELECT COUNT(*) FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')) <> 67
        THROW 52010, 'v0.4 final validation failed: Phase 6 must preserve 67 application tables.', 1;

    IF (SELECT COUNT(*) FROM sys.check_constraints
        WHERE name IN (
            N'CK_ConversationParticipants_LeftAfterJoin',
            N'CK_ConversationParticipants_LastReadAfterJoin',
            N'CK_Messages_LifecycleChronology',
            N'CK_UserNotifications_ReadAfterCreated',
            N'CK_UserNotifications_RequiredText',
            N'CK_Resources_RequiredText',
            N'CK_Devices_RequiredText',
            N'CK_Devices_LastSeenAfterInstalled',
            N'CK_DeviceCommands_CompletedAfterRequested',
            N'CK_SecurityIncidents_ReviewAfterDetected',
            N'CK_SecurityIncidents_ReviewPair',
            N'CK_VideoEvidence_RetainAfterClip',
            N'CK_FileAssets_RequiredMetadata',
            N'CK_FileAssets_Sha256_Format')
          AND is_disabled=0 AND is_not_trusted=0) <> 14
        THROW 52011, 'v0.4 final validation failed: Phase 6 CHECK constraints must all be enabled and trusted.', 1;

    /* Confirm the notification index was replaced rather than duplicated. */
    IF EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id=OBJECT_ID(N'notifications.UserNotifications')
                 AND name=N'IX_Notifications_User_Created')
       OR NOT EXISTS (SELECT 1 FROM sys.indexes
                      WHERE object_id=OBJECT_ID(N'notifications.UserNotifications')
                        AND name=N'IX_Notifications_Tenant_User_Created'
                        AND is_disabled=0)
        THROW 52012, 'v0.4 final validation failed: notification index replacement is incomplete.', 1;

    /* ======================================================================
       PHASE 7 — audit-event integrity and final database quality gate
       ====================================================================== */

    /* P7-AUD-001: required audit EventType must not be blank or whitespace. */
    EXEC sys.sp_executesql N'ALTER TABLE audit.ActivityEvents WITH CHECK
        ADD CONSTRAINT CK_ActivityEvents_EventType_NotBlank
        CHECK (LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EventType, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0);';

    /* P7-AUD-002: entity schema/name are a pair. EntityKey is optional, but
       only allowed when both locator fields are populated and nonblank. */
    EXEC sys.sp_executesql N'ALTER TABLE audit.ActivityEvents WITH CHECK
        ADD CONSTRAINT CK_ActivityEvents_EntityLocator_Consistent
        CHECK (
            (EntitySchema IS NULL AND EntityName IS NULL AND EntityKey IS NULL)
            OR
            (
                EntitySchema IS NOT NULL
                AND LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntitySchema, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0
                AND EntityName IS NOT NULL
                AND LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntityName, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0
                AND (EntityKey IS NULL OR LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntityKey, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0)
            )
        );';

    /* Verify both Phase 7 audit checks are enabled and trusted. */
    IF (SELECT COUNT(*) FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'audit.ActivityEvents')
          AND name IN (
              N'CK_ActivityEvents_EventType_NotBlank',
              N'CK_ActivityEvents_EntityLocator_Consistent'
          )
          AND is_disabled = 0
          AND is_not_trusted = 0) <> 2
        THROW 52130, 'Phase 7 validation failed: audit event CHECK constraints are missing, disabled, or untrusted.', 1;

    /* The Phase 6 total was 69. Phase 7 adds exactly two trusted checks. */
    IF (SELECT COUNT(*) FROM sys.check_constraints cc
        JOIN sys.tables t ON t.object_id = cc.parent_object_id
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')) <> 71
        THROW 52131, 'v0.4 final validation failed: expected 71 CHECK constraints after Phase 7.', 1;

    /* Preserve all earlier phase metadata counts. */
    IF (SELECT COUNT(*) FROM sys.foreign_keys fk
        JOIN sys.tables t ON t.object_id = fk.parent_object_id
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')) <> 116
        THROW 52132, 'v0.4 final validation failed: Phase 7 must preserve 116 foreign keys.', 1;

    IF (SELECT COUNT(*) FROM sys.key_constraints kc
        JOIN sys.tables t ON t.object_id = kc.parent_object_id
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')
          AND kc.type = N'UQ') <> 60
        THROW 52133, 'v0.4 final validation failed: Phase 7 must preserve 60 unique constraints.', 1;

    IF (SELECT COUNT(*) FROM sys.indexes i
        JOIN sys.tables t ON t.object_id = i.object_id
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')
          AND i.index_id > 0
          AND i.is_primary_key = 0
          AND i.is_unique_constraint = 0
          AND i.is_hypothetical = 0) <> 24
        THROW 52134, 'v0.4 final validation failed: Phase 7 must preserve 24 explicit standalone indexes; no CorrelationId index was approved.', 1;

    IF (SELECT COUNT(*) FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')) <> 67
        THROW 52135, 'v0.4 final validation failed: Phase 7 must preserve 67 application tables.', 1;

    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE is_disabled = 1 OR is_not_trusted = 1)
        THROW 52136, 'v0.4 final validation failed: an application foreign key is disabled or untrusted.', 1;

    IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE is_disabled = 1 OR is_not_trusted = 1)
        THROW 52137, 'v0.4 final validation failed: an application CHECK constraint is disabled or untrusted.', 1;

    /* The source has 36 base tinyint columns plus Phase 2 Gender = 37.
       Tenant Status and Gender have approved checks; the remaining 35 code
       columns are documented in the draft dictionary, not constrained until
       their numeric mappings are separately reviewed and approved. */
    IF (SELECT COUNT(*) FROM sys.columns c
        JOIN sys.tables t ON t.object_id = c.object_id
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name IN (
            N'platform', N'organization', N'identity', N'security', N'staff',
            N'crm', N'messaging', N'catalog', N'circulation', N'membership',
            N'inventory', N'shop', N'finance', N'facilities', N'devices',
            N'notifications', N'files', N'audit')
          AND c.system_type_id = 48) <> 37
        THROW 52138, 'v0.4 final validation failed: expected 37 tinyint columns including Phase 2 Gender.', 1;

    /* Confirm the complete unresolved code/type inventory. The numeric mapping
       draft is a separate review artifact; no values are enforced until approved. */
    DECLARE @Phase7ExpectedCodeColumns TABLE
    (
        SchemaName sysname NOT NULL,
        TableName sysname NOT NULL,
        ColumnName sysname NOT NULL,
        PRIMARY KEY (SchemaName, TableName, ColumnName)
    );

    INSERT INTO @Phase7ExpectedCodeColumns (SchemaName, TableName, ColumnName) VALUES
    (N'platform',N'TenantSubscriptions',N'Status'),
    (N'staff',N'EmployeeProfiles',N'EmploymentStatus'),
    (N'crm',N'CustomerProfiles',N'Status'),
    (N'crm',N'CustomerContacts',N'ContactType'),
    (N'crm',N'CustomerInteractions',N'InteractionType'),
    (N'crm',N'ServiceRequests',N'Priority'),
    (N'crm',N'ServiceRequests',N'Status'),
    (N'circulation',N'BookCopies',N'ConditionStatus'),
    (N'circulation',N'BookCopies',N'CirculationStatus'),
    (N'membership',N'CustomerMemberships',N'Status'),
    (N'circulation',N'Loans',N'LoanStatus'),
    (N'circulation',N'BookReservations',N'Status'),
    (N'inventory',N'Products',N'ProductType'),
    (N'inventory',N'StockMovements',N'MovementType'),
    (N'shop',N'Carts',N'Status'),
    (N'shop',N'Orders',N'FulfillmentMethod'),
    (N'shop',N'Orders',N'OrderStatus'),
    (N'shop',N'OrderFulfillments',N'FulfillmentType'),
    (N'shop',N'OrderFulfillments',N'Status'),
    (N'finance',N'Invoices',N'InvoiceType'),
    (N'finance',N'Invoices',N'Status'),
    (N'finance',N'Payments',N'PaymentMethod'),
    (N'finance',N'Payments',N'PaymentStatus'),
    (N'finance',N'PaymentAttempts',N'Status'),
    (N'finance',N'Refunds',N'Status'),
    (N'finance',N'PayrollPeriods',N'Status'),
    (N'finance',N'Payslips',N'Status'),
    (N'messaging',N'Conversations',N'ConversationType'),
    (N'messaging',N'Messages',N'MessageType'),
    (N'files',N'FileAssets',N'Classification'),
    (N'devices',N'Devices',N'Status'),
    (N'devices',N'DeviceCommands',N'Status'),
    (N'devices',N'SecurityIncidents',N'DetectionSource'),
    (N'devices',N'SecurityIncidents',N'Status'),
    (N'facilities',N'ResourceReservations',N'Status');

    IF (SELECT COUNT(*)
        FROM @Phase7ExpectedCodeColumns e
        JOIN sys.schemas s ON s.name=e.SchemaName
        JOIN sys.tables t ON t.schema_id=s.schema_id AND t.name=e.TableName
        JOIN sys.columns c ON c.object_id=t.object_id AND c.name=e.ColumnName
        WHERE c.system_type_id=48) <> 35
        THROW 52140, 'v0.4 final validation failed: expected all 35 unresolved code/type columns to exist as tinyint.', 1;

    /* Phase 7 has no CorrelationId index until tracing query use is confirmed. */
    IF EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'audit.ActivityEvents')
                 AND name = N'IX_Audit_CorrelationId')
        THROW 52139, 'v0.4 final validation failed: unapproved Audit CorrelationId index exists.', 1;

    /* ======================================================================
       PHASE 8 — FINAL STATUS/TYPE DICTIONARY AND WORKFLOW CONSISTENCY
       ====================================================================== */

    BEGIN TRY
        /* Phase 8 runs inside the existing outer fresh-deployment transaction. */
        IF (SELECT COUNT(*) FROM sys.check_constraints cc
            JOIN sys.tables t ON t.object_id=cc.parent_object_id
            JOIN sys.schemas s ON s.schema_id=t.schema_id
            WHERE s.name IN (N'platform',N'organization',N'identity',N'security',N'staff',N'crm',N'messaging',N'catalog',N'circulation',N'membership',N'inventory',N'shop',N'finance',N'facilities',N'devices',N'notifications',N'files',N'audit')) <> 71
            THROW 52200, 'Phase 8 precondition failed: expected exactly 71 trusted schema checks before dictionary finalization.', 1;

        /* All 35 code fields are fixed system-controlled values for the MVP. */
        /* Derived/reserved states are intentionally excluded from accepted values:
           - InvoiceStatus 5 (Overdue): derived from DueAtUtc and outstanding balance.
           - PaymentStatus 6/7 (PartiallyRefunded/Refunded): derived from successful refunds.
           - CustomerMembershipStatus 3 (Expired): derived from EndsAtUtc.
           - SecurityIncidentStatus 6 (Escalated): recorded as an audit event.
           - MessageType 2/3 (Image/File): reserved until attachment support exists.
        */
        /* All existing SQL defaults are preserved; no new defaults are introduced. */

        EXEC sys.sp_executesql N'ALTER TABLE platform.TenantSubscriptions WITH CHECK ADD CONSTRAINT CK_Code_TenantSubscriptions_Status CHECK (Status IN (1, 2, 3, 4, 5, 6, 7));';
        EXEC sys.sp_executesql N'ALTER TABLE staff.EmployeeProfiles WITH CHECK ADD CONSTRAINT CK_Code_EmployeeProfiles_EmploymentStatus CHECK (EmploymentStatus IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE crm.CustomerProfiles WITH CHECK ADD CONSTRAINT CK_Code_CustomerProfiles_Status CHECK (Status IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE crm.CustomerContacts WITH CHECK ADD CONSTRAINT CK_Code_CustomerContacts_ContactType CHECK (ContactType IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE crm.CustomerInteractions WITH CHECK ADD CONSTRAINT CK_Code_CustomerInteractions_InteractionType CHECK (InteractionType IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE crm.ServiceRequests WITH CHECK ADD CONSTRAINT CK_Code_ServiceRequests_Priority CHECK (Priority IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE crm.ServiceRequests WITH CHECK ADD CONSTRAINT CK_Code_ServiceRequests_Status CHECK (Status IN (1, 2, 3, 4, 5, 6));';
        EXEC sys.sp_executesql N'ALTER TABLE circulation.BookCopies WITH CHECK ADD CONSTRAINT CK_Code_BookCopies_ConditionStatus CHECK (ConditionStatus IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE circulation.BookCopies WITH CHECK ADD CONSTRAINT CK_Code_BookCopies_CirculationStatus CHECK (CirculationStatus IN (1, 2, 3, 4, 5, 6));';
        EXEC sys.sp_executesql N'ALTER TABLE membership.CustomerMemberships WITH CHECK ADD CONSTRAINT CK_Code_CustomerMemberships_Status CHECK (Status IN (1, 2, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE circulation.Loans WITH CHECK ADD CONSTRAINT CK_Code_Loans_LoanStatus CHECK (LoanStatus IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE circulation.BookReservations WITH CHECK ADD CONSTRAINT CK_Code_BookReservations_Status CHECK (Status IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE inventory.Products WITH CHECK ADD CONSTRAINT CK_Code_Products_ProductType CHECK (ProductType IN (1, 2));';
        EXEC sys.sp_executesql N'ALTER TABLE inventory.StockMovements WITH CHECK ADD CONSTRAINT CK_Code_StockMovements_MovementType CHECK (MovementType IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10));';
        EXEC sys.sp_executesql N'ALTER TABLE shop.Carts WITH CHECK ADD CONSTRAINT CK_Code_Carts_Status CHECK (Status IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE shop.Orders WITH CHECK ADD CONSTRAINT CK_Code_Orders_FulfillmentMethod CHECK (FulfillmentMethod IN (1, 2));';
        EXEC sys.sp_executesql N'ALTER TABLE shop.Orders WITH CHECK ADD CONSTRAINT CK_Code_Orders_OrderStatus CHECK (OrderStatus IN (1, 2, 3, 4, 5, 6, 7));';
        EXEC sys.sp_executesql N'ALTER TABLE shop.OrderFulfillments WITH CHECK ADD CONSTRAINT CK_Code_OrderFulfillments_FulfillmentType CHECK (FulfillmentType IN (1, 2));';
        EXEC sys.sp_executesql N'ALTER TABLE shop.OrderFulfillments WITH CHECK ADD CONSTRAINT CK_Code_OrderFulfillments_Status CHECK (Status IN (1, 2, 3, 4, 5, 6, 7));';
        EXEC sys.sp_executesql N'ALTER TABLE finance.Invoices WITH CHECK ADD CONSTRAINT CK_Code_Invoices_InvoiceType CHECK (InvoiceType IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE finance.Invoices WITH CHECK ADD CONSTRAINT CK_Code_Invoices_Status CHECK (Status IN (1, 2, 3, 4, 6));';
        EXEC sys.sp_executesql N'ALTER TABLE finance.Payments WITH CHECK ADD CONSTRAINT CK_Code_Payments_PaymentMethod CHECK (PaymentMethod IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE finance.Payments WITH CHECK ADD CONSTRAINT CK_Code_Payments_PaymentStatus CHECK (PaymentStatus IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE finance.PaymentAttempts WITH CHECK ADD CONSTRAINT CK_Code_PaymentAttempts_Status CHECK (Status IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE finance.Refunds WITH CHECK ADD CONSTRAINT CK_Code_Refunds_Status CHECK (Status IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE finance.PayrollPeriods WITH CHECK ADD CONSTRAINT CK_Code_PayrollPeriods_Status CHECK (Status IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE finance.Payslips WITH CHECK ADD CONSTRAINT CK_Code_Payslips_Status CHECK (Status IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE messaging.Conversations WITH CHECK ADD CONSTRAINT CK_Code_Conversations_ConversationType CHECK (ConversationType IN (1, 2, 3));';
        EXEC sys.sp_executesql N'ALTER TABLE messaging.Messages WITH CHECK ADD CONSTRAINT CK_Code_Messages_MessageType CHECK (MessageType IN (1, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE files.FileAssets WITH CHECK ADD CONSTRAINT CK_Code_FileAssets_Classification CHECK (Classification IN (1, 2, 3, 4));';
        EXEC sys.sp_executesql N'ALTER TABLE devices.Devices WITH CHECK ADD CONSTRAINT CK_Code_Devices_Status CHECK (Status IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE devices.DeviceCommands WITH CHECK ADD CONSTRAINT CK_Code_DeviceCommands_Status CHECK (Status IN (1, 2, 3, 4, 5, 6));';
        EXEC sys.sp_executesql N'ALTER TABLE devices.SecurityIncidents WITH CHECK ADD CONSTRAINT CK_Code_SecurityIncidents_DetectionSource CHECK (DetectionSource IN (1, 2));';
        EXEC sys.sp_executesql N'ALTER TABLE devices.SecurityIncidents WITH CHECK ADD CONSTRAINT CK_Code_SecurityIncidents_Status CHECK (Status IN (1, 2, 3, 4, 5));';
        EXEC sys.sp_executesql N'ALTER TABLE facilities.ResourceReservations WITH CHECK ADD CONSTRAINT CK_Code_ResourceReservations_Status CHECK (Status IN (1, 2, 3, 4, 5, 6));';

        /* P8-X01: ProductType and saleable-book edition reference must agree. */
        EXEC sys.sp_executesql N'ALTER TABLE inventory.Products WITH CHECK ADD CONSTRAINT CK_Products_ProductType_BookEdition CHECK ((ProductType = 1 AND BookEditionId IS NULL) OR (ProductType = 2 AND BookEditionId IS NOT NULL));';

        /* P8-X02: a paid payslip must have its payment timestamp. A later void may retain it as history. */
        EXEC sys.sp_executesql N'ALTER TABLE finance.Payslips WITH CHECK ADD CONSTRAINT CK_Payslips_PaidAt_RequiredForPaid CHECK (Status <> 3 OR PaidAtUtc IS NOT NULL);';

        /* P8-X03: fulfilment-specific statuses must match pickup/delivery mode. */
        EXEC sys.sp_executesql N'ALTER TABLE shop.OrderFulfillments WITH CHECK ADD CONSTRAINT CK_OrderFulfillments_Status_CompatibleWithType CHECK ((FulfillmentType = 1 AND Status IN (1, 2, 3, 5, 6, 7)) OR (FulfillmentType = 2 AND Status IN (1, 2, 4, 5, 6, 7)));';

        /* P8-X04: for MVP, every fulfilment row must use the order's selected method. */
        EXEC sys.sp_executesql N'ALTER TABLE shop.Orders ADD CONSTRAINT UQ_Orders_Tenant_Order_FulfillmentMethod UNIQUE (TenantId, OrderId, FulfillmentMethod);';
        EXEC sys.sp_executesql N'ALTER TABLE shop.OrderFulfillments WITH CHECK ADD CONSTRAINT FK_OrderFulfillments_Order_FulfillmentMethod FOREIGN KEY (TenantId, OrderId, FulfillmentType) REFERENCES shop.Orders(TenantId, OrderId, FulfillmentMethod);';

        /* Verify that all 35 dictionary constraints are enabled and trusted. */
        IF (SELECT COUNT(*) FROM sys.check_constraints WHERE name IN (
            N'CK_Code_TenantSubscriptions_Status',
            N'CK_Code_EmployeeProfiles_EmploymentStatus',
            N'CK_Code_CustomerProfiles_Status',
            N'CK_Code_CustomerContacts_ContactType',
            N'CK_Code_CustomerInteractions_InteractionType',
            N'CK_Code_ServiceRequests_Priority',
            N'CK_Code_ServiceRequests_Status',
            N'CK_Code_BookCopies_ConditionStatus',
            N'CK_Code_BookCopies_CirculationStatus',
            N'CK_Code_CustomerMemberships_Status',
            N'CK_Code_Loans_LoanStatus',
            N'CK_Code_BookReservations_Status',
            N'CK_Code_Products_ProductType',
            N'CK_Code_StockMovements_MovementType',
            N'CK_Code_Carts_Status',
            N'CK_Code_Orders_FulfillmentMethod',
            N'CK_Code_Orders_OrderStatus',
            N'CK_Code_OrderFulfillments_FulfillmentType',
            N'CK_Code_OrderFulfillments_Status',
            N'CK_Code_Invoices_InvoiceType',
            N'CK_Code_Invoices_Status',
            N'CK_Code_Payments_PaymentMethod',
            N'CK_Code_Payments_PaymentStatus',
            N'CK_Code_PaymentAttempts_Status',
            N'CK_Code_Refunds_Status',
            N'CK_Code_PayrollPeriods_Status',
            N'CK_Code_Payslips_Status',
            N'CK_Code_Conversations_ConversationType',
            N'CK_Code_Messages_MessageType',
            N'CK_Code_FileAssets_Classification',
            N'CK_Code_Devices_Status',
            N'CK_Code_DeviceCommands_Status',
            N'CK_Code_SecurityIncidents_DetectionSource',
            N'CK_Code_SecurityIncidents_Status',
            N'CK_Code_ResourceReservations_Status'
        ) AND is_disabled = 0 AND is_not_trusted = 0) <> 35
            THROW 52201, 'Phase 8 validation failed: all 35 status/type dictionary checks must exist, be enabled, and be trusted.', 1;

        /* Verify the three cross-column checks and the fulfilment method relationship. */
        IF (SELECT COUNT(*) FROM sys.check_constraints WHERE name IN (N'CK_Products_ProductType_BookEdition', N'CK_Payslips_PaidAt_RequiredForPaid', N'CK_OrderFulfillments_Status_CompatibleWithType') AND is_disabled=0 AND is_not_trusted=0) <> 3
            THROW 52202, 'Phase 8 validation failed: one or more cross-column checks are missing, disabled, or untrusted.', 1;
        IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'shop.Orders') AND name=N'UQ_Orders_Tenant_Order_FulfillmentMethod' AND type=N'UQ')
           OR NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'shop.OrderFulfillments') AND name=N'FK_OrderFulfillments_Order_FulfillmentMethod' AND is_disabled=0 AND is_not_trusted=0)
            THROW 52203, 'Phase 8 validation failed: order/fulfilment method consistency key or FK is missing.', 1;

        /* Final complete v0.4 schema inventory after Phase 8. */
        IF (SELECT COUNT(*) FROM sys.check_constraints cc JOIN sys.tables t ON t.object_id=cc.parent_object_id JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name IN (N'platform',N'organization',N'identity',N'security',N'staff',N'crm',N'messaging',N'catalog',N'circulation',N'membership',N'inventory',N'shop',N'finance',N'facilities',N'devices',N'notifications',N'files',N'audit')) <> 109
            THROW 52204, 'v0.4 final validation failed: expected 109 CHECK constraints after Phase 8.', 1;
        IF (SELECT COUNT(*) FROM sys.foreign_keys fk JOIN sys.tables t ON t.object_id=fk.parent_object_id JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name IN (N'platform',N'organization',N'identity',N'security',N'staff',N'crm',N'messaging',N'catalog',N'circulation',N'membership',N'inventory',N'shop',N'finance',N'facilities',N'devices',N'notifications',N'files',N'audit')) <> 117
            THROW 52205, 'v0.4 final validation failed: expected 117 foreign keys after Phase 8.', 1;
        IF (SELECT COUNT(*) FROM sys.key_constraints kc JOIN sys.tables t ON t.object_id=kc.parent_object_id JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name IN (N'platform',N'organization',N'identity',N'security',N'staff',N'crm',N'messaging',N'catalog',N'circulation',N'membership',N'inventory',N'shop',N'finance',N'facilities',N'devices',N'notifications',N'files',N'audit') AND kc.type=N'UQ') <> 61
            THROW 52206, 'v0.4 final validation failed: expected 61 unique constraints after Phase 8.', 1;
        IF (SELECT COUNT(*) FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name IN (N'platform',N'organization',N'identity',N'security',N'staff',N'crm',N'messaging',N'catalog',N'circulation',N'membership',N'inventory',N'shop',N'finance',N'facilities',N'devices',N'notifications',N'files',N'audit')) <> 67
            THROW 52207, 'v0.4 final validation failed: expected 67 application tables after Phase 8.', 1;
        IF (SELECT COUNT(*) FROM sys.columns c JOIN sys.tables t ON t.object_id=c.object_id JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name IN (N'platform',N'organization',N'identity',N'security',N'staff',N'crm',N'messaging',N'catalog',N'circulation',N'membership',N'inventory',N'shop',N'finance',N'facilities',N'devices',N'notifications',N'files',N'audit') AND c.system_type_id=48) <> 37
            THROW 52208, 'v0.4 final validation failed: expected 37 tinyint code columns after Phase 8.', 1;
        IF (SELECT COUNT(*) FROM sys.indexes i JOIN sys.tables t ON t.object_id=i.object_id JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name IN (N'platform',N'organization',N'identity',N'security',N'staff',N'crm',N'messaging',N'catalog',N'circulation',N'membership',N'inventory',N'shop',N'finance',N'facilities',N'devices',N'notifications',N'files',N'audit') AND i.index_id>0 AND i.is_primary_key=0 AND i.is_unique_constraint=0 AND i.is_hypothetical=0) <> 24
            THROW 52209, 'v0.4 final validation failed: expected 24 standalone indexes after Phase 8.', 1;
        IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE is_disabled=1 OR is_not_trusted=1)
            THROW 52210, 'v0.4 final validation failed: a foreign key is disabled or untrusted.', 1;
        IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE is_disabled=1 OR is_not_trusted=1)
            THROW 52211, 'v0.4 final validation failed: a CHECK constraint is disabled or untrusted.', 1;

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
    COMMIT TRANSACTION;
    PRINT N'LibraryERP v0.4 database schema created successfully. Phases 1, 2, 3, 4, 5, 6, 7 and 8 applied.';
    PRINT N'Run LibraryERP_v0.4_Verification_Phase8.sql for complete Phases 0–8 metadata verification.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
