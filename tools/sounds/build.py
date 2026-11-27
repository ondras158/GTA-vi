#!/usr/bin/env python3
"""Stáhne skutečné nahrávky vozidel z Wikimedia Commons a sestaví ../../sounds.json.

Použití:  python3 build.py [../../sounds.json]
Potřebuje ffmpeg. Klipy, které už v sounds.json jsou, ponechá (smaž klíč, chceš-li ho znovu).
Každý klip se ořízne na nejhlasitější úsek (~2,5 s), převede na mono MP3 64 kb/s a uloží jako base64.
"""
import base64, json, os, subprocess, sys, tempfile, time, urllib.error, urllib.parse, urllib.request

UA = "KidsGameSoundFetcher/1.0"
C = "https://upload.wikimedia.org/wikipedia/commons/"
# klíč ve hře -> (soubor na Commons, licence, délka klipu v s, ruční ořez [start, konec] nebo None)
SRC = {
    "bus":     ("4/4c/Merced_The_Bus_Gillig_engine_start.ogg", "CC BY-SA 4.0", 2.6, None),
    "siren":   ("e/e0/A_fire_truck_running_the_Q_siren.webm", "CC BY-SA 4.0", 2.8, None),
    "amb":     ("4/41/AmbulanceSound1.wav", "CC BY-SA 4.0", 2.6, None),
    "police":  ("a/ae/American_police_siren_i.ogg", "Public domain", 2.4, None),
    "tractor": ("7/75/Porsche_F218_Engine.flac", "CC BY-SA 4.0", 2.4, None),
    "moto":    ("f/fe/Jawa250_motorbike_exhaust_sound.ogg", "Public domain", 2.2, None),
    "plane":   ("9/96/Jet_airliner_overhead.wav", "CC BY-SA 4.0", 3.0, None),
    "heli":    ("f/fd/Helicopter_flying_overhead.wav", "Attribution", 2.6, None),
    "drive":   ("b/b5/Ferrari_599_GTB_Fiorano_-_engine_and_exhaust_sound_%28Flickr_3087503901%29.flac", "CC BY-SA 2.0", 2.2, None),
}
# "horn" (Car_Horn.wav, CC0) je už v sounds.json – dvě troubnutí stažená k sobě ručně.
# "truck" na Commons nemá vhodnou nahrávku, hraje syntezátor.

def fetch(url, dst):
    for _ in range(30):
        try:
            req = urllib.request.Request(url, headers={"User-Agent": UA})
            with urllib.request.urlopen(req, timeout=180) as r, open(dst, "wb") as f: f.write(r.read())
            return True
        except urllib.error.HTTPError as e:
            if e.code != 429: raise
            w = min(max(int(e.headers.get("retry-after") or 60), 30), 300)
            print(f"  Wikimedia omezuje stahování (429), čekám {w} s…", flush=True); time.sleep(w)
    return False

def loudest(path, dur):
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", path, "-ac", "1", "-ar", "8000", "-f", "s16le", "-"], capture_output=True, check=True).stdout
    n = len(raw) // 2; s = memoryview(raw).cast("h"); hop = 400
    e = [sum(x * x for x in s[i:i + hop]) for i in range(0, n, hop)]
    win = max(1, int(dur * 8000 / hop)); best, bi, cur = -1, 0, sum(e[:win])
    for i in range(len(e) - win + 1):
        if cur > best: best, bi = cur, i
        if i + win < len(e): cur += e[i + win] - e[i]
    return bi * hop / 8000

def encode(path, start, dur):
    f = min(0.25, dur / 4)
    af = f"atrim={start}:{start + dur},asetpts=PTS-STARTPTS,afade=t=in:d=0.08,afade=t=out:st={dur - f}:d={f},loudnorm=I=-15:TP=-1.5,aresample=44100"
    return subprocess.run(["ffmpeg", "-v", "error", "-i", path, "-vn", "-ac", "1", "-af", af, "-c:a", "libmp3lame", "-b:a", "64k", "-f", "mp3", "-"],
                          capture_output=True, check=True).stdout

def main():
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), "..", "..", "sounds.json")
    clips = json.load(open(out)) if os.path.exists(out) else {}
    with tempfile.TemporaryDirectory() as tmp:
        for key, (path, lic, dur, cut) in SRC.items():
            if key in clips: print("mám", key); continue
            print("stahuji", key, urllib.parse.unquote(path.split("/")[-1]), flush=True)
            src = os.path.join(tmp, key)
            if not fetch(C + path, src): print("  nepovedlo se, zkus později"); continue
            start, d = (cut[0], cut[1] - cut[0]) if cut else (loudest(src, dur), dur)
            clips[key] = base64.b64encode(encode(src, start, d)).decode()
            json.dump(clips, open(out, "w"), separators=(",", ":"))
            print(f"  hotovo ({start:.1f}–{start + d:.1f} s)", flush=True); time.sleep(5)
    print("klipy v sounds.json:", ", ".join(sorted(clips)))

if __name__ == "__main__":
    main()
