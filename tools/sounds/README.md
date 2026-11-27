# Skutečné zvuky vozidel (sounds.json)

Hra (Autíčka, Auta) přehraje nahrávku ze `sounds.json`, pokud tam pro daný zvuk je; jinak hraje syntezátor.
Klíče: `horn`, `bus`, `siren`, `amb`, `police`, `tractor`, `moto`, `truck`, `plane`, `heli`, `drive`.
Hodnota = MP3 (mono, 64 kb/s) v base64.

Doplnění chybějících zvuků: `python3 build.py` (potřebuje `ffmpeg`). Stahuje z Wikimedia Commons;
když Commons vrací 429 (příliš mnoho požadavků), skript počká a zkusí to znovu.

## Zdroje a licence

| klíč | soubor na Wikimedia Commons | licence |
|---|---|---|
| horn | File:Car Horn.wav | CC0 |
| bus | File:Merced The Bus Gillig engine start.ogg | CC BY-SA 4.0 |
| siren | File:A fire truck running the Q siren.webm | CC BY-SA 4.0 |
| amb | File:AmbulanceSound1.wav | CC BY-SA 4.0 |
| police | File:American police siren i.ogg | public domain |
| tractor | File:Porsche F218 Engine.flac | CC BY-SA 4.0 |
| moto | File:Jawa250 motorbike exhaust sound.ogg | public domain |
| plane | File:Jet airliner overhead.wav | CC BY-SA 4.0 |
| heli | File:Helicopter flying overhead.wav | Attribution |
| drive | File:Ferrari 599 GTB Fiorano - engine and exhaust sound (Flickr 3087503901).flac | CC BY-SA 2.0 |

Autoři jsou uvedeni na stránce každého souboru na commons.wikimedia.org. Ořezané klipy CC BY-SA sdílíme pod stejnou licencí.
`truck` zatím nemá vhodnou nahrávku – hraje syntezátor.
