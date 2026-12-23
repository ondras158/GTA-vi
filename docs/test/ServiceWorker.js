// Keeps the whole game in the browser's cache so it also starts without internet.
// The cache name changes with every build, so a new version replaces the old one.
const CACHE = "bublinkytest-1.0-f195858a15624568e279425060031ae2.data.unityweb";
const FILES = [
  "./",
  "index.html",
  "manifest.webmanifest",
  "TemplateData/icons/icon.svg",
  "TemplateData/icons/icon-180.png",
  "TemplateData/icons/icon-192.png",
  "TemplateData/icons/icon-512.png",
  "Build/9ef386de360874959f5be48672b17a0c.loader.js",
  "Build/7c409edc164e28147cdf26a39fb49c70.framework.js.unityweb",
  "Build/f195858a15624568e279425060031ae2.data.unityweb",
  "Build/e722d57c090e04b130e32a238f4a036f.wasm.unityweb",
];

self.addEventListener("install", e => {
  e.waitUntil(caches.open(CACHE).then(c => c.addAll(FILES)).then(() => self.skipWaiting()));
});

self.addEventListener("activate", e => {
  e.waitUntil(caches.keys()
    .then(keys => Promise.all(keys.filter(k => k.startsWith("bublinkytest-") && k !== CACHE).map(k => caches.delete(k))))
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
