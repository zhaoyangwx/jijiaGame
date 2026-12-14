import json
from pathlib import Path
root=Path("pc-port")
dirs=[root/"examples/practice-8",root/"user-data/packs/practice-8"]
def read(path): return json.loads(path.read_bytes())
def write(path,data): path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
pack=read(dirs[0]/"pack.json")
assert pack == read(dirs[1]/"pack.json") and len(pack["Scenarios"])==1
units=read(root/"content/original.pack.json")["Units"]
types={}
for u in units:
    if u["Sprite"].startswith("2") and u["Name"].startswith("士兵 / "):
        types.setdefault(u["MachineId"],u)
chosen=sorted(types)[:20]
assert len(chosen)==20
spawns=[dict(Blueprint=f"original:m0:unit:{i}",Team=0,OriginalTeam=0,X=x,Y=y) for i,(x,y) in enumerate([(4,5),(4,6),(4,7)])]
for i,machine in enumerate(chosen):
    u=types[machine].copy()
    u.update(Id=f"practice8:target-{machine:02}",Name="训练靶机 / "+u["Name"].split(" / ")[-1],Hp=10000,Skills=[],SkillPool=[],Weapons=[],CarriedReward=None,Upgrade=0,Stats=u["Stats"].copy())
    u["Stats"][2]=0
    pack["Units"].append(u)
    spawns.append(dict(Blueprint=u["Id"],Team=1,OriginalTeam=2,X=7+i%5,Y=[3,4,6,7][i//5]))
pack["Version"]="1.2.0"
pack["Scenarios"].append(dict(Id="practice8:training-range",Name="演习场9",Map="training-range.json",Ready=True,PracticeOrigin=dict(X=1,Y=3),Spawns=spawns,Notes="集中训练场。击破全部二十台靶机完成演习。每台靶机有一万点耐久，不会移动或反击。"))
m=read(dirs[0]/"map.json")
w,h=15,11
cells=[(x,y) for y in range(h) for x in range(w)]
ground=[11 if y==5 or x in (5,12) else 4 for x,y in cells]
m.update(Name="演习场9：集中训练场",Width=w,Height=h,Layers=[ground]+[[-1]*(w*h) for _ in range(3)],Blocked=[False]*(w*h))
m["Terrain"]["Overrides"]={}
for folder in dirs:
    write(folder/"training-range.json",m)
    write(folder/"pack.json",pack)
