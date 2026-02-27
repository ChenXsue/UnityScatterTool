using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class ScatterToolWindow : EditorWindow
{
    [MenuItem("Tools/Scatter Tool")]
    public static void Open()
    {
        GetWindow<ScatterToolWindow>("Scatter Tool");
    }

    private GameObject surface;
    private GameObject prefab;
    private int count = 20;
    private Transform parentContainer;
    private float minSpacing = 1.5f;
    private enum PlacementMode{Random,Grid}
    private PlacementMode placementMode = PlacementMode.Random;
    private float yawMin = 0f;
    private float yawMax = 360f;

    private float scaleMin = 0.8f;
    private float scaleMax = 1.2f;
    
    private bool alignToNormal = false;

    private int previewCount = 20;

    private Vector3[] previewPoints;
    private int previewSeed = 12345;     // 你也可以做成 UI 参数
    private bool previewDirty = true;

    [System.Serializable]
    public class WeightedPrefab
    {
        public GameObject prefab;
        public float weight = 1f;
    }

    private List<WeightedPrefab> prefabList = new List<WeightedPrefab>();

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    private void OnSceneGUI(SceneView view)
    {
        if (surface == null) return;

        Renderer r = surface.GetComponent<Renderer>();
        if (r == null) return;

        Collider col = surface.GetComponent<Collider>();
        if (col == null) return;

        Bounds b = r.bounds;

        // 1️⃣ 画范围框
        Handles.color = Color.yellow;
        Handles.DrawWireCube(b.center, b.size);

        float rayY = b.max.y + 50f;
        float rayDistance = 200f + b.size.y;

        // 2️⃣ 画预览点
        if (placementMode == PlacementMode.Random)
        {
            DrawRandomPreview(b, col, rayY, rayDistance);
        }
        else
        {
            DrawGridPreview(b, col, rayY, rayDistance);
        }

    }

    private void DrawRandomPreview(Bounds b, Collider col, float rayY, float rayDistance)
    {
        EnsureRandomPreviewPoints(b, col, rayY, rayDistance);

        Handles.color = new Color(0f, 1f, 0f, 0.5f);
        if (previewPoints == null) return;

        foreach (var p in previewPoints)
            Handles.SphereHandleCap(0, p, Quaternion.identity, 0.2f, EventType.Repaint);
    }

    private void DrawGridPreview(
    Bounds b,
    Collider col,
    float rayY,
    float rayDistance)
    {
        Handles.color = new Color(0f, 0.5f, 1f, 0.5f); // 半透明蓝

        float spacing = Mathf.Max(0.01f, minSpacing);

        int xCount = Mathf.FloorToInt(b.size.x / spacing);
        int zCount = Mathf.FloorToInt(b.size.z / spacing);

        for (int xi = 0; xi < xCount; xi++)
        {
            for (int zi = 0; zi < zCount; zi++)
            {
                float x = b.min.x + (xi + 0.5f) * spacing;
                float z = b.min.z + (zi + 0.5f) * spacing;

                Ray ray = new Ray(new Vector3(x, rayY, z), Vector3.down);

                if (col.Raycast(ray, out RaycastHit hit, rayDistance))
                {
                    Handles.DotHandleCap(
                        0,
                        hit.point,
                        Quaternion.identity,
                        0.15f,
                        EventType.Repaint
                    );
                }
            }
        }
    }

    private void OnGUI()
    {
        GUILayout.Label("Unity Scatter Tool", EditorStyles.boldLabel);
        // select surface
        GameObject newSurface = (GameObject)EditorGUILayout.ObjectField("Surface", surface, typeof(GameObject), true);

        if (newSurface != surface)
        {
            surface = newSurface;
            previewDirty = true;
        }
        // select prefab
        GUILayout.Label("Prefabs (Weighted)", EditorStyles.boldLabel);

        int removeIndex = -1;

        for (int i = 0; i < prefabList.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();

            prefabList[i].prefab = (GameObject)EditorGUILayout.ObjectField(
                prefabList[i].prefab, typeof(GameObject), false);

            prefabList[i].weight = EditorGUILayout.FloatField(
                prefabList[i].weight, GUILayout.Width(70));

            if (GUILayout.Button("X", GUILayout.Width(24)))
                removeIndex = i;

            EditorGUILayout.EndHorizontal();
        }

        if (removeIndex >= 0)
            prefabList.RemoveAt(removeIndex);

        if (GUILayout.Button("+ Add Prefab"))
            prefabList.Add(new WeightedPrefab());

        GUILayout.Space(10);
        
        // select placement mode
        PlacementMode newMode = (PlacementMode)EditorGUILayout.EnumPopup("Placement Mode", placementMode);

        if (newMode != placementMode)
        {
            placementMode = newMode;
            previewDirty = true;
            Repaint();
            SceneView.RepaintAll();
        }

        if (placementMode == PlacementMode.Random)
        {
            int newCount = EditorGUILayout.IntField("Preview Count", previewCount);
            if (newCount != previewCount)
            {
                previewCount = newCount;
                previewDirty = true;
                Repaint();
                SceneView.RepaintAll();
            }

            int newSeed = EditorGUILayout.IntField("Preview Seed", previewSeed);
            if (newSeed != previewSeed)
            {
                previewSeed = newSeed;
                previewDirty = true;
                Repaint();
                SceneView.RepaintAll();
            }

            if (GUILayout.Button("Reseed Preview"))
            {
                previewSeed = Random.Range(int.MinValue, int.MaxValue);
                previewDirty = true;
                SceneView.RepaintAll();
            }  

        }
        else // Grid
        {
            float newSpacing = EditorGUILayout.FloatField("Cell Spacing", minSpacing);
            if (newSpacing != minSpacing)
            {
                minSpacing = newSpacing;
                previewDirty = true;
                SceneView.RepaintAll();
            }
        }

        // variation
        GUILayout.Space(10);
        GUILayout.Label("Variation", EditorStyles.boldLabel);

        yawMin = EditorGUILayout.FloatField("Yaw Min", yawMin);
        yawMax = EditorGUILayout.FloatField("Yaw Max", yawMax);

        scaleMin = EditorGUILayout.FloatField("Scale Min", scaleMin);
        scaleMax = EditorGUILayout.FloatField("Scale Max", scaleMax);

        alignToNormal = EditorGUILayout.Toggle("Align To Normal", alignToNormal);

        if (GUILayout.Button("Generate"))
        {
            if (surface == null)
            {
                Debug.LogWarning("Assign Surface!");
                return;
            }

            bool hasAnyPrefab = false;
            for (int i = 0; i < prefabList.Count; i++)
            {
                if (prefabList[i].prefab != null && prefabList[i].weight > 0f)
                {
                    hasAnyPrefab = true;
                    break;
                }
            }

            if (!hasAnyPrefab)
            {
                Debug.LogWarning("Add at least one prefab with weight > 0.");
                return;
            }

            Renderer surfaceRenderer = surface.GetComponent<Renderer>();
            if (surfaceRenderer == null)
            {
                Debug.LogWarning("Surface needs a Renderer!");
                return;
            }

            Collider col = surface.GetComponent<Collider>();
            if (col == null)
            {
                Debug.LogWarning("Surface needs a Collider!");
                return;
            }

            Bounds b = surfaceRenderer.bounds;

            // 创建一个父物体（用于管理）
            if (parentContainer == null)
            {
                GameObject container = new GameObject("Scatter_Container");
                Undo.RegisterCreatedObjectUndo(container, "Create Scatter Container");
                parentContainer = container.transform;
            }

            float rayY = b.max.y + 50f;
            float rayDistance = 200f + b.size.y;
            List<Vector3> placedPoints = new List<Vector3>();
            // 生成
            if (placementMode == PlacementMode.Random)
            {
                GenerateRandom_ByCount(b, col, rayY, rayDistance);
            }
            else
            {
                GenerateGrid_BySpacing(b, col, rayY, rayDistance);
            }
        }

        if (GUILayout.Button("Clear"))
        {
            if (parentContainer != null)
            {
                Undo.DestroyObjectImmediate(parentContainer.gameObject); parentContainer = null;
            }
        }
    }

    private GameObject PickPrefabByWeight()
    {
        float total = 0f;
        for (int i = 0; i < prefabList.Count; i++)
        {
            var item = prefabList[i];
            if (item.prefab == null) continue;
            if (item.weight <= 0f) continue;
            total += item.weight;
        }

        if (total <= 0f) return null;

        float r = Random.Range(0f, total);
        float acc = 0f;

        for (int i = 0; i < prefabList.Count; i++)
        {
            var item = prefabList[i];
            if (item.prefab == null) continue;
            if (item.weight <= 0f) continue;

            acc += item.weight;
            if (r <= acc)
                return item.prefab;
        }

        // 理论上不会到这里，兜底
        return null;
    }

    private void EnsureRandomPreviewPoints(Bounds b, Collider col, float rayY, float rayDistance)
    {
        if (!previewDirty && previewPoints != null && previewPoints.Length == previewCount)
            return;

        previewDirty = false;

        Random.State oldState = Random.state;
        Random.InitState(previewSeed);

        previewPoints = new Vector3[previewCount];
        int filled = 0;
        int attempts = 0;
        int maxAttempts = previewCount * 30;

        while (filled < previewCount && attempts < maxAttempts)
        {
            attempts++;

            float x = Random.Range(b.min.x, b.max.x);
            float z = Random.Range(b.min.z, b.max.z);

            Ray ray = new Ray(new Vector3(x, rayY, z), Vector3.down);
            if (col.Raycast(ray, out RaycastHit hit, rayDistance))
            {
                previewPoints[filled] = hit.point;
                filled++;
            }
        }

        if (filled < previewCount)
            System.Array.Resize(ref previewPoints, filled);

        Random.state = oldState;
    }
    private void SnapToGround(Transform t, RaycastHit hit, bool align)
    {
        // 贴地的“抬升方向”：不对齐=世界向上；对齐=沿地面法线
        Vector3 liftDir = align ? hit.normal : Vector3.up;

        // 先把 pivot 放到命中点附近（稍微抬一点避免一开始就穿透）
        t.position = hit.point + liftDir * 0.01f;

        Collider objCol = t.GetComponentInChildren<Collider>();
        if (objCol != null)
        {
            // 找到 collider 在 liftDir 反方向的“支撑点”
            // 给一个远离表面的点，让 ClosestPoint 返回“最底部”
            Vector3 query = hit.point - liftDir * 1000f;
            Vector3 support = objCol.ClosestPoint(query);

            // 把这个支撑点移动到 hit.point
            Vector3 delta = hit.point - support;
            t.position += delta;
            return;
        }

        // 没 collider 的兜底（不完美，但至少不炸）
        Renderer rend = t.GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            // 只能沿 liftDir 用 bounds 做近似
            float along = Vector3.Dot(liftDir, (hit.point - rend.bounds.min));
            t.position += liftDir * along;
        }
    }

    private void GenerateRandom_ByCount(
    Bounds b,
    Collider col,
    float rayY,
    float rayDistance)
    {
        EnsureRandomPreviewPoints(b, col, rayY, rayDistance);

        if (previewPoints == null || previewPoints.Length == 0)
        {
            Debug.LogWarning("No preview points available.");
            return;
        }

        foreach (var point in previewPoints)
        {
            GameObject chosen = PickPrefabByWeight();
            if (chosen == null) { continue; }

            GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(chosen);
            Undo.RegisterCreatedObjectUndo(obj, "Scatter Generate");

            Transform t = obj.transform;
            t.SetParent(parentContainer);

            // ① 缩放先做（否则贴地高度会变）
            float s = Random.Range(scaleMin, scaleMax);
            t.localScale = Vector3.one * s;

            // ② 旋转先做（否则 bounds.min.y 会变）
            float yaw = Random.Range(yawMin, yawMax);

            // 为了拿到 hit（点位/法线），从点上方再打一条短射线
            Ray ray = new Ray(point + Vector3.up * 5f, Vector3.down);
            if (!col.Raycast(ray, out RaycastHit hit, 50f))
                continue;

            if (alignToNormal)
            {
                Quaternion align = Quaternion.FromToRotation(Vector3.up, hit.normal);
                Quaternion spin = Quaternion.Euler(0f, yaw, 0f);
                t.rotation = align * spin;
            }
            else
            {
                t.rotation = Quaternion.Euler(0f, yaw, 0f);
            }

            SnapToGround(t, hit, alignToNormal);
        }
    }

    private void GenerateGrid_BySpacing(Bounds b, Collider col, float rayY, float rayDistance)
    {
        float spacing = Mathf.Max(0.01f, minSpacing);

        int xCount = Mathf.FloorToInt(b.size.x / spacing);
        int zCount = Mathf.FloorToInt(b.size.z / spacing);

        for (int xi = 0; xi < xCount; xi++)
        {
            for (int zi = 0; zi < zCount; zi++)
            {
                float x = b.min.x + (xi + 0.5f) * spacing;
                float z = b.min.z + (zi + 0.5f) * spacing;

                Ray ray = new Ray(new Vector3(x, rayY, z), Vector3.down);

                if (col.Raycast(ray, out RaycastHit hit, rayDistance))
                {
                    GameObject chosen = PickPrefabByWeight();
                    if (chosen == null)
                    {
                        Debug.LogWarning("No valid prefabs in prefabList.");
                        return; // 或 continue
                    }

                    GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(chosen);
                    Undo.RegisterCreatedObjectUndo(obj, "Scatter Generate");

                    Transform t = obj.transform;
                    t.SetParent(parentContainer);

                    // ① 随机缩放
                    float s = Random.Range(scaleMin, scaleMax);
                    t.localScale = Vector3.one * s;

                    // ② 随机绕 Y 旋转（yaw）
                    float yaw = Random.Range(yawMin, yawMax);

                    // ③ 可选：贴坡（对齐到法线）
                    if (alignToNormal)
                    {
                        // 让物体“上方向”对齐到地面法线，再加 yaw
                        Quaternion align = Quaternion.FromToRotation(Vector3.up, hit.normal);
                        Quaternion spin = Quaternion.Euler(0f, yaw, 0f);
                        t.rotation = align * spin;
                    }
                    else
                    {
                        // 不贴坡：只绕世界Y旋转（自然且稳定）
                        t.rotation = Quaternion.Euler(0f, yaw, 0f);
                    }
                    SnapToGround(t, hit, alignToNormal);
                }
            }
        }
    }
}

