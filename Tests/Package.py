"""Write and validate the Unity asset exchange archive without a local Editor."""
from pathlib import Path
import hashlib,tarfile,uuid,io,re,os
project=Path(__file__).resolve().parents[1]
os.chdir(project)
out=project.parent/'A-Little-Life-0.4.0.unitypackage'
assets=sorted(f for f in Path('Assets').rglob('*') if not f.name.endswith('.meta'))
def add(t,path,data):
    info=tarfile.TarInfo(path);info.size=len(data);info.mode=0o644;t.addfile(info,io.BytesIO(data))
hashes={}
def digest(f):
    with f.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()
with tarfile.open(out,'w:gz',compresslevel=5) as t:
    for a in assets:
        meta=Path(str(a)+'.meta')
        if not meta.exists():
            guid=uuid.uuid5(uuid.NAMESPACE_URL,'id.studiosenja.alittlelife/'+a.as_posix()).hex
            prefix='fileFormatVersion: 2\nguid: '+guid+'\n'
            if a.is_dir():prefix+='folderAsset: yes\n'
            title={'.wav':'AudioImporter','.png':'TextureImporter','.shader':'ShaderImporter','.bytes':'TextScriptImporter','.json':'TextScriptImporter','.cs':'MonoImporter','.ttf':'TrueTypeFontImporter','.txt':'TextScriptImporter','.tss':'ScriptedImporter'}.get(a.suffix,'DefaultImporter')
            if a.suffix=='.tss':
                # StyleSheet importer GUID is version-specific, use the normal asset import on first load.
                title='DefaultImporter'
            meta.write_text(prefix+title+':\n  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n')
        gid=re.search(r'^guid: (\w+)',meta.read_text(),re.M)[1]
        assert len(gid)==32 and gid not in hashes
        hashes[gid]=(a.as_posix(),digest(a) if a.is_file() else None)
        info=tarfile.TarInfo(gid+'/');info.type=tarfile.DIRTYPE;info.mode=0o755;t.addfile(info)
        add(t,gid+'/pathname',a.as_posix().encode())
        add(t,gid+'/asset.meta',meta.read_bytes())
        if a.is_file():t.add(a,arcname=gid+'/asset',recursive=False)
with tarfile.open(out,'r:gz') as t:
    assert set(x.name.split('/')[0] for x in t)==set(hashes)
    for gid,(path,sha) in hashes.items():
        assert t.extractfile(gid+'/pathname').read().decode()==path
        assert t.extractfile(gid+'/asset.meta').read()==Path(path+'.meta').read_bytes()
        if sha:
            with t.extractfile(gid+'/asset') as b:assert hashlib.file_digest(b,'sha256').hexdigest()==sha
print('Verified',len(hashes),'entries',out.stat().st_size,'bytes',digest(out))

