#!/usr/bin/env python3
"""Static source validation for LibraryERP.Infrastructure against Domain v0.4 metadata."""
from __future__ import annotations
import hashlib, json, re, sys, xml.etree.ElementTree as ET
from pathlib import Path
ROOT = Path(__file__).resolve().parents[1]
REPO = ROOT.parent
DOMAIN = REPO / "LibraryERP.Domain"
errors: list[str] = []
def check(ok: bool, message: str) -> None:
    if not ok: errors.append(message)
model = json.loads((DOMAIN / "docs/SqlSchemaModel.json").read_text(encoding="utf-8"))
catalog = json.loads((DOMAIN / "docs/Sql-Persistence-Catalog.json").read_text(encoding="utf-8"))
config_files = sorted((ROOT / "Persistence/Configurations").rglob("*Configuration.cs"))
check(len(config_files) == 67, f"Expected 67 explicit configurations, found {len(config_files)}.")
all_text = "\n".join(path.read_text(encoding="utf-8") for path in config_files)
csproj = ROOT / "LibraryERP.Infrastructure.csproj"
csproj_text = csproj.read_text(encoding="utf-8")
ET.parse(csproj)
check('<TargetFramework>net8.0</TargetFramework>' in csproj_text, "Infrastructure must target net8.0.")
check('LibraryERP.Domain.csproj' in csproj_text, "Infrastructure must reference Domain.")
check('Microsoft.EntityFrameworkCore.SqlServer' in csproj_text, "SQL Server provider package reference missing.")
check('Version=' not in csproj_text, "Package versions must use central package management.")
check(all_text.count('.HasColumnName(') == 553, f"Expected 553 explicit column name mappings, found {all_text.count('.HasColumnName(')}.")
check(all_text.count('builder.HasKey(') == 67, f"Expected 67 PK configs, found {all_text.count('builder.HasKey(')}.")
check(all_text.count('builder.HasAlternateKey(') == 26, f"Expected 26 non-nullable alternate keys, found {all_text.count('builder.HasAlternateKey(')}.")
check(all_text.count('.HasConstraintName(') == 117, f"Expected 117 named relationships, found {all_text.count('.HasConstraintName(')}.")
check(all_text.count('.HasDefaultValueSql(') == 81, f"Expected 81 SQL defaults, found {all_text.count('.HasDefaultValueSql(')}.")
check(all_text.count('.IsRowVersion()') == 7, f"Expected 7 rowversion mappings, found {all_text.count('.IsRowVersion()')}.")
check(all_text.count('.HasConversion<byte>()') == 36, f"Expected 36 byte enum conversions, found {all_text.count('.HasConversion<byte>()')}.")
check(all_text.count('.HasCheckConstraint(') == 109, f"Expected 109 CHECK mappings, found {all_text.count('.HasCheckConstraint(')}.")
check(all_text.count('.UseIdentityColumn(1, 1)') == 60, f"Expected 60 identity mappings, found {all_text.count('.UseIdentityColumn(1, 1)')}.")
check(all_text.count('.HasDatabaseName(') == 59, f"Expected 59 named indexes, found {all_text.count('.HasDatabaseName(')}.")
check(all_text.count('.HasFilter(null)') == 2, f"Expected exactly 2 nullable-unique filter overrides, found {all_text.count('.HasFilter(null)')}.")
check('.OnDelete(DeleteBehavior.NoAction)' in all_text, "NoAction delete behavior mappings missing.")
check(all_text.count('.OnDelete(DeleteBehavior.NoAction)') == 117, f"Expected NoAction on all 117 relationships, found {all_text.count('.OnDelete(DeleteBehavior.NoAction)')}.")
check('ForeignKeyIndexConvention' in (ROOT / 'Persistence/LibraryErpDbContext.cs').read_text(encoding='utf-8'), "ForeignKeyIndexConvention suppression is missing.")
check(not re.search(r'HasDefaultValueSql\([^)]*,\s*"[A-Za-z0-9_]+' , all_text), "EF Core 10 named-default overload/pattern found.")
check(not re.search(r'net9\.0|net10\.0|Microsoft\.EntityFrameworkCore(?:\.SqlServer)?"?[^\n]*Version="(?:9|10)\.', '\n'.join(p.read_text(errors='ignore') for p in REPO.rglob('*') if p.is_file() and p.suffix in {'.csproj','.props','.targets','.json'})), "A newer .NET/EF Core target or package was detected.")
# Model/source provenance.
sql_source = ROOT / "docs/source" / model["sourceSql"]
check(sql_source.exists(), "Infrastructure source SQL copy is missing.")
if sql_source.exists(): check(hashlib.sha256(sql_source.read_bytes()).hexdigest() == model["sourceSqlSha256"], "Infrastructure SQL source hash mismatch.")
defaults = json.loads((ROOT / "docs/Sql-Defaults-Catalog.json").read_text(encoding="utf-8"))
check(defaults.get("count") == 81 and len(defaults.get("defaults", [])) == 81, "SQL default catalog must contain 81 entries.")
# Exact configuration class/table coverage.
for entity in model["entities"]:
    schema = entity["sqlTable"].split('.')[0]
    folder = ''.join(w[:1].upper()+w[1:] for w in re.findall(r'[A-Za-z0-9]+', schema))
    path = ROOT / f'Persistence/Configurations/{folder}/{entity["className"]}Configuration.cs'
    check(path.exists(), f'Missing configuration for {entity["sqlTable"]}.')
    if path.exists():
        text = path.read_text(encoding="utf-8")
        check(f'builder.ToTable("{entity["sqlTable"].split(".",1)[1]}", "{schema}"' in text, f'{entity["sqlTable"]}: schema/table mapping mismatch.')
        for col in entity["columns"]:
            check(f'.HasColumnName("{col["name"]}")' in text, f'{entity["sqlTable"]}.{col["name"]}: missing explicit column mapping.')
# Nullable principal-key correction.
file_config = (ROOT / 'Persistence/Configurations/Files/FileAssetConfiguration.cs').read_text(encoding='utf-8')
video_config = (ROOT / 'Persistence/Configurations/Devices/VideoEvidenceClipConfiguration.cs').read_text(encoding='utf-8')
role_config = (ROOT / 'Persistence/Configurations/Security/RoleConfiguration.cs').read_text(encoding='utf-8')
check('HasAlternateKey(e => new { e.TenantId, e.FileAssetId })' not in file_config, "FileAssets nullable TenantId must not be an EF alternate key.")
check('.HasFilter(null)' in file_config and 'UQ_FileAssets_Tenant_Id' in file_config, "FileAssets nullable UNIQUE semantics are not preserved.")
check('.HasFilter(null)' in role_config and 'UQ_Roles_Tenant_Code' in role_config, "Roles nullable UNIQUE semantics are not preserved.")
check('.HasForeignKey(e => e.FileAssetId)' in video_config and '.HasPrincipalKey(p => p.FileAssetId)' in video_config, "VideoEvidence/FileAsset EF navigation must use FileAssetId PK.")
check((ROOT / 'docs/Migration-SQL-Exceptions.md').exists(), "Migration exception guide missing.")
check((REPO / 'LibraryERP.MigrationsHost/Program.cs').exists(), "MigrationsHost verifier missing.")
# MigrationsHost Design package must retain compile assets.
host_project = (REPO / 'LibraryERP.MigrationsHost/LibraryERP.MigrationsHost.csproj').read_text(encoding="utf-8")
check('<IncludeAssets>' not in host_project or bool(re.search(r'<IncludeAssets>[^<]*\bcompile\b', host_project)), "MigrationsHost EF Design compile assets are excluded.")
result = {
    "status": "PASS_STATIC_INFRASTRUCTURE_CHECKS" if not errors else "FAIL",
    "entityConfigurations": len(config_files),
    "scalarColumns": 553,
    "primaryKeys": 67,
    "alternateKeys": 26,
    "foreignKeys": 117,
    "uniqueOnlyIndexes": 35,
    "standaloneIndexes": 24,
    "efModelIndexes": 59,
    "checkConstraints": 109,
    "sqlDefaultExpressions": 81,
    "identityColumns": 60,
    "rowVersionProperties": 7,
    "enumByteProperties": 36,
    "errors": errors,
}
print(json.dumps(result, indent=2))
if errors: raise SystemExit(1)
