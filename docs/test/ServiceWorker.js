// Keeps the whole game in the browser's cache so it also starts without internet.
// The cache name changes with every build, so a new version replaces the old one.
const CACHE = "bublinkytest-1.0-cfc314bd1e171cd3b63163b9b4d7fe96.data.unityweb";
const FILES = [
  "./",
  "index.html",
  "manifest.webmanifest",
  "TemplateData/icons/icon.svg",
  "TemplateData/logo.png",
  "TemplateData/icons/icon-180.png",
  "TemplateData/icons/icon-192.png",
  "TemplateData/icons/icon-512.png",
  "Build/1851e21c98e268880f75095c29ac8229.loader.js",
  "Build/78bf72c5421224207b6c27730f3282c1.framework.js.unityweb",
  "Build/cfc314bd1e171cd3b63163b9b4d7fe96.data.unityweb",
  "Build/df433dc4de063d03cfd8af9b5c60a78b.wasm.unityweb",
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
