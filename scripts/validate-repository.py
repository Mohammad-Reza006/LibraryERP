#!/usr/bin/env python3
"""Validate root monorepo structure and enforce the .NET 8-only policy."""
from __future__ import annotations
import json, re, sys, xml.etree.ElementTree as ET
from pathlib import Path, PurePosixPath
ROOT = Path(__file__).resolve().parents[1]
errors: list[str] = []

def check(ok: bool, message: str) -> None:
    if not ok:
        errors.append(message)

# Root SDK pin must remain on the .NET 8 line.
sdk = json.loads((ROOT / "global.json").read_text(encoding="utf-8"))
check(sdk.get("sdk", {}).get("version", "").startswith("8."), "global.json must pin an .NET 8 SDK.")
check(sdk.get("sdk", {}).get("rollForward") == "latestFeature", "SDK roll-forward must remain within the selected .NET 8 feature band.")

# Every actual project in the repository must target net8.0, and package versions stay centrally managed.
expected_project_names = {
    "LibraryERP.Domain",
    "LibraryERP.Infrastructure",
    "LibraryERP.Application",
    "LibraryERP.Web",
    "LibraryERP.MigrationsHost",
    "LibraryERP.Application.Tests",
    "LibraryERP.Web.Tests",
}
projects = list(ROOT.glob("LibraryERP.*/*.csproj"))
actual_project_names = {project.parent.name for project in projects}
check("LibraryERP.Domain" in actual_project_names, "The implemented Domain project is missing.")
check("LibraryERP.Infrastructure" in actual_project_names, "The implemented Infrastructure project is missing.")
check("LibraryERP.MigrationsHost" in actual_project_names, "The tooling-only MigrationsHost project is missing.")
check(actual_project_names == expected_project_names, f"Expected exactly the seven production/test projects; found {sorted(actual_project_names)}.")
check(actual_project_names.issubset(expected_project_names), f"Unexpected project folder(s): {sorted(actual_project_names - expected_project_names)}.")
expected_references = {
    "LibraryERP.Domain": set(),
    "LibraryERP.Application": {"LibraryERP.Domain"},
    "LibraryERP.Infrastructure": {"LibraryERP.Domain"},
    "LibraryERP.Web": {"LibraryERP.Application", "LibraryERP.Infrastructure"},
    "LibraryERP.MigrationsHost": {"LibraryERP.Infrastructure"},
    "LibraryERP.Application.Tests": {"LibraryERP.Application"},
    "LibraryERP.Web.Tests": {"LibraryERP.Web"},
}

def project_references(project: Path) -> set[str]:
    tree = ET.parse(project).getroot()
    return {
        PurePosixPath(reference.attrib["Include"].replace("\\", "/")).parent.name
        for reference in tree.iter("ProjectReference")
    }

for project in projects:
    tree = ET.parse(project).getroot()
    frameworks = [x.text for x in tree.iter("TargetFramework")]
    check(frameworks == ["net8.0"], f"{project.relative_to(ROOT)} must target only net8.0.")
    check(not list(tree.iter("TargetFrameworks")), f"{project.relative_to(ROOT)} must not multi-target.")
    project_name = project.parent.name
    check(
        project_references(project) == expected_references.get(project_name, set()),
        f"{project.relative_to(ROOT)} project references must be exactly {sorted(expected_references.get(project_name, set()))}; "
        f"found {sorted(project_references(project))}.",
    )

# Project-reference graph must be acyclic.
graph = {project.parent.name: project_references(project) for project in projects}
visiting: set[str] = set()
visited: set[str] = set()

def visit(project_name: str) -> bool:
    if project_name in visiting:
        return False
    if project_name in visited:
        return True
    visiting.add(project_name)
    for referenced in graph.get(project_name, set()):
        if not visit(referenced):
            return False
    visiting.remove(project_name)
    visited.add(project_name)
    return True

for project_name in graph:
    check(visit(project_name), f"Circular project dependency detected involving {project_name}.")

props = ET.parse(ROOT / "Directory.Packages.props").getroot()
for package in props.iter("PackageVersion"):
    package_name = package.attrib.get("Include", "")
    if package_name.startswith("Microsoft.EntityFrameworkCore"):
        check(package.attrib.get("Version") == "8.0.34", f"EF package {package_name} is not pinned to 8.0.34.")

build_targets = (ROOT / "Directory.Build.targets").read_text(encoding="utf-8")
check("EnforceLibraryErpNet8Only" in build_targets and "$(TargetFramework)" in build_targets, "The .NET 8-only build guard is missing.")
check("$(TargetFrameworks)" in build_targets, "The multi-targeting guard is missing.")

# The repository solution must include Domain and must not refer to unimplemented projects.
sln = (ROOT / "LibraryERP.sln").read_text(encoding="utf-8")
solution_entries = re.findall(r'Project\([^\n]+?\) = "([^"]+)", "([^"]+\.csproj)"', sln)
solution_paths = {entry[1].replace("\\", "/") for entry in solution_entries}
expected_solution_paths = {project.relative_to(ROOT).as_posix() for project in projects}
check("LibraryERP.Domain/LibraryERP.Domain.csproj" in solution_paths, "LibraryERP.sln does not include LibraryERP.Domain.")
check("LibraryERP.Infrastructure/LibraryERP.Infrastructure.csproj" in solution_paths, "LibraryERP.sln does not include Infrastructure.")
check("LibraryERP.MigrationsHost/LibraryERP.MigrationsHost.csproj" in solution_paths, "LibraryERP.sln does not include MigrationsHost.")
check(solution_paths == expected_solution_paths, f"Solution project entries differ from actual project files: {solution_paths} != {expected_solution_paths}.")

# All four layer folders exist; not-yet-implemented folders remain README-only, with no fake projects.
for layer in ["LibraryERP.Domain", "LibraryERP.Infrastructure", "LibraryERP.Application", "LibraryERP.Web"]:
    check((ROOT / layer).is_dir(), f"Missing expected layer folder {layer}.")

# Domain must not reference any other layer or EF Core packages.
domain_csproj = (ROOT / "LibraryERP.Domain" / "LibraryERP.Domain.csproj").read_text(encoding="utf-8")
check("<TargetFramework>net8.0</TargetFramework>" in domain_csproj, "Domain does not target net8.0.")
check("PackageReference" not in domain_csproj, "Domain must remain free of package dependencies.")
check("ProjectReference" not in domain_csproj, "Domain must not reference other application layers.")
infra_csproj = (ROOT / "LibraryERP.Infrastructure" / "LibraryERP.Infrastructure.csproj").read_text(encoding="utf-8")
check("LibraryERP.Domain.csproj" in infra_csproj, "Infrastructure must reference Domain.")
check("LibraryERP.Web.csproj" not in infra_csproj, "Infrastructure must not reference Web.")
check("Microsoft.EntityFrameworkCore.SqlServer" in infra_csproj, "Infrastructure SQL Server provider reference is missing.")
app_csproj = (ROOT / "LibraryERP.Application" / "LibraryERP.Application.csproj").read_text(encoding="utf-8")
check("LibraryERP.Domain.csproj" in app_csproj, "Application must reference Domain.")
check("LibraryERP.Infrastructure.csproj" not in app_csproj and "LibraryERP.Web.csproj" not in app_csproj, "Application must not reference Infrastructure or Web.")
web_csproj = (ROOT / "LibraryERP.Web" / "LibraryERP.Web.csproj").read_text(encoding="utf-8")
check("LibraryERP.Application.csproj" in web_csproj and "LibraryERP.Infrastructure.csproj" in web_csproj, "Web must reference Application and Infrastructure.")
check("LibraryERP.Domain.csproj" not in web_csproj, "Web must not reference Domain directly.")
host_csproj = (ROOT / "LibraryERP.MigrationsHost" / "LibraryERP.MigrationsHost.csproj").read_text(encoding="utf-8")
check("LibraryERP.Infrastructure.csproj" in host_csproj, "MigrationsHost must reference Infrastructure.")
check("Microsoft.EntityFrameworkCore.Design" in host_csproj, "MigrationsHost EF Design reference is missing.")

# Ensure no accidental credentials or local-only secrets are committed in textual project files.
secret_patterns = [re.compile(r"(?i)(password|pwd)\s*=\s*[^;\s]+"), re.compile(r"(?i)(api[_-]?key|client[_-]?secret)\s*[:=]\s*['\"][^'\"]{8,}")]
for path in ROOT.rglob("*"):
    if not path.is_file() or any(part in {".git", "bin", "obj"} for part in path.parts):
        continue
    if path.suffix.lower() not in {".cs", ".csproj", ".props", ".targets", ".json", ".yml", ".yaml", ".md", ".ps1", ".sh", ".txt"}:
        continue
    try:
        text = path.read_text(encoding="utf-8")
    except UnicodeDecodeError:
        continue
    for pattern in secret_patterns:
        check(not pattern.search(text), f"Possible committed secret in {path.relative_to(ROOT)}.")

result = {"status": "PASS_REPOSITORY_STRUCTURE" if not errors else "FAIL", "targetFramework": "net8.0", "projects": [p.relative_to(ROOT).as_posix() for p in projects], "fourLayerFoldersPresent": True, "unimplementedLayerFolders": [name for name in sorted(expected_project_names - actual_project_names)], "errors": errors}
print(json.dumps(result, indent=2))
if errors:
    raise SystemExit(1)
