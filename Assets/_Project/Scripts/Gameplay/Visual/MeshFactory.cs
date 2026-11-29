using System.Collections.Generic;
using UnityEngine;

namespace SiagaBencana.Gameplay
{
    /// <summary>Mesh prosedural: kotak ber-bevel (chamfer) dengan vertex color AO palsu, plus cache primitif Unity.</summary>
    public static class MeshFactory
    {
        private static readonly Dictionary<long, Mesh> _bevel = new Dictionary<long, Mesh>();
        private static readonly Dictionary<PrimitiveType, Mesh> _prim = new Dictionary<PrimitiveType, Mesh>();

        public static Mesh Primitive(PrimitiveType t)
        {
            if (_prim.TryGetValue(t, out var m) && m != null) return m;
            var tmp = GameObject.CreatePrimitive(t);
            m = tmp.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(tmp);
            _prim[t] = m; return m;
        }

        public static Mesh BevelBox(Vector3 size, float bevel)
        {
            long key = ((long)Mathf.RoundToInt(size.x * 100) << 40) ^ ((long)Mathf.RoundToInt(size.y * 100) << 20) ^ Mathf.RoundToInt(size.z * 100) ^ ((long)Mathf.RoundToInt(bevel * 1000) << 58);
            if (_bevel.TryGetValue(key, out var cached) && cached != null) return cached;

            float[] h = { size.x * 0.5f, size.y * 0.5f, size.z * 0.5f };
            float b = Mathf.Min(bevel, Mathf.Min(h[0], Mathf.Min(h[1], h[2])) * 0.8f);
            float[] ins = { h[0] - b, h[1] - b, h[2] - b };
            var v = new List<Vector3>(); var n = new List<Vector3>(); var c = new List<Color>(); var uv = new List<Vector2>(); var tri = new List<int>();

            void AddV(Vector3 p, Vector3 nn)
            {
                v.Add(p); n.Add(nn);
                float ao = Mathf.Lerp(0.62f, 1f, (p.y + h[1]) / (2f * h[1]));
                c.Add(new Color(ao, 1f, 1f, 1f)); uv.Add(new Vector2(p.x + p.z, p.y));
            }
            void Quad(Vector3 a, Vector3 bb, Vector3 cc, Vector3 d, Vector3 nn)
            {
                if (Vector3.Dot(Vector3.Cross(bb - a, cc - a), nn) < 0f) { var t = bb; bb = d; d = t; }
                int i0 = v.Count; AddV(a, nn); AddV(bb, nn); AddV(cc, nn); AddV(d, nn);
                tri.Add(i0); tri.Add(i0 + 1); tri.Add(i0 + 2); tri.Add(i0); tri.Add(i0 + 2); tri.Add(i0 + 3);
            }
            void Tri(Vector3 a, Vector3 bb, Vector3 cc, Vector3 nn)
            {
                if (Vector3.Dot(Vector3.Cross(bb - a, cc - a), nn) < 0f) { var t = bb; bb = cc; cc = t; }
                int i0 = v.Count; AddV(a, nn); AddV(bb, nn); AddV(cc, nn);
                tri.Add(i0); tri.Add(i0 + 1); tri.Add(i0 + 2);
            }
            Vector3 P(int ax, float av, int bx, float bv, int cx, float cv)
            {
                var f = new float[3]; f[ax] = av; f[bx] = bv; f[cx] = cv; return new Vector3(f[0], f[1], f[2]);
            }

            for (int a = 0; a < 3; a++)
            {
                int bI = (a + 1) % 3, cI = (a + 2) % 3;
                for (int s = -1; s <= 1; s += 2)
                {
                    var nn = P(a, s, bI, 0, cI, 0);
                    Quad(P(a, s * h[a], bI, -ins[bI], cI, -ins[cI]), P(a, s * h[a], bI, ins[bI], cI, -ins[cI]), P(a, s * h[a], bI, ins[bI], cI, ins[cI]), P(a, s * h[a], bI, -ins[bI], cI, ins[cI]), nn);
                }
            }
            for (int a = 0; a < 3; a++)
                for (int bx = a + 1; bx < 3; bx++)
                {
                    int cx = 3 - a - bx;
                    for (int sa = -1; sa <= 1; sa += 2)
                        for (int sb = -1; sb <= 1; sb += 2)
                        {
                            var nn = (P(a, sa, bx, 0, cx, 0) + P(a, 0, bx, sb, cx, 0)).normalized;
                            Vector3 P1(float t) => P(a, sa * h[a], bx, sb * ins[bx], cx, t);
                            Vector3 P2(float t) => P(a, sa * ins[a], bx, sb * h[bx], cx, t);
                            Quad(P1(-ins[cx]), P2(-ins[cx]), P2(ins[cx]), P1(ins[cx]), nn);
                        }
                }
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        var nn = new Vector3(sx, sy, sz).normalized;
                        Tri(new Vector3(sx * h[0], sy * ins[1], sz * ins[2]), new Vector3(sx * ins[0], sy * h[1], sz * ins[2]), new Vector3(sx * ins[0], sy * ins[1], sz * h[2]), nn);
                    }

            var mesh = new Mesh { name = "BevelBox" };
            mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetColors(c); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            _bevel[key] = mesh; return mesh;
        }

        /// <summary>Bidang air bergrid (untuk gelombang di vertex shader).</summary>
        public static Mesh Grid(float sizeX, float sizeZ, int div)
        {
            var m = new Mesh { name = "WaterGrid", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            var v = new Vector3[(div + 1) * (div + 1)]; var t = new int[div * div * 6];
            for (int z = 0, i = 0; z <= div; z++)
                for (int x = 0; x <= div; x++, i++) v[i] = new Vector3((x / (float)div - 0.5f) * sizeX, 0, (z / (float)div - 0.5f) * sizeZ);
            for (int z = 0, k = 0, vi = 0; z < div; z++, vi++)
                for (int x = 0; x < div; x++, k += 6, vi++)
                {
                    t[k] = vi; t[k + 1] = vi + div + 1; t[k + 2] = vi + 1; t[k + 3] = vi + 1; t[k + 4] = vi + div + 1; t[k + 5] = vi + div + 2;
                }
            m.vertices = v; m.triangles = t; m.RecalculateBounds(); m.RecalculateNormals();
            return m;
        }
    }
}
