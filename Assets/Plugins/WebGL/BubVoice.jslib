// The phone game in the browser: the parrot repeats the child, and calls wait until the child has spoken.
// What the microphone hears stays in the memory of this page: nothing is saved and nothing is sent anywhere.
var BubVoiceLib = {
  $BV: {
    mic: 0, stream: null, ac: null, src: null, node: null, mute: null, mode: 0, floor: 0.006, level: 0, heard: 0, rec: null, pre: [], quiet: 0, loud: 0, len: 0, clip: null, play: null, env: null, ask: 0,
    stopPlay: function () {
      var p = BV.play; if (!p) return; BV.play = null; clearTimeout(p.timer);
      p.all.forEach(function (s) { try { s.stop(); } catch (e) {} }); try { p.out.disconnect(); } catch (e) {}
    },
    stopMic: function () {
      BV.ask++; BV.mic = 0; BV.mode = 0; BV.level = 0; BV.rec = null; BV.pre = []; window.bubMic = false;
      BV.stopPlay();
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
    document.addEventListener("visibilitychange", function () { if (document.hidden) BV.stopMic(); });
  },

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
  // Funny voices: 0 parrot, 1 mouse, 2 giant, 3 robot, 4 echo, 5 under water, 6 backwards, 7 a song made of what the child said
  BubMicPlay: function (effect, vol) {
    var ac = BV.ac, clip = BV.clip; if (!clip || !ac) return 0;
    BV.stopPlay();
    var now = ac.currentTime + 0.02, all = [], len = clip.duration, dur = len, out = ac.createGain(), comp = ac.createDynamicsCompressor(), an = ac.createAnalyser();
    out.gain.value = vol; an.fftSize = 512; out.connect(comp); comp.connect(an); an.connect(ac.destination);
    var src = function (buf, rate, to) { var s = ac.createBufferSource(); s.buffer = buf; s.playbackRate.value = rate; s.connect(to); all.push(s); return s; };
    var lfo = function (type, freq, depth, param) { var o = ac.createOscillator(), g = ac.createGain(); o.type = type; o.frequency.value = freq; g.gain.value = depth; o.connect(g); g.connect(param); o.start(now); all.push(o); };
    var filter = function (type, freq, q, gain, to) { var f = ac.createBiquadFilter(); f.type = type; f.frequency.value = freq; f.Q.value = q; f.gain.value = gain; f.connect(to); return f; }, s;
    if (effect === 1) { s = src(clip, 1.8, out); s.start(now); dur = len / 1.8; }
    else if (effect === 2) { s = src(clip, 0.72, filter("lowshelf", 260, 1, 5, out)); s.start(now); dur = len / 0.72; }
    else if (effect === 3) {
      var ring = ac.createGain(), comb = ac.createDelay(0.1), fb = ac.createGain(); ring.gain.value = 0.25; comb.delayTime.value = 0.009; fb.gain.value = 0.6;
      s = src(clip, 1.06, ring); lfo("square", 48, 0.75, ring.gain); ring.connect(out); ring.connect(comb); comb.connect(fb); fb.connect(comb); comb.connect(out); s.start(now); dur = len / 1.06;
    }
    else if (effect === 4) {
      var d = ac.createDelay(1), f = ac.createGain(); d.delayTime.value = 0.34; f.gain.value = 0.55; s = src(clip, 1.12, out); s.connect(d); d.connect(f); f.connect(d); f.connect(out); s.start(now); dur = len / 1.12 + 1.5;
    }
    else if (effect === 5) { var lp = filter("lowpass", 900, 4, 0, out); lfo("sine", 3.1, 450, lp.frequency); s = src(clip, 1.15, lp); lfo("sine", 6.5, 0.24, s.playbackRate); s.start(now); dur = len / 1.15; }
    else if (effect === 6) {
      var n = clip.length, r = ac.createBuffer(1, n, clip.sampleRate), a = clip.getChannelData(0), b = r.getChannelData(0); for (var i = 0; i < n; i++) b[i] = a[n - 1 - i];
      s = src(r, 1.25, out); s.start(now); dur = len / 1.25;
    }
    else if (effect === 7) {
      // the loudest bit of the recording becomes the instrument
      var tune = [0, 0, 7, 7, 9, 9, 7, 5, 5, 4, 4, 2, 2, 0], beat = 0.3, best = 0, at = 0, w = 7, e = BV.env;
      for (var k = 0; k < e.length; k++) { var sum = 0; for (var m = k; m < Math.min(e.length, k + w); m++) sum += e[m]; if (sum > best) { best = sum; at = k; } }
      var from = Math.max(0, at / 20 - 0.03), when = now;
      tune.forEach(function (semi, i) {
        var hold = i % 7 === 6 ? beat * 2 : beat, rate = 1.1 * Math.pow(2, semi / 12), g = ac.createGain(), q = src(clip, rate, g), l = Math.min(hold * 0.95, (len - from) / rate); g.connect(out);
        g.gain.setValueAtTime(0, when); g.gain.linearRampToValueAtTime(1, when + 0.015); g.gain.setValueAtTime(1, when + Math.max(0.02, l - 0.05)); g.gain.linearRampToValueAtTime(0, when + l); q.start(when, from, l * rate + 0.02); when += hold;
      });
      dur = when - now;
    }
    else { var hs = filter("highshelf", 2500, 1, 6, out); s = src(clip, 1.42, hs); lfo("sine", 13, 0.07, s.playbackRate); s.start(now); dur = len / 1.42; }
    BV.play = { all: all, out: out, an: an, data: new Uint8Array(512), timer: setTimeout(function () { BV.stopPlay(); }, dur * 1000 + 120) };
    return dur;
  },
  BubMicMouth: function () {
    if (!BV.play) return -1;
    var d = BV.play.data, m = 0; BV.play.an.getByteTimeDomainData(d); for (var i = 0; i < d.length; i += 2) m = Math.max(m, Math.abs(d[i] - 128)); return m / 128;
  },
  // "#hra=phone:1" in the address opens a game directly (used for testing); returns 1 + writes the text when it changed
  BubHash: function (buf, size) {
    var h = location.hash; if (h.indexOf("#hra=") !== 0 || h === BV.hash) return 0;
    BV.hash = h; stringToUTF8(decodeURIComponent(h.substring(5)), buf, size); return 1;
  }
};
autoAddDeps(BubVoiceLib, "$BV");
mergeInto(LibraryManager.library, BubVoiceLib);
