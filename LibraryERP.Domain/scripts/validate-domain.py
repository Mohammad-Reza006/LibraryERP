#!/usr/bin/env python3
"""Deep static validation for the LibraryERP.Domain project against its SQL contract."""
from __future__ import annotations

import collections
import hashlib
import json
import re
import shutil
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DOCS = ROOT / "docs"
MODEL_PATH = DOCS / "SqlSchemaModel.json"
DICT_PATH = DOCS / "Status-Type-Dictionary-v0.4.md"
CATALOG_PATH = DOCS / "Sql-Persistence-Catalog.json"
CATALOG_MD = DOCS / "Sql-Persistence-Catalog.md"


def fail(message: str) -> None:
    raise SystemExit(f"FAIL: {message}")


def pascal_words(value: str) -> str:
    return "".join(w[:1].upper() + w[1:] for w in re.findall(r"[A-Za-z0-9]+", value))


def read_json(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8"))


def enum_rows_from_dictionary(dictionary: str):
    return re.findall(
        r"^\|\s*\d+\s*\|\s*`([^`]+)`\s*\|\s*`([^`:]+)\s*:\s*byte`\s*\|\s*(.*?)\s*\|",
        dictionary,
        re.MULTILINE,
    )


def property_declarations(text: str) -> list[tuple[str, str]]:
    # Handles ordinary scalar properties and global:: / ICollection<global::...> navs.
    return re.findall(
        r"^\s*public\s+([^\r\n]+?)\s+(\w+)\s*\{\s*get;\s*set;\s*\}",
        text,
        re.MULTILINE,
    )


def main() -> None:
    for required in (MODEL_PATH, DICT_PATH, CATALOG_PATH, CATALOG_MD):
        if not required.exists():
            fail(f"Missing required metadata: {required.relative_to(ROOT)}")

    model = read_json(MODEL_PATH)
    catalog = read_json(CATALOG_PATH)
    dictionary = DICT_PATH.read_text(encoding="utf-8")
    entities = model["entities"]
    foreign_keys = model["foreignKeys"]
    source_sql = ROOT / "docs" / "source" / model["sourceSql"]
    source_dict = ROOT / "docs" / "source" / model["statusDictionary"]
    if not source_sql.exists() or not source_dict.exists():
        fail("Missing exact source SQL or status dictionary provenance copy.")
    sql = source_sql.read_text(encoding="utf-8")

    if hashlib.sha256(source_sql.read_bytes()).hexdigest() != model["sourceSqlSha256"]:
        fail("SQL source hash differs from SqlSchemaModel.json.")
    if hashlib.sha256(source_dict.read_bytes()).hexdigest() != model["statusDictionarySha256"]:
        fail("Status dictionary source hash differs from SqlSchemaModel.json.")
    if hashlib.sha256(source_dict.read_bytes()).hexdigest() != hashlib.sha256(DICT_PATH.read_bytes()).hexdigest():
        fail("Status dictionary provenance copy differs from the working dictionary.")

    enum_rows = enum_rows_from_dictionary(dictionary)
    if len(enum_rows) != 35:
        fail(f"Expected 35 dictionary enums; found {len(enum_rows)}.")

    enum_map: dict[str, tuple[str, dict[str, int]]] = {}
    for field, enum_name, values_text in enum_rows:
        members = {
            name: int(value)
            for name, value in re.findall(r"([A-Za-z][A-Za-z0-9_]*)\s*=\s*(\d+)", values_text)
        }
        if not members:
            fail(f"No enum values parsed for {field}.")
        if len(set(members.values())) != len(members):
            fail(f"Duplicate numeric enum values for {field}.")
        enum_map[field] = (enum_name.strip(), members)
    enum_map["crm.CustomerProfiles.Gender"] = (
        "Gender", {"NotSpecified": 0, "Male": 1, "Female": 2, "Other": 3}
    )
    if len(enum_map) != 36:
        fail(f"Expected 36 enums including Gender; found {len(enum_map)}.")

    errors: list[str] = []
    entity_by_table = {e["sqlTable"]: e for e in entities}
    class_names = [e["className"] for e in entities]
    if len(entities) != 67 or len(entity_by_table) != 67:
        errors.append(f"Expected 67 unique entities/tables; got {len(entities)} entities and {len(entity_by_table)} tables.")
    if len(set(class_names)) != 67:
        errors.append("Entity class names are not globally unique.")

    sql_to_clr = {
        "uniqueidentifier": "Guid", "bigint": "long", "int": "int",
        "smallint": "short", "tinyint": "byte", "bit": "bool",
        "decimal": "decimal", "datetime2": "DateTime", "date": "DateOnly",
        "rowversion": "byte[]", "nvarchar": "string", "varchar": "string",
        "nchar": "string", "char": "string", "varbinary": "byte[]", "binary": "byte[]",
    }
    actual_total_columns = 0
    actual_total_properties = 0
    entity_text: dict[str, str] = {}
    entity_props: dict[str, dict[str, str]] = {}
    entity_files = list((ROOT / "Entities").rglob("*.cs"))

    # 1. Entity files, exact SQL scalar type/nullability, class/namespace, interfaces.
    for entity in entities:
        table = entity["sqlTable"]
        schema, table_name = table.split(".", 1)
        cls = entity["className"]
        expected_namespace = entity["namespace"]
        file_path = ROOT / "Entities" / pascal_words(schema) / f"{cls}.cs"
        if not file_path.exists():
            errors.append(f"Missing entity file for {table}: {file_path.relative_to(ROOT)}")
            continue
        text = file_path.read_text(encoding="utf-8")
        entity_text[table] = text
        if f"namespace {expected_namespace};" not in text:
            errors.append(f"{table}: namespace mismatch.")
        if not re.search(r"public\s+class\s+" + re.escape(cls) + r"\b", text):
            errors.append(f"{table}: class declaration missing.")

        props = property_declarations(text)
        prop_names = [name for _, name in props]
        if len(prop_names) != len(set(prop_names)):
            duplicates = [n for n, c in collections.Counter(prop_names).items() if c > 1]
            errors.append(f"{table}: duplicate properties {duplicates}.")
        prop_map = {name: typ for typ, name in props}
        entity_props[table] = prop_map
        actual_total_properties += len(prop_map)

        columns = entity["columns"]
        actual_total_columns += len(columns)
        expected_scalar_names = {c["name"] for c in columns}
        missing_scalar = expected_scalar_names - set(prop_map)
        if missing_scalar:
            errors.append(f"{table}: missing scalar properties {sorted(missing_scalar)}.")

        for column in columns:
            field = f"{schema}.{table_name}.{column['name']}"
            base_type = sql_to_clr.get(column["sqlType"].split("(", 1)[0])
            if base_type is None:
                errors.append(f"{field}: unmapped SQL type {column['sqlType']}.")
                continue
            enum_data = enum_map.get(field)
            if enum_data:
                base_type = enum_data[0]
            expected_type = base_type + ("?" if column["nullable"] else "")
            actual_type = prop_map.get(column["name"])
            if actual_type != expected_type:
                errors.append(f"{field}: expected C# {expected_type}, found {actual_type}.")

        # Verify generated primary-key comment and all PK properties exist.
        pk_comment = re.search(r"SQL primary key:\s*([^.]*)\.", text)
        if not pk_comment:
            errors.append(f"{table}: primary-key source comment missing.")
        else:
            comment_columns = [x.strip() for x in pk_comment.group(1).split(",")]
            if comment_columns != entity["primaryKey"]:
                errors.append(f"{table}: primary-key comment {comment_columns} differs from model {entity['primaryKey']}.")
            for pk_col in entity["primaryKey"]:
                if pk_col not in prop_map:
                    errors.append(f"{table}: primary-key property {pk_col} missing.")

        expected_interfaces = set()
        tenant_col = next((c for c in columns if c["name"] == "TenantId"), None)
        if tenant_col:
            expected_interfaces.add("IGlobalOrTenantScoped" if tenant_col["nullable"] else "ITenantOwned")
        if any(c["name"] == "IsDeleted" for c in columns):
            expected_interfaces.add("ISoftDeletable")
        if any(c["name"] == "RowVersion" for c in columns):
            expected_interfaces.add("IConcurrencyTracked")
        class_line = re.search(r"public\s+class\s+" + re.escape(cls) + r"([^\n]*)", text)
        implemented = set(re.findall(r"\b(I\w+)", class_line.group(1))) if class_line else set()
        if implemented != expected_interfaces:
            errors.append(f"{table}: marker interfaces expected {expected_interfaces}, found {implemented}.")

    if len(entity_files) != 67:
        errors.append(f"Expected 67 entity source files; found {len(entity_files)}.")
    if actual_total_columns != 553 or model.get("columnCount") != 553:
        errors.append(f"Expected 553 SQL scalar columns; found {actual_total_columns} in entities and {model.get('columnCount')} in model.")

    # 2. Every FK must have exact dependent and inverse property types, not only comments.
    if len(foreign_keys) != 117:
        errors.append(f"Expected 117 active FKs; found {len(foreign_keys)}.")
    expected_nav_property_names: dict[str, set[str]] = collections.defaultdict(set)
    for fk in foreign_keys:
        child = entity_by_table.get(fk["child"])
        parent = entity_by_table.get(fk["parent"])
        if child is None or parent is None:
            errors.append(f"{fk['name']}: child or parent table missing from model.")
            continue
        child_props = entity_props.get(fk["child"], {})
        parent_props = entity_props.get(fk["parent"], {})
        child_type = f"global::{parent['namespace']}.{parent['className']}" + ("?" if fk["isOptional"] else "")
        inverse_type = f"ICollection<global::{child['namespace']}.{child['className']}>"
        if child_props.get(fk["navigation"]) != child_type:
            errors.append(f"{fk['name']}: dependent nav expected {child_type}, found {child_props.get(fk['navigation'])}.")
        if parent_props.get(fk["inverseNavigation"]) != inverse_type:
            errors.append(f"{fk['name']}: inverse nav expected {inverse_type}, found {parent_props.get(fk['inverseNavigation'])}.")
        expected_nav_property_names[fk["child"]].add(fk["navigation"])
        expected_nav_property_names[fk["parent"]].add(fk["inverseNavigation"])

        local_cols = {c["name"]: c for c in child["columns"]}
        parent_cols = {c["name"]: c for c in parent["columns"]}
        # SQL type equality is not enough for EF relationships: dependent and principal
        # CLR key property types must also match (nullable wrappers may differ).
        for local_name, principal_name in zip(fk["localColumns"], fk["parentColumns"]):
            local_clr = child_props.get(local_name)
            principal_clr = parent_props.get(principal_name)
            if local_clr and principal_clr and local_clr.rstrip("?") != principal_clr.rstrip("?"):
                errors.append(
                    f"{fk['name']}: FK CLR property type mismatch "
                    f"{local_name} ({local_clr}) != {principal_name} ({principal_clr})."
                )
        if len(fk["localColumns"]) != len(fk["parentColumns"]):
            errors.append(f"{fk['name']}: FK column arity mismatch.")
        for local, principal in zip(fk["localColumns"], fk["parentColumns"]):
            if local not in local_cols or principal not in parent_cols:
                errors.append(f"{fk['name']}: FK column missing in schema model.")
            elif local_cols[local]["sqlType"] != parent_cols[principal]["sqlType"]:
                errors.append(f"{fk['name']}: SQL type mismatch {local_cols[local]['sqlType']} != {parent_cols[principal]['sqlType']}.")

    if actual_total_properties != 553 + (2 * len(foreign_keys)):
        errors.append(f"Expected {553 + (2 * len(foreign_keys))} public scalar/navigation properties; found {actual_total_properties}.")

    # 3. Enum files, exact numeric values, and equality with SQL CHECK constraints.
    enum_files = list((ROOT / "Enums").rglob("*.cs"))
    if len(enum_files) != 36:
        errors.append(f"Expected 36 enum files; found {len(enum_files)}.")
    for field, (enum_name, expected_values) in enum_map.items():
        schema, table_name, column = field.split(".")
        enum_path = ROOT / "Enums" / pascal_words(schema) / f"{enum_name}.cs"
        if not enum_path.exists():
            errors.append(f"Missing enum file for {field}: {enum_path.relative_to(ROOT)}.")
            continue
        enum_text = enum_path.read_text(encoding="utf-8")
        if not re.search(r"public\s+enum\s+" + re.escape(enum_name) + r"\s*:\s*byte", enum_text):
            errors.append(f"{field}: enum is not byte-backed.")
        actual_values = {
            name: int(value)
            for name, value in re.findall(r"^\s*(\w+)\s*=\s*(\d+)\s*,?$", enum_text, re.MULTILINE)
        }
        if actual_values != expected_values:
            errors.append(f"{field}: C# enum values differ from approved dictionary.")
        check_name = "CK_CustomerProfiles_Gender" if field == "crm.CustomerProfiles.Gender" else f"CK_Code_{table_name}_{column}"
        check = re.search(
            r"CONSTRAINT\s+" + re.escape(check_name) + r"\s+CHECK\s*\(\s*" + re.escape(column) + r"\s+IN\s*\(([^)]*)\)",
            sql,
            re.IGNORECASE | re.DOTALL,
        )
        if not check:
            errors.append(f"{field}: expected SQL CHECK {check_name} not found.")
        else:
            sql_values = {int(x.strip()) for x in check.group(1).split(",") if x.strip().isdigit()}
            enum_values = set(expected_values.values())
            if sql_values != enum_values:
                errors.append(f"{field}: SQL CHECK values {sql_values} differ from enum values {enum_values}.")

    # Tenant status is intentionally byte, and its existing SQL constraint remains 1..4.
    tenant = entity_by_table.get("platform.Tenants")
    tenant_status_type = entity_props.get("platform.Tenants", {}).get("Status")
    if tenant_status_type != "byte":
        errors.append(f"platform.Tenants.Status must remain byte until meanings are confirmed; found {tenant_status_type}.")
    if not re.search(r"CONSTRAINT\s+CK_Tenants_Status\s+CHECK\s*\(\s*Status\s+IN\s*\(\s*1\s*,\s*2\s*,\s*3\s*,\s*4\s*\)", sql, re.I | re.S):
        errors.append("Existing Tenant status constraint (1,2,3,4) was not preserved.")

    # 4. Persistence catalog correctness — catches the previous empty-PK-column documentation defect.
    if len(catalog.get("primaryKeys", [])) != 67:
        errors.append("Persistence catalog must contain 67 PK entries.")
    for pk in catalog.get("primaryKeys", []):
        entity = entity_by_table.get(pk["table"])
        if entity is None or pk.get("columns") != entity["primaryKey"] or not pk.get("columns"):
            errors.append(f"Persistence catalog primary-key columns incorrect for {pk['table']}.")
    if len(catalog.get("uniqueConstraints", [])) != 61:
        errors.append("Persistence catalog unique-constraint count mismatch.")
    if len(catalog.get("checkConstraints", [])) != 109:
        errors.append("Persistence catalog CHECK count mismatch.")
    for check in catalog.get("checkConstraints", []):
        if "definition" not in check or not check.get("columns"):
            errors.append(f"Persistence catalog CHECK metadata incomplete: {check.get('name')}.")
    if len(catalog.get("foreignKeys", [])) != 117 or len(catalog.get("standaloneIndexes", [])) != 24:
        errors.append("Persistence catalog FK/index counts mismatch.")
    model_fk_signatures = {
        (fk["child"], fk["name"], tuple(fk["localColumns"]), fk["parent"], tuple(fk["parentColumns"]))
        for fk in foreign_keys
    }
    catalog_fk_signatures = {
        (fk["child"], fk["name"], tuple(fk["localColumns"]), fk["parent"], tuple(fk["parentColumns"]))
        for fk in catalog.get("foreignKeys", [])
    }
    if model_fk_signatures != catalog_fk_signatures:
        errors.append("Persistence catalog foreign keys differ from the schema model.")
    for check in catalog.get("checkConstraints", []):
        if not re.search(r"CONSTRAINT\s+" + re.escape(check["name"]) + r"\s+CHECK\s*\(", sql, re.I | re.S):
            errors.append(f"Persistence catalog CHECK not found in source SQL: {check['name']}.")

    # 5. Project/build structure and architecture boundary.
    csproj_path = ROOT / "LibraryERP.Domain.csproj"
    tree = ET.parse(csproj_path)
    csproj_text = csproj_path.read_text(encoding="utf-8")
    if "<TargetFramework>net8.0</TargetFramework>" not in csproj_text:
        errors.append("Domain does not target net8.0.")
    if "<Nullable>enable</Nullable>" not in csproj_text:
        errors.append("Nullable reference types are not enabled.")
    if re.search(r"PackageReference[^>]*(?:EntityFrameworkCore|Microsoft\.Data\.SqlClient)", csproj_text, re.I):
        errors.append("Domain project must not reference EF Core or SQL client packages.")
    if re.search(r"ProjectReference", csproj_text, re.I):
        errors.append("Domain project must not reference other application layers.")
    solution_path = ROOT.parent / "LibraryERP.sln"
    if not solution_path.exists():
        errors.append("Repository-root LibraryERP.sln is missing.")
    else:
        sln_text = solution_path.read_text(encoding="utf-8")
        expected_project_path = r'LibraryERP.Domain\LibraryERP.Domain.csproj'
        if expected_project_path not in sln_text or '"LibraryERP.Domain"' not in sln_text:
            errors.append("Repository solution does not reference LibraryERP.Domain at its expected path.")
    if not csproj_path.exists():
        errors.append("LibraryERP.Domain.csproj is missing.")
    if len(list((ROOT / "Common" / "Interfaces").glob("*.cs"))) != 4:
        errors.append("Expected exactly four common Domain interfaces.")

    # Ensure no EF persistence attributes/packages leaked into Domain source.
    for path in list(ROOT.rglob("*.cs")):
        text = path.read_text(encoding="utf-8")
        if "Microsoft.EntityFrameworkCore" in text or "System.ComponentModel.DataAnnotations.Schema" in text:
            errors.append(f"Persistence framework/annotation leaked into Domain: {path.relative_to(ROOT)}.")
        if re.search(r"\[(?:Key|Column|Table|ForeignKey|Index)\b", text):
            errors.append(f"Persistence attribute leaked into Domain: {path.relative_to(ROOT)}.")

    # 6. Lexical checks; explicitly not a Roslyn compiler substitute.
    lexical_errors = []
    try:
        from pygments import lex
        from pygments.lexers import CSharpLexer
        from pygments.token import Error
        for path in ROOT.rglob("*.cs"):
            for token_type, value in lex(path.read_text(encoding="utf-8"), CSharpLexer()):
                if token_type in Error:
                    lexical_errors.append((str(path.relative_to(ROOT)), value))
    except ImportError:
        lexical_errors = [("validator", "Pygments is unavailable; lexical check skipped")]
    if lexical_errors:
        errors.append(f"C# lexical errors: {lexical_errors[:10]}.")

    # Build availability is informational, never misreported as a compiler pass.
    import shutil as _shutil
    dotnet_available = _shutil.which("dotnet") is not None

    result = {
        "status": "PASS_DEEP_STATIC_SOURCE_CHECKS" if not errors else "FAIL",
        "targetFramework": "net8.0",
        "entities": len(entity_files),
        "sqlScalarColumnsMapped": actual_total_columns,
        "publicScalarAndNavigationProperties": actual_total_properties,
        "activeForeignKeys": len(foreign_keys),
        "dependentAndInverseNavigationPropertiesVerified": 2 * len(foreign_keys),
        "byteBackedEnums": len(enum_files),
        "dictionaryEnums": len(enum_rows),
        "genderEnum": True,
        "tenantStatusRemainsByte": tenant_status_type == "byte",
        "primaryKeyCatalogEntriesWithColumns": sum(bool(x.get("columns")) for x in catalog.get("primaryKeys", [])),
        "checkCatalogEntriesWithDefinitions": sum("definition" in x for x in catalog.get("checkConstraints", [])),
        "efCoreDependencies": 0,
        "dotnetSdkAvailable": dotnet_available,
        "dotnetBuildExecuted": False,
        "csharpLexicalErrors": len(lexical_errors),
        "errors": errors,
    }
    (DOCS / "Static-Validation-Report.json").write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(result, indent=2))
    if errors:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
