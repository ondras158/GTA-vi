"""Collect every phrase the game can say: string literals from the source, data-driven sentences, and single words."""
import re, json, sys, unicodedata

src = open(sys.argv[1], encoding='utf-8').read()
js = src[src.index('<script>'):]

def norm(t):
    t = unicodedata.normalize('NFC', t).lower()
    t = re.sub(r"[^\w\s]", ' ', t)
    return ' '.join(t.split())

phrases = {}
def add(t):
    t = ' '.join(t.split()).strip()
    if not t or not re.search(r'[A-Za-zÀ-ž]', t): return
    k = norm(t)
    if k and k not in phrases: phrases[k] = t

CZ = re.compile(r'[áčďéěíňóřšťúůýžÁČĎÉĚÍŇÓŘŠŤÚŮÝŽ]')
CODE = re.compile(r'[#(){};=<>/\\$`@|_^~\[\]]|px|rgba|\d')

# 1. string literals that look like Czech text
lits = re.findall(r"'((?:[^'\\\n]|\\.)*)'", js)
for s in lits:
    s = s.replace("\\'", "'")
    if CODE.search(s) or len(s) > 140: continue
    if CZ.search(s) or ' ' in s.strip() or re.match(r'^[A-ZČŠŘŽ][a-zá-ž]+[!.?]?$', s):
        if re.search(r'[a-zá-ž]{2}', s): add(s)

# ASCII-only Czech words used as data (numbers, colors, food, names)
for w in ['nula', 'jedna', 'sedm', 'osm', 'deset', 'kost', 'med', 'bambus', 'Duha', 'Auto', 'Lev', 'Vlk', 'Krab', 'Panda', 'Slon', 'Zebra', 'Opel', 'Ford', 'Fiat', 'Mazda', 'Honda', 'Tesla', 'Kia', 'Lada', 'Lotus', 'Volvo', 'Smart', 'Tata', 'Man', 'Daf', 'Mini', 'Audi', 'Seat', 'Tatra', 'Isuzu', 'Subaru', 'Suzuki', 'Lexus', 'Pagani', 'Ferrari', 'Mercedes', 'Bentli', 'Bugati', 'Mahindra', 'Infiniti', 'Lamborgini', 'Mazerati', 'Iveko', 'Rem', 'Hamr', 'Nió', 'Kupra', 'Džíp', 'Abart', 'Sáb', 'Alpín', 'Čeri', 'Džílí', 'Bjuik', 'Linkoln', 'Kadilak', 'Dodž', 'Krajsler', 'Meklaren', 'Kénigsek', 'Rouvr', 'Skánija']:
    add(w)

def grab(pattern, text=js):
    return re.findall(pattern, text)

# 2. data-driven sentences, spelled exactly as the code builds them
colors = ['červená', 'žlutá', 'zelená', 'modrá', 'růžová', 'fialová', 'oranžová', 'hnědá']
shapes = ['kolečko', 'hvězdička', 'trojúhelník', 'čtvereček', 'srdíčko']
for c in colors + shapes:
    add(f'Kde je {c}?'); add(c)
add('Tahle krabice je ' + 'červená' + '.')

animals = grab(r"\{ e: '[^']+', n: '([^']+)',\s+s: '([^']+)',\s+h: '[^']+',\s+f: '([^']+)'")
for n, s_, f in animals:
    add(f'{n}. {s_}'); add(f'{n}. {f}'); add(n); add(s_)

feed = grab(r"\{ e: '[^']+', n: '([^']+)', food: '[^']+', acc: '([^']+)' \}")
for n, acc in feed:
    add(f'{n} má hlad. Co papá?'); add(f'Mňam! {n} papá {acc}.')

veh = grab(r"\{ k: '[a-z]+', n: '([^']+)', s: '([^']+)'")
for n, s_ in veh: add(f'{n}! {s_}'); add(n); add(s_)

brands = grab(r"\['([^']+)', '([^']+)'\]")
for name, sy in brands:
    if len(name) > 20: continue
    add(f'Kde je {sy}?'); add(sy)

NUM = ['nula', 'jedna', 'dvě', 'tři', 'čtyři', 'pět', 'šest', 'sedm', 'osm', 'devět', 'deset', 'jedenáct', 'dvanáct']
for i, w in enumerate(NUM):
    add(w)
for g in grab(r"\{ e: '[^']+', g: '([^']+)' \}"): add(f'Kolik je tu {g}?')

pics = grab(r"\{ n: '([^']+)', acc: '([^']+)'")
for n, acc in pics:
    add(f'Nakreslíme {acc}. Dívej se!'); add(n)
letters = grab(r"\['([A-Z])', '([^']+)', '[^']+', \[")
for ch, word in letters:
    add(f'{ch} jako {word}!'); add(ch)
for n in ['Čokoládový', 'Vanilkový', 'Jahodový']: add(f'{n} dort! A jakou polevu?')
for n in ['Mrkev', 'Slunečnice', 'Jahoda', 'Rajče', 'Kukuřice', 'Tulipán', 'Brokolice', 'Klobouk', 'Šála', 'Koště']: add(f'{n}!')
for n in ['deštník', 'kabát', 'holínky', 'šála', 'rukavice', 'zimní boty', 'brýle', 'klobouk', 'kraťasy']:
    add(n)
items = grab(r"\['[^']+', '([A-ZČŠŘŽÚ][^']*)'\]")
for n in items: add(n)
for n in ['Drak', 'Domeček', 'Rybička', 'Hvězdička', 'Srdíčko']: add(f'{n}!')
for n in ['Hvězdička', 'Stupnice']: add(f'Hurá! {n}!')
add('Ahoj, já jsem Bublinka. Hlas funguje.')

# 3. every single word, so any sentence can be put together from pieces
words = set()
for t in list(phrases.values()):
    for w in re.findall(r"[A-Za-zÀ-ž]+", t):
        if len(w) >= 1: words.add(w.lower())
# single words: only the short helper words that link the pieces together
for w in ['ano', 'hurá', 'kuk', 'teď', 'to', 'je', 'jako', 'písmenko', 'výborně', 'dort', 'jedna', 'koule']: add(w)

out = [{'k': k, 't': t} for k, t in phrases.items()]
json.dump(out, open(sys.argv[2], 'w', encoding='utf-8'), ensure_ascii=False, indent=0)
print('phrases', len(out), 'words', len(words))
