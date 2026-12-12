using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace LibraryERP.Infrastructure.Persistence;

/// <summary>EF Core 8 persistence context for the approved LibraryERP v0.4 schema.</summary>
public sealed class LibraryErpDbContext : DbContext
{
    public LibraryErpDbContext(DbContextOptions<LibraryErpDbContext> options)
        : base(options)
    {
    }

    public DbSet<global::LibraryERP.Domain.Entities.Platform.Tenant> Tenants => Set<global::LibraryERP.Domain.Entities.Platform.Tenant>();
    public DbSet<global::LibraryERP.Domain.Entities.Platform.PlatformPlan> PlatformPlans => Set<global::LibraryERP.Domain.Entities.Platform.PlatformPlan>();
    public DbSet<global::LibraryERP.Domain.Entities.Platform.TenantSubscription> TenantSubscriptions => Set<global::LibraryERP.Domain.Entities.Platform.TenantSubscription>();
    public DbSet<global::LibraryERP.Domain.Entities.Organization.Branch> Branches => Set<global::LibraryERP.Domain.Entities.Organization.Branch>();
    public DbSet<global::LibraryERP.Domain.Entities.Organization.TenantSetting> TenantSettings => Set<global::LibraryERP.Domain.Entities.Organization.TenantSetting>();
    public DbSet<global::LibraryERP.Domain.Entities.Organization.BranchService> BranchServices => Set<global::LibraryERP.Domain.Entities.Organization.BranchService>();
    public DbSet<global::LibraryERP.Domain.Entities.Identity.User> Users => Set<global::LibraryERP.Domain.Entities.Identity.User>();
    public DbSet<global::LibraryERP.Domain.Entities.Security.Role> Roles => Set<global::LibraryERP.Domain.Entities.Security.Role>();
    public DbSet<global::LibraryERP.Domain.Entities.Security.Permission> Permissions => Set<global::LibraryERP.Domain.Entities.Security.Permission>();
    public DbSet<global::LibraryERP.Domain.Entities.Security.RolePermission> RolePermissions => Set<global::LibraryERP.Domain.Entities.Security.RolePermission>();
    public DbSet<global::LibraryERP.Domain.Entities.Security.UserTenantAccess> UserTenantAccess => Set<global::LibraryERP.Domain.Entities.Security.UserTenantAccess>();
    public DbSet<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment> UserRoleAssignments => Set<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment>();
    public DbSet<global::LibraryERP.Domain.Entities.Staff.EmployeeProfile> EmployeeProfiles => Set<global::LibraryERP.Domain.Entities.Staff.EmployeeProfile>();
    public DbSet<global::LibraryERP.Domain.Entities.Staff.EmployeeBranchAssignment> EmployeeBranchAssignments => Set<global::LibraryERP.Domain.Entities.Staff.EmployeeBranchAssignment>();
    public DbSet<global::LibraryERP.Domain.Entities.Crm.CustomerProfile> CustomerProfiles => Set<global::LibraryERP.Domain.Entities.Crm.CustomerProfile>();
    public DbSet<global::LibraryERP.Domain.Entities.Crm.CustomerContact> CustomerContacts => Set<global::LibraryERP.Domain.Entities.Crm.CustomerContact>();
    public DbSet<global::LibraryERP.Domain.Entities.Crm.CustomerAddress> CustomerAddresses => Set<global::LibraryERP.Domain.Entities.Crm.CustomerAddress>();
    public DbSet<global::LibraryERP.Domain.Entities.Crm.CustomerTag> CustomerTags => Set<global::LibraryERP.Domain.Entities.Crm.CustomerTag>();
    public DbSet<global::LibraryERP.Domain.Entities.Crm.CustomerTagAssignment> CustomerTagAssignments => Set<global::LibraryERP.Domain.Entities.Crm.CustomerTagAssignment>();
    public DbSet<global::LibraryERP.Domain.Entities.Crm.CustomerInteraction> CustomerInteractions => Set<global::LibraryERP.Domain.Entities.Crm.CustomerInteraction>();
    public DbSet<global::LibraryERP.Domain.Entities.Crm.ServiceRequest> ServiceRequests => Set<global::LibraryERP.Domain.Entities.Crm.ServiceRequest>();
    public DbSet<global::LibraryERP.Domain.Entities.Catalog.Publisher> Publishers => Set<global::LibraryERP.Domain.Entities.Catalog.Publisher>();
    public DbSet<global::LibraryERP.Domain.Entities.Catalog.Author> Authors => Set<global::LibraryERP.Domain.Entities.Catalog.Author>();
    public DbSet<global::LibraryERP.Domain.Entities.Catalog.BookWork> BookWorks => Set<global::LibraryERP.Domain.Entities.Catalog.BookWork>();
    public DbSet<global::LibraryERP.Domain.Entities.Catalog.BookWorkAuthor> BookWorkAuthors => Set<global::LibraryERP.Domain.Entities.Catalog.BookWorkAuthor>();
    public DbSet<global::LibraryERP.Domain.Entities.Catalog.BookEdition> BookEditions => Set<global::LibraryERP.Domain.Entities.Catalog.BookEdition>();
    public DbSet<global::LibraryERP.Domain.Entities.Catalog.Category> Categories => Set<global::LibraryERP.Domain.Entities.Catalog.Category>();
    public DbSet<global::LibraryERP.Domain.Entities.Catalog.BookEditionCategory> BookEditionCategories => Set<global::LibraryERP.Domain.Entities.Catalog.BookEditionCategory>();
    public DbSet<global::LibraryERP.Domain.Entities.Circulation.BookCopy> BookCopies => Set<global::LibraryERP.Domain.Entities.Circulation.BookCopy>();
    public DbSet<global::LibraryERP.Domain.Entities.Membership.MembershipPlan> MembershipPlans => Set<global::LibraryERP.Domain.Entities.Membership.MembershipPlan>();
    public DbSet<global::LibraryERP.Domain.Entities.Membership.CustomerMembership> CustomerMemberships => Set<global::LibraryERP.Domain.Entities.Membership.CustomerMembership>();
    public DbSet<global::LibraryERP.Domain.Entities.Circulation.BorrowingRule> BorrowingRules => Set<global::LibraryERP.Domain.Entities.Circulation.BorrowingRule>();
    public DbSet<global::LibraryERP.Domain.Entities.Circulation.Loan> Loans => Set<global::LibraryERP.Domain.Entities.Circulation.Loan>();
    public DbSet<global::LibraryERP.Domain.Entities.Circulation.BookReservation> BookReservations => Set<global::LibraryERP.Domain.Entities.Circulation.BookReservation>();
    public DbSet<global::LibraryERP.Domain.Entities.Inventory.Product> Products => Set<global::LibraryERP.Domain.Entities.Inventory.Product>();
    public DbSet<global::LibraryERP.Domain.Entities.Inventory.Warehouse> Warehouses => Set<global::LibraryERP.Domain.Entities.Inventory.Warehouse>();
    public DbSet<global::LibraryERP.Domain.Entities.Inventory.StockBalance> StockBalances => Set<global::LibraryERP.Domain.Entities.Inventory.StockBalance>();
    public DbSet<global::LibraryERP.Domain.Entities.Inventory.StockMovement> StockMovements => Set<global::LibraryERP.Domain.Entities.Inventory.StockMovement>();
    public DbSet<global::LibraryERP.Domain.Entities.Inventory.Supplier> Suppliers => Set<global::LibraryERP.Domain.Entities.Inventory.Supplier>();
    public DbSet<global::LibraryERP.Domain.Entities.Shop.Storefront> Storefronts => Set<global::LibraryERP.Domain.Entities.Shop.Storefront>();
    public DbSet<global::LibraryERP.Domain.Entities.Shop.ProductListing> ProductListings => Set<global::LibraryERP.Domain.Entities.Shop.ProductListing>();
    public DbSet<global::LibraryERP.Domain.Entities.Shop.Cart> Carts => Set<global::LibraryERP.Domain.Entities.Shop.Cart>();
    public DbSet<global::LibraryERP.Domain.Entities.Shop.CartItem> CartItems => Set<global::LibraryERP.Domain.Entities.Shop.CartItem>();
    public DbSet<global::LibraryERP.Domain.Entities.Shop.Order> Orders => Set<global::LibraryERP.Domain.Entities.Shop.Order>();
    public DbSet<global::LibraryERP.Domain.Entities.Shop.OrderItem> OrderItems => Set<global::LibraryERP.Domain.Entities.Shop.OrderItem>();
    public DbSet<global::LibraryERP.Domain.Entities.Shop.OrderFulfillment> OrderFulfillments => Set<global::LibraryERP.Domain.Entities.Shop.OrderFulfillment>();
    public DbSet<global::LibraryERP.Domain.Entities.Finance.Invoice> Invoices => Set<global::LibraryERP.Domain.Entities.Finance.Invoice>();
    public DbSet<global::LibraryERP.Domain.Entities.Finance.Payment> Payments => Set<global::LibraryERP.Domain.Entities.Finance.Payment>();
    public DbSet<global::LibraryERP.Domain.Entities.Finance.PaymentAttempt> PaymentAttempts => Set<global::LibraryERP.Domain.Entities.Finance.PaymentAttempt>();
    public DbSet<global::LibraryERP.Domain.Entities.Finance.Refund> Refunds => Set<global::LibraryERP.Domain.Entities.Finance.Refund>();
    public DbSet<global::LibraryERP.Domain.Entities.Finance.Expense> Expenses => Set<global::LibraryERP.Domain.Entities.Finance.Expense>();
    public DbSet<global::LibraryERP.Domain.Entities.Finance.PayrollPeriod> PayrollPeriods => Set<global::LibraryERP.Domain.Entities.Finance.PayrollPeriod>();
    public DbSet<global::LibraryERP.Domain.Entities.Finance.EmployeeSalaryRecord> EmployeeSalaryRecords => Set<global::LibraryERP.Domain.Entities.Finance.EmployeeSalaryRecord>();
    public DbSet<global::LibraryERP.Domain.Entities.Finance.Payslip> Payslips => Set<global::LibraryERP.Domain.Entities.Finance.Payslip>();
    public DbSet<global::LibraryERP.Domain.Entities.Messaging.Conversation> Conversations => Set<global::LibraryERP.Domain.Entities.Messaging.Conversation>();
    public DbSet<global::LibraryERP.Domain.Entities.Messaging.ConversationParticipant> ConversationParticipants => Set<global::LibraryERP.Domain.Entities.Messaging.ConversationParticipant>();
    public DbSet<global::LibraryERP.Domain.Entities.Messaging.Message> Messages => Set<global::LibraryERP.Domain.Entities.Messaging.Message>();
    public DbSet<global::LibraryERP.Domain.Entities.Notifications.UserNotification> UserNotifications => Set<global::LibraryERP.Domain.Entities.Notifications.UserNotification>();
    public DbSet<global::LibraryERP.Domain.Entities.Files.FileAsset> FileAssets => Set<global::LibraryERP.Domain.Entities.Files.FileAsset>();
    public DbSet<global::LibraryERP.Domain.Entities.Devices.Device> Devices => Set<global::LibraryERP.Domain.Entities.Devices.Device>();
    public DbSet<global::LibraryERP.Domain.Entities.Devices.Camera> Cameras => Set<global::LibraryERP.Domain.Entities.Devices.Camera>();
    public DbSet<global::LibraryERP.Domain.Entities.Devices.DeviceCommand> DeviceCommands => Set<global::LibraryERP.Domain.Entities.Devices.DeviceCommand>();
    public DbSet<global::LibraryERP.Domain.Entities.Devices.SecurityIncident> SecurityIncidents => Set<global::LibraryERP.Domain.Entities.Devices.SecurityIncident>();
    public DbSet<global::LibraryERP.Domain.Entities.Devices.VideoEvidenceClip> VideoEvidenceClips => Set<global::LibraryERP.Domain.Entities.Devices.VideoEvidenceClip>();
    public DbSet<global::LibraryERP.Domain.Entities.Facilities.Resource> Resources => Set<global::LibraryERP.Domain.Entities.Facilities.Resource>();
    public DbSet<global::LibraryERP.Domain.Entities.Facilities.ResourceReservation> ResourceReservations => Set<global::LibraryERP.Domain.Entities.Facilities.ResourceReservation>();
    public DbSet<global::LibraryERP.Domain.Entities.Audit.ActivityEvent> ActivityEvents => Set<global::LibraryERP.Domain.Entities.Audit.ActivityEvent>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        // The approved SQL schema has 79 FK property sets without a matching leading index.
        // Do not let EF add 79 implicit indexes that are not in the reviewed SQL design.
        // Add any future FK index explicitly after query-plan/workload review.
        configurationBuilder.Conventions.Remove<ForeignKeyIndexConvention>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryErpDbContext).Assembly);
    }
}
