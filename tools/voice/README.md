# Nahraný hlas (voice.json)

Hra mluví nahrávkami ze souboru `voice.json` (MP3 v base64, klíč = věta malými písmeny bez interpunkce).
Když věta celá nahraná není, hra ji poskládá z nahraných kousků; teprve potom zkusí hlas telefonu.

Jak nahrávky vyrobit znovu (např. po přidání nových vět do hry):

1. `pip install piper-tts` a mít `ffmpeg`.
2. Stáhnout český hlas Piper `cs_CZ-jirka-medium.onnx` a `.onnx.json` z rhasspy/piper-voices (huggingface.co) do této složky.
3. `python3 collect.py ../../bublinky.html phrases.json` – posbírá všechny věty, které hra říká.
4. `python3 gen.py phrases.json ../../voice.json` – doplní chybějící nahrávky (existující ponechá).
