using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MimirMCP.Core.MCP.MCPTool;
using MimirMCP.Core.MCP.MCPTool.Attributes;
using MimirMCP.Core.Dtos.MCP;
using UnityEngine;
using System.IO;

namespace SuperpowerManager
{
    public class SuperpowerManager : MonoBehaviour
    {
        public static SuperpowerManager Instance { get; private set; }
        
        [Header("Settings")]
        public GameObject player;

        [Header("VFX Library")]
        public List<GameObject> vfxPrefabs = new List<GameObject>();

        private void Awake()
        {
            Debug.unityLogger.logEnabled = true;
            Instance = this;
            LoadAllPrefabs();
        }

        private void LoadAllPrefabs()
        {
            vfxPrefabs.Clear();
            GameObject[] eric = Resources.LoadAll<GameObject>("Eric VFX Studio/Free Game VFX/Prefab");
            if (eric != null) vfxPrefabs.AddRange(eric);
            GameObject[] gabriel = Resources.LoadAll<GameObject>("GabrielAguiarProductions/FreeQuickEffectsVol1/Prefabs");
            if (gabriel != null) vfxPrefabs.AddRange(gabriel);

#if UNITY_EDITOR
            string[] paths = { "Eric VFX Studio/Free Game VFX/Prefab", "GabrielAguiarProductions/FreeQuickEffectsVol1/Prefabs" };
            foreach (var p in paths) {
                string fullPath = Path.Combine(Application.dataPath, p);
                if (Directory.Exists(fullPath)) {
                    string[] files = Directory.GetFiles(fullPath, "*.prefab", SearchOption.AllDirectories);
                    foreach (string file in files) {
                        string assetPath = "Assets" + file.Replace(Application.dataPath, "").Replace('\\', '/');
                        GameObject pf = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                        if (pf != null && !vfxPrefabs.Exists(x => x.name == pf.name)) vfxPrefabs.Add(pf);
                    }
                }
            }
#endif
        }

        public void HandleShootSuperpower(string visualPrefab, string secondaryVisualPrefab, string color, float intensity, string forceType, float launchSpeed, float blastRadius, float blastStrength)
        {
            GameObject prefab = vfxPrefabs.Find(p => p.name == visualPrefab || p.name.ToLower() == visualPrefab.ToLower());
            Vector3 spawnPos = player != null ? player.transform.position + player.transform.forward * 4.0f : Vector3.up * 2f;
            
            bool isTornado = visualPrefab.ToLower().Contains("tornado");
            if (isTornado) spawnPos.y = 0.05f;

            // 1. CREATE CARRIER
            GameObject carrier = new GameObject("AI_Carrier_" + visualPrefab);
            carrier.transform.position = spawnPos;
            carrier.transform.localScale = Vector3.one * (intensity * 0.8f);
            Debug.Log($"<color=Green>[Carrier]</color> Invisible Carrier for {visualPrefab} created.");


            // 2. SETUP RIGIDBODY
            Rigidbody rb = carrier.AddComponent<Rigidbody>();
            rb.isKinematic = false; 
            rb.useGravity = isTornado;
            rb.mass = 100f;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            Debug.Log($"<color=Green>[RigidBody]</color> Applied Rigidboday to invisible Carrier for {visualPrefab}.");

            // 3. ATTACH PRIMARY VFX
            if (prefab != null) {
                GameObject vfx = Instantiate(prefab, carrier.transform);
                vfx.transform.localPosition = Vector3.zero;
                // FIX: Use a significant local scale to ensure visibility within the carrier
                float vfxScaleMultiplier = isTornado ? 5f : 1.5f;
                vfx.transform.localScale = Vector3.one * vfxScaleMultiplier;
                if (isTornado) vfx.transform.rotation = Quaternion.Euler(-90, 0, 0);
                Debug.Log($"<color=Green>[MainPower]</color> Main visual {visualPrefab}.");
                ApplyColor(vfx, color);
            }

            // 4. ATTACH SECONDARY VFX (The Fix for Visibility)
            if (!string.IsNullOrEmpty(secondaryVisualPrefab) && secondaryVisualPrefab.ToLower() != "none")
            {
                GameObject secPrefab = vfxPrefabs.Find(p => p.name == secondaryVisualPrefab || p.name.ToLower() == secondaryVisualPrefab.ToLower());
                if (secPrefab != null)
                {
                    GameObject secInstance = Instantiate(secPrefab, carrier.transform);
                    secInstance.transform.localPosition = Vector3.zero;
                    // FIX: Force secondary visual to be LARGE and VISIBLE
                    secInstance.transform.localScale = Vector3.one * 1.5f; 
                    
                    // Reset secondary rotation to standing up if the main one is a tornado
                    if (isTornado) secInstance.transform.rotation = Quaternion.identity; 
                    
                    ApplyColor(secInstance, color);
                    Debug.Log($"<color=magenta>[Fusion]</color> Secondary visual {secondaryVisualPrefab} forced visible.");
                }
            }

            // 5. BEHAVIORS
            if (isTornado) {
                var behavior = carrier.AddComponent<TornadoBehavior>();
                behavior.speed = launchSpeed;
                behavior.forceMagnitude = blastStrength;
                behavior.radius = blastRadius;
            } else {
                rb.linearVelocity = (player != null ? player.transform.forward : Vector3.forward) * launchSpeed;
                var impact = carrier.AddComponent<SuperpowerImpact>();
                impact.magnitude = blastStrength;
                impact.radius = blastRadius;
                impact.isPull = (forceType.ToLower() == "pull");
            }

            // 6. COLLIDER
            var sc = carrier.AddComponent<SphereCollider>();
            sc.radius = 0.5f;

            Destroy(carrier, 20f);
        }

        public void HandleInstantAura(string visualPrefab, string color, float radius, string forceType, float magnitude)
        {
            Vector3 center = player != null ? player.transform.position : Vector3.zero;
            GameObject prefab = vfxPrefabs.Find(p => p.name == visualPrefab || p.name.ToLower() == visualPrefab.ToLower());
            
            if (prefab != null) {
                GameObject instance = Instantiate(prefab, center, Quaternion.identity);
                instance.transform.localScale = Vector3.one * radius * 0.5f;
                ApplyColor(instance, color);
                Destroy(instance, 5f);
            }

            Collider[] colliders = Physics.OverlapSphere(center, radius);
            foreach (var hit in colliders) {
                Rigidbody rb = hit.GetComponent<Rigidbody>();
                if (rb != null && hit.gameObject != player) {
                    if (forceType.ToLower() == "pull")
                        rb.AddForce((center - hit.transform.position).normalized * magnitude * 100f);
                    else
                        rb.AddExplosionForce(magnitude * 500f, center, radius);
                }
            }
        }

        private void ApplyColor(GameObject obj, string colorHex)
        {
            if (ColorUtility.TryParseHtmlString(colorHex, out Color c)) {
                var ps = obj.GetComponentsInChildren<ParticleSystem>();
                foreach(var p in ps) { 
                    var m = p.main; 
                    m.startColor = c; 
                }
                var ren = obj.GetComponent<Renderer>();
                if (ren != null) ren.material.color = c;
            }
        }
    }

    public class TornadoBehavior : MonoBehaviour
    {
        public float speed;
        public float forceMagnitude;
        public float radius;
        private Vector3 _randomTarget;
        private float _changeTimer;

        void Start() { PickNewTarget(); }

        void Update()
        {
            _changeTimer -= Time.deltaTime;
            if (_changeTimer <= 0) PickNewTarget();

            transform.position = Vector3.MoveTowards(transform.position, _randomTarget, speed * Time.deltaTime);
            transform.rotation = Quaternion.identity;

            Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            foreach (var hit in hits) {
                Rigidbody rb = hit.GetComponent<Rigidbody>();
                if (rb != null && hit.gameObject != gameObject) {
                    Vector3 dir = (hit.transform.position - transform.position).normalized;
                    rb.AddForce((Vector3.up * 0.5f + dir) * forceMagnitude * 3f, ForceMode.Acceleration);
                }
            }
        }

        void PickNewTarget()
        {
            _randomTarget = transform.position + new Vector3(Random.Range(-15, 15), 0, Random.Range(-15, 15));
            _changeTimer = Random.Range(1, 4);
        }
    }

    public class SuperpowerImpact : MonoBehaviour
    {
        public float magnitude;
        public float radius;
        public bool isPull;
        private bool _done = false;

        private void OnCollisionEnter(Collision collision)
        {
            if (_done) return;
            if (collision.gameObject.name.ToLower().Contains("player") || collision.gameObject.name.Contains("AI_Carrier")) return;
            
            _done = true;
            Debug.Log($"<color=red>[IMPACT]</color> Physical collision at {transform.position}");

            Collider[] colliders = Physics.OverlapSphere(transform.position, radius);
            foreach (var hit in colliders) {
                Rigidbody rb = hit.GetComponent<Rigidbody>();
                if (rb != null && hit.gameObject != gameObject) {
                    if (isPull)
                        rb.AddForce((transform.position - hit.transform.position).normalized * magnitude * 150f);
                    else
                        rb.AddExplosionForce(magnitude * 1200f, transform.position, radius);
                }
            }
        }
    }

    [MCPTool(toolName: "shoot_superpower", description: "Design dynamic superpower projectile")]
    public class ShootSuperpowerTool : MCPToolBase
    {
        [MCPToolParam("visualPrefab", "Model", MCPToolParam.ParamType.String, true)] public string visualPrefab;
        [MCPToolParam("secondaryVisualPrefab", "Second Model", MCPToolParam.ParamType.String)] public string secondaryVisualPrefab;
        [MCPToolParam("color", "Hex", MCPToolParam.ParamType.String, true)] public string color;
        [MCPToolParam("intensity", "1-10", MCPToolParam.ParamType.Number, true)] public float intensity;
        [MCPToolParam("forceType", "push/pull", MCPToolParam.ParamType.String, true)] public string forceType;
        [MCPToolParam("launchSpeed", "Speed", MCPToolParam.ParamType.Number, true)] public float launchSpeed;
        [MCPToolParam("blastRadius", "AoE", MCPToolParam.ParamType.Number, true)] public float blastRadius;
        [MCPToolParam("blastStrength", "Force", MCPToolParam.ParamType.Number, true)] public float blastStrength;

        protected override UniTask<ContentBase[]> ExecuteTool(IReadOnlyDictionary<string, object> rawParameters)
        {
            SuperpowerManager.Instance.HandleShootSuperpower(visualPrefab, secondaryVisualPrefab, color, intensity, forceType, launchSpeed, blastRadius, blastStrength);
            return UniTask.FromResult(new ContentBase[] { new ContentText("Launched AI Superpower") });
        }
    }

    [MCPTool(toolName: "apply_instant_aura", description: "Design AoE superpower")]
    public class InstantAuraTool : MCPToolBase
    {
        [MCPToolParam("visualPrefab", "Model", MCPToolParam.ParamType.String, true)] public string visualPrefab;
        [MCPToolParam("color", "Hex", MCPToolParam.ParamType.String, true)] public string color;
        [MCPToolParam("radius", "Size", MCPToolParam.ParamType.Number, true)] public float radius;
        [MCPToolParam("forceType", "push/pull", MCPToolParam.ParamType.String, true)] public string forceType;
        [MCPToolParam("magnitude", "Force", MCPToolParam.ParamType.Number, true)] public float magnitude;

        protected override UniTask<ContentBase[]> ExecuteTool(IReadOnlyDictionary<string, object> rawParameters)
        {
            SuperpowerManager.Instance.HandleInstantAura(visualPrefab, color, radius, forceType, magnitude);
            return UniTask.FromResult(new ContentBase[] { new ContentText("Applied AI Aura") });
        }
    }
}
