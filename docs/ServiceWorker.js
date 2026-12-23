// Keeps the whole game in the browser's cache so it also starts without internet.
// The cache name changes with every build, so a new version replaces the old one.
const CACHE = "bublinky-1.0-b74d5309980fa3de5556e871fd7425a3.data.unityweb";
const FILES = [
  "./",
  "index.html",
  "manifest.webmanifest",
  "TemplateData/icons/icon.svg",
  "TemplateData/icons/icon-180.png",
  "TemplateData/icons/icon-192.png",
  "TemplateData/icons/icon-512.png",
  "Build/83340e2812dc6c1ec884c36e96ddc529.loader.js",
  "Build/7c409edc164e28147cdf26a39fb49c70.framework.js.unityweb",
  "Build/b74d5309980fa3de5556e871fd7425a3.data.unityweb",
  "Build/3d45da25266e5c81428a8f1afe31e9fb.wasm.unityweb",
];

self.addEventListener("install", e => {
  e.waitUntil(caches.open(CACHE).then(c => c.addAll(FILES)).then(() => self.skipWaiting()));
});

self.addEventListener("activate", e => {
  e.waitUntil(caches.keys()
    .then(keys => Promise.all(keys.filter(k => k.startsWith("bublinky-") && k !== CACHE).map(k => caches.delete(k))))
    .then(() => self.clients.claim()));
});

self.addEventListener("fetch", e => {
  if (e.request.method !== "GET") return;
  const url = new URL(e.request.url);
  if (url.origin !== location.origin) return;
  // the page itself: try the network first (to pick up a new version), fall back to the cached copy offline
  if (e.request.mode === "navigate") {
    e.respondWith(fetch(e.request).catch(() => caches.match("index.html")));
    return;
  }
  // everything else: cached copy first, network otherwise
  e.respondWith(caches.match(e.request).then(hit => hit || fetch(e.request).then(res => {
    if (res.ok) { const copy = res.clone(); caches.open(CACHE).then(c => c.put(e.request, copy)); }
    return res;
  })));
});
