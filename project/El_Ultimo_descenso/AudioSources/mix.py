"""Run from the Unity project root with Python, NumPy, SciPy and FFmpeg."""
from pathlib import Path
import subprocess
import numpy as np
from scipy.io import wavfile
from functools import lru_cache

rate = 44100
root = Path(__file__).parent
@lru_cache(None)
def sample(key):
    path, = root.glob('*_' + key + '.*')
    raw = subprocess.check_output(['ffmpeg','-loglevel','error','-i',str(path),'-ac','1','-ar',str(rate),'-f','f32le','-'])
    x = np.frombuffer(raw,dtype='<f4')
    x = x / np.max(np.abs(x))
    return x[max(0,np.flatnonzero(abs(x)>.03)[0]-100):]

def mix(name, duration, *layers):
    y = np.zeros(round(rate*duration))
    for key, pitch, gain, delay in layers:
        x = sample(key)
        pos = round(delay*rate)
        t = np.arange(len(y)-pos)*pitch
        y[pos:] += gain*np.interp(t,np.arange(len(x)),x,right=0)
    y -= y.mean()
    y[:48] *= np.linspace(0,1,48)
    y[-1600:] *= np.linspace(1,0,1600)
    y = np.tanh(y*1.35)
    wavfile.write('Assets/_Game/Audio/'+name+'.wav',rate,(y*(20800/max(abs(y)))).astype('<i2'))

steel='impactMetal_heavy_000'
mail='impactPlate_medium_000'
wood='impactWood_heavy_000'
hit='impactPunch_heavy_000'
stone='impactMining_000'
boot='footstep_concrete_000'
mix('Swing',.39,('swish_2',.81,1,0),('cloth2',.9,.31,0),('knifeSlice',.68,.22,.025))
mix('EnemySwing',.45,('swish_3',.78,1,0),('beltHandle1',.8,.4,.01))
mix('Dodge',.38,('cloth2',1,1,0),('swish_4',.92,.55,0),(boot,.9,.42,.18))
mix('Avoid',.3,('swish_3',1.45,1,0),('cloth2',1.15,.42,0))
mix('EnemyHit',.35,('chop',.86,1,0),(hit,.91,.85,.009),(mail,1.05,.48,.002))
mix('PlayerHurt',.45,(hit,.77,1,0),(steel,.77,.57,.01),('cloth2',.9,.44,.05))
mix('EnemyDeath',.63,(wood,.8,.67,0),(hit,.72,.92,.01),(steel,.84,.64,.12),(boot,.69,.56,.27))
mix('BossDeath',1.45,(steel,.54,1,0),(wood,.51,.95,.03),(stone,.68,.81,.21),(mail,.47,.77,.43),(hit,.55,.88,.57))
mix('WallHit',.4,(stone,.9,.88,0),(wood,1.1,.54,.007))
mix('WarningMelee',.26,('drawKnife1',1.09,1,0),(mail,1.5,.18,0))
mix('WarningCharge',.65,(boot,.74,.92,0),(boot,.83,.88,.16),(mail,.8,.52,.06),('beltHandle1',.85,.56,.19))
mix('Charge',.6,('swish_3',.57,.96,.01),(boot,.71,.83,0),(boot,.83,.88,.14),(boot,.89,.82,.26),(mail,.84,.38,.16))
mix('WarningShot',.42,('beltHandle1',1.13,.85,0),('drawKnife1',.79,.65,.035))
mix('Shot',.53,('Bow',1.09,1,0),('swish_4',1.3,.43,.015))
mix('WarningWave',.58,('impactBell_heavy_000',.67,.66,0),('drawKnife1',.74,.81,.04))
mix('Wave',.86,('swish_2',.47,.96,0),(steel,.6,.51,0),('Bow',.74,.68,.02),('swish_4',.81,.71,.09))
mix('TrapActive',.48,(mail,.9,.77,0),(stone,1.09,.84,.02))
mix('Door',.8,('doorOpen_1',.77,1,0),(wood,.73,.47,.13))
