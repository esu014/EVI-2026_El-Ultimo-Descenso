"""Procedural music and base effects. Reapply the CC0 mixes after generation.
Run with python3 from the Unity project root; existing Unity asset GUIDs are preserved.
"""
from pathlib import Path
import math, random, hashlib, struct, uuid, wave

ROOT = Path('Assets/_Game')
RATE = 44100
CUES = [
 ('Swing',.18),('EnemySwing',.22),('Echo',.34),('Dodge',.22),('Avoid',.16),
 ('EnemyHit',.14),('PlayerHurt',.25),('EnemyDeath',.38),('PlayerDeath',1.1),('BossDeath',.95),
 ('Heal',.65),('Collect',.25),('Blessing',.95),('Purchase',.5),('Door',.42),('RoomClear',.9),
 ('WarningMelee',.24),('WarningShot',.5),('WarningCharge',.72),('WarningWave',1.0),
 ('Shot',.2),('Charge',.48),('Wave',.65),('TrapWarning',.34),('TrapActive',.24),('WallHit',.12),
 ('Story',.7),('Ending',1.6),('Ui',.12)]

def meta(path, folder=False):
    file = Path(str(path)+'.meta')
    if not file.exists(): file.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n'+('folderAsset: yes\n' if folder else ''))
    return next(x.split(': ')[1] for x in file.read_text().splitlines() if x.startswith('guid: '))

def output(name, values):
    values=list(values); mean=sum(values)/len(values); values=[v-mean for v in values]
    peak=max(abs(v) for v in values) or 1
    gain=(.45 if name.startswith('Music') else .65)/peak
    raw=b''.join(struct.pack('<h',round(max(-1,min(1,v*gain))*32767)) for v in values)
    path=ROOT/'Audio'/f'{name}.wav'
    with wave.open(str(path),'wb') as f: f.setparams((1,2,RATE,0,'NONE','not compressed'));f.writeframes(raw)
    return meta(path)

def sound(name,duration):
    if name in ('Swing','EnemySwing','Dodge','EnemyHit','PlayerHurt','EnemyDeath','BossDeath','WallHit'):
        yield from combat(name,duration)
        return
    rng=random.Random(int.from_bytes(hashlib.sha256(name.encode()).digest()[:8],'little'))
    low=0; previous=0
    for i in range(round(duration*RATE)):
        t=i/RATE; u=t/duration; noise=rng.uniform(-1,1);low+=.12*(noise-low);high=noise-previous;previous=noise
        env=min(1,t/.004)*min(1,(duration-t)/.012)
        # Air, moving blade and the short metallic tail have different envelopes.
        def tone(cycles): return math.sin(math.tau*cycles)
        if name in ('Swing','EnemySwing','Dodge','Charge','Door','Wave','WallHit'):
            f={'Swing':245,'EnemySwing':145,'Dodge':330,'Charge':94,'Door':66,'Wave':53,'WallHit':210}[name]
            sweep=math.sin(math.pi*u)**1.4
            value=sweep*(low*1.35+.14*tone(f*t*(1-.41*u))+.024*high)
            if name in ('Swing','EnemySwing'):
                value+=.13*tone(f*4.2*t)*math.exp(-u*5)
            if name in ('Door','WallHit','Charge'):
                value+=math.exp(-u*9)*(.7*tone(f*t)+.25*tone(f*2.7*t)+low)
        elif name in ('EnemyHit','PlayerHurt','EnemyDeath','PlayerDeath','BossDeath','TrapActive'):
            f={'EnemyHit':122,'PlayerHurt':82,'EnemyDeath':93,'PlayerDeath':59,'BossDeath':54,'TrapActive':240}[name]
            value=math.exp(-t*18)*(.95*tone(f*t+3.1*(1-math.exp(-t*50)))+low)
            value+=math.exp(-t*95)*(.26*high+.4*tone(12.7*f*t))
            value+=math.exp(-u*4)*(.28*tone(f*6.13*t)+.16*tone(f*9.41*t))
            if name.endswith('Death'):
                value+=math.sin(math.pi*u)**2*(.56*tone(f*t*(1-.27*u))+.75*low+.2*tone(f*2.01*t))
        elif name.startswith('Warning'):
            f={'WarningMelee':460,'WarningShot':710,'WarningCharge':138,'WarningWave':206}[name]
            phase=f*t*(1+.085*u)
            value=(.33+.36*u)*(tone(phase)+.35*tone(2.01*phase)+.14*tone(3*phase)+low*.3)
            value*=.64+.36*math.cos(math.tau*u*(3 if name=='WarningShot' else 2))
        elif name in ('TrapWarning','Ui'):
            local=t%.11 if name=='TrapWarning' else t
            value=math.exp(-local*48)*(.42*tone((600 if name=='TrapWarning' else 320)*local)+high*.07+.21*tone(811*local))
        elif name in ('Echo','Avoid','Shot'):
            f={'Echo':345,'Avoid':960,'Shot':550}[name]
            value=math.exp(-u*4)*(.36*tone(f*t*(1-.32*u))+.16*tone(f*2.31*t)+low)
        else:
            notes={'Heal':(440,554.37,659.25),'Collect':(880,1318.51),'Blessing':(440,523.25,659.25,880),
                   'Purchase':(330,440,659.25),'RoomClear':(392,493.88,587.33),'Story':(220,261.63,329.63),
                   'Ending':(220,261.63,329.63,440)}[name]
            value=0
            for k,freq in enumerate(notes):
                local=t-k*duration*.1
                if local>=0:value+=math.sin(2*math.pi*freq*local)*math.exp(-local/(duration*.32))*(1-math.exp(-local*120))/len(notes)
        yield value*env

# Render two 48-second arrangements in D minor. NumPy and SciPy are build tools only.
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve

def band(x, lo, hi):
    return sosfilt(butter(2, [lo, hi], btype='bandpass', fs=RATE, output='sos'), x)

def timebase(seconds):
    return np.arange(round(seconds*RATE))/RATE

def drum(rng, f):
    t=timebase(1.35)
    n=rng.normal(size=len(t))
    phase=2*np.pi*f*(t+.012*(1-np.exp(-65*t)))
    skin=sum(a*np.sin(phase*r)*np.exp(-d*t) for a,r,d in
             [(1,1,6),(.57,1.59,9),(.33,2.14,12),(.23,2.66,18)])
    strike=band(n,150,3100)*np.exp(-48*t)*1.8 + band(n,85,470)*np.exp(-12*t)*2
    return (skin+strike)*(1-np.exp(-900*t))

def ensemble(rng, note, duration, choir=False):
    t=timebase(duration)
    f=440*2**((note-69)/12)
    out=np.zeros(len(t))
    for detune in [-.006,0,.005]:
        vibrato=np.sin(2*np.pi*rng.uniform(3.3,4.7)*t+rng.uniform(0,6))
        phase=2*np.pi*f*np.cumsum(1+detune+.004*vibrato-.075*np.exp(-22*t))/RATE
        for h in range(1,16):
            if choir:
                weight=.32/h+.48*np.exp(-((f*h-510)/115)**2)+.18*np.exp(-((f*h-980)/125)**2)
            else:
                weight=h**(-.95)*np.exp(-h/10)
            out+=weight*np.sin(h*phase+rng.uniform(0,6))
    env=np.minimum(1,t/(.21 if choir else .085))*np.minimum(1,(duration-t)/.17)
    return out*env*(.76+.24*np.exp(-4*t))/3

def render_music(boss):
    rng=np.random.default_rng(83 if boss else 45)
    mix=np.zeros((48*RATE,2))
    def add(at, data, gain, pan=0):
        i=round(at*RATE)%len(mix)
        n=min(len(data),len(mix)-i)
        y=data[:,None]*gain*np.array([1-pan,1+pan])
        mix[i:i+n]+=y[:n]
        if n<len(y): mix[:len(y)-n]+=y[n:]
    drums=[drum(rng,f) for f in (58,72,103,142)]
    beat=.5 if boss else .75
    bars=32 if boss else 16
    steps=8 if boss else 12
    roots=(38,38,34,36,38,41,36,33)
    for bar in range(bars):
        start=bar*steps*beat/2
        root=roots[bar%8]
        # Three staggered frame drums, with a rest ahead of the next phrase.
        pattern=([0,2,3,4,6] if boss else [0,3,6,8])
        if bar%4==3: pattern=pattern+[steps-2,steps-1]
        if bar%8==6: pattern=[0,steps//2]
        for k in sorted(set(pattern)):
            at=start+k*beat/2
            main=k%(steps//2)==0
            add(at,drums[0 if main else 2],.54 if main else .25)
            add(at+rng.uniform(.012,.036),drums[1 if main else 3],.29 if main else .18,rng.uniform(-.6,.6))
        span=steps*beat/2
        add(start,ensemble(rng,root,span+.16,True),.44,-.18)
        if bar%8>=2: add(start,ensemble(rng,root+7,span,True),.24,.32)
        if bar%8 in (0,2,4,5,7):
            # Horn call and answer.
            note=root+12
            add(start,ensemble(rng,note,span*.82),.32,.24)
            if bar%8 in (4,5,7):
                add(start+span*.49,ensemble(rng,note+7,span*.48),.26,-.34)
        if boss:
            for k in (0,3,5,7):
                add(start+k*.25,ensemble(rng,root+12,.245),.16,-.2)
    # Circular convolution preserves the hall tail at the end of each loop.
    for ch in range(2):
        t=timebase(2.4)
        ir=band(rng.normal(size=len(t)),90,3800)*np.exp(-t*3)
        ir[:1700]=0
        wet=fftconvolve(mix[:,ch],ir/np.linalg.norm(ir))
        wet[:len(ir)-1]+=wet[len(mix):]
        mix[:,ch]+=wet[:len(mix)]*.24
    mix=np.tanh(.94*mix)
    name='MusicBoss' if boss else 'MusicAmbient'
    path=ROOT/'Audio'/f'{name}.wav'
    with wave.open(str(path),'wb') as stream:
        stream.setparams((2,2,RATE,0,'NONE','not compressed'))
        stream.writeframes((mix*21500).astype('<i2').tobytes())
    return meta(path)

def combat(name,duration):
    rng=np.random.default_rng(sum(map(ord,name)))
    t=timebase(duration)
    noise=rng.normal(size=len(t))
    if name in ('Swing','EnemySwing','Dodge'):
        u=t/duration
        air=band(noise,180,1200)*(1-u)+band(noise,650,4500)*u*.42
        x=air*np.sin(np.pi*u)**2+band(noise,60,270)*np.sin(np.pi*u)**3
        if name!='Dodge': x+=band(noise,2400,6700)*.09*np.exp(-35*t)
    else:
        f={'EnemyHit':96,'PlayerHurt':72,'EnemyDeath':63,'BossDeath':49,'WallHit':150}[name]
        x=drum(rng,f)[:len(t)]*.68+band(noise,190,4200)*np.exp(-t*42)
        for hz in (830,1345,2120,3160):
            x+=.19*np.sin(2*np.pi*hz*rng.uniform(.95,1.05)*t)*np.exp(-t*15)
        if name.endswith('Death'):
            x+=band(noise,50,550)*np.sin(np.pi*t/duration)**2*2
    return np.tanh(x*1.35)*np.minimum(1,t*1200)*np.minimum(1,(duration-t)*70)

if __name__=='__main__':
    for directory in (ROOT/'Scripts/Feedback',ROOT/'Audio',ROOT/'Resources'):meta(directory,True)
    meta(Path(__file__))
    clips=[output(name,sound(name,duration)) for name,duration in CUES]
    ambient=render_music(False);boss=render_music(True)
    script=meta(ROOT/'Scripts/Feedback/FeedbackBank.cs')
    bank=ROOT/'Resources/FeedbackBank.asset';meta(bank)
    bank.write_text('%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!114 &11400000\nMonoBehaviour:\n'
        '  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n'
        '  m_PrefabAsset: {fileID: 0}\n  m_GameObject: {fileID: 0}\n  m_Enabled: 1\n  m_EditorHideFlags: 0\n'
        f'  m_Script: {{fileID: 11500000, guid: {script}, type: 3}}\n  m_Name: FeedbackBank\n'
        '  m_EditorClassIdentifier: ElUltimoDescenso.Runtime::ElUltimoDescenso.FeedbackBank\n  effects:\n'+
        ''.join(f'  - {{fileID: 8300000, guid: {g}, type: 3}}\n' for g in clips)+
        f'  ambient: {{fileID: 8300000, guid: {ambient}, type: 3}}\n  boss: {{fileID: 8300000, guid: {boss}, type: 3}}\n')
    import runpy
    runpy.run_path('AudioSources/mix.py')
    print(f'Generated {len(clips)} effects and two 48-second music loops.')
