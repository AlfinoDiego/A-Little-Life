"""Offline integrity check of all the game's meshes and audio sources."""
import pathlib, math, wave, array, struct, json
root=pathlib.Path(__file__).resolve().parents[1]
res=root/'Assets/Resources'
names='RivieraQuay Concert Marina Aurora Dumpster Escape Laneway Bistro Seat Bun Coffee OperaShell Shuttle Sedan Cab Sleeve Forearm Bus Car Taxi Cube Bench Lamp Ferry Glasses Cap Shin Thigh'.split()
for shape,count in dict(Vitrine=6,Mansard=6,Arm=2,Body=2,Face=2,Hair=3,Pet=3,Shop=5,Tree=4,Tower=4,Item=17).items():
    names.extend(shape+str(i) for i in range(count))
assert {x.stem for x in (res/'Models').glob('*.bytes')}==set(names)
total=0
for shape in names:
    with (res/'Models'/(shape+'.bytes')).open('rb') as f:
        count=struct.unpack('<i',f.read(4))[0]
        assert 0<count<10000
        vertices=0
        for j in range(count):
            n,r,g,b,kind=f.read(5)
            assert 3<=n<=40 and kind in (0,1,2,3,4,5,6,9)
            coords=struct.unpack('<'+'f'*n*3,f.read(12*n))
            assert all(math.isfinite(x) and abs(x)<(110 if shape=='RivieraQuay' else 100) for x in coords)
            vertices+=n
        assert not f.read(1) and vertices<65535
        total+=vertices
clips="LampuKota RotiPagi Sakura SelatBiru Oktober Salju DiRumah KartuPos Gerimis Tap No Yes Step".split()
duration=0
for k,file in enumerate(clips):
    with wave.open(str(res/'Audio'/(file+'.wav')),'rb') as wav:
        assert wav.getsampwidth()==2 and wav.getframerate()==44100 and wav.getnchannels()==2
        n=wav.getnframes()
        if k<8:duration+=n/44100
        wav.setpos(n//4)
        assert max(array.array('h',wav.readframes(22050)))>15
        wav.setpos(n-1);assert len(wav.readframes(1))==4
d=json.loads((root/'Packages/manifest.json').read_text())['dependencies']
assert d['com.unity.render-pipelines.universal'].startswith('17.')
guid=(root/'Assets/Scripts/CityGame.cs.meta').read_text().splitlines()[1]
assert guid in (root/'Assets/Scenes/Sudirman.unity').read_text()
print(len(names),'models,',total,'vertices,',len(clips),'audio files,',round(duration),'seconds of music')
