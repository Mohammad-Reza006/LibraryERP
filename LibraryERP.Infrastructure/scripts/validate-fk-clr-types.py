#!/usr/bin/env python3
"""Verify SQL FK dependent/principal scalar CLR types are compatible."""
from pathlib import Path
import json, re
ROOT = Path(__file__).resolve().parents[2]
DOMAIN = ROOT / "LibraryERP.Domain"
model = json.loads((DOMAIN / "docs" / "SqlSchemaModel.json").read_text(encoding="utf-8"))
entities = {e["sqlTable"]: e for e in model["entities"]}
def properties(entity):
    path = DOMAIN / entity["namespace"].replace("LibraryERP.Domain.", "").replace(".", "/") / f'{entity["className"]}.cs'
    text = path.read_text(encoding="utf-8")
    return {name: typ.strip() for typ, name in re.findall(r'^\s*public\s+([^\r\n]+?)\s+(\w+)\s*\{\s*get;\s*set;\s*\}', text, re.M)}
errors = []
for fk in model["foreignKeys"]:
    child = properties(entities[fk["child"]])
    parent = properties(entities[fk["parent"]])
    for local, principal in zip(fk["localColumns"], fk["parentColumns"]):
        a, b = child.get(local), parent.get(principal)
        if a is None or b is None:
            errors.append(f'{fk["name"]}: missing property {local}/{principal}.')
        elif a.rstrip("?") != b.rstrip("?"):
            errors.append(f'{fk["name"]}: {fk["child"]}.{local} ({a}) != {fk["parent"]}.{principal} ({b}).')
result = {
    "status": "PASS_FK_CLR_TYPE_COMPATIBILITY" if not errors else "FAIL",
    "relationships": len(model["foreignKeys"]),
    "errors": errors,
}
print(json.dumps(result, indent=2))
if errors:
    raise SystemExit(1)
