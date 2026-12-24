// Keeps the whole game in the browser's cache so it also starts without internet.
// The cache name changes with every build, so a new version replaces the old one.
const CACHE = "bublinkytest-1.0-9d0ba034bb026ccaf79a9fbc6d38dace.data.unityweb";
const FILES = [
  "./",
  "index.html",
  "manifest.webmanifest",
  "TemplateData/icons/icon.svg",
  "TemplateData/icons/icon-180.png",
  "TemplateData/icons/icon-192.png",
  "TemplateData/icons/icon-512.png",
  "Build/e12de9bb86a16d8b9978c4e1c378cc5f.loader.js",
  "Build/64e495f2c9ed68795293d041464c1bd7.framework.js.unityweb",
  "Build/9d0ba034bb026ccaf79a9fbc6d38dace.data.unityweb",
  "Build/5702d3848c3fea67cd7f0a8791871a1b.wasm.unityweb",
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
