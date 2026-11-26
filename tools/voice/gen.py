"""Synthesize every phrase with the Czech Piper voice and pack them as small MP3s into one JSON file."""
import json, sys, wave, io, base64, subprocess, time, os
from piper import PiperVoice, SynthesisConfig

phrases = json.load(open(sys.argv[1], encoding='utf-8'))
limit = int(sys.argv[3]) if len(sys.argv) > 3 and sys.argv[3] != 'all' else len(phrases)
pitch = float(sys.argv[4]) if len(sys.argv) > 4 else 1.0
# a higher, cheerful cartoon voice: raise the pitch and keep the speed (slightly livelier)
shift = f'asetrate={22050 * pitch:.0f},aresample=22050,atempo={1.04 / pitch:.4f},' if pitch != 1.0 else ''
voice = PiperVoice.load('cs_CZ-jirka-medium.onnx')
cfg = SynthesisConfig(length_scale=1.08, noise_scale=0.6, noise_w_scale=0.7)
out = {}
if os.path.exists(sys.argv[2]):
    out = json.load(open(sys.argv[2], encoding='utf-8'))
t0 = time.time()
for i, p in enumerate(phrases[:limit]):
    if p['k'] in out: continue
    buf = io.BytesIO()
    with wave.open(buf, 'wb') as w:
        voice.synthesize_wav(p['t'], w, syn_config=cfg)
    mp3 = subprocess.run(['ffmpeg', '-loglevel', 'error', '-f', 'wav', '-i', 'pipe:0', '-af', shift + 'silenceremove=start_periods=1:start_silence=0.03:start_threshold=-45dB,areverse,silenceremove=start_periods=1:start_silence=0.08:start_threshold=-45dB,areverse', '-ac', '1', '-ar', '16000', '-c:a', 'libmp3lame', '-b:a', '16k', '-f', 'mp3', 'pipe:1'],
                         input=buf.getvalue(), capture_output=True).stdout
    out[p['k']] = base64.b64encode(mp3).decode()
    if i % 200 == 0:
        json.dump(out, open(sys.argv[2], 'w', encoding='utf-8'), separators=(',', ':'), ensure_ascii=False)
        print(i, round(time.time() - t0, 1), 's', flush=True)
json.dump(out, open(sys.argv[2], 'w', encoding='utf-8'), separators=(',', ':'), ensure_ascii=False)
print('done', len(out), 'clips', round(sum(len(v) for v in out.values()) / 1e6, 2), 'MB base64', round(time.time() - t0, 1), 's')
