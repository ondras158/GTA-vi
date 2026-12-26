using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Display language. The game's own texts (and the keys of saved progress) are Czech; Slovak is the main language
    /// and is applied when a text is shown. Whole texts are looked up first, then sentence by sentence, then by pattern
    /// ("Kde je {x}?"), so sentences put together from words are translated too.</summary>
    public static class Lang
    {
        const string PREF = "bublinky-lang";
        public static bool sk = true;
        public static string Code => sk ? "SK" : "CZ";

        public static void Init() { sk = PlayerPrefs.GetString(PREF, "sk") != "cs"; }
        public static void Toggle() { sk = !sk; PlayerPrefs.SetString(PREF, sk ? "sk" : "cs"); PlayerPrefs.Save(); }

        static Dictionary<string, string> dict;
        static readonly Dictionary<string, string> cache = new Dictionary<string, string>();
        static readonly HashSet<string> done = new HashSet<string>(); // our own results: never translate them again
        static readonly Regex SENTENCE = new Regex(@"(?<=[.!?])\s+", RegexOptions.CultureInvariant);

        public static string T(string s)
        {
            if (!sk || s == null || s.Length < 2) return s;
            if (cache.TryGetValue(s, out var r)) return r;
            if (done.Contains(s)) return s;
            if (cache.Count > 3000) { cache.Clear(); done.Clear(); }
            string core = s.Trim();
            if (dict == null) Load();
            if (!dict.TryGetValue(core, out r))
            {
                // split first: a pattern must only ever see one sentence
                var parts = SENTENCE.Split(core);
                if (parts.Length > 1) { for (int i = 0; i < parts.Length; i++) parts[i] = Full(parts[i]) ?? parts[i]; r = string.Join(" ", parts); }
                else r = Full(core) ?? core;
            }
            if (core.Length != s.Length) r = s.Replace(core, r);
            cache[s] = r; done.Add(r);
            return r;
        }

        static string Word(string s) => Full(s) ?? s;

        static string Full(string s)
        {
            if (dict == null) Load();
            if (s.Length == 0) return null;
            if (dict.TryGetValue(s, out var r)) return r;
            if (char.IsUpper(s[0]) && dict.TryGetValue(char.ToLowerInvariant(s[0]) + s.Substring(1), out r)) return char.ToUpperInvariant(r[0]) + r.Substring(1);
            char last = s[s.Length - 1];
            if (s.Length > 2 && (last == '.' || last == '!' || last == '?')) { r = Full(s.Substring(0, s.Length - 1)); if (r != null) return r + last; }
            foreach (var (re, to) in PATTERNS)
            {
                var m = re.Match(s); if (!m.Success) continue;
                r = to; for (int g = 1; g < m.Groups.Count; g++) r = r.Replace("{" + g + "}", Word(m.Groups[g].Value));
                return r;
            }
            return null;
        }

        static (Regex, string) P(string re, string to) => (new Regex("^" + re + "$", RegexOptions.CultureInvariant), to);
        static readonly (Regex, string)[] PATTERNS =
        {
            P(@"(.+) se válel v blátě", "{1} sa váľal v blate"),
            P(@"(.+) se válela v blátě", "{1} sa váľala v blate"),
            P(@"(.+) se válelo v blátě", "{1} sa váľalo v blate"),
            P(@"(.+) je nemocný", "{1} je chorý"),
            P(@"(.+) je nemocná", "{1} je chorá"),
            P(@"(.+) je nemocné", "{1} je choré"),
            P(@"Kde je (.+)", "Kde je {1}"),
            P(@"To je (.+)", "To je {1}"),
            P(@"Ano, (.+)", "Áno, {1}"),
            P(@"Teď zahrajeme (.+)", "Teraz zahráme {1}"),
            P(@"Teď (.+)", "Teraz {1}"),
            P(@"Kolik je tu (.+)", "Koľko je tu {1}"),
            P(@"(.+) má hlad", "{1} má hlad"),
            P(@"(.+) papá (.+)", "{1} papá {2}"),
            P(@"Nakreslíme (.+)", "Nakreslíme {1}"),
            P(@"Písmenko (.+)", "Písmenko {1}"),
            P(@"Krásné písmenko (.+)", "Krásne písmenko {1}"),
            P(@"Takhle se píše (.+)", "Takto sa píše {1}"),
            P(@"(.+) jako (.+)", "{1} ako {2}"),
            P(@"Tahle krabice je (.+)", "Táto krabica je {1}"),
            P(@"(.+) sem nepatří", "{1} sem nepatrí"),
            P(@"Sem patří (.+)", "Sem patrí {1}"),
            P(@"(.+) dort", "{1} torta"),
            P(@"Poslouchej: (.+)", "Počúvaj: {1}"),
        };

        static void Load()
        {
            dict = new Dictionary<string, string>();
            foreach (var line in SK.Split('\n'))
            {
                var l = line.Trim(); int i = l.IndexOf('=');
                if (i > 0) dict[l.Substring(0, i)] = l.Substring(i + 1);
            }
        }

        // Czech=Slovak, one per line. A capitalized or punctuated form is found through the plain one.
        const string SK = @"
Jablíčko=Jabĺčko
Bonbon=Cukrík
Sušenka=Sušienka
Jahoda=Jahoda
Třešně=Čerešne
Med=Med
Mrkev=Mrkva
Hvězdička=Hviezdička
Balónek=Balónik
Banán=Banán
Veselá jízda=Veselá jazda
Kam pojedeme?=Kam pôjdeme?
Vyber si auto!=Vyber si auto!
Drž prst a jeď!=Drž prst a jazdi!
Juchú!=Juchú!
Hop!=Hop!
Hurá, jsme v cíli!=Hurá, sme v cieli!
Kde je čí stín?=Kde je čí tieň?
Louka=Lúka
Sladká země=Sladká krajina
Moře=More
Závodní auto=Pretekárske auto
Velká kola=Veľké kolesá
Zmrzlinové auto=Zmrzlinové auto
Kreslení=Kreslenie
Malování=Maľovanie
Autíčka=Autíčka
Značky aut=Značky áut
Lehké značky=Ľahké značky
Zvířátka=Zvieratká
Krmení=Kŕmenie
Pexeso=Pexeso
Kuk!=Kuk!
Koupání=Kúpanie
Myčka=Umyváreň
MYČKA=UMYVÁREŇ
Sněhulák=Snehuliak
Dort=Torta
Zahrádka=Záhradka
Oblékání=Obliekanie
Doktor=Doktor
Barvičky=Farbičky
Uklízení=Upratovanie
Třídění=Triedenie
Počítání=Počítanie
Stíny=Tiene
Skládačka=Skladačka
Spoj tečky=Spoj bodky
Pro děti do 5 let. Nedá se prohrát. Za dokončené hry dítě sbírá nálepky. Domečkem vlevo nahoře se vrátíte do menu. Zvuk, hudba a nový papír fungují jen=Pre deti do 5 rokov. Nedá sa prehrať. Za dokončené hry dieťa zbiera nálepky. Domčekom vľavo hore sa vrátite do menu. Zvuk, hudba a nový papier fungujú len
po podržení.=po podržaní.
Zavřít=Zavrieť
Pro rodiče=Pre rodičov
Změnit jazyk na češtinu?=Zmeniť jazyk na češtinu?
Pro potvrzení vypočítejte příklad:=Na potvrdenie vypočítajte príklad:
Špatně, zkuste jiný příklad.=Nesprávne, skúste iný príklad.
Zrušit=Zrušiť
Za každou dokončenou hru přibude nová nálepka.=Za každú dokončenú hru pribudne nová nálepka.
Tahle hra ještě není hotová=Táto hra ešte nie je hotová
Do menu: ťukněte na domeček=Do menu: ťuknite na domček
Podržte pro nový papír=Podržte pre nový papier
Podržte: zvuky=Podržte: zvuky
Podržte: hudba=Podržte: hudba
Zvuky zapnuto=Zvuky zapnuté
Zvuky vypnuto=Zvuky vypnuté
Hudba zapnuto=Hudba zapnutá
Hudba vypnuto=Hudba vypnutá
POLICIE=POLÍCIA

Ano=Áno
Výborně=Výborne
Hurá=Hurá
Hotovo=Hotovo
Děkuju=Ďakujem
Mňam=Mňam
nula=nula
jedna=jeden
dvě=dva
tři=tri
čtyři=štyri
pět=päť
šest=šesť
sedm=sedem
osm=osem
devět=deväť
deset=desať
jedenáct=jedenásť
dvanáct=dvanásť
třináct=trinásť
čtrnáct=štrnásť
patnáct=pätnásť
červená=červená
oranžová=oranžová
žlutá=žltá
zelená=zelená
modrá=modrá
fialová=fialová
růžová=ružová
hnědá=hnedá
bílá=biela
duha=dúha
duhu=dúhu
kolečko=krúžok
hvězdička=hviezdička
trojúhelník=trojuholník
čtvereček=štvorček
srdíčko=srdiečko

Kravička=Kravička
Bú=Mú
Dává nám mléko.=Dáva nám mlieko.
Prasátko=Prasiatko
Chro chro=Kroch kroch
Rádo se válí v blátě.=Rado sa váľa v blate.
Ovečka=Ovečka
Má teplou vlnu.=Má teplú vlnu.
Kozička=Kozička
Má malou bradku.=Má malú briadku.
Slepička=Sliepočka
Kokodák=Kotkodák
Snáší vajíčka.=Znáša vajíčka.
Koník=Koník
Umí rychle běhat.=Vie rýchlo behať.
Pejsek=Psík
Haf haf=Hav hav
Hlídá domeček.=Stráži domček.
Kočička=Mačička
Chytá myšky.=Chytá myšky.
Kachnička=Kačička
Kvák kvák=Kač kač
Ráda plave na rybníku.=Rada pláva na rybníku.
Králíček=Králiček
Má dlouhé uši.=Má dlhé uši.
Sova=Sova
V noci nespí, hlídá les.=V noci nespí, stráži les.
Medvěd=Medveď
Má rád sladký med.=Má rád sladký med.
Ježek=Ježko
Má na zádech bodlinky.=Má na chrbte pichliače.
Veverka=Veverička
Schovává si oříšky.=Schováva si oriešky.
Liška=Líška
Má huňatý ocásek.=Má huňatý chvostík.
Vlk=Vlk
Vyje na měsíc.=Zavýja na mesiac.
Včelka=Včielka
Dělá sladký med.=Robí sladký med.
Myška=Myška
Má ráda sýr.=Má rada syr.
Slon=Slon
Má dlouhý chobot.=Má dlhý chobot.
Lev=Lev
Je král zvířat.=Je kráľ zvierat.
Opička=Opička
Ráda jí banány.=Rada je banány.
Žirafa=Žirafa
Má nejdelší krk.=Má najdlhší krk.
Má černobílé pruhy.=Má čiernobiele pruhy.
Tygr=Tiger
Má oranžové pruhy.=Má oranžové pruhy.
Hroch=Hroch
Rád se koupe ve vodě.=Rád sa kúpe vo vode.
Krokodýl=Krokodíl
Má velkou tlamu.=Má veľkú tlamu.
Rybička=Rybička
Dýchá pod vodou.=Dýcha pod vodou.
Žabka=Žabka
Skáče do vody.=Skáče do vody.
Chobotnice=Chobotnica
Má osm chapadel.=Má osem chápadiel.
Velryba=Veľryba
Je největší zvíře na světě.=Je najväčšie zviera na svete.
Želva=Korytnačka
Nosí domeček na zádech.=Nosí domček na chrbte.
Krab=Krab
Chodí bokem.=Chodí bokom.
Tučňák=Tučniak
Neumí létat, ale krásně plave.=Nevie lietať, ale krásne pláva.
Delfín=Delfín
Rád skáče nad vlny.=Rád skáče nad vlny.
Zajíček=Zajačik
Medvídek=Macko
Motýlek=Motýlik
Beruška=Lienka
Kuřátko=Kuriatko
Ptáček=Vtáčik
Dinosaurus=Dinosaurus
Na statku=Na farme
V lese=V lese
U vody=Pri vode

Co papá=Čo papá
Ne, to nepapá.=Nie, to nepapá.
kost=kosť
mlíčko=mliečko
mrkvičku=mrkvičku
banán=banán
sýr=syr
kukuřici=kukuricu
trávu=trávu
oříšek=oriešok
rybičku=rybičku
kytičku=kvietok

Hasiči=Hasiči
Sanitka=Sanitka
Policie=Polícia
Hú hú hú=Hú hú hú
Motorka=Motorka
Náklaďák=Nákladiak
Letadlo=Lietadlo
Vrtulník=Vrtuľník
Znáš všechna auta!=Poznáš všetky autá!

Drak=Drak
Domeček=Domček
Zmrzlina=Zmrzlina
Loďka=Loďka
Hříbek=Hríbik
Deštník=Dáždnik
Stromeček=Stromček
Jablko=Jablko
Sluníčko=Slniečko
Spoj tečky podle čísel.=Spoj bodky podľa čísel.
Začni jedničkou!=Začni jednotkou!
Umyjeme ho mýdlem.=Umyjeme ho mydlom.
Umyjeme ji mýdlem.=Umyjeme ju mydlom.
Samá pěna!=Samá pena!
Teď ji spláchneme sprchou.=Teraz ju spláchneme sprchou.
A teď vysušíme kožíšek fénem.=A teraz vysušíme kožúšok fénom.
Děkuju za koupel!=Ďakujem za kúpeľ!

Obrázky=Obrázky
Písmenka=Písmenká
Vyber si písmenko!=Vyber si písmenko!
Vyber si zvířátko!=Vyber si zvieratko!
Vyber si, co budeme kreslit!=Vyber si, čo budeme kresliť!
Dívej se, jak se píše!=Pozeraj sa, ako sa píše!
Dívej se!=Pozeraj sa!
Ještě jednu čáru.=Ešte jednu čiaru.
Další čára.=Ďalšia čiara.
Teď si to vybarvi!=Teraz si to vyfarbi!
Vyber barvu a ťukni do obrázku.=Vyber farbu a ťukni do obrázka.
Děkuju, jsem krásně barevný!=Ďakujem, som krásne farebný!
To je krásně vybarvené!=To je krásne vyfarbené!
Až budeš chtít, ťukni na Pokračovat.=Keď budeš chcieť, ťukni na Pokračovať.
Až budeš chtít kreslit, ťukni na Pokračovat.=Keď budeš chcieť kresliť, ťukni na Pokračovať.
Pokračovat ▶=Pokračovať ▶
Další ▶=Ďalej ▶
Kouzelná hůlka vrátí původní barvy.=Čarovná palička vráti pôvodné farby.
Teď ty!=Teraz ty!
Začni u zelené tečky a jeď podle šipky.=Začni pri zelenej bodke a choď podľa šípky.
Začni u zelené tečky.=Začni pri zelenej bodke.

sluníčko=slniečko
domeček=domček
hvězdičku=hviezdičku
strom=strom
autíčko=autíčko
balónek=balónik
sněhuláka=snehuliaka
raketu=raketu
hříbek=hríbik
motýlka=motýlika
pejska=psíka
kočičku=mačičku
zajíčka=zajačika
prasátko=prasiatko
medvídka=macka
ptáčka=vtáčika
želvu=korytnačku
žabku=žabku
myšku=myšku
kuřátko=kuriatko
slona=slona
lva=leva
žirafu=žirafu
kravičku=kravičku
berušku=lienku
sovu=sovu
koníka=koníka
opičku=opičku
tygra=tigra
pandu=pandu
lišku=líšku
ježka=ježka
dinosaura=dinosaura
Kytička=Kvietok

Teď paprsky.=Teraz lúče.
Nejdřív nakreslíme kolečko.=Najprv nakreslíme krúžok.
A úsměv!=A úsmev!
Nejdřív čtverec.=Najprv štvorec.
Pak střechu.=Potom strechu.
A dveře.=A dvere.
Nakreslíme kvítek.=Nakreslíme kvietok.
Prostředek.=Stred.
Stonek.=Stonka.
A lísteček.=A lístoček.
Nahoru, dolů, nahoru, dolů.=Hore, dole, hore, dole.
Korunu stromu.=Korunu stromu.
A kmen.=A kmeň.
Nejdřív auto.=Najprv auto.
Kolo.=Koleso.
A druhé kolo.=A druhé koleso.
Velký balónek.=Veľký balónik.
A provázek.=A šnúrka.
Velká koule.=Veľká guľa.
Malá koule.=Malá guľa.
Červený oblouk.=Červený oblúk.
Žlutý oblouk.=Žltý oblúk.
Modrý oblouk.=Modrý oblúk.
Nejdřív raketu.=Najprv raketu.
Křidélko.=Krídelko.
Druhé křidélko.=Druhé krídelko.
A oheň!=A oheň!
Klobouček.=Klobúčik.
Nožička.=Nožička.
Levé křídlo.=Ľavé krídlo.
Pravé křídlo.=Pravé krídlo.
Tělíčko.=Telíčko.
Tykadla.=Tykadlá.
Hlavička.=Hlavička.
Ouško.=Uško.
Druhé ouško.=Druhé uško.
Čumáček.=Ňufáčik.
Fousky.=Fúziky.
Dlouhé ouško.=Dlhé uško.
Rypáček.=Rypáčik.
Kulaté tělíčko.=Guľaté telíčko.
Zobáček.=Zobáčik.
Nožičky.=Nožičky.
Ocásek.=Chvostík.
Krunýř.=Pancier.
Široká hlava.=Široká hlava.
Očička.=Očká.
Kulaté ouško.=Guľaté uško.
Kulaté kuřátko.=Guľaté kuriatko.
Velké ucho.=Veľké ucho.
Druhé ucho.=Druhé ucho.
Dlouhý chobot.=Dlhý chobot.
Velká hříva.=Veľká hriva.
Ouška.=Ušká.
Dlouhý krk.=Dlhý krk.
Růžky.=Rožky.
Čumák.=Ňufák.
Kulatá beruška.=Guľatá lienka.
Čára uprostřed.=Čiara uprostred.
Velké oko.=Veľké oko.
Druhé oko.=Druhé oko.
Dlouhá hlavička.=Dlhá hlavička.
Hříva.=Hriva.
Obličej.=Tvár.
Černá ouška.=Čierne ušká.
Skvrnka kolem oka.=Škvrnka okolo oka.
Druhá skvrnka.=Druhá škvrnka.
Bodlinky.=Pichliače.
Velké tělíčko.=Veľké telíčko.
Dlouhý krk a hlava.=Dlhý krk a hlava.

citron=citrón
dort=darček
ementál=ementál
fotbal=futbal
hruška=hruška
ibišek=ibištek
kočka=koník

Óda na radost=Óda na radosť
♪ Óda na radost=♪ Óda na radosť
Rolničky=Rolničky
Stupnice=Stupnica
♪ Stupnice=♪ Stupnica
Xylofon=Xylofón
Klavír=Klavír
Zvonky=Zvončeky
Kytara=Gitara
Bubny=Bubny
Velký buben=Veľký bubon
Malý buben=Malý bubon
Činel=Činel
Tamburína=Tamburína
Ťukej na hvězdičku a zahraj písničku!=Ťukaj na hviezdičku a zahraj pesničku!
Ťukej na hvězdičku.=Ťukaj na hviezdičku.

Všechny dvojice jsou nalezené.=Všetky dvojice sú nájdené.
jablíček=jabĺčok
hrušek=hrušiek
jahod=jahôd
banánů=banánov
kuřátek=kuriatok
rybiček=rybičiek
hvězdiček=hviezdičiek
balónků=balónikov
autíček=autíčok
berušek=lienok
kytiček=kvietkov
sušenek=keksíkov
Zkus je spočítat.=Skús ich spočítať.

Kde je můj stín?=Kde je môj tieň?
To není můj stín.=To nie je môj tieň.
Poskládej obrázek!=Poskladaj obrázok!
Teď to opláchneme sprchou.=Teraz to opláchneme sprchou.
A teď vyleštit!=A teraz vyleštiť!
Auto je čisté a blýská se!=Auto je čisté a leskne sa!
Auto je celé od bláta.=Auto je celé od blata.
Umyjeme ho houbičkou!=Umyjeme ho hubkou!

Postavíme sněhuláka!=Postavíme snehuliaka!
Ťukni a ulepíme kouli.=Ťukni a ulepíme guľu.
Já jsem sněhulák.=Ja som snehuliak.
Děkuju, že jsi mě postavil!=Ďakujem, že si ma postavil!
Sněhulák potřebuje nos, klobouk, šálu a koště.=Snehuliak potrebuje nos, klobúk, šál a metlu.
Jedna koule!=Jedna guľa!
Druhá koule!=Druhá guľa!
mrkev=mrkva
klobouk=klobúk
šála=šál
koště=metla
Venku prší!=Vonku prší!
Co si oblečeme?=Čo si oblečieme?
pláštěnka=pláštenka
bunda=bunda
čepice=čiapka
holínky=gumáky
Venku sněží a je zima, brrr!=Vonku sneží a je zima, brrr!
zimní boty=zimné topánky
Svítí sluníčko a je horko!=Svieti slniečko a je horúco!
Co si vezmeme?=Čo si vezmeme?
brýle=okuliare
kraťasy=kraťasy
Hurá, jdeme skákat do louží!=Hurá, ideme skákať do mlák!
Teď mi je teploučko.=Teraz mi je teplučko.
Jdeme bobovat!=Ideme bobovať!
Jupí, jdeme na sluníčko!=Jupí, ideme na slniečko!
To se teď nehodí.=To sa teraz nehodí.

teploměr=teplomer
lék=liek
náplast=náplasť
pusinka=pusinka
Poslechneme srdíčko!=Vypočujeme si srdiečko!
Teď změříme teplotu.=Teraz zmeriame teplotu.
Pomůže lék.=Pomôže liek.
Má horečku!=Má horúčku!
Mňam, sladký sirup.=Mňam, sladký sirup.
A teď náplast na bolavé koleno.=A teraz náplasť na boľavé koleno.
Ještě pusinku na zahojení!=Ešte pusinku na zahojenie!
Děkuju, už je mi dobře!=Ďakujem, už mi je dobre!
Sem to nepatří.=Sem to nepatrí.
Zkus to tam, kde to svítí.=Skús to tam, kde to svieti.

jídlo=jedlo
zvířátka=zvieratká
doprava=doprava
hračky=hračky
Chleba=Chlieb
Brokolice=Brokolica
Kolo=Bicykel
Míč=Lopta
Kostky=Kocky
Pyramida=Pyramída
Kyblík=Vedierko
Barvy=Farby
Ukliď hračky do krabic podle barvy.=Uprac hračky do krabíc podľa farby.
Roztřiď věci do správných krabic.=Roztrieď veci do správnych krabíc.
Všechno je uklizené.=Všetko je upratané.
Čokoládový=Čokoládová
Vanilkový=Vanilková
Jahodový=Jahodová
Upečeme dort!=Upečieme tortu!
Jaký bude?=Aká bude?
A jakou polevu?=A akú polevu?
Teď dort ozdobíme!=Teraz tortu ozdobíme!
Sfoukni svíčky!=Sfúkni sviečky!
Ťukni na plamínky.=Ťukni na plamienky.
Hodně štěstí!=Veľa šťastia!
Slunečnice=Slnečnica
Rajče=Paradajka
Kukuřice=Kukurica
Tulipán=Tulipán
Zasadíme semínka!=Zasadíme semienka!
Ťukni na každý dolík.=Ťukni na každú jamku.
Teď zalij!=Teraz polievaj!
Jezdi prstem nad záhonkem.=Jazdi prstom nad záhonom.
Sluníčko svítí a všechno roste!=Slniečko svieti a všetko rastie!
Teď sklidíme úrodu.=Teraz pozbierame úrodu.
Košík je plný.=Košík je plný.
Telefon=Telefón
Stavba=Stavba
Jeřáb=Žeriav
Bourání=Búranie
Kostky=Kocky
Raketa=Raketa
Obkresli=Obkresli
Dílna=Dielňa
Silnice=Cesta
Bagr=Bager
Co budeme stavět?=Čo budeme stavať?
Školní autobus=Školský autobus
Do školy=Do školy
Písnička=Pesnička
Autobusová dílna=Autobusová dielňa
Co podnikneme s autobusem?=Čo podnikneme s autobusom?
Podrž prst a jedeme!=Podrž prst a ideme!
Zastávka! Ťukni na dveře.=Zastávka! Ťukni na dvere.
Červená. Počkáme.=Červená. Počkáme.
Kačenky! Zatrub jim.=Kačičky! Zatrúb im.
Jsme ve škole! Ťukni na dveře.=Sme v škole! Ťukni na dvere.
Nastupujeme!=Nastupujeme!
Prší! Zapni stěrače.=Prší! Zapni stierače.
Už neprší. Podívej, duha!=Už neprší. Pozri, dúha!
Zelená! Jedeme.=Zelená! Ideme.
Děkujeme, kačenky!=Ďakujeme, kačičky!
Jedeme do školy! Podrž prst.=Ideme do školy! Podrž prst.
Jedeme do zoo! Podrž prst.=Ideme do zoo! Podrž prst.
Jedeme na hřiště! Podrž prst.=Ideme na ihrisko! Podrž prst.
Jedeme k moři! Podrž prst.=Ideme k moru! Podrž prst.
Jsme v zoo! Ťukni na dveře.=Sme v zoo! Ťukni na dvere.
Jsme na hřišti! Ťukni na dveře.=Sme na ihrisku! Ťukni na dvere.
Jsme u moře! Ťukni na dveře.=Sme pri mori! Ťukni na dvere.
Hurá za zvířátky!=Hurá za zvieratkami!
Hurá na hřiště!=Hurá na ihrisko!
Hurá do vody!=Hurá do vody!
Všichni jedou! Hurá!=Všetci sa vezú! Hurá!
Slepička s kuřátky! Zatrub jim.=Sliepočka s kuriatkami! Zatrúb im.
Ovečky! Zatrub jim.=Ovečky! Zatrúb im.
Ježečci! Zatrub jim.=Ježkovia! Zatrúb im.
Prasátka! Zatrub jim.=Prasiatka! Zatrúb im.
Děkujeme!=Ďakujeme!
Balónky! Praskni je.=Balóny! Praskni ich.
Paráda! Jedeme dál.=Paráda! Ideme ďalej.
Listí na cestě! Ťukej.=Lístie na ceste! Ťukaj.
Sníh na cestě! Ťukej.=Sneh na ceste! Ťukaj.
Krabice na cestě! Ťukej.=Škatule na ceste! Ťukaj.
Hotovo! Cesta je volná.=Hotovo! Cesta je voľná.
Sněží! Zapni stěrače.=Sneží! Zapni stierače.
Už nesněží. Jedeme dál!=Už nesneží. Ideme ďalej!
Tunel! Rozsviť světla.=Tunel! Rozsvieť svetlá.
Tunel! Jedeme skrz.=Tunel! Prejdeme cezeň.
Je večer. Rozsviť světla!=Je večer. Rozsvieť svetlá!
Šplouch!=Čľup!
Všichni jedou! Hurá do školy!=Všetci sa vezú! Hurá do školy!
Jedeme dál!=Ideme ďalej!
Jedna!=Jeden!
Dvě!=Dva!
Tři!=Tri!
Čtyři!=Štyri!
Pět!=Päť!
Zvoní! Hurá do školy!=Zvoní! Hurá do školy!
Kola se točí dokola!=Kolesá sa točia dokola!
Dveře: otevřít, zavřít!=Dvere: otvoriť, zatvoriť!
Stěrače: šup, šup, šup!=Stierače: šup, šup, šup!
Klakson dělá tú tú tú!=Klaksón robí tú tú tú!
Světla blikají: blik, blik!=Svetlá blikajú: blik, blik!
Zvířátka skáčou: hop, hop!=Zvieratká skáču: hop, hop!
Ťukej na autobus!=Ťukaj na autobus!
A teď celá písnička!=A teraz celá pesnička!
Co ještě umí autobus?=Čo ešte vie autobus?
Autobus je špinavý. Umyjeme ho!=Autobus je špinavý. Umyjeme ho!
Nafoukneme pneumatiky! Ťukej na pumpu.=Nafúkame pneumatiky! Ťukaj na pumpu.
Natankujeme! Dej hadici k nádrži.=Natankujeme! Daj hadicu k nádrži.
Jakou bude mít barvu?=Akú bude mať farbu?
Nalepíme samolepky!=Nalepíme nálepky!
Hotovo! Ťukni, ať vyjede.=Hotovo! Ťukni, nech vyrazí.
Krásně čistý!=Krásne čistý!
Šťastnou cestu!=Šťastnú cestu!
Dej okna na místo.=Daj okná na miesto.
Zbourej starý dům!=Zbúraj starý dom!
Postav nový!=Postav nový!
Slož stavbu z kostek.=Zlož stavbu z kociek.
Postav raketu!=Postav raketu!
Jeď prstem po čáře.=Choď prstom po čiare.
Řež pilkou!=Píl pílkou!
Zatluč hřebíky!=Zatlč klince!
Natři boudu!=Natri búdu!
Oprav cestu!=Oprav cestu!
Naber písek!=Naber piesok!
";
    }
}
