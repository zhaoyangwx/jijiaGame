import zipfile, pathlib, hashlib, json, struct, collections, re

ROOT = pathlib.Path(__file__).resolve().parents[1]
OUT = ROOT / 'work' / 'audit'
OUT.mkdir(parents=True, exist_ok=True)
archives = {}
for jar in sorted((ROOT / 'prototype').glob('*.jar')):
    with zipfile.ZipFile(str(jar)) as z:
        records = {}
        for info in z.infolist():
            if info.is_dir():
                continue
            data = z.read(info.filename)
            records[info.filename] = {'size': len(data), 'sha256': hashlib.sha256(data).hexdigest()}
            target = OUT / 'extracted' / jar.stem / info.filename
            if not str(target.resolve()).startswith(str((OUT / 'extracted' / jar.stem).resolve()) + '\\'):
                raise ValueError(info.filename)
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(data)
        effective = dict(records)
        packed = {}
        for name in z.namelist():
            if not name.endswith('.pak'):
                continue
            raw = z.read(name)
            count = struct.unpack_from('>h', raw, 0)[0]
            pos = 2
            index = []
            for _ in range(count):
                size = struct.unpack_from('>H', raw, pos)[0]
                pos += 2
                key = raw[pos:pos+size].decode('utf-8')
                pos += size
                length = struct.unpack_from('>h', raw, pos)[0]
                pos += 2
                if length < 0:
                    raise ValueError('Negative pak length')
                index.append((key, length))
            packed[name] = [k for k,v in index]
            for key, length in index:
                data = raw[pos:pos+length]
                pos += length
                if len(data) != length:
                    raise ValueError('Truncated pak')
                record = {'size': length, 'sha256': hashlib.sha256(data).hexdigest(), 'pak': name}
                if key in effective and effective[key]['sha256'] != record['sha256']:
                    print('OVERRIDE', jar.name, name, key)
                effective[key] = record
                target = OUT / 'effective' / jar.stem / key
                if not str(target.resolve()).startswith(str((OUT / 'effective' / jar.stem).resolve()) + '\\'):
                    raise ValueError(key)
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_bytes(data)
            if pos != len(raw):
                raise ValueError('Trailing pak data')
        for key in records:
            if key not in effective or 'pak' not in effective[key]:
                target = OUT / 'effective' / jar.stem / key
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_bytes(z.read(key))
        archives[jar.name] = {'sha256': hashlib.sha256(jar.read_bytes()).hexdigest(), 'entries': records, 'effective': effective, 'packed': packed,
                              'manifest': z.read('META-INF/MANIFEST.MF').decode('utf-8', 'replace')}
keys = list(archives)
a, b = [archives[k]['entries'] for k in keys]
diff = {'archives': archives, 'comparison': {'a': keys[0], 'b': keys[1],
        'only_a': sorted(set(a)-set(b)), 'only_b': sorted(set(b)-set(a)),
        'changed': sorted(k for k in set(a)&set(b) if a[k]['sha256'] != b[k]['sha256']),
        'identical': sorted(k for k in set(a)&set(b) if a[k]['sha256'] == b[k]['sha256'])}}
(OUT / 'jars.json').write_text(json.dumps(diff, ensure_ascii=False, indent=2), encoding='utf-8')
for name, archive in archives.items():
    print(name, len(archive['entries']), collections.Counter(pathlib.Path(k).suffix for k in archive['entries']))
    print(archive['manifest'])
    print('sample:', list(archive['entries'])[:55])
print('Comparison:', {k: (len(v) if isinstance(v,list) else v) for k,v in diff['comparison'].items()})
print('only a:', diff['comparison']['only_a'])
print('only b:', diff['comparison']['only_b'])
ea, eb = [archives[k]['effective'] for k in keys]
print('EFFECTIVE ONLY A', sorted(set(ea)-set(eb)))
print('EFFECTIVE ONLY B', sorted(set(eb)-set(ea)))
for name, arc in archives.items():
    print('PACKS', name, arc['packed'])
