import json, pathlib, urllib.request, hashlib, zipfile
root = pathlib.Path(__file__).resolve().parents[2]
metadata = json.loads((root / 'work/tools/dotnet10-releases.json').read_text(encoding='utf-8'))
sdk = metadata['releases'][0]['sdk']
item = next(f for f in sdk['files'] if f['rid'] == 'win-x64' and f['url'].endswith('.zip'))
archive = root / 'work/tools/dotnet10-sdk.zip'
print('Downloading SDK ' + sdk['version'], flush=True)
urllib.request.urlretrieve(item['url'], str(archive))
actual = hashlib.sha512(archive.read_bytes()).hexdigest()
if actual.lower() != item['hash'].lower():
    raise ValueError('SDK SHA512 mismatch')
target = root / 'work/tools/dotnet10'
with zipfile.ZipFile(str(archive)) as z:
    for name in z.namelist():
        if not str((target / name).resolve()).startswith(str(target.resolve()) + '\\'):
            raise ValueError(name)
    z.extractall(str(target))
print('Extracted verified SDK into ' + str(target), flush=True)
