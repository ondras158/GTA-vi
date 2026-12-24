// The phone game in the browser: the animals speak with the voice built into the device, and the parrot repeats the child.
// What the microphone hears stays in the memory of this page: nothing is saved and nothing is sent anywhere.
var BubVoiceLib = {
  $BV: {
    tts: 0, utter: null, unlocked: false,
    mic: 0, stream: null, ac: null, src: null, node: null, mute: null, mode: 0, floor: 0.006, level: 0, heard: 0, rec: null, pre: [], quiet: 0, loud: 0, len: 0, clip: null, play: null, playAt: 0, playRate: 1, env: null, ask: 0,
    voice: function (lang) {
      if (!window.speechSynthesis) return null;
      var all = speechSynthesis.getVoices(), best = null;
      for (var i = 0; i < all.length; i++) {
        if (all[i].lang.toLowerCase().replace("_", "-").indexOf(lang) !== 0) continue;
        if (!all[i].localService && navigator.onLine === false) continue;
        if (!best || (all[i].localService && !best.localService)) best = all[i];
      }
      return best;
    },
    stopMic: function () {
      BV.ask++; BV.mic = 0; BV.mode = 0; BV.level = 0; BV.rec = null; BV.pre = []; window.bubMic = false;
      if (BV.play) { try { BV.play.stop(); } catch (e) {} BV.play = null; }
      if (BV.node) { BV.node.onaudioprocess = null; try { BV.node.disconnect(); BV.src.disconnect(); BV.mute.disconnect(); } catch (e) {} BV.node = null; }
      if (BV.stream) { BV.stream.getTracks().forEach(function (t) { t.stop(); }); BV.stream = null; }
      try { if (navigator.audioSession) navigator.audioSession.type = "playback"; } catch (e) {}
    },
    hear: function (e) {
      var d = e.inputBuffer.getChannelData(0), n = d.length, sum = 0, i; for (i = 0; i < n; i++) sum += d[i] * d[i];
      var rms = Math.sqrt(sum / n), sec = n / BV.ac.sampleRate; BV.level = rms;
      if (!BV.mode || BV.play) { BV.rec = null; BV.pre = []; return; }
      var part = new Float32Array(d), speech = rms > Math.max(0.014, BV.floor * 3);
      if (!BV.rec) {
        BV.floor += (Math.min(rms, 0.05) - BV.floor) * (rms < BV.floor ? 0.3 : 0.02);
        BV.pre.push(part); while (BV.pre.length * sec > 0.35) BV.pre.shift();
        BV.loud = speech ? BV.loud + sec : 0;
        if (BV.loud >= 0.08) { BV.rec = BV.pre; BV.pre = []; BV.quiet = 0; BV.len = BV.rec.length * sec; }
        return;
      }
      BV.rec.push(part); BV.len += sec; BV.quiet = speech ? 0 : BV.quiet + sec;
      if (BV.quiet < 0.8 && BV.len < 6) return;
      var parts = BV.rec, total = parts.length * n, all = new Float32Array(total), peak = 0.001; BV.rec = null; BV.loud = 0;
      for (i = 0; i < parts.length; i++) all.set(parts[i], i * n);
      if (BV.quiet >= 0.8) all = all.subarray(0, Math.max(n, total - Math.floor(0.6 * BV.ac.sampleRate)));
      for (i = 0; i < all.length; i++) peak = Math.max(peak, Math.abs(all[i]));
      var gain = Math.min(8, 0.85 / peak), fade = Math.floor(0.02 * BV.ac.sampleRate);
      for (i = 0; i < all.length; i++) all[i] *= gain * Math.min(1, i / fade, (all.length - i) / fade);
      BV.clip = BV.ac.createBuffer(1, all.length, BV.ac.sampleRate); BV.clip.getChannelData(0).set(all);
      var hop = Math.floor(BV.ac.sampleRate / 20); BV.env = [];
      for (i = 0; i < all.length; i += hop) { var m = 0; for (var j = i; j < Math.min(all.length, i + hop); j += 4) m = Math.max(m, Math.abs(all[j])); BV.env.push(m); }
      BV.mode = 0; BV.heard++;
    }
  },

  BubVoiceInit: function () {
    if (!window.speechSynthesis) return;
    speechSynthesis.getVoices();
    // iPhones speak only after something was "said" directly in a touch
    var unlock = function () {
      if (BV.unlocked) return; BV.unlocked = true;
      try { var u = new SpeechSynthesisUtterance(" "); u.volume = 0; speechSynthesis.speak(u); } catch (e) {}
      ["touchend", "click"].forEach(function (n) { document.removeEventListener(n, unlock, true); });
    };
    ["touchend", "click"].forEach(function (n) { document.addEventListener(n, unlock, true); });
    document.addEventListener("visibilitychange", function () { if (document.hidden) { speechSynthesis.cancel(); BV.stopMic(); } });
  },
  BubTtsHas: function (lang) { return BV.voice(UTF8ToString(lang)) ? 1 : 0; },
  BubTtsSay: function (text, lang, pitch, rate, vol) {
    var v = BV.voice(UTF8ToString(lang)); if (!v) { BV.tts = 3; return; }
    speechSynthesis.cancel();
    var u = new SpeechSynthesisUtterance(UTF8ToString(text)); u.voice = v; u.lang = v.lang; u.pitch = pitch; u.rate = rate; u.volume = vol;
    BV.utter = u; BV.tts = 1;
    u.onstart = function () { if (BV.utter === u) BV.tts = 2; };
    u.onend = function () { if (BV.utter === u) BV.tts = 0; };
    u.onerror = function () { if (BV.utter === u) BV.tts = 3; };
    speechSynthesis.speak(u); speechSynthesis.resume();
  },
  BubTtsState: function () { return BV.tts; },
  BubTtsStop: function () { BV.utter = null; BV.tts = 0; if (window.speechSynthesis) speechSynthesis.cancel(); },

  BubMicStart: function () {
    if (BV.mic === 1 || BV.mic === 2) return;
    if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) { BV.mic = 4; return; }
    BV.mic = 1; var ask = ++BV.ask; window.bubMic = true;
    try { if (navigator.audioSession) navigator.audioSession.type = "play-and-record"; } catch (e) {}
    navigator.mediaDevices.getUserMedia({ audio: { echoCancellation: true, noiseSuppression: true, autoGainControl: true } }).then(function (s) {
      if (ask !== BV.ask) { s.getTracks().forEach(function (t) { t.stop(); }); return; }
      if (!BV.ac) BV.ac = new (window.AudioContext || window.webkitAudioContext)();
      BV.ac.resume(); BV.stream = s; BV.src = BV.ac.createMediaStreamSource(s); BV.node = BV.ac.createScriptProcessor(2048, 1, 1);
      BV.mute = BV.ac.createGain(); BV.mute.gain.value = 0; BV.src.connect(BV.node); BV.node.connect(BV.mute); BV.mute.connect(BV.ac.destination);
      BV.node.onaudioprocess = BV.hear; BV.floor = 0.006; BV.mic = 2;
      s.getTracks()[0].onended = function () { BV.stopMic(); };
    }).catch(function () { if (ask === BV.ask) { BV.stopMic(); BV.mic = 3; } });
  },
  BubMicStop: function () { BV.stopMic(); },
  BubMicState: function () { return BV.mic; },
  BubMicListen: function (on) { if (on && !BV.mode) { BV.rec = null; BV.pre = []; BV.loud = 0; } BV.mode = on; if (!on) BV.rec = null; },
  BubMicHeard: function () { return BV.heard; },
  BubMicHearing: function () { return BV.rec ? 1 : 0; },
  BubMicLevel: function () { return BV.level; },
  BubMicPlay: function (rate, vol) {
    if (!BV.clip || !BV.ac) return 0;
    var s = BV.ac.createBufferSource(), g = BV.ac.createGain(); s.buffer = BV.clip; s.playbackRate.value = rate; g.gain.value = vol; s.connect(g); g.connect(BV.ac.destination);
    BV.play = s; BV.playAt = BV.ac.currentTime; BV.playRate = rate; s.onended = function () { if (BV.play === s) BV.play = null; }; s.start();
    return BV.clip.duration / rate;
  },
  BubMicMouth: function () {
    if (!BV.play || !BV.env) return -1;
    var i = Math.floor((BV.ac.currentTime - BV.playAt) * BV.playRate * 20); return i < BV.env.length ? BV.env[i] : 0;
  },
  // "#hra=phone:1" in the address opens a game directly (used for testing); returns 1 + writes the text when it changed
  BubHash: function (buf, size) {
    var h = location.hash; if (h.indexOf("#hra=") !== 0 || h === BV.hash) return 0;
    BV.hash = h; stringToUTF8(decodeURIComponent(h.substring(5)), buf, size); return 1;
  }
};
autoAddDeps(BubVoiceLib, "$BV");
mergeInto(LibraryManager.library, BubVoiceLib);
