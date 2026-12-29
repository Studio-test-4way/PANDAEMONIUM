using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FallenBones
{
    // Dodaj na glavni objekt skeletona. Kad HP padne na nulu, pozovi Die().
    [DisallowMultipleComponent]
    public sealed class SkeletonDeath : MonoBehaviour
    {
        public SkinnedMeshRenderer body;
        [Range(0, 3)] public float scatter = 0.75f;
        [Min(0.1f)] public float lifetime = 8f;

        public GameObject LastDebris { get; private set; }
        [SerializeField, HideInInspector] int[] importedLabels;

        void Reset()
        {
            body = GetComponentInChildren<SkinnedMeshRenderer>();
            CacheLabels();
        }

        [ContextMenu("Test death in Play Mode")]
        public void Die() => BreakApart(Vector3.zero);

        public void BreakApart(Vector3 velocity)
        {
            if (!Application.isPlaying || !gameObject.activeInHierarchy) return;
            if (!body) Reset();
            if (!body || !body.sharedMesh || body.sharedMesh.subMeshCount != 1)
            {
                Debug.LogError("U Body povuci SkinnedMeshRenderer skeletona s jednim materijalom.", this);
                return;
            }

            // Snimi trenutnu pozu i odvoji trokute koji pripadaju istoj kosti.
            var pose = new Mesh();
            body.BakeMesh(pose, false);
            var points = pose.vertices;
            var triangles = pose.triangles;
            var uv = pose.uv;
            var normals = pose.normals;
            var ids = ReadLabels(pose.uv3, points.Length);
            Destroy(pose);

            if (ids == null && importedLabels?.Length != points.Length) CacheLabels();
            if (ids == null && importedLabels?.Length == points.Length) ids = importedLabels;
            // Ako se redoslijed vrhova promijenio pri uvozu, ponovno nađi dijelove.
            for (int i = 0; ids != null && i < triangles.Length; i += 3)
            {
                int id = ids[triangles[i]];
                if (ids[triangles[i + 1]] != id || ids[triangles[i + 2]] != id) ids = null;
            }
            if (ids == null) ids = SeparateIslands(points, triangles);

            var groups = triangles.GroupBy(i => ids[i]).ToArray();
            if (groups.Length < 2 || groups.Length > 48)
            {
                Debug.LogError("Model se ne može razdvojiti. Probaj Runner.fbx iz paketa.", this);
                return;
            }

            LastDebris = new GameObject(name + " - Kosti");
            float seconds = Mathf.Max(0.1f, lifetime);
            Destroy(LastDebris, seconds);
            var poseToWorld = PoseMatrix(body, points);
            var normalMatrix = poseToWorld.inverse.transpose;

            foreach (var group in groups)
            {
                var vertices = group.Select(i => poseToWorld.MultiplyPoint3x4(points[i])).ToArray();
                var bounds = new Bounds(vertices[0], Vector3.zero);
                foreach (var point in vertices) bounds.Encapsulate(point);

                var mesh = new Mesh();
                mesh.vertices = vertices.Select(v => v - bounds.center).ToArray();
                mesh.triangles = Enumerable.Range(0, vertices.Length).ToArray();
                if (uv.Length == points.Length) mesh.uv = group.Select(i => uv[i]).ToArray();
                if (normals.Length == points.Length)
                    mesh.normals = group.Select(i => normalMatrix.MultiplyVector(normals[i]).normalized).ToArray();
                else mesh.RecalculateNormals();
                Destroy(mesh, seconds);

                var bone = new GameObject("Kost " + group.Key);
                bone.transform.SetParent(LastDebris.transform);
                bone.transform.position = bounds.center;
                bone.AddComponent<MeshFilter>().sharedMesh = mesh;
                bone.AddComponent<MeshRenderer>().sharedMaterial = body.sharedMaterial;

                var collider = bone.AddComponent<MeshCollider>();
                collider.convex = true;
                collider.sharedMesh = mesh;
                collider.contactOffset = 0.002f;

                var rb = bone.AddComponent<Rigidbody>();
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
                rb.maxDepenetrationVelocity = 1f;
                var push = Random.insideUnitSphere + Vector3.up * 0.3f;
                rb.AddForce(velocity + push * scatter, ForceMode.VelocityChange);
                rb.AddTorque(Random.onUnitSphere * 4f * scatter, ForceMode.VelocityChange);
            }

            gameObject.SetActive(false);
        }

        // BakeMesh može već sadržavati skalu FBX-a. Usporedi s vrhovima koji
        // su vezani za jednu kost kako skalu ne bismo primijenili dvaput.
        public static Matrix4x4 PoseMatrix(SkinnedMeshRenderer skin, Vector3[] posed)
        {
            Transform t = skin.transform;
            var rigid = Matrix4x4.TRS(t.position, t.rotation, Vector3.one);
            var full = t.localToWorldMatrix;
            var mesh = skin.sharedMesh;
            if (!mesh || !mesh.isReadable || mesh.vertexCount != posed.Length) return rigid;

            var weights = mesh.boneWeights;
            var bones = skin.bones;
            var bind = mesh.bindposes;
            var rest = mesh.vertices;
            float rigidError = 0f, fullError = 0f;
            int samples = 0;
            for (int i = 0; i < weights.Length && samples < 32; ++i)
            {
                var w = weights[i];
                int b = w.boneIndex0;
                if (w.weight0 < .9999f || b < 0 || b >= bones.Length || b >= bind.Length || !bones[b]) continue;
                var world = bones[b].TransformPoint(bind[b].MultiplyPoint3x4(rest[i]));
                rigidError += (rigid.MultiplyPoint3x4(posed[i]) - world).sqrMagnitude;
                fullError += (full.MultiplyPoint3x4(posed[i]) - world).sqrMagnitude;
                samples++;
            }
            return fullError < rigidError ? full : rigid;
        }

        // Runner.fbx već ima oznake za 21 dio u trećem UV kanalu.
        static int[] ReadLabels(Vector2[] uv, int count)
        {
            if (uv.Length != count || uv.Any(v => Mathf.Abs(v.x * 32 % 1 - 0.5f) > 0.05f)) return null;
            var ids = uv.Select(v => Mathf.FloorToInt(v.x * 32)).ToArray();
            if (ids.Any(id => id < 0 || id >= 21) || ids.Distinct().Count() != 21) return null;
            return ids;
        }

        public bool CacheLabels()
        {
            var mesh = body ? body.sharedMesh : null;
            importedLabels = mesh && mesh.isReadable ? ReadLabels(mesh.uv3, mesh.vertexCount) : null;
            return importedLabels != null;
        }

        // Za stariji model bez oznaka spoji trokute koji dijele iste točke.
        static int[] SeparateIslands(Vector3[] points, int[] triangles)
        {
            var link = new int[points.Length];
            var seen = new Dictionary<Vector3, int>();
            for (int i = 0; i < points.Length; i++)
            {
                if (!seen.ContainsKey(points[i])) seen[points[i]] = i;
                link[i] = seen[points[i]];
            }
            int Root(int i)
            {
                while (link[i] != i) i = link[i];
                return i;
            }
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int root = Root(triangles[i]);
                link[Root(triangles[i + 1])] = root;
                link[Root(triangles[i + 2])] = root;
            }
            return link.Select(Root).ToArray();
        }

        // Opcionalno za postojeći Animator iz paketa.
        public void DieWithRecoil()
        {
            var animator = GetComponentInChildren<Animator>();
            int recoil = Animator.StringToHash("Base Layer.Recoil");
            if (!animator || !animator.runtimeAnimatorController || !animator.HasState(0, recoil))
            {
                Die();
                return;
            }
            if (IsInvoking(nameof(Die))) return;
            animator.CrossFadeInFixedTime(recoil, 0.04f, 0, 0f);
            Invoke(nameof(Die), 0.25f);
        }

        void OnDisable() => CancelInvoke(nameof(Die));
    }
}
