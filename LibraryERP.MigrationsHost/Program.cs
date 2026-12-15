using LibraryERP.Domain.Entities.Files;
using LibraryERP.Domain.Entities.Security;
using LibraryERP.Domain.Entities.Shop;
using LibraryERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Infrastructure;

if (!args.Contains("--verify-model", StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine("LibraryERP MigrationsHost. Use --verify-model to build and inspect the EF model without connecting to SQL Server.");
    return 0;
}

try
{
    // Building DbContext.Model does not open a SQL connection; the connection string is a placeholder.
    var options = new DbContextOptionsBuilder<LibraryErpDbContext>()
        .UseSqlServer("Server=localhost;Database=LibraryERP_ModelVerification;Integrated Security=True;TrustServerCertificate=True")
        .Options;

    using var context = new LibraryErpDbContext(options);

// Use the design-time model because it retains relational configuration metadata,
// including check constraints, required by this verification program.
    var model = context.GetService<IDesignTimeModel>().Model;
    var entityTypes = model.GetEntityTypes().ToArray();
    var properties = entityTypes.SelectMany(entity => entity.GetProperties()).ToArray();
    var keys = entityTypes.SelectMany(entity => entity.GetKeys()).ToArray();
    var foreignKeys = entityTypes.SelectMany(entity => entity.GetForeignKeys()).ToArray();
    var indexes = entityTypes.SelectMany(entity => entity.GetIndexes()).ToArray();
    var checkConstraints = entityTypes.SelectMany(entity => entity.GetCheckConstraints()).ToArray();

    var alternateKeys = keys.Count(key => !key.IsPrimaryKey());
    var uniqueIndexes = indexes.Count(index => index.IsUnique);
    var sqlDefaults = properties.Count(property => property.GetDefaultValueSql() is not null);
    var rowVersions = properties.Count(property => property.IsConcurrencyToken &&
        property.ValueGenerated == ValueGenerated.OnAddOrUpdate && property.ClrType == typeof(byte[]));
    var identityColumns = properties.Count(property =>
        property.GetValueGenerationStrategy() == SqlServerValueGenerationStrategy.IdentityColumn);
    var enumByteProperties = properties.Count(property => property.ClrType.IsEnum &&
        property.GetTypeMapping().Converter?.ProviderClrType == typeof(byte));
    var shadowProperties = properties.Count(property => property.IsShadowProperty());
    var alternateKeyPropertiesAreNonNullable = keys.Where(key => !key.IsPrimaryKey())
        .SelectMany(key => key.Properties).All(property => !property.IsNullable);

    var fileAssetType = model.FindEntityType(typeof(FileAsset));
    var roleType = model.FindEntityType(typeof(Role));
    var fileAssetTenantIdNullable = fileAssetType?.FindProperty(nameof(FileAsset.TenantId))?.IsNullable == true;
    var fileAssetHasNoTenantAlternateKey = fileAssetType is not null &&
        fileAssetType.GetKeys().All(key => key.Properties.All(property => property.Name != nameof(FileAsset.TenantId)));
    var fileAssetUniqueIndexHasNoFilter = fileAssetType?.GetIndexes().SingleOrDefault(index =>
        index.GetDatabaseName() == "UQ_FileAssets_Tenant_Id") is { IsUnique: true } fileAssetIndex && fileAssetIndex.GetFilter() is null;
    var roleUniqueIndexHasNoFilter = roleType?.GetIndexes().SingleOrDefault(index =>
        index.GetDatabaseName() == "UQ_Roles_Tenant_Code") is { IsUnique: true } roleIndex && roleIndex.GetFilter() is null;

    var videoEvidenceType = model.FindEntityType(typeof(global::LibraryERP.Domain.Entities.Devices.VideoEvidenceClip));
    var videoEvidenceFileAssetFk = videoEvidenceType?.GetForeignKeys().SingleOrDefault(foreignKey =>
        foreignKey.GetConstraintName() == "FK_VideoEvidence_FileTenant");
    var videoEvidenceFileAssetUsesPrimaryKey = videoEvidenceFileAssetFk is not null &&
        videoEvidenceFileAssetFk.Properties.Select(property => property.Name).SequenceEqual(new[] { nameof(FileAsset.FileAssetId) }) &&
        videoEvidenceFileAssetFk.PrincipalKey.Properties.Select(property => property.Name).SequenceEqual(new[] { nameof(FileAsset.FileAssetId) });

    var fulfillmentType = model.FindEntityType(typeof(OrderFulfillment))?.FindProperty(nameof(OrderFulfillment.FulfillmentType));
    var orderType = model.FindEntityType(typeof(global::LibraryERP.Domain.Entities.Shop.Order))?.FindProperty(nameof(global::LibraryERP.Domain.Entities.Shop.Order.FulfillmentMethod));
    var fulfillmentClrTypesMatch = fulfillmentType is not null && orderType is not null && fulfillmentType.ClrType == orderType.ClrType;

    static Type UnderlyingNullableType(Type type) => Nullable.GetUnderlyingType(type) ?? type;
    var foreignKeyClrTypesMatch = foreignKeys.All(foreignKey =>
        foreignKey.Properties.Select(property => UnderlyingNullableType(property.ClrType))
            .SequenceEqual(foreignKey.PrincipalKey.Properties.Select(property => UnderlyingNullableType(property.ClrType))));

    var checks = new Dictionary<string, object>
    {
        ["EntityTypes"] = entityTypes.Length,
        ["ScalarProperties"] = properties.Length,
        ["PrimaryKeys"] = keys.Count(key => key.IsPrimaryKey()),
        ["AlternateKeys"] = alternateKeys,
        ["ForeignKeys"] = foreignKeys.Length,
        ["Indexes"] = indexes.Length,
        ["UniqueIndexes"] = uniqueIndexes,
        ["CheckConstraints"] = checkConstraints.Length,
        ["SqlDefaultExpressions"] = sqlDefaults,
        ["IdentityColumns"] = identityColumns,
        ["RowVersionProperties"] = rowVersions,
        ["EnumByteProperties"] = enumByteProperties,
        ["ShadowProperties"] = shadowProperties,
        ["AlternateKeyPropertiesAreNonNullable"] = alternateKeyPropertiesAreNonNullable,
        ["FileAssetTenantIdNullable"] = fileAssetTenantIdNullable,
        ["FileAssetTenantUniqueIsIndexNotAlternateKey"] = fileAssetHasNoTenantAlternateKey && fileAssetUniqueIndexHasNoFilter,
        ["RoleTenantUniqueIndexHasNoFilter"] = roleUniqueIndexHasNoFilter,
        ["VideoEvidenceFileAssetNavigationUsesPrimaryKey"] = videoEvidenceFileAssetUsesPrimaryKey,
        ["FulfillmentKeyClrTypesMatch"] = fulfillmentClrTypesMatch,
        ["AllForeignKeyClrTypesMatch"] = foreignKeyClrTypesMatch
    };

    foreach (var item in checks)
    {
        Console.WriteLine($"{item.Key}: {item.Value}");
    }

    var passed = entityTypes.Length == 67 &&
        properties.Length == 553 &&
        keys.Count(key => key.IsPrimaryKey()) == 67 &&
        alternateKeys == 26 &&
        foreignKeys.Length == 117 &&
        indexes.Length == 59 &&
        uniqueIndexes == 45 &&
        checkConstraints.Length == 109 &&
        sqlDefaults == 81 &&
        identityColumns == 60 &&
        rowVersions == 7 &&
        enumByteProperties == 36 &&
        shadowProperties == 0 &&
        alternateKeyPropertiesAreNonNullable &&
        fileAssetTenantIdNullable &&
        fileAssetHasNoTenantAlternateKey &&
        fileAssetUniqueIndexHasNoFilter &&
        roleUniqueIndexHasNoFilter &&
        videoEvidenceFileAssetUsesPrimaryKey &&
        fulfillmentClrTypesMatch &&
        foreignKeyClrTypesMatch;

    if (!passed)
    {
        Console.Error.WriteLine("EF model verification FAILED. Compare the values above with the approved v0.4 inventory.");
        return 1;
    }

    Console.WriteLine("EF model verification succeeded.");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine("EF model verification failed:");
    Console.Error.WriteLine(exception);
    return 1;
}
