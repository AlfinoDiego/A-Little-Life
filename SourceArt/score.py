"""Original score: rendered Rhodes, percussion, bass, guitar and street ambience."""
import numpy as np, pathlib, wave
from scipy.signal import butter,sosfilt
dst=pathlib.Path(__file__).resolve().parents[1]/'Assets/Resources/Audio'
sr=44100
def noise(n,hz):
    return sosfilt(butter(2,hz,fs=sr,output='sos'),rng.normal(size=n))
def write(name,ab):
    with wave.open(str(dst/(name+'.wav')),'wb') as w:
        w.setparams((2,2,sr,0,'NONE',''))
        w.writeframes((np.tanh(ab)*30000).astype('<i2').tobytes())
def voice(m,k,L):
    t=np.arange(int(sr*L))/sr
    f=440*2**((m-69)/12)
    p=2*np.pi*f*t+.024*np.sin(30*t)
    if k=='kick':return np.sin(2*np.pi*(48*t-1.54*np.exp(-32*t)))*np.exp(-12*t)
    if k=='hat':return np.diff(rng.normal(size=len(t)+1))*np.exp(-55*t)
    if k=='rim':return (np.sin(p)*.5*np.exp(-49*t)+noise(len(t),5700)*np.exp(-23*t))
    if k=='bass': y=np.sin(p)+.16*np.sin(2*p)+.04*np.sin(3*p)
    if k=='bell': y=np.sin(p+.85*np.exp(-4*t)*np.sin(p*2.005))+.19*np.sin(p*3)
    if k=='keys': y=np.sin(p+.73*np.exp(-6*t)*np.sin(p))+.11*np.sin(p*4.01)*np.exp(-6*t)
    if k=='pluck': y=sum(np.sin(p*i)*np.exp(-i*t*2)/i for i in range(1,7))
    if k=='pad': y=(np.sin(p*.998)+np.sin(p*1.003)+.25*np.sin(2*p))*.55
    return y*(1-np.exp(-t*(3 if k=='pad' else 155)))*np.exp(-t*(.36 if k in ('bass','pad') else 1.55))*np.minimum(1,(L-t)*9)
tracks=[
('LampuKota',76,0,[0,3,2,5,1,4,0,4]),
('RotiPagi',84,5,[3,4,2,5,1,4,0,0]),
('Sakura',78,2,[0,5,1,4,2,5,3,4]),
('SelatBiru',88,-2,[1,4,0,5,3,2,1,4]),
('Oktober',72,3,[5,2,3,0,1,5,3,4]),
('Salju',66,-3,[3,0,3,5,1,4,0,0]),
('DiRumah',74,1,[0,2,3,4,5,1,4,0]),
('KartuPos',70,4,[5,3,0,4,3,4,0,0])]
for ix,(name,bpm,key,chords) in enumerate(tracks):
    rng=np.random.default_rng(317+ix)
    beat=60/bpm; bars=44 if ix in (0,1,6,7) else 52
    n=round(bars*beat*4*sr)
    out=np.zeros((n,2),np.float32)
    def play(b,m,k,L,vol,pan=0):
        i=round(b*beat*sr)
        if i>=n:return
        v=voice(m,k,L*beat)[:n-i]*vol
        out[i:i+len(v),0]+=v*(1-pan)
        out[i:i+len(v),1]+=v*(1+pan)
    def note(d):return 48+key+12*(d//7)+[0,2,4,5,7,9,11][d%7]
    motif=rng.choice([0,2,4,6,8],size=(4,5))
    for bar in range(bars):
        b=4*bar;d=chords[bar%8] if bar<bars-4 else [3,4,0,0][bar-bars+4]
        if bar==bars-1:break
        for j,a in enumerate([2,4,6,8]):
            play(b+.029*j,note(d+a),'keys',3.9,.069,(j-1.5)*.18)
            if 8<=bar<40:play(b,note(d+a),'pad',4.25,.021,(1.5-j)*.22)
        if bar>=4:
            play(b,note(d)-12,'bass',1.86,.15)
            play(b+2.08,note(d+(4 if bar%3 else 0))-12,'bass',1.7,.12)
        if bar>=2 and bar%8!=7:
            for j,o in enumerate([.54,1,1.56,2.55,3.05]):
                if rng.random()<.25:continue
                a=d+motif[bar%4,j]+7
                play(b+o,note(a-7 if a>17 else a),'pluck' if (ix+bar//8)%2 else 'bell',1.62,rng.uniform(.055,.101),.17)
        if 4<=bar<bars-4 and bar not in (23,24,25,39):
            for o in [0,2.54 if bar%2 else 2]:play(b+o,30,'kick',.62,.24)
            for o in (1.023,3.026):play(b+o,64,'rim',.42,.112,-.18)
            for j in range(8):play(b+j*.5+(j%2)*.057,0,'hat',.21,.011 if j%2 else .006,.32)
    for delay,amp in [(.021,.12),(.047,.115),(.078,.105),(beat*.75,.135),(beat*1.5,.081)]:
        i=int(sr*delay);out[i:]+=out[:-i,::-1]*amp
    out[:sr]*=np.linspace(0,1,sr)[:,None]
    out[-3*sr:]*=np.linspace(1,0,3*sr)[:,None]
    write(name,out);print(name,n/sr,flush=True)
rng=np.random.default_rng(11)
n=sr*42
rain=np.stack([noise(n,8900)*.081+noise(n,560)*.12 for i in (0,1)],axis=1)
for _ in range(5600):
    i=rng.integers(0,n-2500);t=np.arange(2500)/sr
    rain[i:i+2500,rng.integers(2)]+=np.sin(t*(rng.uniform(3500,16000)+14000*t))*rng.uniform(.005,.057)*np.exp(-97*t)
write('Gerimis',rain)
for name,ns in [('Tap',[72]),('Yes',[69,76,83]),('No',[58,53]),('Step',[35])]:
    out=np.zeros((sr,2))
    for i,m in enumerate(ns):
        a=voice(m,'rim' if name=='Step' else 'bell',.11 if name in ('Tap','Step') else .52)
        out[4300*i:4300*i+len(a)]+=a[:,None]*.19
    write(name,out[:4300*i+len(a)])
