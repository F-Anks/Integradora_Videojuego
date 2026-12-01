using System.Collections.Generic;
using UnityEngine;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// Builds smooth, organic procedural 3D meshes with welded continuous vertex normals
    /// so the Nenesh/ComicToon shader renders silky cel-shading bands and unbroken Cuphead ink outlines.
    /// </summary>
    public static class ComicMeshLibrary
    {
        static readonly Dictionary<string, Mesh> Cache = new Dictionary<string, Mesh>();

        public static void ClearCache() => Cache.Clear();

        public static Mesh GetHead()
        {
            return GetOrBuild("Head", () => CreateLathe("ComicHead", new[]
            {
                new Vector2(0.00f, -0.34f),
                new Vector2(0.18f, -0.32f),
                new Vector2(0.33f, -0.20f), // plump cartoon cheeks
                new Vector2(0.36f, -0.05f),
                new Vector2(0.34f,  0.14f),
                new Vector2(0.26f,  0.29f),
                new Vector2(0.13f,  0.36f),
                new Vector2(0.00f,  0.38f),
            }, 24));
        }

        public static Mesh GetTunicTorso()
        {
            return GetOrBuild("TunicTorso", () => CreateLathe("ComicTunic", new[]
            {
                new Vector2(0.00f, -0.42f),
                new Vector2(0.31f, -0.40f), // flared tunic skirt
                new Vector2(0.24f, -0.16f), // belt waist
                new Vector2(0.28f,  0.12f), // chest
                new Vector2(0.24f,  0.32f), // shoulders
                new Vector2(0.11f,  0.38f),
                new Vector2(0.00f,  0.39f),
            }, 22));
        }

        public static Mesh GetDressTorso()
        {
            return GetOrBuild("DressTorso", () => CreateLathe("ComicDress", new[]
            {
                new Vector2(0.00f, -0.68f),
                new Vector2(0.44f, -0.66f), // wide bell peasant dress hem
                new Vector2(0.36f, -0.38f),
                new Vector2(0.22f, -0.08f), // gathered waist ribbon
                new Vector2(0.26f,  0.14f), // bodice
                new Vector2(0.21f,  0.31f),
                new Vector2(0.10f,  0.36f),
                new Vector2(0.00f,  0.37f),
            }, 24));
        }

        public static Mesh GetLimb(float topR = 0.10f, float botR = 0.08f, float length = 0.42f)
        {
            string key = $"Limb_{topR:F2}_{botR:F2}_{length:F2}";
            return GetOrBuild(key, () => CreateLathe(key, new[]
            {
                new Vector2(0.00f, -length),
                new Vector2(botR * 0.7f, -length * 0.96f),
                new Vector2(botR, -length * 0.84f),
                new Vector2(Mathf.Lerp(topR, botR, 0.5f), -length * 0.45f),
                new Vector2(topR, -length * 0.12f),
                new Vector2(topR * 0.7f, 0.02f),
                new Vector2(0.00f, 0.05f),
            }, 16));
        }

        public static Mesh GetBoot()
        {
            return GetOrBuild("Boot", () =>
            {
                var m = CreateLathe("ComicBoot", new[]
                {
                    new Vector2(0.00f, -0.12f),
                    new Vector2(0.15f, -0.11f),
                    new Vector2(0.17f, -0.03f),
                    new Vector2(0.14f,  0.09f),
                    new Vector2(0.12f,  0.18f),
                    new Vector2(0.00f,  0.19f),
                }, 16);
                // Stretch slightly forward (+Z) for classic rubber-hose boot toe
                var verts = m.vertices;
                for (int i = 0; i < verts.Length; i++)
                {
                    if (verts[i].y < 0.06f && verts[i].z > 0f)
                        verts[i].z *= 1.48f;
                }
                m.vertices = verts;
                RecalcSmoothWeldedNormals(m);
                m.RecalculateBounds();
                return m;
            });
        }

        public static Mesh GetKettleHelmet()
        {
            return GetOrBuild("KettleHelmet", () => CreateLathe("KettleHelm", new[]
            {
                new Vector2(0.36f, -0.04f),
                new Vector2(0.50f, -0.02f), // wide kettle brim
                new Vector2(0.49f,  0.03f),
                new Vector2(0.35f,  0.09f),
                new Vector2(0.34f,  0.24f),
                new Vector2(0.25f,  0.37f),
                new Vector2(0.10f,  0.43f),
                new Vector2(0.00f,  0.45f),
            }, 22));
        }

        public static Mesh GetBurlapSack()
        {
            return GetOrBuild("BurlapSack", () => CreateLathe("BurlapSack", new[]
            {
                new Vector2(0.00f, -0.46f),
                new Vector2(0.32f, -0.42f),
                new Vector2(0.45f, -0.20f), // plump belly holding Sicse
                new Vector2(0.41f,  0.08f),
                new Vector2(0.20f,  0.28f), // rope neck cinch
                new Vector2(0.30f,  0.44f), // ruffled sack collar
                new Vector2(0.24f,  0.46f),
                new Vector2(0.14f,  0.30f),
                new Vector2(0.00f,  0.26f),
            }, 22));
        }

        public static Mesh GetBarrel()
        {
            return GetOrBuild("Barrel", () => CreateLathe("ComicBarrel", new[]
            {
                new Vector2(0.00f, -0.52f),
                new Vector2(0.38f, -0.51f),
                new Vector2(0.46f, -0.22f),
                new Vector2(0.49f,  0.00f),
                new Vector2(0.46f,  0.22f),
                new Vector2(0.38f,  0.51f),
                new Vector2(0.00f,  0.52f),
            }, 20));
        }

        public static Mesh GetBarrelLid()
        {
            return GetOrBuild("BarrelLid", () => CreateLathe("BarrelLid", new[]
            {
                new Vector2(0.00f, -0.05f),
                new Vector2(0.46f, -0.04f),
                new Vector2(0.50f,  0.00f),
                new Vector2(0.46f,  0.05f),
                new Vector2(0.00f,  0.06f),
            }, 22));
        }

        public static Mesh GetBoulder()
        {
            return GetOrBuild("Boulder", () =>
            {
                var m = CreateSmoothSphere("ComicBoulder", 1.0f, 24, 18);
                var verts = m.vertices;
                for (int i = 0; i < verts.Length; i++)
                {
                    Vector3 v = verts[i];
                    float n = 1.0f
                              + 0.14f * Mathf.Sin(v.x * 3.7f + 0.5f) * Mathf.Cos(v.y * 3.1f)
                              + 0.10f * Mathf.Sin(v.z * 4.3f - v.x * 2.2f)
                              + 0.06f * Mathf.Cos(v.y * 5.4f + v.z * 2.8f);
                    verts[i] = v * n;
                }
                m.vertices = verts;
                RecalcSmoothWeldedNormals(m);
                m.RecalculateBounds();
                return m;
            });
        }

        public static Mesh GetPuffSphere(string key = "PuffSphere")
        {
            return GetOrBuild(key, () => CreateSmoothSphere(key, 0.5f, 18, 14));
        }

        public static Mesh GetMountainCone()
        {
            return GetOrBuild("MountainCone", () =>
            {
                var m = CreateLathe("MountainCone", new[]
                {
                    new Vector2(0.00f,  0.00f),
                    new Vector2(1.00f,  0.02f),
                    new Vector2(0.76f,  0.34f),
                    new Vector2(0.48f,  0.68f),
                    new Vector2(0.20f,  0.93f),
                    new Vector2(0.05f,  0.99f),
                    new Vector2(0.00f,  1.00f),
                }, 18);
                var verts = m.vertices;
                for (int i = 0; i < verts.Length; i++)
                {
                    Vector3 v = verts[i];
                    float ridge = 1f + 0.12f * Mathf.Sin(Mathf.Atan2(v.z, v.x) * 5f + v.y * 3f) * (1f - v.y * 0.6f);
                    verts[i] = new Vector3(v.x * ridge, v.y, v.z * ridge);
                }
                m.vertices = verts;
                RecalcSmoothWeldedNormals(m);
                m.RecalculateBounds();
                return m;
            });
        }

        public static Mesh GetCurvedHorn()
        {
            return GetOrBuild("CurvedHorn", () =>
            {
                int rings = 12;
                int segs = 10;
                var verts = new List<Vector3>();
                var uvs = new List<Vector2>();
                var tris = new List<int>();

                for (int r = 0; r <= rings; r++)
                {
                    float u = r / (float)rings;
                    float angle = u * 1.45f;
                    Vector3 center = new Vector3(0f, Mathf.Sin(angle) * 0.28f, -(1f - Mathf.Cos(angle)) * 0.24f);
                    Vector3 tangent = new Vector3(0f, Mathf.Cos(angle), -Mathf.Sin(angle)).normalized;
                    Vector3 right = Vector3.right;
                    Vector3 normal = Vector3.Cross(right, tangent).normalized;
                    float rad = Mathf.Lerp(0.075f, 0.010f, u);

                    for (int s = 0; s <= segs; s++)
                    {
                        float a = (s / (float)segs) * Mathf.PI * 2f;
                        Vector3 offset = (right * Mathf.Cos(a) + normal * Mathf.Sin(a)) * rad;
                        verts.Add(center + offset);
                        uvs.Add(new Vector2(s / (float)segs, u));
                    }
                }
                int stride = segs + 1;
                for (int r = 0; r < rings; r++)
                {
                    for (int s = 0; s < segs; s++)
                    {
                        int a = r * stride + s;
                        int b = a + stride;
                        tris.Add(a); tris.Add(b); tris.Add(a + 1);
                        tris.Add(a + 1); tris.Add(b); tris.Add(b + 1);
                    }
                }
                var m = new Mesh { name = "CurvedHorn" };
                m.SetVertices(verts);
                m.SetUVs(0, uvs);
                m.SetTriangles(tris, 0);
                RecalcSmoothWeldedNormals(m);
                m.RecalculateBounds();
                return m;
            });
        }

        public static Mesh GetRoundedBox(float sx, float sy, float sz, float bevel = 0.08f)
        {
            string key = $"RBox_{sx:F2}_{sy:F2}_{sz:F2}_{bevel:F2}";
            return GetOrBuild(key, () =>
            {
                // Subdivided box warped with smooth rounded bevels so outlines never split at corners!
                int nx = 8, ny = 8, nz = 8;
                var verts = new List<Vector3>();
                var tris = new List<int>();
                var uvs = new List<Vector2>();

                Vector3 half = new Vector3(sx * 0.5f, sy * 0.5f, sz * 0.5f);
                float r = Mathf.Min(bevel, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.45f);
                Vector3 inner = half - new Vector3(r, r, r);

                void AddFace(Vector3 origin, Vector3 uAxis, Vector3 vAxis, int nu, int nv)
                {
                    int start = verts.Count;
                    for (int iv = 0; iv <= nv; iv++)
                    {
                        float fv = iv / (float)nv;
                        for (int iu = 0; iu <= nu; iu++)
                        {
                            float fu = iu / (float)nu;
                            Vector3 p = origin + uAxis * fu + vAxis * fv;
                            Vector3 boxPt = new Vector3(p.x * half.x, p.y * half.y, p.z * half.z);
                            Vector3 clamped = new Vector3(
                                Mathf.Clamp(boxPt.x, -inner.x, inner.x),
                                Mathf.Clamp(boxPt.y, -inner.y, inner.y),
                                Mathf.Clamp(boxPt.z, -inner.z, inner.z));
                            Vector3 delta = boxPt - clamped;
                            Vector3 finalPt = delta.sqrMagnitude > 1e-6f ? clamped + delta.normalized * r : boxPt;
                            verts.Add(finalPt);
                            uvs.Add(new Vector2(fu, fv));
                        }
                    }
                    int stride = nu + 1;
                    for (int iv = 0; iv < nv; iv++)
                    {
                        for (int iu = 0; iu < nu; iu++)
                        {
                            int a = start + iv * stride + iu;
                            int b = a + stride;
                            tris.Add(a); tris.Add(b); tris.Add(a + 1);
                            tris.Add(a + 1); tris.Add(b); tris.Add(b + 1);
                        }
                    }
                }

                AddFace(new Vector3(-1, -1, -1), new Vector3(2, 0, 0), new Vector3(0, 2, 0), nx, ny); // Front (-Z)
                AddFace(new Vector3( 1, -1,  1), new Vector3(-2, 0, 0), new Vector3(0, 2, 0), nx, ny); // Back (+Z)
                AddFace(new Vector3(-1, -1,  1), new Vector3(0, 0, -2), new Vector3(0, 2, 0), nz, ny); // Left (-X)
                AddFace(new Vector3( 1, -1, -1), new Vector3(0, 0,  2), new Vector3(0, 2, 0), nz, ny); // Right (+X)
                AddFace(new Vector3(-1,  1, -1), new Vector3(2, 0, 0), new Vector3(0, 0, 2), nx, nz); // Top (+Y)
                AddFace(new Vector3(-1, -1,  1), new Vector3(2, 0, 0), new Vector3(0, 0, -2), nx, nz); // Bottom (-Y)

                var m = new Mesh { name = key };
                m.SetVertices(verts);
                m.SetUVs(0, uvs);
                m.SetTriangles(tris, 0);
                RecalcSmoothWeldedNormals(m);
                m.RecalculateBounds();
                return m;
            });
        }

        public static Mesh GetGableRoof(float width, float height, float depth)
        {
            string key = $"Gable_{width:F2}_{height:F2}_{depth:F2}";
            return GetOrBuild(key, () =>
            {
                var m = GetRoundedBox(width, height, depth, 0.10f);
                var src = m.vertices;
                var verts = new Vector3[src.Length];
                float hy = height * 0.5f;
                for (int i = 0; i < src.Length; i++)
                {
                    Vector3 v = src[i];
                    float t = Mathf.InverseLerp(-hy, hy, v.y);
                    float pinch = Mathf.Lerp(1.06f, 0.10f, t);
                    verts[i] = new Vector3(v.x * pinch, v.y, v.z);
                }
                var roof = Object.Instantiate(m);
                roof.name = key;
                roof.vertices = verts;
                RecalcSmoothWeldedNormals(roof);
                roof.RecalculateBounds();
                return roof;
            });
        }

        static Mesh GetOrBuild(string key, System.Func<Mesh> builder)
        {
            if (Cache.TryGetValue(key, out Mesh existing) && existing != null)
                return existing;
            Mesh created = builder();
            Cache[key] = created;
            return created;
        }

        static Mesh CreateSmoothSphere(string name, float radius, int lon, int lat)
        {
            var profile = new Vector2[lat + 1];
            for (int i = 0; i <= lat; i++)
            {
                float a = -Mathf.PI * 0.5f + (i / (float)lat) * Mathf.PI;
                profile[i] = new Vector2(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius);
            }
            return CreateLathe(name, profile, lon);
        }

        static Mesh CreateLathe(string name, Vector2[] profile, int radialSegs)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            for (int p = 0; p < profile.Length; p++)
            {
                float r = Mathf.Max(0f, profile[p].x);
                float y = profile[p].y;
                float v = p / (float)(profile.Length - 1);
                for (int s = 0; s <= radialSegs; s++)
                {
                    float u = s / (float)radialSegs;
                    float ang = u * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(ang) * r, y, Mathf.Sin(ang) * r));
                    uvs.Add(new Vector2(u, v));
                }
            }

            int stride = radialSegs + 1;
            for (int p = 0; p < profile.Length - 1; p++)
            {
                for (int s = 0; s < radialSegs; s++)
                {
                    int a = p * stride + s;
                    int b = a + stride;
                    // Winding order so normals face outward (+R) in Unity's left-handed space
                    tris.Add(a); tris.Add(b); tris.Add(a + 1);
                    tris.Add(a + 1); tris.Add(b); tris.Add(b + 1);
                }
            }

            var mesh = new Mesh { name = name };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            RecalcSmoothWeldedNormals(mesh);
            mesh.RecalculateBounds();
            return mesh;
        }

        static void RecalcSmoothWeldedNormals(Mesh mesh)
        {
            mesh.RecalculateNormals();
            var verts = mesh.vertices;
            var norms = mesh.normals;
            var map = new Dictionary<Vector3Int, Vector3>(verts.Length);

            for (int i = 0; i < verts.Length; i++)
            {
                Vector3Int k = new Vector3Int(
                    Mathf.RoundToInt(verts[i].x * 2000f),
                    Mathf.RoundToInt(verts[i].y * 2000f),
                    Mathf.RoundToInt(verts[i].z * 2000f));
                if (map.TryGetValue(k, out Vector3 acc))
                    map[k] = acc + norms[i];
                else
                    map[k] = norms[i];
            }

            for (int i = 0; i < verts.Length; i++)
            {
                Vector3Int k = new Vector3Int(
                    Mathf.RoundToInt(verts[i].x * 2000f),
                    Mathf.RoundToInt(verts[i].y * 2000f),
                    Mathf.RoundToInt(verts[i].z * 2000f));
                Vector3 sum = map[k];
                norms[i] = sum.sqrMagnitude > 1e-8f ? sum.normalized : Vector3.up;
            }
            mesh.normals = norms;
        }
    }
}
