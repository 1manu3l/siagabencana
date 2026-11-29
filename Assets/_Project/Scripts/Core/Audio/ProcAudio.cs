using System;
using UnityEngine;

namespace SiagaBencana.Core
{
    public enum Sfx { Click, Hover, Footstep, Pickup, GlassBreak, Impact, Tick, Star, Success, Fail, Whistle, Zap, Splash, Heartbeat, Decision }
    public enum LoopSfx { Rumble, Alarm, Water, Rain }

    /// <summary>Sintesis audio prosedural (tanpa file audio eksternal, bebas lisensi). Diganti aset nyata bila tersedia (Docs/ASSET_LICENSES.md).</summary>
    public static class ProcAudio
    {
        private const int Rate = 22050;

        private static AudioClip Make(string name, float sec, Func<float, int, float> gen, float edgeFade = 0.01f)
        {
            int n = Mathf.Max(1, (int)(sec * Rate));
            var data = new float[n];
            int fade = Mathf.Max(1, (int)(edgeFade * Rate));
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float v = gen(t, i);
                float e = Mathf.Min(1f, Mathf.Min(i, n - 1 - i) / (float)fade);
                data[i] = Mathf.Clamp(v * e, -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float Sin(float f, float t) => Mathf.Sin(2f * Mathf.PI * f * t);
        private static float Dec(float t, float tau) => Mathf.Exp(-t / tau);

        public static AudioClip BuildSfx(Sfx s)
        {
            var rnd = new System.Random(100 + (int)s);
            float lp = 0f;
            Func<float> noise = () => (float)(rnd.NextDouble() * 2.0 - 1.0);
            switch (s)
            {
                case Sfx.Click: return Make("click", 0.08f, (t, i) => Sin(1300f, t) * Dec(t, 0.02f) * 0.5f);
                case Sfx.Hover: return Make("hover", 0.05f, (t, i) => Sin(900f, t) * Dec(t, 0.015f) * 0.25f);
                case Sfx.Footstep: return Make("step", 0.16f, (t, i) => { lp += (noise() - lp) * 0.18f; return lp * Dec(t, 0.04f) * 1.6f; });
                case Sfx.Pickup: return Make("pickup", 0.25f, (t, i) => (Sin(660f, t) * (t < 0.1f ? 1f : 0f) + Sin(990f, t) * (t >= 0.1f ? 1f : 0f)) * Dec(t, 0.12f) * 0.45f);
                case Sfx.GlassBreak: return Make("glass", 0.9f, (t, i) => (noise() * 0.5f * Dec(t, 0.12f) + (Sin(3100f, t) + Sin(4700f, t) + Sin(6900f, t)) * 0.12f * Dec(t, 0.25f)) * 0.8f);
                case Sfx.Impact: return Make("impact", 0.5f, (t, i) => { lp += (noise() - lp) * 0.08f; return (Sin(70f - 30f * t, t) * 0.9f + lp) * Dec(t, 0.12f); });
                case Sfx.Tick: return Make("tick", 0.04f, (t, i) => Sin(1800f, t) * Dec(t, 0.01f) * 0.35f);
                case Sfx.Star: return Make("star", 0.7f, (t, i) => (Sin(880f, t) + Sin(1320f, t) * 0.6f + Sin(1760f, t) * 0.3f) * Dec(t, 0.25f) * 0.35f);
                case Sfx.Success: return Make("success", 1.1f, (t, i) => { float[] n = { 523f, 659f, 784f, 1046f }; int k = Mathf.Min(3, (int)(t / 0.2f)); float lt = t - k * 0.2f; return (Sin(n[k], t) + Sin(n[k] * 2f, t) * 0.3f) * Dec(lt, 0.25f) * 0.35f; });
                case Sfx.Fail: return Make("fail", 1.0f, (t, i) => { float[] n = { 392f, 330f, 262f }; int k = Mathf.Min(2, (int)(t / 0.3f)); float lt = t - k * 0.3f; return Sin(n[k], t) * Dec(lt, 0.3f) * 0.4f; });
                case Sfx.Whistle: return Make("whistle", 0.6f, (t, i) => Sin(2800f + Mathf.Sin(t * 40f) * 80f, t) * Mathf.Min(1f, t * 30f) * Dec(t, 0.5f) * 0.3f);
                case Sfx.Zap: return Make("zap", 0.3f, (t, i) => noise() * Dec(t, 0.08f) * Mathf.Sign(Sin(120f, t)) * 0.5f);
                case Sfx.Splash: return Make("splash", 0.35f, (t, i) => { lp += (noise() - lp) * 0.35f; return lp * Dec(t, 0.1f) * 1.2f; });
                case Sfx.Heartbeat: return Make("heart", 0.9f, (t, i) => (Sin(55f, t) * Dec(t % 0.45f, 0.06f) * (t < 0.9f ? 1f : 0f)) * 0.9f);
                default: return Make("decision", 0.5f, (t, i) => (Sin(440f, t) + Sin(554f, t)) * Dec(t, 0.2f) * 0.3f);
            }
        }

        public static AudioClip BuildLoop(LoopSfx s)
        {
            var rnd = new System.Random(500 + (int)s);
            float lp = 0f, lp2 = 0f;
            Func<float> noise = () => (float)(rnd.NextDouble() * 2.0 - 1.0);
            switch (s)
            {
                case LoopSfx.Rumble: return Make("rumble", 3f, (t, i) => { lp += (noise() - lp) * 0.03f; lp2 += (lp - lp2) * 0.2f; return (lp2 * 5f + Sin(38f, t) * 0.5f + Sin(52f, t) * 0.3f) * (0.75f + 0.25f * Sin(2f, t)) * 0.7f; }, 0.05f);
                case LoopSfx.Alarm: return Make("alarm", 2f, (t, i) => Sin(700f + 220f * Mathf.Sin(2f * Mathf.PI * 0.5f * t), t) * 0.25f, 0.02f);
                case LoopSfx.Water: return Make("water", 4f, (t, i) => { lp += (noise() - lp) * 0.07f; return lp * (1.3f + 0.4f * Sin(0.5f, t)) ; }, 0.08f);
                default: return Make("rain", 3f, (t, i) => { lp += (noise() - lp) * 0.6f; return lp * 0.35f; }, 0.05f);
            }
        }

        /// <summary>Lapisan musik adaptif: 0 tenang (persiapan), 1 tegang (bencana), 2 lega (debrief).</summary>
        public static AudioClip BuildMusic(int layer)
        {
            float dur = 12f;
            var rnd = new System.Random(900 + layer);
            if (layer == 0)
            {
                float[][] chords = { new[] { 220f, 261.6f, 329.6f, 392f }, new[] { 174.6f, 220f, 261.6f, 329.6f }, new[] { 196f, 246.9f, 293.7f, 392f }, new[] { 164.8f, 207.7f, 246.9f, 329.6f } };
                return Make("music_calm", dur, (t, i) => { int c = Mathf.Min(3, (int)(t / 3f)); float lt = t - c * 3f; float env = Mathf.Sin(Mathf.PI * lt / 3f); float v = 0; foreach (var f in chords[c]) v += Sin(f, t) + Sin(f * 2f, t) * 0.2f; return v * env * 0.07f; }, 0.2f);
            }
            if (layer == 1)
            {
                return Make("music_tense", dur, (t, i) => { float beat = t % 0.5f; float pulse = Sin(55f, t) * Dec(beat, 0.12f); float drone = (Sin(110f, t) + Sin(155.6f, t)) * 0.12f * (0.6f + 0.4f * Sin(0.25f, t)); float hat = ((float)rnd.NextDouble() * 2f - 1f) * Dec(t % 0.25f, 0.015f) * 0.12f; return pulse * 0.45f + drone + hat; }, 0.2f);
            }
            float[] arp = { 523.3f, 659.3f, 784f, 659.3f, 880f, 784f, 659.3f, 523.3f };
            return Make("music_relief", dur, (t, i) => { int k = (int)(t / 0.5f) % arp.Length; float lt = t % 0.5f; return (Sin(arp[k], t) + Sin(arp[k] * 2f, t) * 0.25f) * Dec(lt, 0.3f) * 0.18f + Sin(130.8f, t) * 0.06f; }, 0.2f);
        }
    }
}
