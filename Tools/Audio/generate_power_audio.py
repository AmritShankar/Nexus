import numpy as np
import wave
from pathlib import Path

RATE = 44100
rng = np.random.default_rng(37)
out = Path(__file__).parent

def time(duration):
    return np.arange(round(duration * RATE)) / RATE

def sweep(t, start, end):
    return np.sin(2*np.pi*(start*t + (end-start)*t*t/(2*(len(t)/RATE))))

def noise(t, low, high):
    x = rng.standard_normal(len(t))
    f = np.fft.rfftfreq(len(t), 1/RATE)
    s = np.fft.rfft(x)
    mask = (1-np.exp(-(f/max(low,1))**4))*np.exp(-(f/high)**4)
    y = np.fft.irfft(s*mask, n=len(t))
    return y/(np.std(y)+1e-8)

def write(name, t, x, level=.72):
    x = np.tanh(x)
    fade = np.minimum(1,t/.008)*np.minimum(1,(t[-1]-t)/.045)
    x *= fade
    x *= level/max(np.max(np.abs(x)),1e-8)
    with wave.open(str(out/(name+'.wav')), 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE)
        w.writeframes((x*32767).astype('<i2').tobytes())

t=time(.48); write('ForcePulse',t,(.85*sweep(t,145,38)+.38*noise(t,90,1400)+.22*sweep(t,520,95))*np.exp(-8*t))
t=time(.46); write('ForcePull',t,(.55*sweep(t,100,410)+.23*sweep(t,220,860)+.25*noise(t,200,1800))*np.sin(np.pi*t/.46)**1.3)
t=time(.27); write('ForceBolt',t,(.62*sweep(t,1100,230)+.22*sweep(t,1700,390)+.24*noise(t,350,3300))*np.exp(-12*t))
t=time(.48); write('Haste',t,(.48*sweep(t,350,970)+.27*sweep(t,525,1455)+.13*noise(t,600,4000))*np.sin(np.pi*t/.48)**1.1)
t=time(.52); write('Slow',t,(.50*sweep(t,620,140)+.25*sweep(t,930,215)+.19*noise(t,140,1500))*np.exp(-4*t))
t=time(.42); write('Anchor',t,(.62*sweep(t,210,55)+.28*np.sin(2*np.pi*82*t)+.16*noise(t,100,900))*np.exp(-9*t))
t=time(.25); write('BoltImpact',t,(.52*sweep(t,420,95)+.42*noise(t,140,3700))*np.exp(-16*t))
