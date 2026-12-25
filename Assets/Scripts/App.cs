using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Threading;
using UnityEngine;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Boots the game, runs the frame loop, routes touches and draws the shell (menu, corner buttons, toast).</summary>
    public sealed class App : MonoBehaviour
    {
        public static RenderTexture screenRT;
        public static bool rtFlipped;
        public static App inst;
        public static double cssScale = 1, safeTop, safeLeft, safeRight;
        static Camera cam;
        int lastSW, lastSH;
        double lastTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (inst != null) return;
            var go = new GameObject("Bublinky");
            DontDestroyOnLoad(go);
            go.AddComponent<App>();
        }

        void Awake()
        {
            inst = this;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            Application.targetFrameRate = 60;
            Input.multiTouchEnabled = true;
            Lang.Init(); Gfx.Init(); TextDraw.Init();
            gameObject.AddComponent<Synth>();

            foreach (var c in FindObjectsByType<Camera>(FindObjectsInactive.Exclude)) c.enabled = false;
            var cg = new GameObject("Screen camera"); cg.transform.SetParent(transform);
            cam = cg.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Css.Parse("#dff4ff"); cam.cullingMask = 0; cam.depth = 100;
            cam.orthographic = true; cam.allowMSAA = false; cam.allowHDR = false;
            cg.AddComponent<ScreenBlit>();
            // the scene is empty, so without this there is nothing to hear the game: every sound would play at volume 0
            if (FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude).Length == 0) cg.AddComponent<AudioListener>();

            ctx = new Ctx(null);
            Games.RegisterAll(); StartCoroutine(warmVoices());
            Resize(true);
            current = games["bubbles"]; current.enter(true);
            lastTime = Time.realtimeSinceStartupAsDouble;
            VX.Warm(); Voice.Init();
        }

        void Resize(bool force)
        {
            int sw = Screen.width, sh = Screen.height;
            if (!force && sw == lastSW && sh == lastSH) return;
            lastSW = sw; lastSH = sh;
            double dpi = Screen.dpi > 1 ? Screen.dpi : (Application.isMobilePlatform ? 320 : 96);
            cssScale = Math.max(0.75, Math.min(4, dpi / (Application.isMobilePlatform ? 160 : 96)));
            W = sw / cssScale; H = sh / cssScale;
            double k = Math.min(1, Math.min(Math.sqrt(2400000.0 / Math.max(1, (double)sw * sh)), 2 / cssScale));
            DPR = cssScale * k;
            U = Math.max(1, Math.min(1.6, Math.min(W, H) / 430));
            var sa = Screen.safeArea;
            SAFE_B = sa.y / cssScale; safeTop = (sh - sa.yMax) / cssScale; safeLeft = sa.x / cssScale; safeRight = (sw - sa.xMax) / cssScale;
            int pw = Mathf.Max(1, (int)Math.round(W * DPR)), ph = Mathf.Max(1, (int)Math.round(H * DPR));
            if (screenRT == null || screenRT.width != pw || screenRT.height != ph)
            {
                if (screenRT != null) { screenRT.Release(); Destroy(screenRT); }
                screenRT = Gfx.NewTarget(pw, ph, QualitySettings.antiAliasing > 1 ? QualitySettings.antiAliasing : 4);
            }
            if (current != null) current.resize();
            Menu.Layout();
        }

        void Update()
        {
            Resize(false);
            double nowT = Time.realtimeSinceStartupAsDouble;
            double dt = Math.min(0.05, nowT - lastTime); lastTime = nowT; t += dt;
            RunTimers();
            MusicTick();
            HandleInput();
            if (Time.frameCount % 15 == 0) { var go = Voice.HashGame(); if (go != null) Begin(go); }
            if (Input.GetKeyDown(KeyCode.Escape)) OnBack();

            Gfx.Target(screenRT);
            GL.Clear(true, true, Css.Parse("#dff4ff"));
            ctx.ResetState();
            ctx.setTransform(DPR, 0, 0, DPR, 0, 0);
            try
            {
                // the menu covers the whole screen, so the game behind it rests
                if (inGame) { current.update(dt); stepFx(dt); current.draw(); }
                ctx.ResetState(); ctx.setTransform(DPR, 0, 0, DPR, 0, 0);
                if (inGame) drawFx();
                if (inGame) { drawGuide(dt); drawReward(dt); drawIris(dt); }
                ctx.ResetState(); ctx.setTransform(DPR, 0, 0, DPR, 0, 0);
                if (!inGame) Menu.Draw(dt);
                else DrawCorner(dt);
                DrawToast(dt);
            }
            catch (Exception e) { Debug.LogException(e); ctx.ResetState(); ctx.ResetClipStencil(); }
            Gfx.EndFrame();
            DebugShots();
        }

        // ---------- automated screenshots for testing: -shots menu,bubbles,... -shotdir <folder> ----------
        string[] shotList; string shotDir; int shotIndex = -1, shotFrame;
        void DebugShots()
        {
            if (shotList == null)
            {
                var args = Environment.GetCommandLineArgs();
                int i = Array.IndexOf(args, "-shots");
                if (i < 0 || i + 1 >= args.Length) { shotList = new string[0]; return; }
                AudioListener.volume = 0; shotList = args[i + 1].Split(',');
                int d = Array.IndexOf(args, "-shotdir");
                shotDir = d >= 0 && d + 1 < args.Length ? args[d + 1] : Application.persistentDataPath;
                System.IO.Directory.CreateDirectory(shotDir);
            }
            if (shotList.Length == 0) return;
            shotFrame++;
            if (shotIndex < 0) { if (shotFrame < 60) return; shotIndex = 0; shotFrame = 0; Begin(shotList[0]); return; }
            if (shotFrame == 30 && inGame && !shotList[shotIndex].Contains(":")) { current.down(W * 0.5, H * 0.55, 1); current.up(1); }
            if (shotFrame < 100) return;
            var tmp = RenderTexture.GetTemporary(screenRT.width, screenRT.height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(screenRT, tmp);
            var prev = RenderTexture.active; RenderTexture.active = tmp;
            var tex = new Texture2D(tmp.width, tmp.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, tmp.width, tmp.height), 0, 0); tex.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(tmp);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(shotDir, shotList[shotIndex].Replace(':', '_') + ".png"), tex.EncodeToPNG());
            Destroy(tex);
            shotIndex++; shotFrame = 0;
            if (shotIndex >= shotList.Length) { Application.Quit(); return; }
            Begin(shotList[shotIndex]);
        }
        void Begin(string what)
        {
            if (inGame) goHome();
            if (what == "menu") return;
            if (what == "sounds") { foreach (var k in realNames) Debug.Log("Bublinky: playReal " + k + " = " + playReal(k)); foreach (var k in voiceAnimals) Debug.Log("Bublinky: playVoice " + k + " = " + playVoice(k)); return; }
            if (what == "album") { Menu.albumOpen = true; return; }
            var parts = what.Split(new[] { ':' }, 2);
            startGame(parts[0]);
            if (parts.Length > 1 && current != null) current.debug(parts[1]);
        }

        void OnBack()
        {
            if (inGame) Toast("Do menu: ťukněte na domeček");
            else if (Menu.gateOpen) Menu.gateOpen = false;
            else if (Menu.albumOpen) Menu.albumOpen = false;
            else Application.Quit();
        }

        // ---------- input ----------
        readonly HashSet<int> downIds = new HashSet<int>();
        readonly Dictionary<int, Vector2> lastPos = new Dictionary<int, Vector2>();

        void HandleInput()
        {
            if (Input.touchCount > 0 || downIds.Count > 0 && Input.touchSupported && !Input.mousePresent)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var tc = Input.GetTouch(i);
                    double x = tc.position.x / cssScale, y = (Screen.height - tc.position.y) / cssScale;
                    int id = tc.fingerId + 10;
                    switch (tc.phase)
                    {
                        case TouchPhase.Began: PDown(x, y, id); break;
                        case TouchPhase.Moved: case TouchPhase.Stationary: PMove(x, y, id); break;
                        case TouchPhase.Ended: case TouchPhase.Canceled: PMove(x, y, id); PUp(id); break;
                    }
                }
                if (Input.touchCount > 0) return;
            }
            if (Input.touchCount == 0)
            {
                var mp = Input.mousePosition;
                double mx = mp.x / cssScale, my = (Screen.height - mp.y) / cssScale;
                if (Input.GetMouseButtonDown(0)) PDown(mx, my, 1);
                else if (Input.GetMouseButton(0)) PMove(mx, my, 1);
                // the release event can get lost in a slow browser frame: whatever is no longer held is let go
                if (Input.GetMouseButtonUp(0) || !Input.GetMouseButton(0)) PUp(1);
                if (downIds.Count > 0) foreach (int id in downIds.Where(i => i >= 10).ToList()) PUp(id);
                if (!inGame && Math.Abs(Input.mouseScrollDelta.y) > 0) Menu.Wheel(-Input.mouseScrollDelta.y * 60);
            }
        }

        void PDown(double x, double y, int id)
        {
            downIds.Add(id); lastPos[id] = new Vector2((float)x, (float)y);
            if (!inGame) { Menu.Down(x, y, id); return; }
            if (CornerDown(x, y, id)) return;
            ripples.Add(new Ripple { x = x, y = y, r = 8, life = 0.5, color = "#ffffff" });
            current.down(x, y, id);
        }
        void PMove(double x, double y, int id)
        {
            if (!downIds.Contains(id)) return;
            if (lastPos.TryGetValue(id, out var lp) && Math.Abs(lp.x - x) < 0.01 && Math.Abs(lp.y - y) < 0.01) return;
            lastPos[id] = new Vector2((float)x, (float)y);
            if (!inGame) { Menu.Move(x, y, id); return; }
            if (holdId == id) { if (!InButton(holdBtn, x, y)) EndHold(); return; }
            current.move(x, y, id);
        }
        void PUp(int id)
        {
            if (!downIds.Remove(id)) return;
            lastPos.Remove(id);
            if (!inGame) { Menu.Up(id); return; }
            if (holdId == id) { EndHold(); return; }
            if (homeId == id) { homeId = -1; return; }
            current.up(id);
        }

        // ---------- corner buttons ----------
        sealed class Btn { public string kind; public double x, y, r; }
        static double BtnSize => (W >= 700 && H >= 600) ? 60 : 48;
        List<Btn> Buttons()
        {
            double s = BtnSize, r = s / 2, top = 12 + safeTop + r;
            var l = new List<Btn> { new Btn { kind = "home", x = 12 + safeLeft + r, y = top, r = r } };
            if (Is("paint")) l.Add(new Btn { kind = "clear", x = 70 + safeLeft + r, y = top, r = r });
            l.Add(new Btn { kind = "music", x = W - 12 - safeRight - r, y = top, r = r });
            l.Add(new Btn { kind = "sound", x = W - 12 - safeRight - r - s - 10, y = top, r = r });
            return l;
        }
        static bool InButton(Btn b, double x, double y) => b != null && Math.hypot(x - b.x, y - b.y) < b.r + 4;
        Btn holdBtn; int holdId = -1, homeId = -1; double holdStart;

        bool CornerDown(double x, double y, int id)
        {
            foreach (var b in Buttons())
            {
                if (!InButton(b, x, y)) continue;
                if (b.kind == "home") { homeId = id; if (!current.back()) goHome(); return true; }
                holdBtn = b; holdId = id; holdStart = now();
                Toast(b.kind == "clear" ? "Podržte pro nový papír" : b.kind == "sound" ? "Podržte: zvuky" : "Podržte: hudba");
                return true;
            }
            return false;
        }
        void EndHold() { holdBtn = null; holdId = -1; }

        void DrawCorner(double dt)
        {
            if (holdBtn != null)
            {
                double p = (now() - holdStart) / 800;
                if (p >= 1)
                {
                    var k = holdBtn.kind; EndHold();
                    if (k == "clear") current.clear();
                    else if (k == "sound") { soundOn = !soundOn; Toast("Zvuky " + (soundOn ? "zapnuto" : "vypnuto")); }
                    else if (k == "music") { musicOn = !musicOn; Toast("Hudba " + (musicOn ? "zapnuto" : "vypnuto")); }
                }
            }
            foreach (var b in Buttons())
            {
                bool off = (b.kind == "sound" && !soundOn) || (b.kind == "music" && !musicOn);
                ctx.globalAlpha = off ? 0.45 : 1;
                string bc = b.kind == "home" ? "#ff8a1f" : b.kind == "sound" ? "#2f9cf5" : b.kind == "music" ? "#a05cf0" : "#3cc46e"; PetArt.flat(b.x, b.y + b.r * 0.1, b.r, b.r, "rgba(43,35,64,.25)"); PetArt.flat(b.x, b.y, b.r, b.r, "#ffffff"); PetArt.flat(b.x, b.y, b.r * 0.85, b.r * 0.85, shade(bc, -0.14)); PetArt.flat(b.x, b.y - b.r * 0.06, b.r * 0.83, b.r * 0.78, bc);
                Icons.Draw(b.kind, b.x, b.y, b.r * (BtnSize >= 60 ? 28.0 / 60 : 24.0 / 48));
                if (holdBtn == b)
                {
                    double p = Math.min(1, (now() - holdStart) / 800);
                    ctx.beginPath(); ctx.arc(b.x, b.y, b.r * 22 / 24, -Math.PI / 2, -Math.PI / 2 + p * Math.PI * 2);
                    ctx.strokeStyle = "#ff5a4e"; ctx.lineWidth = 4 * b.r / 24; ctx.lineCap = "butt"; ctx.stroke();
                }
                ctx.globalAlpha = 1;
            }
        }

        // ---------- toast ----------
        static string toastText = ""; static double toastUntil, toastK;
        public static void Toast(string text) { toastText = Lang.T(text); toastUntil = now() + 1800; }
        void DrawToast(double dt)
        {
            toastK += ((now() < toastUntil ? 1 : 0) - toastK) * Math.min(1, dt * 12);
            if (toastK < 0.02) return;
            ctx.globalAlpha = toastK;
            ctx.font = "700 14.4px Nunito";
            double tw = ctx.measureText(toastText).width, bw = tw + 28, bh = 30, bx = W / 2 - bw / 2, by = 70 + safeTop;
            ctx.fillStyle = "rgba(43,35,64,.12)"; rrect(ctx, bx, by + 4, bw, bh, 14); ctx.fill();
            ctx.fillStyle = "#fffdf7"; rrect(ctx, bx, by, bw, bh, 14); ctx.fill();
            ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(toastText, W / 2, by + bh / 2 + 1);
            ctx.globalAlpha = 1;
        }

        public static void OnStartGame(string name) { Screen.sleepTimeout = SleepTimeout.NeverSleep; }
        public static void OnGoHome() { Screen.sleepTimeout = SleepTimeout.SystemSetting; Menu.OnShow(); }

        void OnApplicationFocus(bool f) { if (f) lastTime = Time.realtimeSinceStartupAsDouble; }
    }

    /// <summary>Shows the canvas render texture on screen.</summary>
    public sealed class ScreenBlit : MonoBehaviour
    {
        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            if (App.screenRT != null) Graphics.Blit(App.screenRT, dst);
            else Graphics.Blit(src, dst);
        }
    }

    public static class Haptics
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject vib; static bool tried;
#endif
        public static void Vibrate(int ms)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                if (!tried)
                {
                    tried = true;
                    using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                        vib = act.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
                if (vib != null) vib.Call("vibrate", (long)ms);
            }
            catch (Exception) { vib = null; }
#endif
        }
        // referenced so the build asks for the vibration permission
#if UNITY_ANDROID || UNITY_IOS
        static void PermissionHint() { Handheld.Vibrate(); }
#endif
    }
}
