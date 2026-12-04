using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Bublinky
{
    public enum BlendMode { Normal, Premul, Erase, SourceIn, Clear }
    public enum StencilMode { Draw, WindNZ, WindEO, CoverNZ, CoverEO, Once, ResetLow, ClipSet, ClipReset }

    /// <summary>Immediate-mode GL batcher: one material, state changes flush the batch.</summary>
    public static class Gfx
    {
        static Material mat;
        static bool open;
        static Texture curTex; static int curMode = -1; static BlendMode curBlend; static StencilMode curStencil; static float curR0 = -1;
        public static RenderTexture curTarget; static bool targetSet;
        public static int drawCalls;

        static readonly int P_Tex = Shader.PropertyToID("_MainTex"), P_Mode = Shader.PropertyToID("_Mode"), P_R0 = Shader.PropertyToID("_R0"),
            P_Src = Shader.PropertyToID("_SrcBlend"), P_Dst = Shader.PropertyToID("_DstBlend"), P_SrcA = Shader.PropertyToID("_SrcBlendA"), P_DstA = Shader.PropertyToID("_DstBlendA"),
            P_CM = Shader.PropertyToID("_ColorMask"), P_SRef = Shader.PropertyToID("_SRef"), P_SRM = Shader.PropertyToID("_SRM"), P_SWM = Shader.PropertyToID("_SWM"),
            P_SComp = Shader.PropertyToID("_SComp"), P_SPF = Shader.PropertyToID("_SPassF"), P_SPB = Shader.PropertyToID("_SPassB");

        public static void Init()
        {
            if (mat != null) return;
            var sh = Shader.Find("Hidden/BublinkyDraw");
            if (sh == null) sh = Resources.Load<Shader>("BublinkyDraw");
            mat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
        }

        public static RenderTexture NewTarget(int w, int h, int msaa)
        {
            var desc = new RenderTextureDescriptor(Mathf.Max(1, w), Mathf.Max(1, h), RenderTextureFormat.ARGB32, 24)
            {
                msaaSamples = Mathf.Max(1, msaa),
                useMipMap = false,
                autoGenerateMips = false,
                sRGB = false,
            };
            desc.depthStencilFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil);
            Flush();
            var rt = new RenderTexture(desc) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            rt.Create();
            var prev = RenderTexture.active;
            RenderTexture.active = rt; GL.Clear(true, true, new Color(0, 0, 0, 0));
            RenderTexture.active = prev;
            return rt;
        }

        /// <summary>Make rt the GL target (flushing the previous batch).</summary>
        public static void Target(RenderTexture rt)
        {
            if (targetSet && rt == curTarget) return;
            Flush();
            if (targetSet) GL.PopMatrix();
            curTarget = rt; targetSet = true;
            RenderTexture.active = rt;
            GL.PushMatrix();
            GL.LoadPixelMatrix(0, rt.width, rt.height, 0);
        }

        /// <summary>Forget the current target (after something else changed RenderTexture.active).</summary>
        public static void Invalidate()
        {
            Flush();
            if (targetSet) { GL.PopMatrix(); targetSet = false; curTarget = null; }
            curMode = -1; curTex = null;
        }

        public static void EndFrame()
        {
            Flush();
            if (targetSet) { GL.PopMatrix(); targetSet = false; curTarget = null; }
            RenderTexture.active = null;
            curMode = -1; curTex = null;
        }

        public static void Flush()
        {
            if (open) { GL.End(); open = false; }
        }

        static void SetBlend(BlendMode b)
        {
            switch (b)
            {
                case BlendMode.Normal: mat.SetFloat(P_Src, (float)UnityEngine.Rendering.BlendMode.SrcAlpha); mat.SetFloat(P_Dst, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); mat.SetFloat(P_SrcA, (float)UnityEngine.Rendering.BlendMode.One); mat.SetFloat(P_DstA, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); break;
                case BlendMode.Premul: mat.SetFloat(P_Src, (float)UnityEngine.Rendering.BlendMode.One); mat.SetFloat(P_Dst, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); mat.SetFloat(P_SrcA, (float)UnityEngine.Rendering.BlendMode.One); mat.SetFloat(P_DstA, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); break;
                case BlendMode.Erase: mat.SetFloat(P_Src, (float)UnityEngine.Rendering.BlendMode.Zero); mat.SetFloat(P_Dst, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); mat.SetFloat(P_SrcA, (float)UnityEngine.Rendering.BlendMode.Zero); mat.SetFloat(P_DstA, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); break;
                case BlendMode.SourceIn: mat.SetFloat(P_Src, (float)UnityEngine.Rendering.BlendMode.DstAlpha); mat.SetFloat(P_Dst, (float)UnityEngine.Rendering.BlendMode.Zero); mat.SetFloat(P_SrcA, (float)UnityEngine.Rendering.BlendMode.DstAlpha); mat.SetFloat(P_DstA, (float)UnityEngine.Rendering.BlendMode.Zero); break;
                case BlendMode.Clear: mat.SetFloat(P_Src, (float)UnityEngine.Rendering.BlendMode.Zero); mat.SetFloat(P_Dst, (float)UnityEngine.Rendering.BlendMode.Zero); mat.SetFloat(P_SrcA, (float)UnityEngine.Rendering.BlendMode.Zero); mat.SetFloat(P_DstA, (float)UnityEngine.Rendering.BlendMode.Zero); break;
            }
        }

        static void S(int refv, int rm, int wm, CompareFunction comp, StencilOp pf, StencilOp pb, int colorMask)
        {
            mat.SetFloat(P_SRef, refv); mat.SetFloat(P_SRM, rm); mat.SetFloat(P_SWM, wm); mat.SetFloat(P_SComp, (float)comp);
            mat.SetFloat(P_SPF, (float)pf); mat.SetFloat(P_SPB, (float)pb); mat.SetFloat(P_CM, colorMask);
        }

        static void SetStencil(StencilMode s)
        {
            // bit 0x80 set = outside the clip; low 7 bits = fill winding scratch
            switch (s)
            {
                case StencilMode.Draw: S(0, 0x80, 0, CompareFunction.Equal, StencilOp.Keep, StencilOp.Keep, 15); break;
                case StencilMode.WindNZ: S(0, 0x80, 0x7F, CompareFunction.Equal, StencilOp.IncrementWrap, StencilOp.DecrementWrap, 0); break;
                case StencilMode.WindEO: S(0, 0x80, 0x01, CompareFunction.Equal, StencilOp.Invert, StencilOp.Invert, 0); break;
                case StencilMode.CoverNZ: S(0, 0x7F, 0x7F, CompareFunction.NotEqual, StencilOp.Zero, StencilOp.Zero, 15); break;
                case StencilMode.CoverEO: S(0, 0x01, 0x01, CompareFunction.NotEqual, StencilOp.Zero, StencilOp.Zero, 15); break;
                case StencilMode.Once: S(0, 0xFF, 0x7F, CompareFunction.Equal, StencilOp.IncrementSaturate, StencilOp.IncrementSaturate, 15); break;
                case StencilMode.ResetLow: S(0, 0, 0x7F, CompareFunction.Always, StencilOp.Zero, StencilOp.Zero, 0); break;
                case StencilMode.ClipSet: S(0x80, 0x7F, 0x80, CompareFunction.Equal, StencilOp.Replace, StencilOp.Replace, 0); break;
                case StencilMode.ClipReset: S(0, 0, 0x80, CompareFunction.Always, StencilOp.Zero, StencilOp.Zero, 0); break;
            }
        }

        /// <summary>Begin (or continue) a triangle batch with this state. mode: 0 image/color, 1 alpha-only tint, 2 linear gradient, 3 radial.</summary>
        public static void State(Texture tex, int mode, BlendMode blend, StencilMode stencil, float r0 = 0)
        {
            if (tex == null) tex = Texture2D.whiteTexture;
            if (open && tex == curTex && mode == curMode && blend == curBlend && stencil == curStencil && (mode != 3 || r0 == curR0)) return;
            Flush();
            curTex = tex; curMode = mode; curBlend = blend; curStencil = stencil; curR0 = r0;
            mat.SetTexture(P_Tex, tex); mat.SetFloat(P_Mode, mode); mat.SetFloat(P_R0, r0);
            SetBlend(blend); SetStencil(stencil);
            mat.SetPass(0);
            GL.Begin(GL.TRIANGLES);
            open = true; drawCalls++;
        }

        public static void V(Vector2 p, Color c, float u, float v)
        {
            GL.Color(c); GL.TexCoord2(u, v); GL.Vertex3(p.x, p.y, 0);
        }
        public static void V(float x, float y, Color c, float u, float v)
        {
            GL.Color(c); GL.TexCoord2(u, v); GL.Vertex3(x, y, 0);
        }
    }
}
