using UnityEditor;
using UnityEngine;

namespace ModularCafe.Editor
{
    [CustomEditor(typeof(ModularCafeBuilder))]
    public class ModularCafeBuilderEditor : UnityEditor.Editor
    {
        private SerializedProperty widthProp;
        private SerializedProperty lengthProp;
        private SerializedProperty generateFloorProp;
        private SerializedProperty generateRoofProp;
        private SerializedProperty generateRoofLightsProp;
        private SerializedProperty roofLightsOnProp;
        private SerializedProperty outsideLightsOnProp;
        private SerializedProperty showOutsideFillLightsProp;
        private SerializedProperty showCafeSignProp;
        private SerializedProperty cafeSignLine1Prop;
        private SerializedProperty cafeSignLine2Prop;
        private SerializedProperty cafeSignScaleProp;
        private SerializedProperty cafeSignLetterSpacingProp;
        private SerializedProperty showFrontLeftSignProp;
        private SerializedProperty frontLeftSignLine1Prop;
        private SerializedProperty frontLeftSignLine2Prop;
        private SerializedProperty frontLeftSignScaleProp;
        private SerializedProperty frontLeftSignLetterSpacingProp;
        private SerializedProperty generateOutsideFenceProp;
        private SerializedProperty showBackStorageProp;
        private SerializedProperty showFrontTableFoodsProp;
        private SerializedProperty showFrontTablePosItemsProp;
        private SerializedProperty showFrontTableDecorationsProp;
        private SerializedProperty showBackWallFramesProp;
        private SerializedProperty showBackWallShelvesProp;
        private SerializedProperty showBackWallShelfItemsProp;
        private SerializedProperty showFrontEntrancePlantsProp;
        private SerializedProperty showFrontEntranceShelvesProp;
        private SerializedProperty showFrontEntranceFramesProp;
        private SerializedProperty generateInsideTablesProp;
        private SerializedProperty generateOutsideTablesProp;
        private SerializedProperty frontDoorPositionProp;
        private SerializedProperty rightDoorPositionProp;
        private SerializedProperty extraOutsideWidthProp;
        private SerializedProperty extraOutsideLengthProp;
        private SerializedProperty insideTablePrefabsProp;
        private SerializedProperty outsideRightLineTablePrefabProp;
        private SerializedProperty outsideTablePrefabsProp;
        private SerializedProperty tableVariantModeProp;
        private SerializedProperty tableRandomSeedProp;
        private SerializedProperty tableSpacingXProp;
        private SerializedProperty tableSpacingZProp;
        private SerializedProperty outsideTableSpacingXProp;
        private SerializedProperty outsideTableSpacingZProp;
        private SerializedProperty rotateInsideTables90Prop;

        private SerializedProperty backLeftProp;
        private SerializedProperty backRightProp;
        private SerializedProperty frontLeftProp;
        private SerializedProperty frontRightProp;
        private SerializedProperty backPanelProp;
        private SerializedProperty frontPanelProp;
        private SerializedProperty frontDoorProp;
        private SerializedProperty leftPanelProp;
        private SerializedProperty leftMiddlePanelProp;
        private SerializedProperty rightPanelProp;
        private SerializedProperty rightDoorProp;
        private SerializedProperty floorPanelProp;
        private SerializedProperty roofPanelProp;
        private SerializedProperty roofLightPanelProp;
        private SerializedProperty roofLedLightPanelProp;

        private SerializedProperty outsideBackRightProp;
        private SerializedProperty outsideFrontRightProp;
        private SerializedProperty outsideBackPanelProp;
        private SerializedProperty outsideFrontPanelProp;
        private SerializedProperty outsideLeftPanelProp;
        private SerializedProperty outsideRightPanelProp;
        private SerializedProperty backStorageProp;
        private SerializedProperty lightboardLettersProp;
        private SerializedProperty lightboardIconProp;
        private SerializedProperty lightboardMaterialProp;

        private void OnEnable()
        {
            widthProp = serializedObject.FindProperty("width");
            lengthProp = serializedObject.FindProperty("length");
            generateFloorProp = serializedObject.FindProperty("generateFloor");
            generateRoofProp = serializedObject.FindProperty("generateRoof");
            generateRoofLightsProp = serializedObject.FindProperty("generateRoofLights");
            roofLightsOnProp = serializedObject.FindProperty("roofLightsOn");
            outsideLightsOnProp = serializedObject.FindProperty("outsideLightsOn");
            showOutsideFillLightsProp = serializedObject.FindProperty("showOutsideFillLights");
            showCafeSignProp = serializedObject.FindProperty("showCafeSign");
            cafeSignLine1Prop = serializedObject.FindProperty("cafeSignLine1");
            cafeSignLine2Prop = serializedObject.FindProperty("cafeSignLine2");
            cafeSignScaleProp = serializedObject.FindProperty("cafeSignScale");
            cafeSignLetterSpacingProp = serializedObject.FindProperty("cafeSignLetterSpacing");
            showFrontLeftSignProp = serializedObject.FindProperty("showFrontLeftSign");
            frontLeftSignLine1Prop = serializedObject.FindProperty("frontLeftSignLine1");
            frontLeftSignLine2Prop = serializedObject.FindProperty("frontLeftSignLine2");
            frontLeftSignScaleProp = serializedObject.FindProperty("frontLeftSignScale");
            frontLeftSignLetterSpacingProp = serializedObject.FindProperty("frontLeftSignLetterSpacing");
            generateOutsideFenceProp = serializedObject.FindProperty("generateOutsideFence");
            showBackStorageProp = serializedObject.FindProperty("showBackStorage");
            showFrontTableFoodsProp = serializedObject.FindProperty("showFrontTableFoods");
            showFrontTablePosItemsProp = serializedObject.FindProperty("showFrontTablePosItems");
            showFrontTableDecorationsProp = serializedObject.FindProperty("showFrontTableDecorations");
            showBackWallFramesProp = serializedObject.FindProperty("showBackWallFrames");
            showBackWallShelvesProp = serializedObject.FindProperty("showBackWallShelves");
            showBackWallShelfItemsProp = serializedObject.FindProperty("showBackWallShelfItems");
            showFrontEntrancePlantsProp = serializedObject.FindProperty("showFrontEntrancePlants");
            showFrontEntranceShelvesProp = serializedObject.FindProperty("showFrontEntranceShelves");
            showFrontEntranceFramesProp = serializedObject.FindProperty("showFrontEntranceFrames");
            generateInsideTablesProp = serializedObject.FindProperty("generateInsideTables");
            generateOutsideTablesProp = serializedObject.FindProperty("generateOutsideTables");
            frontDoorPositionProp = serializedObject.FindProperty("frontDoorPosition");
            rightDoorPositionProp = serializedObject.FindProperty("rightDoorPosition");
            extraOutsideWidthProp = serializedObject.FindProperty("extraOutsideWidth");
            extraOutsideLengthProp = serializedObject.FindProperty("extraOutsideLength");
            insideTablePrefabsProp = serializedObject.FindProperty("insideTablePrefabs");
            outsideRightLineTablePrefabProp = serializedObject.FindProperty("outsideRightLineTablePrefab");
            outsideTablePrefabsProp = serializedObject.FindProperty("outsideTablePrefabs");
            tableVariantModeProp = serializedObject.FindProperty("tableVariantMode");
            tableRandomSeedProp = serializedObject.FindProperty("tableRandomSeed");
            tableSpacingXProp = serializedObject.FindProperty("tableSpacingX");
            tableSpacingZProp = serializedObject.FindProperty("tableSpacingZ");
            outsideTableSpacingXProp = serializedObject.FindProperty("outsideTableSpacingX");
            outsideTableSpacingZProp = serializedObject.FindProperty("outsideTableSpacingZ");
            rotateInsideTables90Prop = serializedObject.FindProperty("rotateInsideTables90");

            backLeftProp = serializedObject.FindProperty("backLeftCorner");
            backRightProp = serializedObject.FindProperty("backRightCorner");
            frontLeftProp = serializedObject.FindProperty("frontLeftCorner");
            frontRightProp = serializedObject.FindProperty("frontRightCorner");
            backPanelProp = serializedObject.FindProperty("backPanel");
            frontPanelProp = serializedObject.FindProperty("frontPanel");
            frontDoorProp = serializedObject.FindProperty("frontDoor");
            leftPanelProp = serializedObject.FindProperty("leftPanel");
            leftMiddlePanelProp = serializedObject.FindProperty("leftMiddlePanel");
            rightPanelProp = serializedObject.FindProperty("rightPanel");
            rightDoorProp = serializedObject.FindProperty("rightDoor");
            floorPanelProp = serializedObject.FindProperty("floorPanel");
            roofPanelProp = serializedObject.FindProperty("roofPanel");
            roofLightPanelProp = serializedObject.FindProperty("roofLightPanel");
            roofLedLightPanelProp = serializedObject.FindProperty("roofLedLightPanel");

            outsideBackRightProp = serializedObject.FindProperty("outsideBackRightCorner");
            outsideFrontRightProp = serializedObject.FindProperty("outsideFrontRightCorner");
            outsideBackPanelProp = serializedObject.FindProperty("outsideBackPanel");
            outsideFrontPanelProp = serializedObject.FindProperty("outsideFrontPanel");
            outsideLeftPanelProp = serializedObject.FindProperty("outsideLeftPanel");
            outsideRightPanelProp = serializedObject.FindProperty("outsideRightPanel");
            backStorageProp = serializedObject.FindProperty("backStorage");
            lightboardLettersProp = serializedObject.FindProperty("lightboardLettersPrefab");
            lightboardIconProp = serializedObject.FindProperty("lightboardIconPrefab");
            lightboardMaterialProp = serializedObject.FindProperty("lightboardMaterial");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var builder = (ModularCafeBuilder)target;

            EditorGUILayout.LabelField("Modular Cafe Builder", EditorStyles.boldLabel);
            if (GUILayout.Button("Open Cafe Builder Window", GUILayout.Height(26)))
            {
                ModularCafeBuilderWindow.OpenWindow(builder);
            }
            EditorGUILayout.Space(6);

            // Dimensions with slider and quick +/- 1m step buttons
            EditorGUI.BeginChangeCheck();
            DrawDimensionRow("Width (m)", widthProp, ModularCafeBuilder.MinWidth, ModularCafeBuilder.MaxWidth);
            DrawDimensionRow("Length (m)", lengthProp, ModularCafeBuilder.MinLength, ModularCafeBuilder.MaxLength);
            int maxFrontDoorPos = ModularCafeBuilder.MinFrontPanels + Mathf.Max(0, widthProp.intValue - ModularCafeBuilder.MinWidth);
            DrawDimensionRow("Front Door Position", frontDoorPositionProp, 0, maxFrontDoorPos);
            int maxRightDoorPos = ModularCafeBuilder.MinRightPanels + Mathf.Max(0, lengthProp.intValue - ModularCafeBuilder.MinLength);
            DrawDimensionRow("Right Door Position", rightDoorPositionProp, 0, maxRightDoorPos);
            EditorGUILayout.PropertyField(generateFloorProp);
            EditorGUILayout.PropertyField(generateRoofProp);
            EditorGUILayout.PropertyField(showBackStorageProp, new GUIContent("Show Back Storage"));
            EditorGUILayout.PropertyField(showCafeSignProp, new GUIContent("Show Inside Cafe Sign"));
            if (showCafeSignProp.boolValue)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(cafeSignLine1Prop, new GUIContent("Inside Line 1"));
                EditorGUILayout.PropertyField(cafeSignLine2Prop, new GUIContent("Inside Line 2"));
                EditorGUILayout.PropertyField(cafeSignScaleProp, new GUIContent("Inside Scale"));
                EditorGUILayout.PropertyField(cafeSignLetterSpacingProp, new GUIContent("Inside Spacing"));
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.PropertyField(showFrontLeftSignProp, new GUIContent("Show Front-Left Logo"));
            if (showFrontLeftSignProp.boolValue)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(frontLeftSignLine1Prop, new GUIContent("Front-Left Line 1"));
                EditorGUILayout.PropertyField(frontLeftSignLine2Prop, new GUIContent("Front-Left Line 2"));
                EditorGUILayout.PropertyField(frontLeftSignScaleProp, new GUIContent("Front-Left Scale"));
                EditorGUILayout.PropertyField(frontLeftSignLetterSpacingProp, new GUIContent("Front-Left Spacing"));
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.PropertyField(generateOutsideFenceProp);
            if (generateOutsideFenceProp.boolValue)
            {
                EditorGUI.indentLevel++;
                DrawDimensionRow("Extra Outside Width (m)", extraOutsideWidthProp, 0, ModularCafeBuilder.MaxExtraOutsideWidth);
                DrawDimensionRow("Extra Outside Length (m)", extraOutsideLengthProp, 0, ModularCafeBuilder.MaxExtraOutsideLength);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.PropertyField(generateInsideTablesProp);
            if (generateInsideTablesProp.boolValue || (generateOutsideFenceProp.boolValue && generateOutsideTablesProp.boolValue))
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(tableVariantModeProp, new GUIContent("Table Variant Pattern"));
                if ((TableVariantMode)tableVariantModeProp.enumValueIndex == TableVariantMode.SeededRandom)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.PropertyField(tableRandomSeedProp, new GUIContent("Random Seed"));
                        if (GUILayout.Button("Shuffle", GUILayout.Width(64)))
                        {
                            tableRandomSeedProp.intValue = Random.Range(0, 99999);
                        }
                    }
                }
                if (generateInsideTablesProp.boolValue)
                {
                    EditorGUILayout.PropertyField(tableSpacingXProp, new GUIContent("Inside Aisle X (m)"));
                    EditorGUILayout.PropertyField(tableSpacingZProp, new GUIContent("Inside Aisle Z (m)"));
                    EditorGUILayout.PropertyField(rotateInsideTables90Prop, new GUIContent("Rotate Inside 90°"));
                }
                EditorGUI.indentLevel--;
            }

            if (generateOutsideFenceProp.boolValue)
            {
                EditorGUILayout.PropertyField(generateOutsideTablesProp);
                if (generateOutsideTablesProp.boolValue)
                {
                    EditorGUI.indentLevel++;
                    EditorGUILayout.PropertyField(outsideTableSpacingXProp, new GUIContent("Outside Aisle X (m)"));
                    EditorGUILayout.PropertyField(outsideTableSpacingZProp, new GUIContent("Outside Aisle Z (m)"));
                    EditorGUI.indentLevel--;
                }
            }
            bool layoutChanged = EditorGUI.EndChangeCheck();

            serializedObject.ApplyModifiedProperties();

            if (layoutChanged)
            {
                Undo.RegisterFullObjectHierarchyUndo(builder.gameObject, "Resize Modular Cafe");
                builder.Rebuild();
                EditorUtility.SetDirty(builder.gameObject);
            }

            // Lighting Control section
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Lighting Control", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            using (new EditorGUI.DisabledScope(!generateRoofProp.boolValue))
            {
                EditorGUILayout.PropertyField(generateRoofLightsProp, new GUIContent("Roof Lights"));
            }
            bool roofLightsChanged = EditorGUI.EndChangeCheck();
            if (roofLightsChanged)
            {
                serializedObject.ApplyModifiedProperties();
                Undo.RegisterFullObjectHierarchyUndo(builder.gameObject, "Toggle Roof Lights");
                builder.Rebuild();
                EditorUtility.SetDirty(builder.gameObject);
            }

            EditorGUI.BeginChangeCheck();
            using (new EditorGUI.DisabledScope(!generateRoofProp.boolValue || !generateRoofLightsProp.boolValue))
            {
                EditorGUILayout.PropertyField(roofLightsOnProp, new GUIContent("Inside Lights On"));
            }
            EditorGUILayout.PropertyField(outsideLightsOnProp, new GUIContent("Outside Lights On"));
            using (new EditorGUI.DisabledScope(!outsideLightsOnProp.boolValue))
            {
                EditorGUILayout.PropertyField(showOutsideFillLightsProp, new GUIContent("Outside Fill Lights"));
            }
            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                Undo.RegisterFullObjectHierarchyUndo(builder.gameObject, "Toggle Cafe Lighting");
                builder.ApplyRoofLightsState();
                builder.ApplyOutsideLightsState();
                EditorUtility.SetDirty(builder.gameObject);
            }

            // DEVELOPER ONLY - Remove before Asset Store release
            if (GUILayout.Button(GetDayNightButtonLabel(), GUILayout.Height(22)))
            {
                ToggleDayNight();
            }

            // Item Categories section (instant visibility toggles)
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Item Categories", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.LabelField("Front Table Items", EditorStyles.miniBoldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(showFrontTableFoodsProp, new GUIContent("Foods"));
            EditorGUILayout.PropertyField(showFrontTablePosItemsProp, new GUIContent("POS Items"));
            EditorGUILayout.PropertyField(showFrontTableDecorationsProp, new GUIContent("Decorations"));
            EditorGUI.indentLevel--;

            EditorGUILayout.LabelField("Back Wall", EditorStyles.miniBoldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(showBackWallFramesProp, new GUIContent("Frames"));
            EditorGUILayout.PropertyField(showBackWallShelvesProp, new GUIContent("Shelves"));
            using (new EditorGUI.DisabledScope(!showBackWallShelvesProp.boolValue))
            {
                EditorGUILayout.PropertyField(showBackWallShelfItemsProp, new GUIContent("Shelf Items"));
            }
            EditorGUI.indentLevel--;

            EditorGUILayout.LabelField("Front Entrance", EditorStyles.miniBoldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(showFrontEntrancePlantsProp, new GUIContent("Plants"));
            EditorGUILayout.PropertyField(showFrontEntranceShelvesProp, new GUIContent("Shelves"));
            EditorGUILayout.PropertyField(showFrontEntranceFramesProp, new GUIContent("Frames"));
            EditorGUI.indentLevel--;

            EditorGUILayout.LabelField("Back Storage", EditorStyles.miniBoldLabel);
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(showBackStorageProp, new GUIContent("Back Storage (Entire Prefab)"));
            EditorGUI.indentLevel--;

            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                Undo.RegisterFullObjectHierarchyUndo(builder.gameObject, "Toggle Cafe Item Category");
                builder.ApplyItemCategoryVisibility();
                EditorUtility.SetDirty(builder.gameObject);
            }

            EditorGUILayout.Space(6);
            string outsideSummary = builder.GenerateOutsideFence
                ? $"\nOutside Fence: Back ×{builder.OutsideBackPanelCount}, Front ×{builder.OutsideFrontPanelCount}, Left ×{builder.OutsideLeftPanelCount}, Right ×{builder.OutsideRightPanelCount}"
                : "\nOutside Fence: Off";

            string tablesSummary = builder.GenerateInsideTables
                ? $"\nInside Tables: {builder.InsideTableCount} | Outside Tables: {builder.OutsideTableCount}"
                : $"\nInside Tables: Off | Outside Tables: {builder.OutsideTableCount}";

            EditorGUILayout.HelpBox(
                $"Inside Footprint: {builder.Width}m × {builder.Length}m (+{builder.ExtraWidth}m W, +{builder.ExtraLength}m L)\n" +
                $"Inside Walls: Back ×{builder.BackPanelCount}, Front ×{builder.FrontPanelCount}, Left ×{builder.LeftPanelCount}, Right ×{builder.RightPanelCount}\n" +
                $"Tiles: Floor ×{builder.FloorTileCount}, Roof ×{builder.RoofTileCount}" +
                outsideSummary +
                tablesSummary,
                MessageType.Info);

            EditorGUILayout.Space(6);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Rebuild Cafe", GUILayout.Height(28)))
                {
                    Undo.RegisterFullObjectHierarchyUndo(builder.gameObject, "Rebuild Modular Cafe");
                    builder.Rebuild();
                    EditorUtility.SetDirty(builder.gameObject);
                }

                if (GUILayout.Button("Clear", GUILayout.Height(28), GUILayout.Width(80)))
                {
                    Undo.RegisterFullObjectHierarchyUndo(builder.gameObject, "Clear Modular Cafe");
                    builder.ClearGenerated();
                    EditorUtility.SetDirty(builder.gameObject);
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Auto-Assign Models"))
                {
                    AutoAssignModels(builder);
                    Undo.RegisterFullObjectHierarchyUndo(builder.gameObject, "Rebuild Modular Cafe");
                    builder.Rebuild();
                    EditorUtility.SetDirty(builder.gameObject);
                }

                if (GUILayout.Button("Save As Prefab..."))
                {
                    SaveAsPrefab(builder);
                }
            }

            EditorGUILayout.Space(8);
            serializedObject.Update();
            EditorGUILayout.PropertyField(backLeftProp);
            EditorGUILayout.PropertyField(backRightProp);
            EditorGUILayout.PropertyField(frontLeftProp);
            EditorGUILayout.PropertyField(frontRightProp);
            EditorGUILayout.Space(4);
            EditorGUILayout.PropertyField(backPanelProp);
            EditorGUILayout.PropertyField(frontPanelProp);
            EditorGUILayout.PropertyField(frontDoorProp);
            EditorGUILayout.PropertyField(leftPanelProp);
            EditorGUILayout.PropertyField(leftMiddlePanelProp);
            EditorGUILayout.PropertyField(rightPanelProp);
            EditorGUILayout.PropertyField(rightDoorProp);
            EditorGUILayout.PropertyField(floorPanelProp);
            EditorGUILayout.PropertyField(roofPanelProp);
            EditorGUILayout.PropertyField(roofLightPanelProp, new GUIContent("Roof Hanging Light"));
            EditorGUILayout.PropertyField(roofLedLightPanelProp, new GUIContent("Roof LED Light"));
            EditorGUILayout.Space(6);
            EditorGUILayout.PropertyField(outsideBackRightProp);
            EditorGUILayout.PropertyField(outsideFrontRightProp);
            EditorGUILayout.Space(4);
            EditorGUILayout.PropertyField(outsideBackPanelProp);
            EditorGUILayout.PropertyField(outsideFrontPanelProp);
            EditorGUILayout.PropertyField(outsideLeftPanelProp);
            EditorGUILayout.PropertyField(outsideRightPanelProp);
            EditorGUILayout.Space(4);
            EditorGUILayout.PropertyField(backStorageProp);
            EditorGUILayout.PropertyField(lightboardLettersProp, new GUIContent("Lightboard Letters"));
            EditorGUILayout.PropertyField(lightboardIconProp, new GUIContent("Lightboard Coffee Icon"));
            EditorGUILayout.PropertyField(lightboardMaterialProp, new GUIContent("Lightboard Material"));
            EditorGUILayout.Space(6);
            EditorGUILayout.PropertyField(insideTablePrefabsProp, new GUIContent("Inside Table Variants"), true);
            EditorGUILayout.PropertyField(outsideRightLineTablePrefabProp, new GUIContent("Outside Right-Line Table"));
            EditorGUILayout.PropertyField(outsideTablePrefabsProp, new GUIContent("Outside Table Variants"), true);
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawDimensionRow(string label, SerializedProperty prop, int minValue, int maxValue)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                prop.intValue = Mathf.Clamp(
                    EditorGUILayout.IntSlider(label, prop.intValue, minValue, maxValue),
                    minValue,
                    maxValue);

                using (new EditorGUI.DisabledScope(prop.intValue <= minValue))
                {
                    if (GUILayout.Button("-1m", GUILayout.Width(42)))
                    {
                        prop.intValue = Mathf.Max(minValue, prop.intValue - 1);
                    }
                }

                using (new EditorGUI.DisabledScope(prop.intValue >= maxValue))
                {
                    if (GUILayout.Button("+1m", GUILayout.Width(42)))
                    {
                        prop.intValue = Mathf.Min(maxValue, prop.intValue + 1);
                    }
                }
            }
        }

        internal static void AutoAssignModels(ModularCafeBuilder builder)
        {
            Undo.RecordObject(builder, "Auto-Assign Cafe Models");
            builder.SetParts(
                FindModel("back_left_corner_INSIDE"),
                FindModel("back_right_corner_INSIDE"),
                FindModel("front_left_corner_INSIDE"),
                FindModel("front_right_corner_INSIDE"),
                FindModel("back_MOD_INSIDE"),
                FindModel("front_MOD_INSIDE"),
                FindModel("left_MOD_INSIDE"),
                FindModel("right_MOD_INSIDE"),
                FindModel("floor_MOD_COMMON"),
                FindModel("roof_MOD_INSIDE")
            );
            builder.SetLeftMiddlePanel(FindModel("left_middle_MOD_INSIDE"));
            builder.SetFrontDoor(FindModel("front_door_INSIDE"));
            builder.SetRightDoor(FindModel("right_door_INSIDE"));
            builder.SetOutsideParts(
                FindModel("back_right_corner_OUTSIDE"),
                FindModel("front_right_corner_OUTSIDE"),
                FindModel("back_MOD_OUTSIDE"),
                FindModel("front_MOD_OUTSIDE"),
                FindModel("left_MOD_OUTSIDE"),
                FindModel("right_MOD_OUTSIDE")
            );
            builder.SetBackStorage(FindModel("back_storage"));
            builder.SetRoofLightPanel(FindModel("roof_hanginglight_MOD_INSIDE"));
            builder.SetRoofLedLightPanel(FindModel("roof_ledlight_MOD_INSIDE"));
            Material goldMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/ModularCafe/Materials/Mat_Lightboard_Gold.mat");
            builder.SetCafeSignAssets(FindModel("fraunces_letters"), FindModel("coffee_icon_lightboard"), goldMat);
            builder.SetInsideTablePrefabs(
                FindModel("2chair_square_table"),
                FindModel("3chair_round_table")
            );
            builder.SetOutsideRightLineTablePrefab(FindModel("2chair_round_table"));
            builder.SetOutsideTablePrefabs(
                FindModel("4chair_square_table"),
                FindModel("2chair_round_table"),
                FindModel("3chair_round_table"),
                FindModel("2chair_square_table")
            );
            EditorUtility.SetDirty(builder);
        }

        private static GameObject FindModel(string assetName)
        {
            // Prefer categorized prefabs under Assets/ModularCafe/Prefabs first
            string[] prefabGuids = AssetDatabase.FindAssets($"{assetName} t:Prefab", new[] { "Assets/ModularCafe/Prefabs" });
            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == assetName)
                {
                    return AssetDatabase.LoadAssetAtPath<GameObject>(path);
                }
            }

            string[] guids = AssetDatabase.FindAssets($"{assetName} t:Model");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == assetName)
                {
                    return AssetDatabase.LoadAssetAtPath<GameObject>(path);
                }
            }
            return null;
        }

        private static GameObject[] FindModelsInFolder(string folderPath)
        {
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                return new GameObject[0];
            }

            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { folderPath });
            var results = new System.Collections.Generic.List<GameObject>();
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go != null)
                {
                    results.Add(go);
                }
            }
            return results.ToArray();
        }

        internal static void SaveAsPrefab(ModularCafeBuilder builder)
        {
            string path = EditorUtility.SaveFilePanelInProject(
                "Save Modular Cafe Prefab",
                $"ModularCafe_{builder.Width}x{builder.Length}",
                "prefab",
                "Choose where to save the generated cafe prefab.");

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            Transform generated = builder.transform.Find("__GeneratedCafe");
            if (generated == null)
            {
                builder.Rebuild();
                generated = builder.transform.Find("__GeneratedCafe");
            }

            if (generated == null) return;

            GameObject copy = Instantiate(generated.gameObject);
            copy.name = System.IO.Path.GetFileNameWithoutExtension(path);
            PrefabUtility.SaveAsPrefabAsset(copy, path);
            DestroyImmediate(copy);
            AssetDatabase.Refresh();
            Debug.Log($"Saved Modular Cafe prefab to {path}");
        }

        // DEVELOPER ONLY - Remove before Asset Store release
        public static bool IsNightMode()
        {
            var sun = RenderSettings.sun;
            if (sun == null)
            {
                var dl = GameObject.Find("Directional Light");
                if (dl != null) sun = dl.GetComponent<Light>();
            }
            return sun != null && sun.intensity < 1.0f;
        }

        // DEVELOPER ONLY - Remove before Asset Store release
        public static string GetDayNightButtonLabel()
        {
            return IsNightMode()
                ? "Switch to Day  [DEVELOPER ONLY]"
                : "Switch to Night  [DEVELOPER ONLY]";
        }

        // DEVELOPER ONLY - Remove before Asset Store release
        public static void ToggleDayNight()
        {
            bool toDay = IsNightMode();

            var sun = RenderSettings.sun;
            if (sun == null)
            {
                var dl = GameObject.Find("Directional Light");
                if (dl != null) sun = dl.GetComponent<Light>();
            }

            if (sun != null)
            {
                Undo.RecordObject(sun, "Toggle Day/Night (Developer Only)");
                Undo.RecordObject(sun.transform, "Toggle Day/Night (Developer Only)");
                sun.transform.eulerAngles = toDay ? new Vector3(44f, 138f, 0f) : new Vector3(38f, 145f, 0f);
                ColorUtility.TryParseHtmlString(toDay ? "#FFF6E8" : "#8BA8D9", out Color lightCol);
                sun.color = lightCol;
                sun.intensity = toDay ? 2.5f : 0.14f;
                EditorUtility.SetDirty(sun);
            }

            var sky = RenderSettings.skybox;
            if (sky != null)
            {
                Undo.RecordObject(sky, "Toggle Skybox Day/Night (Developer Only)");
                ColorUtility.TryParseHtmlString(toDay ? "#73ADF2FF" : "#0A1426", out Color skyTint);
                ColorUtility.TryParseHtmlString(toDay ? "#B8BDBFFF" : "#0D1117", out Color gndCol);
                sky.SetColor("_SkyTint", skyTint);
                sky.SetColor("_GroundColor", gndCol);
                sky.SetFloat("_AtmosphereThickness", toDay ? 0.78f : 0.25f);
                sky.SetFloat("_Exposure", toDay ? 1.25f : 0.18f);
                sky.SetFloat("_SunDisk", toDay ? 2f : 0f);
                EditorUtility.SetDirty(sky);
            }

            ColorUtility.TryParseHtmlString(toDay ? "#C2DBF5" : "#162238", out Color ambSky);
            ColorUtility.TryParseHtmlString(toDay ? "#D6E6F2" : "#121A29", out Color ambEq);
            ColorUtility.TryParseHtmlString(toDay ? "#8C8E8C" : "#0B0E14", out Color ambGnd);
            ColorUtility.TryParseHtmlString(toDay ? "#D6E6F2" : "#0E1522", out Color fogCol);

            RenderSettings.ambientSkyColor = ambSky;
            RenderSettings.ambientEquatorColor = ambEq;
            RenderSettings.ambientGroundColor = ambGnd;
            RenderSettings.ambientIntensity = toDay ? 1.0f : 0.45f;
            RenderSettings.fogColor = fogCol;

            DynamicGI.UpdateEnvironment();
            SceneView.RepaintAll();
        }
    }
}
