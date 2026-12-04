# Bublinky – Unity verze

Unity verze dětské hry Bublinky (25 miniher pro děti do 5 let), převedená z webové hry ve větvi s `index.html`.

## Hrát v prohlížeči

Webová verze je ve složce [`docs/`](docs/). Když je zapnuté GitHub Pages (Settings → Pages → Branch `unity`, složka `/docs`), hra běží na adrese repozitáře na `github.io`.

Po prvním otevření se hra uloží do prohlížeče a funguje i **bez internetu**. Na telefonu ji jde přidat na plochu („Přidat na plochu“ / „Nainstalovat aplikaci“), pak se spouští jako aplikace.

## Otevřít v Unity

- Unity **6000.6.11f1** (Built-in render pipeline).
- Otevřít složku projektu, scéna `Assets/Scenes/Main.unity`, Play. Hra se spouští sama ze skriptů.
- Menu **Bublinky**:
  - *Setup project* – nastavení projektu a buildů,
  - *Bake emoji and logos* – znovu připraví obrázky emoji ze složky `emoji_dl/`,
  - *Build web version* – sestaví webovou verzi do `Builds/Web` (pro GitHub Pages ji zkopírujte do `docs/`).

## Struktura

- `Assets/Scripts/Engine` – náhrada HTML canvasu (kreslení), syntezátor zvuku.
- `Assets/Scripts/Shared` – společné kreslení, realistická auta a vozidla, nahrávky aut.
- `Assets/Scripts/Games` – jednotlivé hry.
- `Assets/WebGLTemplates/Bublinky` – webová stránka, offline režim (service worker) a manifest aplikace.

Licence použitých emoji a nahrávek zvuků: [THIRD_PARTY_NOTICES.txt](THIRD_PARTY_NOTICES.txt).
