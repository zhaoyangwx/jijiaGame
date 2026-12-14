import json, pathlib

root = pathlib.Path(__file__).resolve().parents[1]
project = root / 'pc-port'
out = project / 'examples' / 'terrain-lab'
out.mkdir(parents=True, exist_ok=True)
catalog = json.loads((project / 'content/catalog.json').read_text(encoding='utf-8'))
previous_pack = (out / 'pack.json').read_bytes() if (out / 'pack.json').exists() else None
previous_map = (out / 'map.json').read_bytes() if (out / 'map.json').exists() else None
w, h = 12, 10
base = [4] * (w*h)
for y in range(1, 9):
    if y != 5:
        base[y*w+5] = 16
forest = 0
overrides = {}
for x in range(2, 5):
    base[5*w+x] = forest
    overrides[str(5*w+x)] = 3
map_data = dict(Version=1, Name='扩展验证：水域、桥梁、三方', Width=w, Height=h, TileSize=24, Atlas='original', TransparentColor=16777215,
    Source='authored:terrainlab', Layers=[base]+[[-1]*(w*h) for _ in range(3)], Blocked=[False]*(w*h), OriginalTrailer='',
    Terrain=dict(Source='legacy-fe', Tiles=catalog['Tiles'], Types=catalog['Terrains'], Overrides=overrides))
(out / 'map.json').write_text(json.dumps(map_data, ensure_ascii=False, indent=2), encoding='utf-8')
pack = dict(Id='terrainlab', Version='1.1.0', Assets={}, AssetBases={'terrainlab:cyan':'primary', 'terrainlab:red':'primary'}, Weapons={}, Units=[], Scenarios=[])
for n, color, movement in [(0, 'cyan', 1), (1, 'red', 1), (2, 'cyan', 4)]:
    pack['Units'].append(dict(Id='terrainlab:unit:'+str(n), Name=['青色试验机','红色试验机','浮空试验机'][n], MachineId=0, Kind=0,
        Stats=[4,8,5,18,5,10,14,12,9,18,6], Hp=400, Level=1, MovementType=movement, WeaponMask=1023, Sprite='100', AssetVersion='terrainlab:'+color,
        Palette=[1,4,2][n], Weapons=['original:weapon:0','original:weapon:5'] + (['original:weapon:55','original:weapon:60','original:item:satellite-all'] if n == 0 else []), Skills=['original:skill:39','original:skill:36','original:skill:42'] if n == 0 else [], Upgrade=0))
pack['Scenarios'].append(dict(Id='terrainlab:bridge', Name='扩展验证 · 地形/三方', Map='map.json', Ready=True, Notes='新增角色、两套显式素材版本与三方对局示例；浮空单位可以越水，普通单位需要过桥。',
    Spawns=[dict(Blueprint='terrainlab:unit:'+str(i),Team=i,X=x,Y=y) for i,(x,y) in enumerate([(1,2),(10,7),(5,2)])]))
coop = dict(pack['Scenarios'][0])
coop.update(Id='terrainlab:coop', Name='扩展验证 · 双人合作', Alliances={'0':0,'1':0,'2':1}, Notes='队伍0和1同盟，队伍2敌对；各玩家只能控制自己的队伍。')
pack['Scenarios'].append(coop)
(out / 'pack.json').write_text(json.dumps(pack,ensure_ascii=False,indent=2),encoding='utf-8')
installed = project / 'user-data/packs/terrain-lab'
for name, previous in [('pack.json',previous_pack),('map.json',previous_map)]:
    target = installed / name
    if target.exists() and previous is not None and target.read_bytes() == previous:
        target.write_bytes((out / name).read_bytes())
