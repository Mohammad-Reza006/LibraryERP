#!/usr/bin/env python3
"""Rebuild primary-key and CHECK-constraint details in the Domain persistence catalog."""
from __future__ import annotations

import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DOCS = ROOT / "docs"
MODEL = json.loads((DOCS / "SqlSchemaModel.json").read_text(encoding="utf-8"))
CATALOG_PATH = DOCS / "Sql-Persistence-Catalog.json"
CATALOG = json.loads(CATALOG_PATH.read_text(encoding="utf-8"))
SQL_PATH = DOCS / "source" / MODEL["sourceSql"]
SQL = SQL_PATH.read_text(encoding="utf-8")


def extract_parenthesized(text: str, open_pos: int) -> tuple[str, int]:
    """Return text inside balanced parentheses, respecting SQL string literals."""
    if text[open_pos] != "(":
        raise ValueError("open_pos must point to an opening parenthesis")
    depth = 0
    in_string = False
    i = open_pos
    while i < len(text):
        ch = text[i]
        if ch == "'":
            if in_string and i + 1 < len(text) and text[i + 1] == "'":
                i += 2
                continue
            in_string = not in_string
        elif not in_string:
            if ch == "(":
                depth += 1
            elif ch == ")":
                depth -= 1
                if depth == 0:
                    return text[open_pos + 1:i].strip(), i + 1
        i += 1
    raise ValueError(f"Unclosed SQL parentheses at offset {open_pos}")


# The generated schema model is the source for each entity's PK property list.
entity_by_table = {entity["sqlTable"]: entity for entity in MODEL["entities"]}
for pk in CATALOG["primaryKeys"]:
    entity = entity_by_table.get(pk["table"])
    if entity is None:
        raise ValueError(f"Primary key refers to unknown table: {pk['table']}")
    pk["columns"] = entity["primaryKey"]

# Add the actual SQL CHECK expression and referenced columns to each check entry.
for check in CATALOG["checkConstraints"]:
    table = check["table"]
    entity = entity_by_table.get(table)
    if entity is None:
        raise ValueError(f"CHECK constraint refers to unknown table: {table}")
    pattern = re.compile(
        r"CONSTRAINT\s+" + re.escape(check["name"]) + r"\s+CHECK\s*\(",
        re.IGNORECASE,
    )
    matches = list(pattern.finditer(SQL))
    if len(matches) != 1:
        raise ValueError(f"Expected one source definition for {check['name']}; found {len(matches)}")
    opening = SQL.find("(", matches[0].start())
    expression, _ = extract_parenthesized(SQL, opening)
    # SQL column identifiers are selected from the actual table column inventory.
    referenced = []
    for col in entity["columns"]:
        if re.search(r"(?<![A-Za-z0-9_])" + re.escape(col["name"]) + r"(?![A-Za-z0-9_])", expression, re.IGNORECASE):
            referenced.append(col["name"])
    check["columns"] = referenced
    check["definition"] = expression

# Assert complete primary-key metadata and all CHECK expressions were recovered.
if len(CATALOG["primaryKeys"]) != 67 or any(not x["columns"] for x in CATALOG["primaryKeys"]):
    raise ValueError("Primary-key catalog is incomplete")
if len(CATALOG["checkConstraints"]) != 109 or any("definition" not in x for x in CATALOG["checkConstraints"]):
    raise ValueError("CHECK catalog is incomplete")

CATALOG_PATH.write_text(json.dumps(CATALOG, indent=2) + "\n", encoding="utf-8")

# Rebuild the human-readable catalog from the machine-readable catalog.
lines = [
    "# SQL Persistence Catalog — LibraryERP v0.4",
    "",
    f"Authoritative source: `{MODEL['sourceSql']}`. The following lists represent active objects after chronological processing of CREATE, ALTER ADD and DROP operations.",
    "",
    "## Final object counts",
    "",
    "| Object | Count |",
    "|---|---:|",
]
for label, key in [
    ("Schemas", None),
    ("Tables", None),
    ("Primary keys", "primaryKeys"),
    ("Unique constraints", "uniqueConstraints"),
    ("CHECK constraints", "checkConstraints"),
    ("Foreign keys", "foreignKeys"),
    ("Standalone indexes", "standaloneIndexes"),
]:
    if key is None:
        count = 18 if label == "Schemas" else 67
    else:
        count = len(CATALOG[key])
    lines.append(f"| {label} | {count} |")

lines += ["", "## Primary keys", "", "| Table | Constraint | Columns |", "|---|---|---|"]
for pk in CATALOG["primaryKeys"]:
    lines.append(f"| `{pk['table']}` | `{pk['name']}` | `{', '.join(pk['columns'])}` |")

lines += ["", "## Unique constraints", "", "| Table | Constraint | Columns |", "|---|---|---|"]
for uq in CATALOG["uniqueConstraints"]:
    lines.append(f"| `{uq['table']}` | `{uq['name']}` | `{', '.join(uq['columns'])}` |")

lines += ["", "## CHECK constraints", "", "| Table | Constraint | Columns | Definition |", "|---|---|---|---|"]
for ck in CATALOG["checkConstraints"]:
    definition = ck["definition"].replace("|", "\\|").replace("\n", " ")
    lines.append(f"| `{ck['table']}` | `{ck['name']}` | `{', '.join(ck['columns'])}` | `{definition}` |")

lines += ["", "## Foreign keys", "", "| Constraint | Dependent columns | Principal table | Principal columns |", "|---|---|---|---|"]
for fk in CATALOG["foreignKeys"]:
    lines.append(f"| `{fk['name']}` | `{', '.join(fk['localColumns'])}` | `{fk['parent']}` | `{', '.join(fk['parentColumns'])}` |")

lines += ["", "## Standalone indexes", "", "| Table | Index | Unique | Key columns | Filter | Included columns |", "|---|---|---:|---|---|---|"]
for idx in CATALOG["standaloneIndexes"]:
    filter_text = idx.get("filter") or ""
    include = ", ".join(idx.get("include") or [])
    lines.append(f"| `{idx['table']}` | `{idx['name']}` | {'Yes' if idx['unique'] else 'No'} | `{', '.join(idx['columns'])}` | `{filter_text}` | `{include}` |")

(DOCS / "Sql-Persistence-Catalog.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
print(json.dumps({
    "status": "PASS",
    "primaryKeysWithColumns": len(CATALOG["primaryKeys"]),
    "checkConstraintsWithDefinitions": len(CATALOG["checkConstraints"]),
    "foreignKeys": len(CATALOG["foreignKeys"]),
    "uniqueConstraints": len(CATALOG["uniqueConstraints"]),
    "standaloneIndexes": len(CATALOG["standaloneIndexes"]),
}, indent=2))
