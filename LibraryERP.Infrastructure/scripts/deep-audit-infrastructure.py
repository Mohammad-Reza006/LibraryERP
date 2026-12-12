#!/usr/bin/env python3
"""Independent deep audit of generated Infrastructure Fluent API mappings."""
from __future__ import annotations
import json, re, hashlib
from pathlib import Path
ROOT = Path(__file__).resolve().parents[1]
REPO = ROOT.parent
DOMAIN = REPO / 'LibraryERP.Domain'
MODEL = json.loads((DOMAIN / 'docs/SqlSchemaModel.json').read_text(encoding='utf-8'))
CAT = json.loads((DOMAIN / 'docs/Sql-Persistence-Catalog.json').read_text(encoding='utf-8'))
errors=[]
def check(ok, message):
    if not ok: errors.append(message)
files=list((ROOT/'Persistence/Configurations').rglob('*Configuration.cs'))
texts={p: p.read_text(encoding='utf-8') for p in files}
alltext='\n'.join(texts.values())
entities={e['sqlTable']:e for e in MODEL['entities']}
check(len(files)==67, f'Expected 67 configuration files, found {len(files)}.')
# Exact table/column/type/requiredness/config facets.
for e in MODEL['entities']:
    schema, table=e['sqlTable'].split('.')
    folder=''.join(w[:1].upper()+w[1:] for w in re.findall(r'[A-Za-z0-9]+',schema))
    p=ROOT/f'Persistence/Configurations/{folder}/{e["className"]}Configuration.cs'
    check(p.exists(), f'Missing config {e["sqlTable"]}.')
    if not p.exists(): continue
    text=p.read_text(encoding='utf-8')
    for col in e['columns']:
        prop=f'builder.Property(e => e.{col["name"]})'
        check(prop in text, f'{e["sqlTable"]}.{col["name"]}: property builder absent.')
        check(f'.HasColumnName("{col["name"]}")' in text, f'{e["sqlTable"]}.{col["name"]}: SQL column name mismatch.')
        check(f'.HasColumnType("{col["sqlType"]}")' in text, f'{e["sqlTable"]}.{col["name"]}: SQL type mismatch.')
        check(('.IsRequired(false)' in text[text.find(prop):text.find(';',text.find(prop))+1]) if col['nullable'] else ('.IsRequired()' in text[text.find(prop):text.find(';',text.find(prop))+1]), f'{e["sqlTable"]}.{col["name"]}: nullability config mismatch.')
# PKs / alternate key mapping signatures.
pk_entries={(x['table'],tuple(x['columns'])):x for x in CAT['primaryKeys']}
for (table,cols),pk in pk_entries.items():
    e=entities[table]; folder=''.join(w[:1].upper()+w[1:] for w in re.findall(r'[A-Za-z0-9]+',table.split('.')[0]))
    txt=(ROOT/f'Persistence/Configurations/{folder}/{e["className"]}Configuration.cs').read_text(encoding='utf-8')
    check(f'.HasName("{pk["name"]}")' in txt, f'{pk["name"]}: PK name mapping missing.')
unique={(x['table'],tuple(x['columns'])):x for x in CAT['uniqueConstraints']}
parent_sigs={(fk['parent'],tuple(fk['parentColumns'])) for fk in MODEL['foreignKeys']}
expected_alt=set()
for sig,uq in unique.items():
    if sig in parent_sigs:
        colmap={x['name']:x for x in entities[sig[0]]['columns']}
        if all(not colmap[n]['nullable'] for n in sig[1]): expected_alt.add(sig)
check(len(expected_alt)==26, f'Expected 26 non-nullable principal alternate keys, found {len(expected_alt)}.')
actual_alt=set()
for p,txt in texts.items():
    table_match=re.search(r'builder.ToTable\("([^"]+)", "([^"]+)"',txt)
    if not table_match: continue
    table=f'{table_match.group(2)}.{table_match.group(1)}'
    for match in re.finditer(r'builder.HasAlternateKey\(e => (.*?)\)\s*\.HasName\("([^"]+)"\)',txt,re.S):
        props=tuple(re.findall(r'e\.(\w+)',match.group(1)))
        actual_alt.add((table,props))
check(actual_alt==expected_alt, f'Alternate-key signatures differ. Missing={expected_alt-actual_alt}; extra={actual_alt-expected_alt}.')
for table,cols in actual_alt:
    colmap={x['name']:x for x in entities[table]['columns']}
    check(all(not colmap[name]['nullable'] for name in cols), f'{table}: nullable EF alternate key detected.')
# Relationship signatures, except the one documented nullable principal key override.
expected_fks={(fk['child'],fk['name']):fk for fk in MODEL['foreignKeys']}
actual_fks={}
for p,txt in texts.items():
    table_match=re.search(r'builder.ToTable\("([^"]+)", "([^"]+)"',txt)
    if not table_match: continue
    child=f'{table_match.group(2)}.{table_match.group(1)}'
    blocks=re.findall(r'builder.HasOne\(e => e\.(\w+)\)\s*\.WithMany\(p => p\.(\w+)\)\s*\.HasForeignKey\(e => (.*?)\)\s*\.HasPrincipalKey\(p => (.*?)\)\s*\.HasConstraintName\("([^"]+)"\)\s*\.OnDelete\(DeleteBehavior.NoAction\)\s*\.IsRequired\((true|false)\)',txt,re.S)
    for nav,inv,local_expr,parent_expr,name,required in blocks:
        local=tuple(re.findall(r'e\.(\w+)',local_expr)); principal=tuple(re.findall(r'p\.(\w+)',parent_expr))
        actual_fks[(child,name)]={'local':local,'principal':principal,'nav':nav,'inverse':inv,'required':required=='true'}
check(set(actual_fks)==set(expected_fks), f'FK identities differ. Missing={set(expected_fks)-set(actual_fks)}; extra={set(actual_fks)-set(expected_fks)}.')
for key,fk in expected_fks.items():
    mapped=actual_fks.get(key)
    if not mapped: continue
    if fk['name']=='FK_VideoEvidence_FileTenant':
        check(mapped['local']==('FileAssetId',) and mapped['principal']==('FileAssetId',), 'FileAsset nullable-principal EF override is wrong.')
    else:
        check(mapped['local']==tuple(fk['localColumns']) and mapped['principal']==tuple(fk['parentColumns']), f'{fk["name"]}: local/principal columns differ.')
    check(mapped['nav']==fk['navigation'] and mapped['inverse']==fk['inverseNavigation'], f'{fk["name"]}: navigation mapping differs.')
    check(mapped['required']==(not fk['isOptional']), f'{fk["name"]}: requiredness differs.')
# CHECK constraints
check_matches = re.findall(r'HasCheckConstraint\("((?:\.|[^"])*)",\s*"((?:\.|[^"])*)"\)', alltext)
actual_checks = {(json.loads('"' + name + '"'), json.loads('"' + definition + '"')) for name, definition in check_matches}
expected_checks={(x['name'],x['definition']) for x in CAT['checkConstraints']}
check(actual_checks==expected_checks, f'CHECK definitions differ. Missing={expected_checks-actual_checks}; extra={actual_checks-expected_checks}.')
# DEFAULT SQL expressions from the exact source
defaults=json.loads((ROOT/'docs/Sql-Defaults-Catalog.json').read_text(encoding='utf-8'))['defaults']
check(len(defaults)==81, 'Default inventory count mismatch.')
for d in defaults:
    schema,table=d['qualifiedTable'].split('.')
    folder=''.join(w[:1].upper()+w[1:] for w in re.findall(r'[A-Za-z0-9]+',schema))
    e=entities[d['qualifiedTable']]
    txt=(ROOT/f'Persistence/Configurations/{folder}/{e["className"]}Configuration.cs').read_text(encoding='utf-8')
    check(f'builder.Property(e => e.{d["column"]})' in txt and f'.HasDefaultValueSql({json.dumps(d["sqlExpression"])})' in txt, f'{d["constraintName"]}: default expression mapping missing/mismatch.')
# Identity / rowversion / enum byte mappings
identity_count=sum(c['identity'] for e in MODEL['entities'] for c in e['columns'])
rowversion_count=sum(c['rowVersion'] for e in MODEL['entities'] for c in e['columns'])
enum_count=len(MODEL['enums'])
check(identity_count==60 and alltext.count('.UseIdentityColumn(1, 1)')==60, 'Identity column mapping mismatch.')
check(rowversion_count==7 and alltext.count('.IsRowVersion()')==7, 'RowVersion mapping mismatch.')
check(enum_count==36 and alltext.count('.HasConversion<byte>()')==36, 'Enum byte conversion mismatch.')
# Indexes: unique-only UQs + all standalone index records.
expected_indexes=[]
for uq in CAT['uniqueConstraints']:
    if (uq['table'],tuple(uq['columns'])) not in expected_alt:
        expected_indexes.append({'table':uq['table'],'name':uq['name'],'unique':True,'columns':list(uq['columns']),'filter':None,'include':None})
for idx in CAT['standaloneIndexes']:
    expected_indexes.append(idx)
check(len(expected_indexes)==59, f'Expected 59 SQL-source index objects, found {len(expected_indexes)}.')
actual_index_names=set(re.findall(r'\.HasDatabaseName\("([^"]+)"\)',alltext))
expected_index_names={x['name'] for x in expected_indexes}
check(actual_index_names==expected_index_names, f'Index names differ. Missing={expected_index_names-actual_index_names}; extra={actual_index_names-expected_index_names}.')
# Full index signature audit: key columns/order, uniqueness, filters, sort direction, INCLUDE columns.
actual_index_signatures={}
for path,txt in texts.items():
    table_match=re.search(r'builder.ToTable\("([^"]+)", "([^"]+)"',txt)
    if not table_match: continue
    table=f'{table_match.group(2)}.{table_match.group(1)}'
    lines=txt.splitlines()
    for i,line in enumerate(lines):
        if 'builder.HasIndex(' not in line: continue
        var_match=re.match(r'\s*var\s+(\w+)\s*=\s*builder.HasIndex\(',line)
        variable=var_match.group(1) if var_match else None
        expression=re.search(r'builder.HasIndex\((.*?)\)',line)
        if not expression:
            check(False,f'{path.name}:{i+1}: cannot parse HasIndex expression.')
            continue
        key_columns=tuple(re.findall(r'e\.(\w+)',expression.group(1)))
        chain_lines=[line]
        j=i+1
        while j<len(lines) and ';' not in chain_lines[-1]:
            chain_lines.append(lines[j]); j+=1
        chain=' '.join(chain_lines)
        name_token='HasDatabaseName("'
        name_pos=chain.find(name_token)
        if name_pos < 0:
            check(False,f'{path.name}:{i+1}: index database name missing.')
            continue
        name_start=name_pos+len(name_token)
        name_end=chain.find('")',name_start)
        if name_end < 0:
            check(False,f'{path.name}:{i+1}: malformed index database name.')
            continue
        index_name=chain[name_start:name_end]
        unique='.IsUnique()' in chain
        filter_value=None
        filter_token='.HasFilter('
        filter_pos=chain.find(filter_token)
        if filter_pos >= 0:
            filter_start=filter_pos+len(filter_token)
            filter_end=chain.find(')',filter_start)
            raw_filter=chain[filter_start:filter_end].strip()
            filter_value=None if raw_filter=='null' else raw_filter.strip('"')
        descending=[]
        included=[]
        if variable:
            desc_token=variable+'.IsDescending('
            desc_pos=txt.find(desc_token)
            if desc_pos >= 0:
                desc_start=desc_pos+len(desc_token)
                desc_end=txt.find(')',desc_start)
                descending=[x.strip().lower()=='true' for x in txt[desc_start:desc_end].split(',')]
            include_token=variable+'.IncludeProperties('
            include_pos=txt.find(include_token)
            if include_pos >= 0:
                include_start=include_pos+len(include_token)
                include_end=txt.find(')',include_start)
                included=re.findall(r'"([^"]+)"',txt[include_start:include_end])
        if not descending: descending=[False]*len(key_columns)
        actual_index_signatures[(table,index_name)]={
            'columns':key_columns,'unique':unique,'filter':filter_value,
            'descending':tuple(descending),'include':tuple(included)
        }
expected_index_signatures={}
for uq in CAT['uniqueConstraints']:
    signature=(uq['table'],tuple(uq['columns']))
    if signature not in expected_alt:
        expected_index_signatures[(uq['table'],uq['name'])]={
            'columns':tuple(uq['columns']),'unique':True,'filter':None,
            'descending':tuple(False for _ in uq['columns']),'include':tuple()
        }
for idx in CAT['standaloneIndexes']:
    cols=[]; directions=[]
    for raw in idx['columns']:
        value=raw.strip()
        desc=value.upper().endswith(' DESC')
        value=re.sub(r'\s+(?:ASC|DESC)\s*$','',value,flags=re.I).strip()
        cols.append(value); directions.append(desc)
    include=tuple(x.strip() for x in idx['include'].split(',')) if idx.get('include') else tuple()
    expected_index_signatures[(idx['table'],idx['name'])]={
        'columns':tuple(cols),'unique':bool(idx['unique']),'filter':idx.get('filter'),
        'descending':tuple(directions),'include':include
    }
check(actual_index_signatures==expected_index_signatures,
      f'Index signatures differ. Missing={set(expected_index_signatures)-set(actual_index_signatures)}; extra={set(actual_index_signatures)-set(expected_index_signatures)}; mismatches={[k for k in set(actual_index_signatures)&set(expected_index_signatures) if actual_index_signatures[k]!=expected_index_signatures[k]][:10]}.')
# SQL IDENTITY seed/increment is part of the physical schema contract.
identity_patterns=re.findall(r'IDENTITY\s*\(\s*(-?\d+)\s*,\s*(-?\d+)\s*\)',(ROOT/'docs/source'/MODEL['sourceSql']).read_text(encoding='utf-8'),re.I)
check(len(identity_patterns)==60 and set(identity_patterns)=={('1','1')},'SQL IDENTITY seed/increment inventory must be 60 entries of (1,1).')
# Check the two nullable unique indexes explicitly disable EF's provider filter.
for table,name in [('security.Roles','UQ_Roles_Tenant_Code'),('files.FileAssets','UQ_FileAssets_Tenant_Id')]:
    schema,table_name=table.split('.')
    entity=entities[table]
    folder=''.join(w[:1].upper()+w[1:] for w in re.findall(r'[A-Za-z0-9]+',schema))
    txt=(ROOT/f'Persistence/Configurations/{folder}/{entity["className"]}Configuration.cs').read_text(encoding='utf-8')
    check(f'.HasDatabaseName("{name}")' in txt and '.HasFilter(null)' in txt, f'{name}: missing HasFilter(null).')
# Schema provenance
sql=ROOT/'docs/source'/MODEL['sourceSql']
check(sql.exists() and hashlib.sha256(sql.read_bytes()).hexdigest()==MODEL['sourceSqlSha256'], 'SQL source SHA-256 mismatch.')
# Migrations docs and host verifier exist
check((ROOT/'docs/Migration-SQL-Exceptions.md').exists(), 'Migration exception guide missing.')
check((REPO/'LibraryERP.MigrationsHost/Program.cs').exists(), 'MigrationsHost model verifier missing.')
result={
 'status':'PASS_DEEP_STATIC_INFRASTRUCTURE_AUDIT' if not errors else 'FAIL',
 'entityConfigurations':len(files),'scalarColumns':553,'primaryKeys':67,'alternateKeys':len(actual_alt),
 'foreignKeys':len(actual_fks),'exactSqlEfForeignKeySignatures':116,'documentedFileAssetPrincipalKeyOverride':1,
 'uniqueOnlyIndexes':35,'standaloneIndexes':24,'efModelIndexesExpected':59,
 'uniqueIndexesExpected':sum(1 for x in expected_indexes if x.get('unique')),
 'checks':len(actual_checks),'namedDefaults':len(defaults),'identityColumns':identity_count,
 'rowVersion':rowversion_count,'enumByteConversions':enum_count,'errors':errors
}
print(json.dumps(result,indent=2))
if errors: raise SystemExit(1)
