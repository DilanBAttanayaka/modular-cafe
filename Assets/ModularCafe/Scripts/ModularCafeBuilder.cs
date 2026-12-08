using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ModularCafe
{
    public enum TableVariantMode
    {
        Checkerboard,
        SeededRandom,
        AlternateByRow,
        AlternateByColumn
    }

    [DisallowMultipleComponent]
    public class ModularCafeBuilder : MonoBehaviour
    {
        public const int MinWidth = 10;
        public const int MaxWidth = 16;
        public const int MinLength = 8;
        public const int MaxLength = 12;

        public const int MaxExtraOutsideWidth = 5;
        public const int MaxExtraOutsideLength = 2;

        public const int MinBackPanels = 1;
        public const int MinFrontPanels = 2; // 6 total minus 4m front_door_INSIDE
        public const int MinLeftPanels = 1;
        public const int MinRightPanels = 2;

        public const int MinOutsideBackPanels = 6;
        public const int MinOutsideFrontPanels = 13;
        public const int MinOutsideLeftPanels = 5;
        public const int MinOutsideRightPanels = 11;

        private const int OutsideBaseRightOffsetX = 4; // 10 - 6
        private const int OutsideBaseFrontOffsetZ = -3; // 5 - 8

        [Header("Dimensions (Meters)")]
        [Tooltip("Total cafe width along X in meters (10m to 16m).")]
        [Range(MinWidth, MaxWidth)]
        [SerializeField] private int width = MinWidth;

        [Tooltip("Total cafe length along Z in meters (8m to 12m).")]
        [Range(MinLength, MaxLength)]
        [SerializeField] private int length = MinLength;

        [Header("Generation Options")]
        [SerializeField] private bool generateFloor = true;
        [SerializeField] private bool generateRoof = true;
        [SerializeField] private bool generateRoofLights = true;
        [SerializeField] private bool roofLightsOn = true;
        [SerializeField] private bool outsideLightsOn = true;
        [SerializeField] private bool showOutsideFillLights = true;
        [SerializeField] private bool showCafeSign = true;
        [SerializeField] private bool showFrontLeftSign = true;
        [SerializeField] private bool generateOutsideFence = true;
        [SerializeField] private bool showBackStorage = true;
        [SerializeField] private bool generateInsideTables = true;
        [SerializeField] private bool generateOutsideTables = true;

        [Header("Door Placement")]
        [Tooltip("Number of front_MOD_INSIDE segments placed left of the front door (0 = closest to front-left corner).")]
        [Min(0)]
        [SerializeField] private int frontDoorPosition = 1;

        [Tooltip("Number of right_MOD_INSIDE segments placed left of the right door (0 = closest to back-right corner).")]
        [Min(0)]
        [SerializeField] private int rightDoorPosition = 0;

        [Header("Outside Patio Extra Size (Meters)")]
        [Range(0, MaxExtraOutsideWidth)]
        [SerializeField] private int extraOutsideWidth = 0;
        [Range(0, MaxExtraOutsideLength)]
        [SerializeField] private int extraOutsideLength = 0;

        [Header("Item Categories")]
        [SerializeField] private bool showFrontTableFoods = true;
        [SerializeField] private bool showFrontTablePosItems = true;
        [SerializeField] private bool showFrontTableDecorations = true;
        [SerializeField] private bool showBackWallFrames = true;
        [SerializeField] private bool showBackWallShelves = true;
        [SerializeField] private bool showBackWallShelfItems = true;
        [SerializeField] private bool showFrontEntrancePlants = true;
        [SerializeField] private bool showFrontEntranceShelves = true;
        [SerializeField] private bool showFrontEntranceFrames = true;

        [Header("Inside Furniture (Responsive)")]
        [SerializeField] private GameObject[] insideTablePrefabs;
        [SerializeField] private TableVariantMode tableVariantMode = TableVariantMode.Checkerboard;
        [SerializeField] private int tableRandomSeed = 42;
        [Range(0.2f, 2.5f)]
        [SerializeField] private float tableSpacingX = 0.6f;
        [Range(0.4f, 2.5f)]
        [SerializeField] private float tableSpacingZ = 0.6f;
        [SerializeField] private bool rotateInsideTables90 = false;

        [Header("Outside Furniture (Responsive)")]
        [SerializeField] private GameObject outsideRightLineTablePrefab;
        [SerializeField] private GameObject[] outsideTablePrefabs;
        [Range(0.3f, 3.0f)]
        [SerializeField] private float outsideTableSpacingX = 0.8f;
        [Range(0.3f, 3.0f)]
        [SerializeField] private float outsideTableSpacingZ = 0.8f;

        [Header("Inside Corner Parts")]
        [SerializeField] private GameObject backLeftCorner;
        [SerializeField] private GameObject backRightCorner;
        [SerializeField] private GameObject frontLeftCorner;
        [SerializeField] private GameObject frontRightCorner;

        [Header("Inside Modular Panels (1m Increments)")]
        [SerializeField] private GameObject backPanel;
        [SerializeField] private GameObject frontPanel;
        [SerializeField] private GameObject frontDoor;
        [SerializeField] private GameObject leftPanel;
        [SerializeField] private GameObject leftMiddlePanel;
        [SerializeField] private GameObject rightPanel;
        [SerializeField] private GameObject rightDoor;
        [SerializeField] private GameObject floorPanel;
        [SerializeField] private GameObject roofPanel;
        [SerializeField] private GameObject roofLightPanel;
        [SerializeField] private GameObject roofLedLightPanel;

        [Header("Outside Corner Parts (Fence)")]
        [SerializeField] private GameObject outsideBackRightCorner;
        [SerializeField] private GameObject outsideFrontRightCorner;

        [Header("Outside Modular Panels (Fence, 1m Increments)")]
        [SerializeField] private GameObject outsideBackPanel;
        [SerializeField] private GameObject outsideFrontPanel;
        [SerializeField] private GameObject outsideLeftPanel;
        [SerializeField] private GameObject outsideRightPanel;

        [Header("Optional Add-Ons")]
        [SerializeField] private GameObject backStorage;

        [Header("Inside Cafe Sign (3D Lightboard)")]
        [SerializeField] private string cafeSignLine1 = "Knox";
        [SerializeField] private string cafeSignLine2 = "Cafe";
        [Range(0.4f, 1.5f)]
        [SerializeField] private float cafeSignScale = 1.0f;
        [Range(0.0f, 0.12f)]
        [SerializeField] private float cafeSignLetterSpacing = 0.025f;

        [Header("Front-Left Exterior Logo")]
        [SerializeField] private string frontLeftSignLine1 = "Knox";
        [SerializeField] private string frontLeftSignLine2 = "Cafe";
        [Range(0.4f, 1.5f)]
        [SerializeField] private float frontLeftSignScale = 1.0f;
        [Range(0.0f, 0.12f)]
        [SerializeField] private float frontLeftSignLetterSpacing = 0.025f;

        [Header("Cafe Sign Shared Assets")]
        [SerializeField] private GameObject lightboardLettersPrefab;
        [SerializeField] private GameObject lightboardIconPrefab;
        [SerializeField] private Material lightboardMaterial;

        private const string GeneratedRootName = "__GeneratedCafe";
        private const float TableBaseWidthX = 2.41f;
        private const float TableBaseDepthZ = 1.00f;

        public int Width
        {
            get => Mathf.Clamp(width, MinWidth, MaxWidth);
            set => width = Mathf.Clamp(value, MinWidth, MaxWidth);
        }

        public int Length
        {
            get => Mathf.Clamp(length, MinLength, MaxLength);
            set => length = Mathf.Clamp(value, MinLength, MaxLength);
        }

        public bool GenerateFloor
        {
            get => generateFloor;
            set => generateFloor = value;
        }

        public bool GenerateRoof
        {
            get => generateRoof;
            set => generateRoof = value;
        }

        public bool GenerateRoofLights
        {
            get => generateRoofLights;
            set => generateRoofLights = value;
        }

        public bool RoofLightsOn
        {
            get => roofLightsOn;
            set
            {
                roofLightsOn = value;
                ApplyRoofLightsState();
            }
        }

        public bool OutsideLightsOn
        {
            get => outsideLightsOn;
            set
            {
                outsideLightsOn = value;
                ApplyOutsideLightsState();
            }
        }

        public bool ShowOutsideFillLights
        {
            get => showOutsideFillLights;
            set
            {
                showOutsideFillLights = value;
                ApplyOutsideLightsState();
            }
        }

        public bool GenerateOutsideFence
        {
            get => generateOutsideFence;
            set => generateOutsideFence = value;
        }

        public bool ShowBackStorage
        {
            get => showBackStorage;
            set => showBackStorage = value;
        }

        public bool ShowFrontTableFoods
        {
            get => showFrontTableFoods;
            set { showFrontTableFoods = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowFrontTablePosItems
        {
            get => showFrontTablePosItems;
            set { showFrontTablePosItems = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowFrontTableDecorations
        {
            get => showFrontTableDecorations;
            set { showFrontTableDecorations = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowBackWallFrames
        {
            get => showBackWallFrames;
            set { showBackWallFrames = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowBackWallShelves
        {
            get => showBackWallShelves;
            set { showBackWallShelves = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowBackWallShelfItems
        {
            get => showBackWallShelfItems;
            set { showBackWallShelfItems = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowFrontEntrancePlants
        {
            get => showFrontEntrancePlants;
            set { showFrontEntrancePlants = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowFrontEntranceShelves
        {
            get => showFrontEntranceShelves;
            set { showFrontEntranceShelves = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowFrontEntranceFrames
        {
            get => showFrontEntranceFrames;
            set { showFrontEntranceFrames = value; ApplyItemCategoryVisibility(); }
        }

        public bool ShowCafeSign
        {
            get => showCafeSign;
            set => showCafeSign = value;
        }

        public string CafeSignLine1
        {
            get => cafeSignLine1;
            set => cafeSignLine1 = value;
        }

        public string CafeSignLine2
        {
            get => cafeSignLine2;
            set => cafeSignLine2 = value;
        }

        public float CafeSignScale
        {
            get => cafeSignScale;
            set => cafeSignScale = Mathf.Clamp(value, 0.4f, 1.5f);
        }

        public float CafeSignLetterSpacing
        {
            get => cafeSignLetterSpacing;
            set => cafeSignLetterSpacing = Mathf.Clamp(value, 0.0f, 0.12f);
        }

        public bool ShowFrontLeftSign
        {
            get => showFrontLeftSign;
            set => showFrontLeftSign = value;
        }

        public string FrontLeftSignLine1
        {
            get => frontLeftSignLine1;
            set => frontLeftSignLine1 = value;
        }

        public string FrontLeftSignLine2
        {
            get => frontLeftSignLine2;
            set => frontLeftSignLine2 = value;
        }

        public float FrontLeftSignScale
        {
            get => frontLeftSignScale;
            set => frontLeftSignScale = Mathf.Clamp(value, 0.4f, 1.5f);
        }

        public float FrontLeftSignLetterSpacing
        {
            get => frontLeftSignLetterSpacing;
            set => frontLeftSignLetterSpacing = Mathf.Clamp(value, 0.0f, 0.12f);
        }

        public bool GenerateInsideTables
        {
            get => generateInsideTables;
            set => generateInsideTables = value;
        }

        public bool GenerateOutsideTables
        {
            get => generateOutsideTables;
            set => generateOutsideTables = value;
        }

        public TableVariantMode VariantMode
        {
            get => tableVariantMode;
            set => tableVariantMode = value;
        }

        public int TableRandomSeed
        {
            get => tableRandomSeed;
            set => tableRandomSeed = value;
        }

        public int InsideTableColumns => CalculateInsideTableGrid().x;
        public int InsideTableRows => CalculateInsideTableGrid().y;
        public int InsideTableCount
        {
            get
            {
                if (!generateInsideTables || !HasValidPrefabs(insideTablePrefabs)) return 0;
                Vector2Int mainGrid = CalculateInsideTableGrid();
                Vector2Int sideGrid = CalculateBackRightTableGrid();
                return mainGrid.x * mainGrid.y + sideGrid.x * sideGrid.y;
            }
        }

        public int OutsideTableCount
        {
            get
            {
                if (!generateOutsideFence || !generateOutsideTables) return 0;
                int count = 0;
                if (outsideRightLineTablePrefab != null)
                {
                    count += CalculateOutsideRightLineCount();
                }
                if (HasValidPrefabs(outsideTablePrefabs))
                {
                    Vector2Int frontGrid = CalculateOutsideFrontTableGrid();
                    Vector2Int midRightGrid = CalculateOutsideMidRightTableGrid();
                    count += frontGrid.x * frontGrid.y + midRightGrid.x * midRightGrid.y;
                }
                return count;
            }
        }

        public int ExtraOutsideWidth
        {
            get => Mathf.Clamp(extraOutsideWidth, 0, MaxExtraOutsideWidth);
            set => extraOutsideWidth = Mathf.Clamp(value, 0, MaxExtraOutsideWidth);
        }

        public int ExtraOutsideLength
        {
            get => Mathf.Clamp(extraOutsideLength, 0, MaxExtraOutsideLength);
            set => extraOutsideLength = Mathf.Clamp(value, 0, MaxExtraOutsideLength);
        }

        public int ExtraWidth => Width - MinWidth;
        public int ExtraLength => Length - MinLength;

        public int BackPanelCount => MinBackPanels + ExtraWidth;
        public int FrontPanelCount => MinFrontPanels + ExtraWidth;
        public int LeftPanelCount => MinLeftPanels + ExtraLength;
        public int RightPanelCount => MinRightPanels + ExtraLength;

        public int FrontDoorPosition
        {
            get => Mathf.Clamp(frontDoorPosition, 0, FrontPanelCount);
            set => frontDoorPosition = Mathf.Clamp(value, 0, FrontPanelCount);
        }

        public int RightDoorPosition
        {
            get => Mathf.Clamp(rightDoorPosition, 0, RightPanelCount);
            set => rightDoorPosition = Mathf.Clamp(value, 0, RightPanelCount);
        }
        public int FloorWidth => generateOutsideFence ? Width + OutsideBackPanelCount + 1 : Width;
        public int FloorLength => generateOutsideFence ? Length + OutsideLeftPanelCount : Length;
        public int FloorTileCount => generateFloor ? FloorWidth * FloorLength : 0;
        public int RoofTileCount => generateRoof ? Width * Length : 0;

        public int OutsideBackPanelCount => generateOutsideFence ? MinOutsideBackPanels + ExtraOutsideWidth : 0;
        public int OutsideFrontPanelCount => generateOutsideFence ? MinOutsideFrontPanels + ExtraWidth + ExtraOutsideWidth : 0;
        public int OutsideLeftPanelCount => generateOutsideFence ? MinOutsideLeftPanels + ExtraOutsideLength : 0;
        public int OutsideRightPanelCount => generateOutsideFence ? MinOutsideRightPanels + ExtraLength + ExtraOutsideLength : 0;

        public void SetParts(
            GameObject backLeft,
            GameObject backRight,
            GameObject frontLeft,
            GameObject frontRight,
            GameObject back,
            GameObject front,
            GameObject left,
            GameObject right,
            GameObject floor,
            GameObject roof)
        {
            backLeftCorner = backLeft;
            backRightCorner = backRight;
            frontLeftCorner = frontLeft;
            frontRightCorner = frontRight;
            backPanel = back;
            frontPanel = front;
            leftPanel = left;
            rightPanel = right;
            floorPanel = floor;
            roofPanel = roof;
        }

        public void SetLeftMiddlePanel(GameObject middlePanelPrefab)
        {
            leftMiddlePanel = middlePanelPrefab;
        }

        public void SetFrontDoor(GameObject doorPrefab)
        {
            frontDoor = doorPrefab;
        }

        public void SetRightDoor(GameObject doorPrefab)
        {
            rightDoor = doorPrefab;
        }

        public void SetOutsideParts(
            GameObject outBackRightCorner,
            GameObject outFrontRightCorner,
            GameObject outBackPanel,
            GameObject outFrontPanel,
            GameObject outLeftPanel,
            GameObject outRightPanel)
        {
            outsideBackRightCorner = outBackRightCorner;
            outsideFrontRightCorner = outFrontRightCorner;
            outsideBackPanel = outBackPanel;
            outsideFrontPanel = outFrontPanel;
            outsideLeftPanel = outLeftPanel;
            outsideRightPanel = outRightPanel;
        }

        public void SetInsideTablePrefabs(params GameObject[] tablePrefabs)
        {
            insideTablePrefabs = tablePrefabs;
        }

        public void SetOutsideTablePrefabs(params GameObject[] tablePrefabs)
        {
            outsideTablePrefabs = tablePrefabs;
        }

        public void SetOutsideRightLineTablePrefab(GameObject tablePrefab)
        {
            outsideRightLineTablePrefab = tablePrefab;
        }

        public void SetBackStorage(GameObject backStoragePrefab)
        {
            backStorage = backStoragePrefab;
        }

        public void SetRoofLightPanel(GameObject roofLightPrefab)
        {
            roofLightPanel = roofLightPrefab;
        }

        public void SetRoofLedLightPanel(GameObject roofLedLightPrefab)
        {
            roofLedLightPanel = roofLedLightPrefab;
        }

        public void SetCafeSignAssets(GameObject lettersPrefab, GameObject iconPrefab, Material signMaterial)
        {
            lightboardLettersPrefab = lettersPrefab;
            lightboardIconPrefab = iconPrefab;
            lightboardMaterial = signMaterial;
        }

        private static List<GameObject> GetValidPrefabs(GameObject[] source)
        {
            var valid = new List<GameObject>();
            if (source == null) return valid;
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i] != null)
                {
                    valid.Add(source[i]);
                }
            }
            return valid;
        }

        private static bool HasValidPrefabs(GameObject[] source)
        {
            if (source == null) return false;
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i] != null) return true;
            }
            return false;
        }

        private static Bounds GetPrefabLocalBounds(GameObject prefab)
        {
            if (prefab == null) return new Bounds(Vector3.zero, new Vector3(TableBaseWidthX, 0.85f, TableBaseDepthZ));

            MeshFilter[] mfs = prefab.GetComponentsInChildren<MeshFilter>(true);
            bool hasBounds = false;
            Bounds b = new Bounds();
            foreach (var mf in mfs)
            {
                if (mf.sharedMesh == null) continue;
                Matrix4x4 m = mf.transform.localToWorldMatrix;
                Bounds mb = mf.sharedMesh.bounds;
                Vector3 min = mb.min, max = mb.max;
                Vector3[] corners =
                {
                    m.MultiplyPoint3x4(new Vector3(min.x, min.y, min.z)),
                    m.MultiplyPoint3x4(new Vector3(min.x, min.y, max.z)),
                    m.MultiplyPoint3x4(new Vector3(min.x, max.y, min.z)),
                    m.MultiplyPoint3x4(new Vector3(min.x, max.y, max.z)),
                    m.MultiplyPoint3x4(new Vector3(max.x, min.y, min.z)),
                    m.MultiplyPoint3x4(new Vector3(max.x, min.y, max.z)),
                    m.MultiplyPoint3x4(new Vector3(max.x, max.y, min.z)),
                    m.MultiplyPoint3x4(new Vector3(max.x, max.y, max.z))
                };
                foreach (var c in corners)
                {
                    if (!hasBounds) { b = new Bounds(c, Vector3.zero); hasBounds = true; }
                    else b.Encapsulate(c);
                }
            }

            return hasBounds ? b : new Bounds(Vector3.zero, new Vector3(TableBaseWidthX, 0.85f, TableBaseDepthZ));
        }

        private Vector2 GetEffectiveTableCellSize(List<GameObject> validPrefabs, bool rotate90, bool allowAverageZ)
        {
            if (validPrefabs == null || validPrefabs.Count == 0)
            {
                return rotate90
                    ? new Vector2(TableBaseDepthZ, TableBaseWidthX)
                    : new Vector2(TableBaseWidthX, TableBaseDepthZ);
            }

            float maxX = 0f;
            float sumZ = 0f;
            float maxZ = 0f;

            for (int i = 0; i < validPrefabs.Count; i++)
            {
                Bounds b = GetPrefabLocalBounds(validPrefabs[i]);
                float sx = rotate90 ? b.size.z : b.size.x;
                float sz = rotate90 ? b.size.x : b.size.z;
                if (sx > maxX) maxX = sx;
                if (sz > maxZ) maxZ = sz;
                sumZ += sz;
            }

            float effectiveZ = allowAverageZ && validPrefabs.Count > 1 && tableVariantMode == TableVariantMode.Checkerboard
                ? sumZ / validPrefabs.Count
                : maxZ;

            return new Vector2(maxX, effectiveZ);
        }

        private Vector2Int CalculateInsideTableGrid()
        {
            return CalculateGridForZone(
                4.4f + ExtraWidth, 2.2f + ExtraLength,
                GetValidPrefabs(insideTablePrefabs), tableSpacingX, tableSpacingZ, rotateInsideTables90, true);
        }

        private Vector2Int CalculateBackRightTableGrid()
        {
            // Open floor space created on the back-right when Width increases beyond minimum
            float usableX = (-9.0f) - (-8.7f - ExtraWidth);
            float usableZ = 3.6f - 0.6f;
            if (usableX <= 0f) return Vector2Int.zero;
            return CalculateGridForZone(
                usableX, usableZ,
                GetValidPrefabs(insideTablePrefabs), tableSpacingX, tableSpacingZ, rotateInsideTables90, true);
        }

        private float GetOutsideRightLineStartX()
        {
            return -14.9f - (ExtraWidth + ExtraOutsideWidth); // ~0.8m clearance from right fence inner edge (-15.7)
        }

        private float GetOutsideRightLineInnerEdgeX()
        {
            float startX = GetOutsideRightLineStartX();
            if (outsideRightLineTablePrefab == null)
            {
                return -15.3f - (ExtraWidth + ExtraOutsideWidth);
            }

            Bounds b = GetPrefabLocalBounds(outsideRightLineTablePrefab);
            float lineWidthX = Mathf.Max(0.5f, b.size.x);
            return startX + lineWidthX + 0.6f; // 0.6m walkway beside the right-fence line
        }

        private int CalculateOutsideRightLineCount()
        {
            if (outsideRightLineTablePrefab == null) return 0;
            Bounds b = GetPrefabLocalBounds(outsideRightLineTablePrefab);
            float tableDepthZ = Mathf.Max(0.5f, b.size.z);
            float minGapZ = Mathf.Max(0.2f, outsideTableSpacingZ);

            float zMin = 1.0f;
            float zMax = 11.0f + ExtraLength + ExtraOutsideLength;
            float usableZ = zMax - zMin;
            if (usableZ < tableDepthZ) return 0;

            return Mathf.Max(1, Mathf.FloorToInt((usableZ + minGapZ) / (tableDepthZ + minGapZ)));
        }

        private Vector2Int CalculateOutsideFrontTableGrid()
        {
            float xMin = GetOutsideRightLineInnerEdgeX();
            float xMax = -2.9f;
            float zMin = 7.9f + ExtraLength;
            float zMax = 11.3f + ExtraLength + ExtraOutsideLength;
            return CalculateGridForZone(
                xMax - xMin, zMax - zMin,
                GetValidPrefabs(outsideTablePrefabs), outsideTableSpacingX, outsideTableSpacingZ, false, false);
        }

        private Vector2Int CalculateOutsideMidRightTableGrid()
        {
            float xMin = GetOutsideRightLineInnerEdgeX();
            float xMax = -9.9f - ExtraWidth;
            float zMin = 0.7f;
            float zMax = 7.3f + ExtraLength;
            return CalculateGridForZone(
                xMax - xMin, zMax - zMin,
                GetValidPrefabs(outsideTablePrefabs), outsideTableSpacingX, outsideTableSpacingZ, false, false);
        }

        private Vector2Int CalculateGridForZone(
            float usableX,
            float usableZ,
            List<GameObject> validPrefabs,
            float spacingX,
            float spacingZ,
            bool rotate90,
            bool allowAverageZ)
        {
            if (usableX <= 0f || usableZ <= 0f) return Vector2Int.zero;

            Vector2 cellSize = GetEffectiveTableCellSize(validPrefabs, rotate90, allowAverageZ);

            float minGapX = Mathf.Max(0.1f, spacingX);
            float minGapZ = Mathf.Max(0.1f, spacingZ);

            int cols = Mathf.Max(0, Mathf.FloorToInt((usableX + minGapX) / (cellSize.x + minGapX)));
            int rows = Mathf.Max(0, Mathf.FloorToInt((usableZ + minGapZ) / (cellSize.y + minGapZ)));
            return new Vector2Int(cols, rows);
        }

        public void ClearGenerated()
        {
            var toDestroy = new List<GameObject>();
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                if (child.name == GeneratedRootName)
                {
                    toDestroy.Add(child.gameObject);
                }
            }

            foreach (GameObject go in toDestroy)
            {
                DestroyManaged(go);
            }
        }

        public void Rebuild()
        {
            width = Mathf.Clamp(width, MinWidth, MaxWidth);
            length = Mathf.Clamp(length, MinLength, MaxLength);
            extraOutsideWidth = Mathf.Clamp(extraOutsideWidth, 0, MaxExtraOutsideWidth);
            extraOutsideLength = Mathf.Clamp(extraOutsideLength, 0, MaxExtraOutsideLength);

            ClearGenerated();

            int w = ExtraWidth;
            int l = ExtraLength;

            Transform root = CreateGroup(GeneratedRootName, transform);

            // 1. Corners
            Transform cornersGroup = CreateGroup("Corners", root);
            SpawnPart(backLeftCorner, cornersGroup, new Vector3(0f, 0f, 0f), "back_left_corner_INSIDE");
            SpawnPart(backRightCorner, cornersGroup, new Vector3(-w, 0f, 0f), "back_right_corner_INSIDE");
            SpawnPart(frontLeftCorner, cornersGroup, new Vector3(0f, 0f, l), "front_left_corner_INSIDE");
            SpawnPart(frontRightCorner, cornersGroup, new Vector3(-w, 0f, l), "front_right_corner_INSIDE");

            // 2. Back wall panels (1 + extraWidth along -X)
            Transform backGroup = CreateGroup("Walls_Back", root);
            for (int i = 0; i < BackPanelCount; i++)
            {
                GameObject bp = SpawnPart(backPanel, backGroup, new Vector3(-i, 0f, 0f), $"back_MOD_INSIDE_{i:00}");
                ApplyBackPanelFrameVariant(bp, i);
            }

            // 3. Front wall panels (2 + extraWidth) + front_door_INSIDE (4m wide, slidable between panels)
            Transform frontGroup = CreateGroup("Walls_Front", root);
            int frontDoorIdx = FrontDoorPosition;
            frontDoorPosition = frontDoorIdx;

            // Panels left of the front door (X: -2.5 - i .. -3.5 - i)
            for (int i = 0; i < frontDoorIdx; i++)
            {
                SpawnPart(frontPanel, frontGroup, new Vector3(-i, 0f, l), $"front_MOD_INSIDE_{i:00}");
            }

            // Front door (base X is -7.5..-3.5, which is frontDoorIdx == 1 -> offset 1 - frontDoorIdx)
            SpawnPart(frontDoor, frontGroup, new Vector3(1 - frontDoorIdx, 0f, l), "front_door_INSIDE");

            // Panels right of the front door (shifted by -4 for the 4m door)
            for (int i = frontDoorIdx; i < FrontPanelCount; i++)
            {
                SpawnPart(frontPanel, frontGroup, new Vector3(-(i + 4), 0f, l), $"front_MOD_INSIDE_{i:00}");
            }

            // 4. Left wall panels (1 + extraLength along +Z); when >= 4 panels, replace the 2 middle panels with 2m left_middle_MOD_INSIDE
            Transform leftGroup = CreateGroup("Walls_Left", root);
            int leftCount = LeftPanelCount;
            if (leftCount >= 4 && leftMiddlePanel != null)
            {
                int midStart = (leftCount - 2) / 2; // Even: centered; Odd: shifted 1m toward back side

                for (int j = 0; j < midStart; j++)
                {
                    GameObject lp = SpawnPart(leftPanel, leftGroup, new Vector3(0f, 0f, j), $"left_MOD_INSIDE_{j:00}");
                    ApplyLeftPanelPlantVariant(lp, j);
                }

                // left_middle_MOD_INSIDE base spans Z: 4..6 (which is slot index 1 -> offset midStart - 1)
                SpawnPart(leftMiddlePanel, leftGroup, new Vector3(0f, 0f, midStart - 1), "left_middle_MOD_INSIDE");

                for (int j = midStart + 2; j < leftCount; j++)
                {
                    GameObject lp = SpawnPart(leftPanel, leftGroup, new Vector3(0f, 0f, j), $"left_MOD_INSIDE_{j:00}");
                    ApplyLeftPanelPlantVariant(lp, j);
                }
            }
            else
            {
                for (int j = 0; j < leftCount; j++)
                {
                    GameObject lp = SpawnPart(leftPanel, leftGroup, new Vector3(0f, 0f, j), $"left_MOD_INSIDE_{j:00}");
                    ApplyLeftPanelPlantVariant(lp, j);
                }
            }

            // 5. Right wall panels (2 + extraLength) + right_door_INSIDE (4m wide, slidable between panels)
            Transform rightGroup = CreateGroup("Walls_Right", root);
            int doorIndex = RightDoorPosition;
            rightDoorPosition = doorIndex;
            int panelsRightOfDoor = RightPanelCount - doorIndex;
            bool showFurnitureRightOfDoor = panelsRightOfDoor >= 2;

            // Panels left of the door (toward back corner, Z: 0.5 .. 0.5 + doorIndex) -> always hide chair & table
            for (int j = 0; j < doorIndex; j++)
            {
                GameObject panel = SpawnPart(rightPanel, rightGroup, new Vector3(-w, 0f, j - 4), $"right_MOD_INSIDE_{j:00}");
                SetRightPanelFurnitureVisible(panel, false);
            }

            // Right door (Z: 0.5 + doorIndex .. 4.5 + doorIndex; base door Z is 0.5..4.5 -> offset doorIndex)
            SpawnPart(rightDoor, rightGroup, new Vector3(-w, 0f, doorIndex), "right_door_INSIDE");

            // Panels right of the door (toward front corner, Z: 4.5 + doorIndex .. 6.5 + l) -> hide chair & table if only 1 panel
            for (int j = doorIndex; j < RightPanelCount; j++)
            {
                GameObject panel = SpawnPart(rightPanel, rightGroup, new Vector3(-w, 0f, j), $"right_MOD_INSIDE_{j:00}");
                SetRightPanelFurnitureVisible(panel, showFurnitureRightOfDoor);
            }

            // 6. Floor grid (starts at 0,0 and spans full outer rectangle)
            if (generateFloor && floorPanel != null)
            {
                Transform floorGroup = CreateGroup("Floor", root);
                int floorW = FloorWidth;
                int floorL = FloorLength;
                for (int x = 0; x < floorW; x++)
                {
                    for (int z = 0; z < floorL; z++)
                    {
                        SpawnPart(floorPanel, floorGroup, new Vector3(-x, 0f, z), $"floor_MOD_{x:00}_{z:00}");
                    }
                }
            }

            // 7. Roof grid (starts at 0,0 and spans full Width x Length, covering outer edges on all sides)
            if (generateRoof && roofPanel != null)
            {
                Transform roofGroup = CreateGroup("Roof", root);
                for (int x = 0; x < Width; x++)
                {
                    for (int z = 0; z < Length; z++)
                    {
                        SpawnPart(roofPanel, roofGroup, new Vector3(-x, 0f, z), $"roof_MOD_{x:00}_{z:00}");
                    }
                }
            }

            // 7a. Hanging roof lights + LED downlights in between (same 0.5m X/Z offset pattern, skipping back-left & front-left obstacles)
            if (generateRoof && generateRoofLights && (roofLightPanel != null || roofLedLightPanel != null))
            {
                Transform lightsGroup = CreateGroup("Roof_Lights", root);
                if (roofLightPanel != null)
                {
                    for (int x = 1; x < Width - 1; x += 2)
                    {
                        if (x + 0.5f >= Width - 1f) continue;
                        for (int z = 3; z < Length - 1; z += 2)
                        {
                            if (z + 0.5f >= Length - 1f) continue;
                            if (IsRoofLightBlocked(x, z)) continue;
                            GameObject lightInst = SpawnPart(roofLightPanel, lightsGroup, new Vector3(-x - 0.5f, 0f, z + 0.5f), $"roof_hanginglight_MOD_{x:00}_{z:00}");
                            SetLightsEnabled(lightInst, roofLightsOn);
                        }
                    }
                }

                if (roofLedLightPanel != null)
                {
                    for (int x = 2; x < Width - 1; x += 2)
                    {
                        if (x + 0.5f >= Width - 1f) continue;
                        for (int z = 0; z < Length - 1; z += 2)
                        {
                            if (z + 0.5f >= Length - 1f) continue;
                            if (IsRoofLightBlocked(x, z)) continue;
                            GameObject ledInst = SpawnPart(roofLedLightPanel, lightsGroup, new Vector3(-x - 0.5f, 0f, z + 0.5f), $"roof_ledlight_MOD_{x:00}_{z:00}");
                            SetLightsEnabled(ledInst, roofLightsOn);
                        }
                    }
                }
            }

            // 7b. Optional Back Storage (fixed at 0, 0, 0)
            if (showBackStorage && backStorage != null)
            {
                Transform storageGroup = CreateGroup("Back_Storage", root);
                SpawnPart(backStorage, storageGroup, Vector3.zero, "back_storage");
            }

            // 7c. Customizable 3D Cafe Signs (Inside left alcove wall + Front-Left exterior fascia)
            if ((showCafeSign || showFrontLeftSign) && (lightboardIconPrefab != null || lightboardLettersPrefab != null))
            {
                BuildCafeSign(root);
            }

            // 8. Outside Fence Perimeter
            if (generateOutsideFence)
            {
                int ow = ExtraOutsideWidth;
                int ol = ExtraOutsideLength;

                int rightShiftX = OutsideBaseRightOffsetX - (w + ow);
                int frontShiftZ = OutsideBaseFrontOffsetZ + l + ol;

                Transform outsideGroup = CreateGroup("Outside_Fence", root);

                Transform outCornersGroup = CreateGroup("Corners", outsideGroup);
                SpawnPart(outsideBackRightCorner, outCornersGroup, new Vector3(rightShiftX, 0f, 0f), "back_right_corner_OUTSIDE");
                SpawnPart(outsideFrontRightCorner, outCornersGroup, new Vector3(rightShiftX, 0f, frontShiftZ), "front_right_corner_OUTSIDE");

                Transform outBackGroup = CreateGroup("Back", outsideGroup);
                for (int i = 0; i < OutsideBackPanelCount; i++)
                {
                    SpawnPart(outsideBackPanel, outBackGroup, new Vector3(-(w + i), 0f, 0f), $"back_MOD_OUTSIDE_{i:00}");
                }

                Transform outFrontGroup = CreateGroup("Front", outsideGroup);
                for (int i = 0; i < OutsideFrontPanelCount; i++)
                {
                    SpawnPart(outsideFrontPanel, outFrontGroup, new Vector3(-i, 0f, frontShiftZ), $"front_MOD_OUTSIDE_{i:00}");
                }

                Transform outLeftGroup = CreateGroup("Left", outsideGroup);
                for (int j = 0; j < OutsideLeftPanelCount; j++)
                {
                    SpawnPart(outsideLeftPanel, outLeftGroup, new Vector3(0f, 0f, l + j), $"left_MOD_OUTSIDE_{j:00}");
                }

                Transform outRightGroup = CreateGroup("Right", outsideGroup);
                for (int j = 0; j < OutsideRightPanelCount; j++)
                {
                    SpawnPart(outsideRightPanel, outRightGroup, new Vector3(rightShiftX, 0f, j), $"right_MOD_OUTSIDE_{j:00}");
                }
            }

            // 9. Responsive Inside Tables (main seating zone + back-right expansion zone when width grows)
            List<GameObject> validInsideTables = GetValidPrefabs(insideTablePrefabs);
            if (generateInsideTables && validInsideTables.Count > 0)
            {
                Vector2 cellSize = GetEffectiveTableCellSize(validInsideTables, rotateInsideTables90, true);
                Quaternion tableRot = rotateInsideTables90 ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;
                var rng = new System.Random(tableRandomSeed);

                var centerOffsets = ComputeCenterOffsets(validInsideTables, tableRot);

                Transform tablesGroup = CreateGroup("Inside_Tables", root);

                // 9a. Main front seating zone
                Vector2Int mainGrid = CalculateInsideTableGrid();
                PopulateTableZone(
                    tablesGroup, validInsideTables, centerOffsets, cellSize, tableRot, rng,
                    mainGrid.x, mainGrid.y,
                    -7.4f - w, -3.0f,
                    4.0f, 6.2f + l,
                    0, "Main");

                // 9b. Back-right expansion zone (fills open space created on the right when Width increases)
                Vector2Int sideGrid = CalculateBackRightTableGrid();
                PopulateTableZone(
                    tablesGroup, validInsideTables, centerOffsets, cellSize, tableRot, rng,
                    sideGrid.x, sideGrid.y,
                    -8.7f - w, -9.0f,
                    0.6f, 3.6f,
                    1, "BackRight");
            }

            // 10. Responsive Outside Courtyard Tables
            List<GameObject> validOutsideTables = GetValidPrefabs(outsideTablePrefabs);
            if (generateOutsideFence && generateOutsideTables && (outsideRightLineTablePrefab != null || validOutsideTables.Count > 0))
            {
                int ow = ExtraOutsideWidth;
                int ol = ExtraOutsideLength;

                Transform outTablesGroup = CreateGroup("Outside_Tables", root);

                // 10a. Right-side fence line: single straight line of outsideRightLineTablePrefab (2chair_round_table) from back-right to front-right
                if (outsideRightLineTablePrefab != null)
                {
                    int lineCount = CalculateOutsideRightLineCount();
                    if (lineCount > 0)
                    {
                        Bounds lineBounds = GetPrefabLocalBounds(outsideRightLineTablePrefab);
                        float lineWidthX = Mathf.Max(0.5f, lineBounds.size.x);
                        float lineDepthZ = Mathf.Max(0.5f, lineBounds.size.z);
                        Vector3 lineCenterOffset = new Vector3(lineBounds.center.x, 0f, lineBounds.center.z);

                        float posX = GetOutsideRightLineStartX() + lineWidthX * 0.5f;
                        float zMin = 1.0f;
                        float zMax = 11.0f + l + ol;
                        float gapZ = ((zMax - zMin) - lineCount * lineDepthZ) / (lineCount + 1);

                        for (int r = 0; r < lineCount; r++)
                        {
                            float posZ = zMin + gapZ + lineDepthZ * 0.5f + r * (lineDepthZ + gapZ);
                            Vector3 spawnPos = new Vector3(posX, 0f, posZ) - lineCenterOffset;
                            SpawnPart(outsideRightLineTablePrefab, outTablesGroup, spawnPos, $"RightLine_{outsideRightLineTablePrefab.name}_{r:00}");
                        }
                    }
                }

                // 10b & 10c. Remaining exterior zones populated with all mixed outside table variants
                if (validOutsideTables.Count > 0)
                {
                    Vector2 outCellSize = GetEffectiveTableCellSize(validOutsideTables, false, false);
                    var outRng = new System.Random(tableRandomSeed + 101);
                    var outCenterOffsets = ComputeCenterOffsets(validOutsideTables, Quaternion.identity);
                    float rightLineInnerX = GetOutsideRightLineInnerEdgeX();

                    // Front patio wing (clear of the right-fence line)
                    Vector2Int frontPatioGrid = CalculateOutsideFrontTableGrid();
                    PopulateTableZone(
                        outTablesGroup, validOutsideTables, outCenterOffsets, outCellSize, Quaternion.identity, outRng,
                        frontPatioGrid.x, frontPatioGrid.y,
                        rightLineInnerX, -2.9f,
                        7.9f + l, 11.3f + l + ol,
                        0, "FrontPatio");

                    // Middle right patio wing (fills space between right-fence line and cafe wall when ExtraOutsideWidth grows)
                    Vector2Int midRightGrid = CalculateOutsideMidRightTableGrid();
                    PopulateTableZone(
                        outTablesGroup, validOutsideTables, outCenterOffsets, outCellSize, Quaternion.identity, outRng,
                        midRightGrid.x, midRightGrid.y,
                        rightLineInnerX, -9.9f - w,
                        0.7f, 7.3f + l,
                        2, "MidRightPatio");
                }
            }

            // 10b. Randomize table decor (at most 1 vase per table; Table_Reserved shown on some tables with or without a vase)
            ApplyTableDecorVariants(root);

            // 11. Halve wall & fence spotlights + spawn fixed outside fill point lights
            BuildOutsideFillLights(root);
            ApplyWallSpotlightAlternation(root);
            ApplyOutsideLightsState();

            // 12. Apply category visibility toggles
            ApplyItemCategoryVisibility();
        }

        private void ApplyTableDecorVariants(Transform root)
        {
            if (root == null) return;

            var rng = new System.Random(tableRandomSeed + 307);
            ApplyTableDecorInGroup(root.Find("Inside_Tables"), rng);
            ApplyTableDecorInGroup(root.Find("Outside_Tables"), rng);
        }

        private static void ApplyTableDecorInGroup(Transform tablesGroup, System.Random rng)
        {
            if (tablesGroup == null) return;

            var vases = new List<Transform>();
            for (int i = 0; i < tablesGroup.childCount; i++)
            {
                Transform table = tablesGroup.GetChild(i);
                vases.Clear();
                Transform reserved = null;

                for (int c = 0; c < table.childCount; c++)
                {
                    Transform child = table.GetChild(c);
                    if (child.name == "Table_Reserved")
                    {
                        reserved = child;
                    }
                    else if (child.name.IndexOf("vase", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        vases.Add(child);
                    }
                }

                // Roll: 0..54 -> 1 vase only; 55..79 -> 1 vase + reserved; 80..99 -> reserved without vase
                int roll = rng.Next(100);
                bool showVase = roll < 80;
                bool showReserved = roll >= 55;

                int chosenVase = vases.Count > 0 ? rng.Next(vases.Count) : -1;
                for (int v = 0; v < vases.Count; v++)
                {
                    vases[v].gameObject.SetActive(showVase && v == chosenVase);
                }

                if (reserved != null)
                {
                    reserved.gameObject.SetActive(showReserved);
                }
            }
        }

        private void ApplyWallSpotlightAlternation(Transform root)
        {
            if (root == null) return;

            Transform frontRightCornerInst = root.Find("Corners/front_right_corner_INSIDE");

            // 1. Inside Front Wall (sorted along -X: front_MOD_INSIDE + 4-light front_door_INSIDE + front_right_corner front spotlight)
            var frontSpots = new List<Transform>();
            CollectSpotlights(root.Find("Walls_Front"), frontSpots);
            if (frontRightCornerInst != null)
            {
                CollectCornerSpotlights(frontRightCornerInst, frontSpots, isFrontFace: true);
            }
            ApplyAlternatingRow(frontSpots, root, sortByNegX: true);

            // 2. Inside Right Wall (sorted along +Z: right_MOD_INSIDE + 4-light right_door_INSIDE + front_right_corner right spotlight)
            var rightSpots = new List<Transform>();
            CollectSpotlights(root.Find("Walls_Right"), rightSpots);
            if (frontRightCornerInst != null)
            {
                CollectCornerSpotlights(frontRightCornerInst, rightSpots, isFrontFace: false);
            }
            ApplyAlternatingRow(rightSpots, root, sortByNegX: false);

            // 3. Outside Fence sides (each continuous row alternates cleanly every 2m)
            Transform fence = root.Find("Outside_Fence");
            if (fence != null)
            {
                var fenceBack = new List<Transform>();
                CollectSpotlights(fence.Find("Back"), fenceBack);
                ApplyAlternatingRow(fenceBack, root, sortByNegX: true);

                var fenceFront = new List<Transform>();
                CollectSpotlights(fence.Find("Front"), fenceFront);
                ApplyAlternatingRow(fenceFront, root, sortByNegX: true);

                var fenceRight = new List<Transform>();
                CollectSpotlights(fence.Find("Right"), fenceRight);
                ApplyAlternatingRow(fenceRight, root, sortByNegX: false);

                var fenceLeft = new List<Transform>();
                CollectSpotlights(fence.Find("Left"), fenceLeft);
                ApplyAlternatingRow(fenceLeft, root, sortByNegX: false);
            }
        }

        private static void CollectSpotlights(Transform group, List<Transform> list)
        {
            if (group == null) return;
            for (int i = 0; i < group.childCount; i++)
            {
                Transform panel = group.GetChild(i);
                for (int j = 0; j < panel.childCount; j++)
                {
                    Transform child = panel.GetChild(j);
                    if (child.name.StartsWith("spotlight", System.StringComparison.OrdinalIgnoreCase))
                    {
                        list.Add(child);
                    }
                }
            }
        }

        private static void CollectCornerSpotlights(Transform corner, List<Transform> list, bool isFrontFace)
        {
            for (int i = 0; i < corner.childCount; i++)
            {
                Transform child = corner.GetChild(i);
                if (!child.name.StartsWith("spotlight", System.StringComparison.OrdinalIgnoreCase)) continue;

                // In front_right_corner_INSIDE local space:
                // Front-facing spotlight is at (-8.94, 2.35, 7.30) (z > 7.15),
                // Right-facing spotlight is at (-9.26, 2.35, 6.99) (z <= 7.15).
                bool matchesFront = child.localPosition.z > 7.15f;
                if (matchesFront == isFrontFace)
                {
                    list.Add(child);
                }
            }
        }

        private static void ApplyAlternatingRow(List<Transform> spots, Transform root, bool sortByNegX)
        {
            if (spots.Count == 0) return;

            spots.Sort((a, b) =>
            {
                Vector3 pa = root.InverseTransformPoint(a.position);
                Vector3 pb = root.InverseTransformPoint(b.position);
                float ka = sortByNegX ? -pa.x : pa.z;
                float kb = sortByNegX ? -pb.x : pb.z;
                return ka.CompareTo(kb);
            });

            for (int i = 0; i < spots.Count; i++)
            {
                spots[i].gameObject.SetActive((i % 2) == 0);
            }
        }

        public void ApplyItemCategoryVisibility()
        {
            Transform root = transform.Find(GeneratedRootName);
            if (root == null) return;

            // 1 & 2. Back-left corner counter & back wall items
            Transform backLeft = root.Find("Corners/back_left_corner_INSIDE");
            if (backLeft != null)
            {
                Transform cp = backLeft.Find("CounterProps");
                if (cp != null)
                {
                    SetChildActive(cp, "FrontTable_Foods", showFrontTableFoods);
                    SetChildActive(cp, "FrontTable_PosItems", showFrontTablePosItems);
                    SetChildActive(cp, "FrontTable_Decorations", showFrontTableDecorations);
                    SetChildActive(cp, "BackWall_Frames", showBackWallFrames);
                    SetChildActive(cp, "BackWall_Shelves", showBackWallShelves);
                    SetChildActive(cp, "BackWall_ShelfItems", showBackWallShelves && showBackWallShelfItems);
                }
            }

            // 2b. Expandable back wall gallery frames
            Transform wallsBack = root.Find("Walls_Back");
            if (wallsBack != null)
            {
                for (int i = 0; i < wallsBack.childCount; i++)
                {
                    GameObject bp = wallsBack.GetChild(i).gameObject;
                    if (showBackWallFrames)
                    {
                        ApplyBackPanelFrameVariant(bp, i);
                    }
                    else
                    {
                        Transform wf = bp.transform.Find("WallFrames");
                        if (wf != null) wf.gameObject.SetActive(false);
                    }
                }
            }

            // 3. Front entrance items
            Transform frontLeft = root.Find("Corners/front_left_corner_INSIDE");
            if (frontLeft != null)
            {
                SetChildActive(frontLeft, "FrontEntrance_Plants", showFrontEntrancePlants);
                SetChildActive(frontLeft, "FrontEntrance_Shelves", showFrontEntranceShelves);
                SetChildActive(frontLeft, "FrontEntrance_Frames", showFrontEntranceFrames);
            }

            // 4. Back storage (entire prefab)
            Transform existingStorage = root.Find("Back_Storage");
            if (showBackStorage)
            {
                if (existingStorage == null && backStorage != null)
                {
                    Transform storageGroup = CreateGroup("Back_Storage", root);
                    SpawnPart(backStorage, storageGroup, Vector3.zero, "back_storage");
                }
                else if (existingStorage != null)
                {
                    existingStorage.gameObject.SetActive(true);
                }
            }
            else if (existingStorage != null)
            {
                DestroyManaged(existingStorage.gameObject);
            }
        }

        private static void SetChildActive(Transform parent, string childName, bool active)
        {
            if (parent == null) return;
            Transform child = parent.Find(childName);
            if (child != null)
            {
                child.gameObject.SetActive(active);
            }
        }

        private static void ApplyLeftPanelPlantVariant(GameObject leftPanelInstance, int slotIndex)
        {
            if (leftPanelInstance == null) return;
            Transform soffitPlants = leftPanelInstance.transform.Find("SoffitPlants");
            if (soffitPlants == null) return;

            // 4-panel non-repeating A/B pattern across the 5 soffit spots so adjacent panels never look identical
            int[] patterns = { 0b00000, 0b11111, 0b10110, 0b01001 };
            int mask = patterns[Mathf.Abs(slotIndex) % patterns.Length];

            for (int i = 0; i < soffitPlants.childCount; i++)
            {
                Transform child = soffitPlants.GetChild(i);
                string n = child.name;
                if (!n.StartsWith("Spot") || n.Length < 7) continue;

                int spotIdx = n[4] - '0';
                if (spotIdx < 0 || spotIdx > 4) continue;

                bool useB = ((mask >> spotIdx) & 1) == 1;
                bool isA = n.Contains("_A_");
                bool isB = n.Contains("_B_");
                if (isA) child.gameObject.SetActive(!useB);
                else if (isB) child.gameObject.SetActive(useB);
            }
        }

        private static void SetRightPanelFurnitureVisible(GameObject panelInstance, bool visible)
        {
            if (panelInstance == null) return;

            Transform[] children = panelInstance.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                Transform child = children[i];
                if (child == panelInstance.transform) continue;

                string lowerName = child.name.ToLowerInvariant();
                if (lowerName.Contains("chair") || lowerName.Contains("table"))
                {
                    child.gameObject.SetActive(visible);
                }
            }
        }

        private static Vector3[] ComputeCenterOffsets(List<GameObject> prefabs, Quaternion rotation)
        {
            var offsets = new Vector3[prefabs.Count];
            for (int i = 0; i < prefabs.Count; i++)
            {
                Bounds b = GetPrefabLocalBounds(prefabs[i]);
                offsets[i] = rotation * new Vector3(b.center.x, 0f, b.center.z);
            }
            return offsets;
        }

        private void PopulateTableZone(
            Transform parent,
            List<GameObject> validTables,
            Vector3[] centerOffsets,
            Vector2 cellSize,
            Quaternion tableRot,
            System.Random rng,
            int cols,
            int rows,
            float xMin,
            float xMax,
            float zMin,
            float zMax,
            int patternOffset,
            string zonePrefix)
        {
            if (cols <= 0 || rows <= 0 || xMax <= xMin || zMax <= zMin) return;

            float gapX = ((xMax - xMin) - cols * cellSize.x) / (cols + 1);
            float gapZ = ((zMax - zMin) - rows * cellSize.y) / (rows + 1);

            for (int c = 0; c < cols; c++)
            {
                float posX = xMin + gapX + cellSize.x * 0.5f + c * (cellSize.x + gapX);
                for (int r = 0; r < rows; r++)
                {
                    float posZ = zMin + gapZ + cellSize.y * 0.5f + r * (cellSize.y + gapZ);

                    int variantIndex = PickTableVariantIndex(validTables.Count, c + patternOffset, r, rng);
                    GameObject chosenPrefab = validTables[variantIndex];
                    Vector3 spawnPos = new Vector3(posX, 0f, posZ) - centerOffsets[variantIndex];

                    GameObject table = SpawnPart(chosenPrefab, parent, spawnPos, $"{zonePrefix}_{chosenPrefab.name}_{c:00}_{r:00}");
                    if (table != null)
                    {
                        table.transform.localRotation = tableRot;
                    }
                }
            }
        }

        private int PickTableVariantIndex(int variantCount, int col, int row, System.Random rng)
        {
            if (variantCount <= 1) return 0;

            switch (tableVariantMode)
            {
                case TableVariantMode.Checkerboard:
                    return (col + row) % variantCount;
                case TableVariantMode.AlternateByRow:
                    return row % variantCount;
                case TableVariantMode.AlternateByColumn:
                    return col % variantCount;
                case TableVariantMode.SeededRandom:
                    return rng.Next(0, variantCount);
                default:
                    return 0;
            }
        }

        public void RebuildCafeSignOnly()
        {
            Transform root = transform.Find(GeneratedRootName);
            if (root == null)
            {
                Rebuild();
                return;
            }

            Transform existing = root.Find("Cafe_Sign");
            if (existing != null)
            {
                DestroyManaged(existing.gameObject);
            }

            Transform existingFront = root.Find("FrontLeft_Cafe_Sign");
            if (existingFront != null)
            {
                DestroyManaged(existingFront.gameObject);
            }

            if ((showCafeSign || showFrontLeftSign) && (lightboardIconPrefab != null || lightboardLettersPrefab != null))
            {
                BuildCafeSign(root);
            }
        }

        private void BuildCafeSign(Transform root)
        {
            // 1. Interior left-wall sign (under booth soffit, facing -X)
            if (showCafeSign)
            {
                BuildSignInstance(
                    root,
                    groupName: "Cafe_Sign",
                    line1: cafeSignLine1,
                    line2: cafeSignLine2,
                    rawScale: cafeSignScale,
                    rawSpacing: cafeSignLetterSpacing,
                    centerPos: new Vector3(0.005f, 1.88f, 3.45f + ExtraLength * 0.5f),
                    iconWallOffset: new Vector3(0.015f, 0f, 0f),
                    textRotation: Quaternion.Euler(0f, -90f, 0f),
                    iconRotation: Quaternion.Euler(90f, 90f, 0f),
                    rightAxis: new Vector3(0f, 0f, -1f),
                    maxTotalWidth: 2.15f + ExtraLength * 0.65f,
                    baseScaleMultiplier: 1.0f);
            }

            // 2. Exterior front-left fascia logo (on front_left_corner_INSIDE upper green beam, facing +Z)
            if (showFrontLeftSign)
            {
                BuildSignInstance(
                    root,
                    groupName: "FrontLeft_Cafe_Sign",
                    line1: frontLeftSignLine1,
                    line2: frontLeftSignLine2,
                    rawScale: frontLeftSignScale,
                    rawSpacing: frontLeftSignLetterSpacing,
                    centerPos: new Vector3(-1.00f, 2.853f, 7.505f + ExtraLength),
                    iconWallOffset: new Vector3(0f, 0.047f, 0.015f),
                    textRotation: Quaternion.identity,
                    iconRotation: Quaternion.Euler(90f, 180f, 0f),
                    rightAxis: new Vector3(-1f, 0f, 0f),
                    maxTotalWidth: 2.65f,
                    baseScaleMultiplier: 1.05f,
                    customIconGap: 0.16f);
            }
        }

        private void BuildSignInstance(
            Transform root,
            string groupName,
            string line1,
            string line2,
            float rawScale,
            float rawSpacing,
            Vector3 centerPos,
            Vector3 iconWallOffset,
            Quaternion textRotation,
            Quaternion iconRotation,
            Vector3 rightAxis,
            float maxTotalWidth,
            float baseScaleMultiplier,
            float customIconGap = 0.16f)
        {
            Transform signGroup = CreateGroup(groupName, root);

            // Build char -> Mesh lookup from fraunces_letters.fbx
            var charMeshes = new Dictionary<char, Mesh>();
            Material fallbackMat = lightboardMaterial;
            if (lightboardLettersPrefab != null)
            {
                foreach (MeshFilter mf in lightboardLettersPrefab.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (mf.sharedMesh == null) continue;
                    if (TryMapLetterMeshName(mf.name, out char ch) && !charMeshes.ContainsKey(ch))
                    {
                        charMeshes[ch] = mf.sharedMesh;
                    }
                    if (fallbackMat == null)
                    {
                        var mr = mf.GetComponent<MeshRenderer>();
                        if (mr != null && mr.sharedMaterial != null) fallbackMat = mr.sharedMaterial;
                    }
                }
            }

            var lines = new List<string>();
            if (!string.IsNullOrWhiteSpace(line1)) lines.Add(line1.Trim());
            if (!string.IsNullOrWhiteSpace(line2)) lines.Add(line2.Trim());

            float scale = Mathf.Clamp(rawScale, 0.4f, 1.5f) * baseScaleMultiplier;
            float spacing = Mathf.Clamp(rawSpacing, 0.0f, 0.12f);
            float spaceWidth = 0.14f;
            float lineHeight = 0.40f;

            // Measure each line width (in unscaled letter space)
            var lineWidths = new List<float>();
            float maxTextWidth = 0f;
            foreach (string line in lines)
            {
                float w = MeasureLineWidth(line, charMeshes, spacing, spaceWidth);
                lineWidths.Add(w);
                if (w > maxTextWidth) maxTextWidth = w;
            }

            float iconWidth = lightboardIconPrefab != null ? 0.68f : 0f;
            float iconGap = (lightboardIconPrefab != null && maxTextWidth > 0f) ? customIconGap : 0f;
            float desiredTotalWidth = (maxTextWidth * scale) + (iconWidth * scale) + (iconGap * scale);

            // Auto-fit scale so long names never overflow the sign wall/fascia
            float effectiveScale = scale;
            if (desiredTotalWidth > maxTotalWidth && desiredTotalWidth > 0.01f)
            {
                effectiveScale *= maxTotalWidth / desiredTotalWidth;
            }

            float finalTextW = maxTextWidth * effectiveScale;
            float finalIconW = iconWidth * effectiveScale;
            float finalGap = iconGap * effectiveScale;
            float totalW = finalTextW + finalGap + finalIconW;

            Vector3 leftEdge = centerPos - rightAxis * (totalW * 0.5f);
            Vector3 textCenter = leftEdge + rightAxis * (finalTextW * 0.5f);
            Vector3 iconCenter = leftEdge + rightAxis * (finalTextW + finalGap + finalIconW * 0.5f);

            // 1. Spawn 3D extruded letters
            if (lines.Count > 0 && charMeshes.Count > 0)
            {
                Transform textRoot = CreateGroup("Sign_Text", signGroup);
                textRoot.localPosition = textCenter;
                textRoot.localRotation = textRotation;
                textRoot.localScale = Vector3.one * effectiveScale;

                float totalTextH = lines.Count == 1 ? 0.32f : (lineHeight + 0.32f);
                float topBaselineY = totalTextH * 0.5f - 0.32f;

                for (int li = 0; li < lines.Count; li++)
                {
                    string line = lines[li];
                    float lw = lineWidths[li];
                    float baselineY = topBaselineY - li * lineHeight;
                    float cursorX = lw * 0.5f;

                    for (int ci = 0; ci < line.Length; ci++)
                    {
                        char ch = line[ci];
                        if (ch == ' ')
                        {
                            cursorX -= spaceWidth + spacing;
                            continue;
                        }

                        if (!charMeshes.TryGetValue(ch, out Mesh mesh))
                        {
                            if (!charMeshes.TryGetValue(char.ToUpperInvariant(ch), out mesh))
                                continue;
                        }

                        float glyphW = Mathf.Max(0.04f, mesh.bounds.size.x);
                        var letterObj = new GameObject($"Char_{li}_{ci}_{ch}");
                        letterObj.transform.SetParent(textRoot, false);
                        letterObj.transform.localPosition = new Vector3(cursorX, baselineY, 0f);
                        letterObj.transform.localRotation = Quaternion.identity;
                        letterObj.transform.localScale = Vector3.one;

                        var mf = letterObj.AddComponent<MeshFilter>();
                        mf.sharedMesh = mesh;
                        var mr = letterObj.AddComponent<MeshRenderer>();
                        mr.sharedMaterial = fallbackMat;

                        cursorX -= glyphW + spacing;
                    }
                }
            }

            // 2. Spawn persistent Coffee Cup Icon right beside the text
            if (lightboardIconPrefab != null)
            {
                GameObject iconInst = SpawnPart(lightboardIconPrefab, signGroup, iconCenter + iconWallOffset, "coffee_icon_lightboard");
                if (iconInst != null)
                {
                    iconInst.transform.localRotation = iconRotation;
                    iconInst.transform.localScale = Vector3.one * effectiveScale;

                    var iconMf = iconInst.GetComponentInChildren<MeshFilter>(true);
                    if (iconMf != null && iconMf.sharedMesh != null)
                    {
                        Bounds mb = iconMf.sharedMesh.bounds;
                        float offsetY = mb.center.z * effectiveScale;
                        iconInst.transform.localPosition = iconCenter + iconWallOffset + new Vector3(0f, offsetY, 0f);
                    }

                    if (fallbackMat != null)
                    {
                        foreach (var mr in iconInst.GetComponentsInChildren<MeshRenderer>(true))
                        {
                            mr.sharedMaterial = fallbackMat;
                        }
                    }
                }
            }
        }

        private static float MeasureLineWidth(string line, Dictionary<char, Mesh> charMeshes, float spacing, float spaceWidth)
        {
            float w = 0f;
            int validChars = 0;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == ' ')
                {
                    w += spaceWidth;
                    validChars++;
                    continue;
                }
                if (!charMeshes.TryGetValue(ch, out Mesh mesh))
                {
                    if (!charMeshes.TryGetValue(char.ToUpperInvariant(ch), out mesh))
                        continue;
                }
                w += Mathf.Max(0.04f, mesh.bounds.size.x);
                validChars++;
            }
            if (validChars > 1) w += spacing * (validChars - 1);
            return w;
        }

        private static bool TryMapLetterMeshName(string meshName, out char ch)
        {
            ch = '\0';
            if (string.IsNullOrEmpty(meshName)) return false;
            if (meshName.StartsWith("Char_Upper_") && meshName.Length == 12) { ch = meshName[11]; return true; }
            if (meshName.StartsWith("Char_Lower_") && meshName.Length == 12) { ch = meshName[11]; return true; }
            if (meshName.StartsWith("Char_Digit_") && meshName.Length == 12) { ch = meshName[11]; return true; }
            switch (meshName)
            {
                case "Char_Amp": ch = '&'; return true;
                case "Char_Apos": ch = '\''; return true;
                case "Char_Dash": ch = '-'; return true;
                case "Char_Dot": ch = '.'; return true;
                case "Char_Excl": ch = '!'; return true;
                case "Char_Plus": ch = '+'; return true;
            }
            return false;
        }

        public void ApplyRoofLightsState()
        {
            Transform lightsGroup = transform.Find($"{GeneratedRootName}/Roof_Lights");
            if (lightsGroup == null) return;
            SetLightsEnabled(lightsGroup.gameObject, roofLightsOn);
        }

        public void ApplyOutsideLightsState()
        {
            Transform root = transform.Find(GeneratedRootName);
            if (root == null) return;

            var spots = new List<Transform>();
            CollectSpotlights(root.Find("Walls_Front"), spots);
            CollectSpotlights(root.Find("Walls_Right"), spots);
            CollectSpotlights(root.Find("Walls_Back"), spots);
            CollectSpotlights(root.Find("Walls_Left"), spots);

            Transform frontRightCornerInst = root.Find("Corners/front_right_corner_INSIDE");
            if (frontRightCornerInst != null)
            {
                CollectCornerSpotlights(frontRightCornerInst, spots, isFrontFace: true);
                CollectCornerSpotlights(frontRightCornerInst, spots, isFrontFace: false);
            }

            Transform fence = root.Find("Outside_Fence");
            if (fence != null)
            {
                CollectSpotlights(fence.Find("Back"), spots);
                CollectSpotlights(fence.Find("Front"), spots);
                CollectSpotlights(fence.Find("Right"), spots);
                CollectSpotlights(fence.Find("Left"), spots);
            }

            for (int i = 0; i < spots.Count; i++)
            {
                SetLightsEnabled(spots[i].gameObject, outsideLightsOn);
            }

            Transform fillLights = root.Find("Outside_FillLights");
            if (fillLights != null)
            {
                SetLightsEnabled(fillLights.gameObject, outsideLightsOn && showOutsideFillLights);
            }

            // Left exterior wall sconce lights (on left_MOD_INSIDE, left_middle_MOD_INSIDE, corners)
            SetNonAreaLightsEnabled(root.Find("Walls_Left"), outsideLightsOn);
            SetNonAreaLightsEnabled(root.Find("Corners/front_left_corner_INSIDE"), outsideLightsOn);
            SetNonAreaLightsEnabled(root.Find("Corners/back_left_corner_INSIDE"), outsideLightsOn);
        }

        private static void SetNonAreaLightsEnabled(Transform target, bool enabled)
        {
            if (target == null) return;
            Light[] lights = target.GetComponentsInChildren<Light>(true);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Rectangle) continue;
                lights[i].enabled = enabled;
            }
        }

        private static readonly Vector3[] OutsideFillLightPositions =
        {
            new Vector3(-4.16f, 5.13f, 11.70f),
            new Vector3( 1.14f, 5.13f, 11.70f),
            new Vector3(-10.15f, 5.13f, 11.70f),
            new Vector3(-15.67f, 5.13f, 11.70f),
            new Vector3(-15.67f, 5.13f,  6.29f),
            new Vector3(-15.67f, 5.13f, -0.12f),
            new Vector3( 6.10f, 5.13f,  6.10f),
            new Vector3( 6.10f, 5.13f, -0.13f),
            new Vector3( 6.31f, 5.13f, 11.70f),
        };

        private void BuildOutsideFillLights(Transform root)
        {
            Transform group = CreateGroup("Outside_FillLights", root);
            for (int i = 0; i < OutsideFillLightPositions.Length; i++)
            {
                var go = new GameObject($"Outside_FillLight_{i:00}");
                go.transform.SetParent(group, false);
                go.transform.localPosition = OutsideFillLightPositions[i];

                var light = go.AddComponent<Light>();
                light.type = LightType.Point;
                light.lightmapBakeType = LightmapBakeType.Realtime;
                light.color = Color.white;
                light.intensity = 5f;
                light.range = 20f;
                light.shadows = LightShadows.None;
                light.enabled = outsideLightsOn && showOutsideFillLights;
            }
        }

        private static void SetLightsEnabled(GameObject root, bool enabled)
        {
            if (root == null) return;
            Light[] lights = root.GetComponentsInChildren<Light>(true);
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].enabled = enabled;
            }
        }

        private bool IsRoofLightBlocked(int x, int z)
        {
            // Back-left corner obstacle (wall trellis / alcove / upper shelves)
            if ((x <= 3 && z <= 2) || (x <= 1 && z <= 3))
            {
                return true;
            }

            // Front-left corner obstacle (shifts with ExtraLength)
            if ((x <= 2 && z >= Length - 3) || (x <= 1 && z >= Length - 4))
            {
                return true;
            }

            return false;
        }

        private static void ApplyBackPanelFrameVariant(GameObject backPanelInstance, int panelIndex)
        {
            if (backPanelInstance == null) return;
            Transform framesRoot = backPanelInstance.transform.Find("WallFrames");
            if (framesRoot == null) return;

            // Panels 0 and 1 sit behind back_left_corner_INSIDE's menu boards & display fridge
            if (panelIndex < 2)
            {
                framesRoot.gameObject.SetActive(false);
                return;
            }

            framesRoot.gameObject.SetActive(true);
            int variantCount = framesRoot.childCount;
            if (variantCount <= 0) return;

            int activeVariant = (panelIndex - 2) % variantCount;
            for (int i = 0; i < variantCount; i++)
            {
                framesRoot.GetChild(i).gameObject.SetActive(i == activeVariant);
            }
        }

        private Transform CreateGroup(string groupName, Transform parent)
        {
            var go = new GameObject(groupName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        private GameObject SpawnPart(GameObject prefab, Transform parent, Vector3 localPosition, string instanceName)
        {
            if (prefab == null)
            {
                return null;
            }

            GameObject instance = null;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Object instantiated = PrefabUtility.InstantiatePrefab(prefab, parent);
                instance = instantiated as GameObject;
            }
#endif
            if (instance == null)
            {
                instance = Instantiate(prefab, parent);
            }

            instance.name = instanceName;
            instance.transform.localPosition = localPosition;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;
            return instance;
        }

        private void DestroyManaged(GameObject target)
        {
            if (target == null) return;

            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }
    }
}
