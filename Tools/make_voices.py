"""Makes the Slovak lines of the phone animals (Assets/Resources/PhoneVoice/<animal>/<line>.wav) with the free Piper voice sk_SK-lili-medium.
Usage: python make_voices.py <voice.onnx> <out folder> [animal ...]      (needs piper-tts and numpy; the lines come from VETY_NA_NAHRANIE.md)"""
import os, re, sys, wave
import numpy as np
from piper_tts import PiperVoice, SynthesisConfig
SR = 22050
# pitch against the original voice, tempo (above 1 = quicker), liveliness
WHO = {"medved": (0.95, 0.88, 0.55), "kralik": (1.45, 0.98, 0.65), "pes": (1.18, 0.97, 0.7), "kocka": (1.33, 0.9, 0.6),
       "zaba": (1.08, 0.9, 0.7), "opice": (1.26, 1.02, 0.75), "krava": (1.0, 0.85, 0.55), "slon": (0.89, 0.85, 0.55), "deti": (1.18, 0.82, 0.55), "papagaj": (1.36, 0.95, 0.8)}
def f0(x):
    out = []
    for i in range(0, len(x) - 1024, 512):
        w = x[i:i + 1024] - x[i:i + 1024].mean()
        if np.sqrt((w * w).mean()) < 0.04: continue
        c = np.correlate(w, w, "full")[1023:]; k = 40 + int(np.argmax(c[40:300]))
        if c[k] > 0.45 * c[0]: out.append(SR / k)
    return float(np.median(out)) if out else 0
def speed(x, r):
    """Plays the sound r times faster (and so higher), exactly, through its spectrum."""
    n = int(round(len(x) / r)); X = np.fft.rfft(x); m = n // 2 + 1; Y = np.zeros(m, complex); k = min(m, len(X)); Y[:k] = X[:k]; return np.fft.irfft(Y, n) * n / len(x)
def trim(x):
    e = np.convolve(np.abs(x), np.ones(220) / 220, "same"); on = np.where(e > 0.012)[0]; a, b = max(0, on[0] - 700), min(len(x), on[-1] + 2200); x = x[a:b].copy()
    x[:200] *= np.linspace(0, 1, 200); x[-900:] *= np.linspace(1, 0, 900); return x
def main():
    voice = PiperVoice.load(sys.argv[1]); out = sys.argv[2]; only = sys.argv[3:]
    md = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "VETY_NA_NAHRANIE.md"), encoding="utf-8").read()
    lines = [(k, t) for t, k in re.findall(r"\| \d+ \| (.+?) \| (\w+)\.wav \|", md)]
    kids = {"komu", "vola"} | {f"c{i}" for i in range(10)}
    bird = {"opakuj", "smiesne", "esteraz", "haloo"}
    for who, (pitch, tempo, live) in WHO.items():
        if only and who not in only: continue
        os.makedirs(f"{out}/{who}", exist_ok=True); stat = []
        for key, text in lines:
            if (key in bird) != (who == "papagaj"): continue
            if (key in kids) != (who == "deti") or (key.startswith("ahoj_") and key != "ahoj_" + who): continue
            cfg = SynthesisConfig(length_scale=pitch / tempo, noise_scale=live, noise_w_scale=0.4 if live < 0.6 else 0.5)
            gap = np.zeros(int(SR * 0.1), np.float32)
            takes = sorted((trim(np.concatenate([np.append(c.audio_float_array, gap) for c in voice.synthesize(text.replace('Mňam, ', 'Mňam! '), cfg)])) for _ in range(3)), key=len)
            x = speed(takes[1], pitch); t = np.arange(len(x)) / SR
            if who == "zaba": x = x * (1 + 0.28 * np.sin(2 * np.pi * 27 * t))
            x = np.tanh(x / np.percentile(np.abs(x), 99.5) * 0.9) * 0.93
            with wave.open(f"{out}/{who}/{key}.wav", "wb") as w: w.setparams((1, 2, SR, 0, "NONE", "")); w.writeframes((np.clip(x, -1, 1) * 32767).astype("<i2").tobytes())
            stat.append((len(x) / SR, f0(x), key))
        d = [s[0] for s in stat]; f = [s[1] for s in stat if s[1]]
        print(f"{who}: {len(stat)} clips {sum(d):.0f} s, shortest {min(stat)[0]:.2f} {min(stat)[2]}, longest {max(stat)[0]:.2f} {max(stat)[2]}, tone {np.median(f):.0f} Hz", flush=True)
main()
