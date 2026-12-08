using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace ModularCafe.Editor
{
    public class ModularCafeBuilderWindow : EditorWindow
    {
        private const string StyleSheetPath = "Assets/ModularCafe/Scripts/Editor/ModularCafeBuilderWindow.uss";

        private ModularCafeBuilder targetBuilder;
        private SerializedObject serializedBuilder;
        private bool isRefreshing;

        // UI references
        private ObjectField targetField;
        private Button devDayNightBtn;
        private VisualElement contentRoot;
        private VisualElement emptyStateRoot;
        private VisualElement blueprintView;

        private Label statFootprint;
        private Label statWalls;
        private Label statTables;
        private Label statTiles;

        private SliderInt widthSlider;
        private SliderInt lengthSlider;
        private SliderInt frontDoorSlider;
        private SliderInt rightDoorSlider;

        private Toggle floorToggle;
        private Toggle roofToggle;
        private Toggle roofLightsToggle;
        private Toggle roofLightsOnToggle;
        private Toggle outsideLightsOnToggle;
        private Toggle outsideFillLightsToggle;
        private Toggle backStorageToggle;
        private Toggle cafeSignToggle;
        private VisualElement cafeSignContainer;
        private TextField signLine1Field;
        private TextField signLine2Field;
        private Slider signScaleSlider;
        private Slider signSpacingSlider;

        private Toggle frontLeftSignToggle;
        private VisualElement frontLeftSignContainer;
        private TextField frontLeftLine1Field;
        private TextField frontLeftLine2Field;
        private Slider frontLeftScaleSlider;
        private Slider frontLeftSpacingSlider;
        private Toggle outsideFenceToggle;
        private VisualElement outsideSizeContainer;
        private SliderInt extraOutsideWidthSlider;
        private SliderInt extraOutsideLengthSlider;

        private Toggle insideTablesToggle;
        private Toggle outsideTablesToggle;
        private EnumField variantModeField;
        private VisualElement seedRow;
        private IntegerField seedField;
        private Slider insideAisleXSlider;
        private Slider insideAisleZSlider;
        private Toggle rotateInsideToggle;
        private VisualElement outsideTableOptions;
        private Slider outsideAisleXSlider;
        private Slider outsideAisleZSlider;

        // Item Categories toggles
        private Toggle catFrontTableFoodsToggle;
        private Toggle catFrontTablePosToggle;
        private Toggle catFrontTableDecorationsToggle;
        private Toggle catBackWallFramesToggle;
        private Toggle catBackWallShelvesToggle;
        private Toggle catBackWallShelfItemsToggle;
        private Toggle catFrontEntrancePlantsToggle;
        private Toggle catFrontEntranceShelvesToggle;
        private Toggle catFrontEntranceFramesToggle;
        private Toggle catBackStorageToggle;

        private Foldout modelsFoldout;
        private VisualElement modelsContainer;

        [MenuItem("Tools/Modular Cafe/Cafe Builder Window")]
        public static void OpenWindow()
        {
            OpenWindow(null);
        }

        public static void OpenWindow(ModularCafeBuilder builder)
        {
            var window = GetWindow<ModularCafeBuilderWindow>("Cafe Builder");
            window.minSize = new Vector2(360f, 520f);
            if (builder != null)
            {
                window.SetTarget(builder);
            }
            window.Show();
        }

        private void OnEnable()
        {
            Selection.selectionChanged += OnSelectionChanged;
            Undo.undoRedoPerformed += RefreshFromTarget;
        }

        private void OnDisable()
        {
            Selection.selectionChanged -= OnSelectionChanged;
            Undo.undoRedoPerformed -= RefreshFromTarget;
        }

        private void OnSelectionChanged()
        {
            if (Selection.activeGameObject != null)
            {
                var found = Selection.activeGameObject.GetComponentInParent<ModularCafeBuilder>();
                if (found != null && found != targetBuilder)
                {
                    SetTarget(found);
                }
            }
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            root.AddToClassList("mc-root");

            var uss = AssetDatabase.LoadAssetAtPath<StyleSheet>(StyleSheetPath);
            if (uss != null)
            {
                root.styleSheets.Add(uss);
            }

            // Header
            var header = new VisualElement();
            header.AddToClassList("mc-header");

            var titleRow = new VisualElement();
            titleRow.AddToClassList("mc-title-row");

            var titleBlock = new VisualElement();
            var titleLabel = new Label("MODULAR CAFE BUILDER");
            titleLabel.AddToClassList("mc-title");
            var subtitleLabel = new Label("Interactive 1m Modular Layout & Furniture Tool");
            subtitleLabel.AddToClassList("mc-subtitle");
            titleBlock.Add(titleLabel);
            titleBlock.Add(subtitleLabel);
            titleRow.Add(titleBlock);
            header.Add(titleRow);

            var targetRow = new VisualElement();
            targetRow.AddToClassList("mc-target-row");

            targetField = new ObjectField("Target")
            {
                objectType = typeof(ModularCafeBuilder),
                allowSceneObjects = true
            };
            targetField.AddToClassList("mc-target-field");
            targetField.labelElement.style.minWidth = 48;
            targetField.RegisterValueChangedCallback(evt =>
            {
                if (!isRefreshing)
                {
                    SetTarget(evt.newValue as ModularCafeBuilder);
                }
            });

            var newCafeBtn = new Button(CreateNewCafeInScene) { text = "+ New Cafe" };
            newCafeBtn.AddToClassList("mc-preset-btn");
            newCafeBtn.style.flexGrow = 0;
            newCafeBtn.style.width = 86;

            targetRow.Add(targetField);
            targetRow.Add(newCafeBtn);
            header.Add(targetRow);
            root.Add(header);

            // Empty State
            emptyStateRoot = new VisualElement();
            emptyStateRoot.AddToClassList("mc-empty-state");
            var emptyLabel = new Label("No ModularCafeBuilder selected or found in the active scene.\nCreate a new Modular Cafe or assign one above.");
            emptyLabel.AddToClassList("mc-empty-label");
            var createBigBtn = new Button(CreateNewCafeInScene) { text = "Create & Auto-Build New Cafe" };
            createBigBtn.AddToClassList("mc-btn-primary");
            createBigBtn.style.width = 220;
            emptyStateRoot.Add(emptyLabel);
            emptyStateRoot.Add(createBigBtn);
            root.Add(emptyStateRoot);

            // Main Content
            contentRoot = new VisualElement();
            contentRoot.style.flexGrow = 1;
            contentRoot.style.flexShrink = 1;
            contentRoot.style.flexBasis = 0;
            contentRoot.style.minHeight = 0;

            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.AddToClassList("mc-scroll");

            // 1. Blueprint Preview + Stats Card
            var previewCard = CreateCard("LIVE TOP-DOWN FLOORPLAN");
            blueprintView = new VisualElement();
            blueprintView.AddToClassList("mc-blueprint");
            blueprintView.generateVisualContent += DrawBlueprint;
            previewCard.Add(blueprintView);

            var statsRow = new VisualElement();
            statsRow.AddToClassList("mc-stats-row");
            statFootprint = CreateStatPill();
            statWalls = CreateStatPill();
            statTables = CreateStatPill();
            statTiles = CreateStatPill();
            statsRow.Add(statFootprint);
            statsRow.Add(statTables);
            statsRow.Add(statWalls);
            statsRow.Add(statTiles);
            previewCard.Add(statsRow);
            scroll.Add(previewCard);

            // 2. Quick Presets Card
            var presetsCard = CreateCard("QUICK PRESETS");
            var presetRow = new VisualElement();
            presetRow.AddToClassList("mc-preset-row");
            presetRow.Add(CreatePresetButton("Cozy (10×8)", 10, 8, 0, 0, 1, 0));
            presetRow.Add(CreatePresetButton("Medium (13×10)", 13, 10, 2, 1, 2, 1));
            presetRow.Add(CreatePresetButton("Large (16×12)", 16, 12, 4, 2, 4, 2));
            presetsCard.Add(presetRow);
            scroll.Add(presetsCard);

            // 3. Inside Dimensions & Doors Card
            var layoutCard = CreateCard("INSIDE DIMENSIONS & DOORS");
            widthSlider = AddIntSliderRow(layoutCard, "Width (m)", ModularCafeBuilder.MinWidth, ModularCafeBuilder.MaxWidth, val => ApplyIntProp("width", val));
            lengthSlider = AddIntSliderRow(layoutCard, "Length (m)", ModularCafeBuilder.MinLength, ModularCafeBuilder.MaxLength, val => ApplyIntProp("length", val));
            frontDoorSlider = AddIntSliderRow(layoutCard, "Front Door Pos", 0, ModularCafeBuilder.MinFrontPanels, val => ApplyIntProp("frontDoorPosition", val));
            rightDoorSlider = AddIntSliderRow(layoutCard, "Right Door Pos", 0, ModularCafeBuilder.MinRightPanels, val => ApplyIntProp("rightDoorPosition", val));
            scroll.Add(layoutCard);

            // 4. Structure & Outside Patio Card
            var structureCard = CreateCard("STRUCTURE & OUTSIDE PATIO");
            var toggleGrid = new VisualElement();
            toggleGrid.AddToClassList("mc-toggle-grid");
            floorToggle = AddToggle(toggleGrid, "Floor", val => ApplyBoolProp("generateFloor", val));
            roofToggle = AddToggle(toggleGrid, "Roof", val => ApplyBoolProp("generateRoof", val));
            backStorageToggle = AddToggle(toggleGrid, "Back Storage", val => ApplyBoolProp("showBackStorage", val));
            outsideFenceToggle = AddToggle(toggleGrid, "Outside Fence", val => ApplyBoolProp("generateOutsideFence", val));
            structureCard.Add(toggleGrid);

            outsideSizeContainer = new VisualElement();
            extraOutsideWidthSlider = AddIntSliderRow(outsideSizeContainer, "Extra Patio W (m)", 0, ModularCafeBuilder.MaxExtraOutsideWidth, val => ApplyIntProp("extraOutsideWidth", val));
            extraOutsideLengthSlider = AddIntSliderRow(outsideSizeContainer, "Extra Patio L (m)", 0, ModularCafeBuilder.MaxExtraOutsideLength, val => ApplyIntProp("extraOutsideLength", val));
            structureCard.Add(outsideSizeContainer);
            scroll.Add(structureCard);

            // 4a. Lighting Control Card
            var lightingCard = CreateCard("LIGHTING CONTROL");
            var lightToggleGrid = new VisualElement();
            lightToggleGrid.AddToClassList("mc-toggle-grid");
            roofLightsToggle = AddToggle(lightToggleGrid, "Roof Lights", val => ApplyBoolProp("generateRoofLights", val));
            roofLightsOnToggle = AddToggle(lightToggleGrid, "Inside Lights On", val =>
            {
                if (isRefreshing || targetBuilder == null) return;
                Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, "Toggle Cafe Lights");
                serializedBuilder.Update();
                serializedBuilder.FindProperty("roofLightsOn").boolValue = val;
                serializedBuilder.ApplyModifiedProperties();
                targetBuilder.ApplyRoofLightsState();
                EditorUtility.SetDirty(targetBuilder.gameObject);
            });
            outsideLightsOnToggle = AddToggle(lightToggleGrid, "Outside Lights", val =>
            {
                if (isRefreshing || targetBuilder == null) return;
                Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, "Toggle Outside Lights");
                serializedBuilder.Update();
                serializedBuilder.FindProperty("outsideLightsOn").boolValue = val;
                serializedBuilder.ApplyModifiedProperties();
                targetBuilder.ApplyOutsideLightsState();
                EditorUtility.SetDirty(targetBuilder.gameObject);
                RefreshFromTarget();
            });
            outsideFillLightsToggle = AddToggle(lightToggleGrid, "Outside Fill Lights", val =>
            {
                if (isRefreshing || targetBuilder == null) return;
                Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, "Toggle Outside Fill Lights");
                serializedBuilder.Update();
                serializedBuilder.FindProperty("showOutsideFillLights").boolValue = val;
                serializedBuilder.ApplyModifiedProperties();
                targetBuilder.ApplyOutsideLightsState();
                EditorUtility.SetDirty(targetBuilder.gameObject);
            });
            lightingCard.Add(lightToggleGrid);

            // DEVELOPER ONLY - Remove before Asset Store release
            devDayNightBtn = new Button(() =>
            {
                ModularCafeBuilderEditor.ToggleDayNight();
                UpdateDayNightButtonText();
            });
            devDayNightBtn.style.marginTop = 6;
            devDayNightBtn.style.height = 24;
            devDayNightBtn.style.backgroundColor = new Color(0.45f, 0.30f, 0.10f, 1f);
            devDayNightBtn.style.color = new Color(1f, 0.92f, 0.72f, 1f);
            devDayNightBtn.style.borderTopLeftRadius = 4;
            devDayNightBtn.style.borderTopRightRadius = 4;
            devDayNightBtn.style.borderBottomLeftRadius = 4;
            devDayNightBtn.style.borderBottomRightRadius = 4;
            devDayNightBtn.tooltip = "DEVELOPER ONLY: Quick Day/Night lighting toggle for testing. Remove before release.";
            UpdateDayNightButtonText();
            lightingCard.Add(devDayNightBtn);
            scroll.Add(lightingCard);

            // 4b. Inside Cafe Sign (3D Lightboard) Card
            CreateSignPanel(
                scroll,
                "INSIDE CAFE SIGN (3D LIGHTBOARD)",
                "Show Inside Cafe Sign",
                "showCafeSign", "cafeSignLine1", "cafeSignLine2", "cafeSignScale", "cafeSignLetterSpacing",
                out cafeSignToggle, out cafeSignContainer, out signLine1Field, out signLine2Field, out signScaleSlider, out signSpacingSlider);

            // 4c. Front-Left Exterior Logo Card
            CreateSignPanel(
                scroll,
                "FRONT-LEFT EXTERIOR LOGO",
                "Show Front-Left Exterior Logo",
                "showFrontLeftSign", "frontLeftSignLine1", "frontLeftSignLine2", "frontLeftSignScale", "frontLeftSignLetterSpacing",
                out frontLeftSignToggle, out frontLeftSignContainer, out frontLeftLine1Field, out frontLeftLine2Field, out frontLeftScaleSlider, out frontLeftSpacingSlider);

            // 5. Furniture & Tables Card
            var furnitureCard = CreateCard("RESPONSIVE FURNITURE");
            var tableToggles = new VisualElement();
            tableToggles.AddToClassList("mc-toggle-grid");
            insideTablesToggle = AddToggle(tableToggles, "Inside Tables", val => ApplyBoolProp("generateInsideTables", val));
            outsideTablesToggle = AddToggle(tableToggles, "Outside Tables", val => ApplyBoolProp("generateOutsideTables", val));
            furnitureCard.Add(tableToggles);

            variantModeField = new EnumField("Variant Pattern", TableVariantMode.Checkerboard);
            variantModeField.style.marginBottom = 5;
            variantModeField.RegisterValueChangedCallback(evt =>
            {
                if (isRefreshing || targetBuilder == null) return;
                ApplyEnumProp("tableVariantMode", (int)(TableVariantMode)evt.newValue);
            });
            furnitureCard.Add(variantModeField);

            seedRow = new VisualElement();
            seedRow.AddToClassList("mc-row");
            seedField = new IntegerField("Random Seed");
            seedField.AddToClassList("mc-flex-grow");
            seedField.RegisterValueChangedCallback(evt =>
            {
                if (isRefreshing || targetBuilder == null) return;
                ApplyIntProp("tableRandomSeed", evt.newValue);
            });
            var shuffleBtn = new Button(() =>
            {
                if (targetBuilder == null) return;
                ApplyIntProp("tableRandomSeed", Random.Range(0, 99999));
            }) { text = "Shuffle" };
            shuffleBtn.AddToClassList("mc-preset-btn");
            shuffleBtn.style.flexGrow = 0;
            shuffleBtn.style.width = 64;
            seedRow.Add(seedField);
            seedRow.Add(shuffleBtn);
            furnitureCard.Add(seedRow);

            insideAisleXSlider = AddFloatSlider(furnitureCard, "Inside Aisle X (m)", 0.2f, 2.5f, val => ApplyFloatProp("tableSpacingX", val));
            insideAisleZSlider = AddFloatSlider(furnitureCard, "Inside Aisle Z (m)", 0.4f, 2.5f, val => ApplyFloatProp("tableSpacingZ", val));
            rotateInsideToggle = new Toggle("Rotate Inside Tables 90°");
            rotateInsideToggle.style.marginBottom = 6;
            rotateInsideToggle.RegisterValueChangedCallback(evt =>
            {
                if (isRefreshing || targetBuilder == null) return;
                ApplyBoolProp("rotateInsideTables90", evt.newValue);
            });
            furnitureCard.Add(rotateInsideToggle);

            outsideTableOptions = new VisualElement();
            outsideAisleXSlider = AddFloatSlider(outsideTableOptions, "Outside Aisle X (m)", 0.3f, 3.0f, val => ApplyFloatProp("outsideTableSpacingX", val));
            outsideAisleZSlider = AddFloatSlider(outsideTableOptions, "Outside Aisle Z (m)", 0.3f, 3.0f, val => ApplyFloatProp("outsideTableSpacingZ", val));
            furnitureCard.Add(outsideTableOptions);
            scroll.Add(furnitureCard);

            // 5b. Item Categories Card (add/remove props category-wise)
            var categoriesCard = CreateCard("ITEM CATEGORIES");

            AddCategorySubheader(categoriesCard, "Front Table Items");
            var frontTableGrid = new VisualElement();
            frontTableGrid.AddToClassList("mc-toggle-grid");
            catFrontTableFoodsToggle = AddToggle(frontTableGrid, "Foods", val => ApplyCategoryBoolProp("showFrontTableFoods", val));
            catFrontTablePosToggle = AddToggle(frontTableGrid, "POS Items", val => ApplyCategoryBoolProp("showFrontTablePosItems", val));
            catFrontTableDecorationsToggle = AddToggle(frontTableGrid, "Decorations", val => ApplyCategoryBoolProp("showFrontTableDecorations", val));
            categoriesCard.Add(frontTableGrid);

            AddCategorySubheader(categoriesCard, "Back Wall");
            var backWallGrid = new VisualElement();
            backWallGrid.AddToClassList("mc-toggle-grid");
            catBackWallFramesToggle = AddToggle(backWallGrid, "Frames", val => ApplyCategoryBoolProp("showBackWallFrames", val));
            catBackWallShelvesToggle = AddToggle(backWallGrid, "Shelves", val => ApplyCategoryBoolProp("showBackWallShelves", val));
            catBackWallShelfItemsToggle = AddToggle(backWallGrid, "Shelf Items", val => ApplyCategoryBoolProp("showBackWallShelfItems", val));
            categoriesCard.Add(backWallGrid);

            AddCategorySubheader(categoriesCard, "Front Entrance");
            var frontEntranceGrid = new VisualElement();
            frontEntranceGrid.AddToClassList("mc-toggle-grid");
            catFrontEntrancePlantsToggle = AddToggle(frontEntranceGrid, "Plants", val => ApplyCategoryBoolProp("showFrontEntrancePlants", val));
            catFrontEntranceShelvesToggle = AddToggle(frontEntranceGrid, "Shelves", val => ApplyCategoryBoolProp("showFrontEntranceShelves", val));
            catFrontEntranceFramesToggle = AddToggle(frontEntranceGrid, "Frames", val => ApplyCategoryBoolProp("showFrontEntranceFrames", val));
            categoriesCard.Add(frontEntranceGrid);

            AddCategorySubheader(categoriesCard, "Back Storage");
            var backStorageGrid = new VisualElement();
            backStorageGrid.AddToClassList("mc-toggle-grid");
            catBackStorageToggle = AddToggle(backStorageGrid, "Back Storage", val => ApplyCategoryBoolProp("showBackStorage", val));
            categoriesCard.Add(backStorageGrid);

            scroll.Add(categoriesCard);

            // 6. Model Assignments Foldout (clean & tucked away)
            var modelsCard = CreateCard("MODEL ASSIGNMENTS");
            modelsFoldout = new Foldout { text = "Show Modular Prefabs & Table Variants", value = false };
            modelsContainer = new VisualElement();
            modelsFoldout.Add(modelsContainer);
            modelsCard.Add(modelsFoldout);
            scroll.Add(modelsCard);

            contentRoot.Add(scroll);

            // Sticky Footer Actions
            var footer = new VisualElement();
            footer.AddToClassList("mc-footer");

            var autoAssignBtn = new Button(() =>
            {
                if (targetBuilder == null) return;
                ModularCafeBuilderEditor.AutoAssignModels(targetBuilder);
                RebuildTarget("Auto-Assign & Rebuild Modular Cafe");
            }) { text = "Auto-Assign" };
            autoAssignBtn.AddToClassList("mc-btn-secondary");

            var rebuildBtn = new Button(() =>
            {
                if (targetBuilder == null) return;
                RebuildTarget("Rebuild Modular Cafe");
            }) { text = "Rebuild Cafe" };
            rebuildBtn.AddToClassList("mc-btn-primary");

            var savePrefabBtn = new Button(() =>
            {
                if (targetBuilder == null) return;
                ModularCafeBuilderEditor.SaveAsPrefab(targetBuilder);
            }) { text = "Save Prefab" };
            savePrefabBtn.AddToClassList("mc-btn-secondary");

            var clearBtn = new Button(() =>
            {
                if (targetBuilder == null) return;
                Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, "Clear Modular Cafe");
                targetBuilder.ClearGenerated();
                EditorUtility.SetDirty(targetBuilder.gameObject);
            }) { text = "Clear" };
            clearBtn.AddToClassList("mc-btn-danger");

            footer.Add(autoAssignBtn);
            footer.Add(rebuildBtn);
            footer.Add(savePrefabBtn);
            footer.Add(clearBtn);
            contentRoot.Add(footer);

            root.Add(contentRoot);

            // Auto-locate target
            if (targetBuilder == null)
            {
                ModularCafeBuilder found = null;
                if (Selection.activeGameObject != null)
                {
                    found = Selection.activeGameObject.GetComponentInParent<ModularCafeBuilder>();
                }
                if (found == null)
                {
                    found = FindAnyObjectByType<ModularCafeBuilder>();
                }
                SetTarget(found);
            }
            else
            {
                SetTarget(targetBuilder);
            }
        }

        private void SetTarget(ModularCafeBuilder builder)
        {
            targetBuilder = builder;
            serializedBuilder = builder != null ? new SerializedObject(builder) : null;
            BindModelFields();
            RefreshFromTarget();
        }

        private void BindModelFields()
        {
            if (modelsContainer == null) return;
            modelsContainer.Clear();
            if (serializedBuilder == null) return;

            string[] propNames =
            {
                "backLeftCorner", "backRightCorner", "frontLeftCorner", "frontRightCorner",
                "backPanel", "frontPanel", "frontDoor", "leftPanel", "leftMiddlePanel", "rightPanel", "rightDoor",
                "floorPanel", "roofPanel", "roofLightPanel", "roofLedLightPanel",
                "outsideBackRightCorner", "outsideFrontRightCorner",
                "outsideBackPanel", "outsideFrontPanel", "outsideLeftPanel", "outsideRightPanel",
                "backStorage", "lightboardLettersPrefab", "lightboardIconPrefab", "lightboardMaterial",
                "insideTablePrefabs", "outsideRightLineTablePrefab", "outsideTablePrefabs"
            };

            foreach (string propName in propNames)
            {
                SerializedProperty prop = serializedBuilder.FindProperty(propName);
                if (prop != null)
                {
                    var field = new PropertyField(prop);
                    field.Bind(serializedBuilder);
                    modelsContainer.Add(field);
                }
            }
        }

        private void RefreshFromTarget()
        {
            if (contentRoot == null || emptyStateRoot == null) return;

            isRefreshing = true;
            try
            {
                bool hasTarget = targetBuilder != null;
                targetField?.SetValueWithoutNotify(targetBuilder);
                contentRoot.style.display = hasTarget ? DisplayStyle.Flex : DisplayStyle.None;
                emptyStateRoot.style.display = hasTarget ? DisplayStyle.None : DisplayStyle.Flex;

                if (!hasTarget) return;

                serializedBuilder ??= new SerializedObject(targetBuilder);
                serializedBuilder.Update();

                widthSlider.SetValueWithoutNotify(targetBuilder.Width);
                lengthSlider.SetValueWithoutNotify(targetBuilder.Length);

                frontDoorSlider.highValue = targetBuilder.FrontPanelCount;
                frontDoorSlider.SetValueWithoutNotify(targetBuilder.FrontDoorPosition);

                rightDoorSlider.highValue = targetBuilder.RightPanelCount;
                rightDoorSlider.SetValueWithoutNotify(targetBuilder.RightDoorPosition);

                floorToggle.SetValueWithoutNotify(targetBuilder.GenerateFloor);
                roofToggle.SetValueWithoutNotify(targetBuilder.GenerateRoof);
                roofLightsToggle.SetValueWithoutNotify(targetBuilder.GenerateRoofLights);
                roofLightsToggle.SetEnabled(targetBuilder.GenerateRoof);
                roofLightsOnToggle.SetValueWithoutNotify(targetBuilder.RoofLightsOn);
                roofLightsOnToggle.SetEnabled(targetBuilder.GenerateRoof && targetBuilder.GenerateRoofLights);
                outsideLightsOnToggle.SetValueWithoutNotify(targetBuilder.OutsideLightsOn);
                outsideFillLightsToggle.SetValueWithoutNotify(targetBuilder.ShowOutsideFillLights);
                outsideFillLightsToggle.SetEnabled(targetBuilder.OutsideLightsOn);
                backStorageToggle.SetValueWithoutNotify(targetBuilder.ShowBackStorage);
                cafeSignToggle.SetValueWithoutNotify(targetBuilder.ShowCafeSign);
                cafeSignContainer.style.display = targetBuilder.ShowCafeSign ? DisplayStyle.Flex : DisplayStyle.None;
                signLine1Field.SetValueWithoutNotify(targetBuilder.CafeSignLine1 ?? "");
                signLine2Field.SetValueWithoutNotify(targetBuilder.CafeSignLine2 ?? "");
                signScaleSlider.SetValueWithoutNotify(targetBuilder.CafeSignScale);
                signSpacingSlider.SetValueWithoutNotify(targetBuilder.CafeSignLetterSpacing);

                frontLeftSignToggle.SetValueWithoutNotify(targetBuilder.ShowFrontLeftSign);
                frontLeftSignContainer.style.display = targetBuilder.ShowFrontLeftSign ? DisplayStyle.Flex : DisplayStyle.None;
                frontLeftLine1Field.SetValueWithoutNotify(targetBuilder.FrontLeftSignLine1 ?? "");
                frontLeftLine2Field.SetValueWithoutNotify(targetBuilder.FrontLeftSignLine2 ?? "");
                frontLeftScaleSlider.SetValueWithoutNotify(targetBuilder.FrontLeftSignScale);
                frontLeftSpacingSlider.SetValueWithoutNotify(targetBuilder.FrontLeftSignLetterSpacing);
                outsideFenceToggle.SetValueWithoutNotify(targetBuilder.GenerateOutsideFence);

                outsideSizeContainer.style.display = targetBuilder.GenerateOutsideFence ? DisplayStyle.Flex : DisplayStyle.None;
                extraOutsideWidthSlider.SetValueWithoutNotify(targetBuilder.ExtraOutsideWidth);
                extraOutsideLengthSlider.SetValueWithoutNotify(targetBuilder.ExtraOutsideLength);

                insideTablesToggle.SetValueWithoutNotify(targetBuilder.GenerateInsideTables);
                outsideTablesToggle.SetValueWithoutNotify(targetBuilder.GenerateOutsideTables);
                outsideTablesToggle.SetEnabled(targetBuilder.GenerateOutsideFence);

                variantModeField.SetValueWithoutNotify(targetBuilder.VariantMode);
                seedRow.style.display = targetBuilder.VariantMode == TableVariantMode.SeededRandom ? DisplayStyle.Flex : DisplayStyle.None;
                seedField.SetValueWithoutNotify(targetBuilder.TableRandomSeed);

                insideAisleXSlider.SetValueWithoutNotify(serializedBuilder.FindProperty("tableSpacingX").floatValue);
                insideAisleZSlider.SetValueWithoutNotify(serializedBuilder.FindProperty("tableSpacingZ").floatValue);
                rotateInsideToggle.SetValueWithoutNotify(serializedBuilder.FindProperty("rotateInsideTables90").boolValue);

                bool showOutTables = targetBuilder.GenerateOutsideFence && targetBuilder.GenerateOutsideTables;
                outsideTableOptions.style.display = showOutTables ? DisplayStyle.Flex : DisplayStyle.None;
                outsideAisleXSlider.SetValueWithoutNotify(serializedBuilder.FindProperty("outsideTableSpacingX").floatValue);
                outsideAisleZSlider.SetValueWithoutNotify(serializedBuilder.FindProperty("outsideTableSpacingZ").floatValue);

                // Item Categories
                catFrontTableFoodsToggle.SetValueWithoutNotify(targetBuilder.ShowFrontTableFoods);
                catFrontTablePosToggle.SetValueWithoutNotify(targetBuilder.ShowFrontTablePosItems);
                catFrontTableDecorationsToggle.SetValueWithoutNotify(targetBuilder.ShowFrontTableDecorations);
                catBackWallFramesToggle.SetValueWithoutNotify(targetBuilder.ShowBackWallFrames);
                catBackWallShelvesToggle.SetValueWithoutNotify(targetBuilder.ShowBackWallShelves);
                catBackWallShelfItemsToggle.SetValueWithoutNotify(targetBuilder.ShowBackWallShelfItems);
                catBackWallShelfItemsToggle.SetEnabled(targetBuilder.ShowBackWallShelves);
                catFrontEntrancePlantsToggle.SetValueWithoutNotify(targetBuilder.ShowFrontEntrancePlants);
                catFrontEntranceShelvesToggle.SetValueWithoutNotify(targetBuilder.ShowFrontEntranceShelves);
                catFrontEntranceFramesToggle.SetValueWithoutNotify(targetBuilder.ShowFrontEntranceFrames);
                catBackStorageToggle.SetValueWithoutNotify(targetBuilder.ShowBackStorage);

                // Stats pills
                UpdateDayNightButtonText();
                statFootprint.text = $"Inside: {targetBuilder.Width}m × {targetBuilder.Length}m";
                statTables.text = $"Tables: {targetBuilder.InsideTableCount} In / {targetBuilder.OutsideTableCount} Out";
                statWalls.text = $"Panels: B{targetBuilder.BackPanelCount} F{targetBuilder.FrontPanelCount} L{targetBuilder.LeftPanelCount} R{targetBuilder.RightPanelCount}";
                statTiles.text = $"Tiles: Floor {targetBuilder.FloorTileCount} / Roof {targetBuilder.RoofTileCount}";

                blueprintView.MarkDirtyRepaint();
            }
            finally
            {
                isRefreshing = false;
            }
        }

        private void DrawBlueprint(MeshGenerationContext ctx)
        {
            if (targetBuilder == null) return;

            var painter = ctx.painter2D;
            Rect rect = blueprintView.contentRect;
            if (rect.width <= 4f || rect.height <= 4f) return;

            float totalW = targetBuilder.GenerateOutsideFence
                ? targetBuilder.Width + targetBuilder.OutsideBackPanelCount + 1f
                : targetBuilder.Width;
            float totalL = targetBuilder.GenerateOutsideFence
                ? targetBuilder.Length + targetBuilder.OutsideLeftPanelCount
                : targetBuilder.Length;

            float pad = 16f;
            float scale = Mathf.Min((rect.width - pad * 2f) / totalW, (rect.height - pad * 2f) / totalL);

            float drawW = totalW * scale;
            float drawL = totalL * scale;
            float originX = (rect.width - drawW) * 0.5f + drawW; // X=0 is on the right side in top-down (-X goes left)
            float originY = (rect.height - drawL) * 0.5f + drawL; // Z=0 is at the bottom (+Z goes up)

            // Helper: world (x, z) -> canvas (cx, cy)
            Vector2 ToCanvas(float wx, float wz)
            {
                return new Vector2(originX + (wx - 0.5f) * scale, originY - (wz + 0.5f) * scale);
            }

            // 1. Outside courtyard rectangle
            if (targetBuilder.GenerateOutsideFence)
            {
                float outMaxX = 0.5f;
                float outMinX = -(totalW - 0.5f);
                float outMinZ = -0.5f;
                float outMaxZ = totalL - 0.5f;

                Vector2 tl = ToCanvas(outMinX, outMaxZ);
                Vector2 br = ToCanvas(outMaxX, outMinZ);

                painter.fillColor = new Color(0.18f, 0.24f, 0.18f, 1f);
                painter.BeginPath();
                painter.MoveTo(tl);
                painter.LineTo(new Vector2(br.x, tl.y));
                painter.LineTo(br);
                painter.LineTo(new Vector2(tl.x, br.y));
                painter.ClosePath();
                painter.Fill();

                painter.strokeColor = new Color(0.42f, 0.62f, 0.35f, 1f);
                painter.lineWidth = 2f;
                painter.Stroke();
            }

            // 2. Inside cafe footprint
            float inMinX = -(targetBuilder.Width - 0.5f);
            float inMaxX = 0.5f;
            float inMinZ = -0.5f;
            float inMaxZ = targetBuilder.Length - 0.5f;

            Vector2 inTL = ToCanvas(inMinX, inMaxZ);
            Vector2 inBR = ToCanvas(inMaxX, inMinZ);

            painter.fillColor = new Color(0.28f, 0.35f, 0.26f, 1f);
            painter.BeginPath();
            painter.MoveTo(inTL);
            painter.LineTo(new Vector2(inBR.x, inTL.y));
            painter.LineTo(inBR);
            painter.LineTo(new Vector2(inTL.x, inBR.y));
            painter.ClosePath();
            painter.Fill();

            painter.strokeColor = new Color(0.65f, 0.82f, 0.55f, 1f);
            painter.lineWidth = 2f;
            painter.Stroke();

            // 3. Back counter indicator
            Vector2 cTL = ToCanvas(-7.9f, 3.0f);
            Vector2 cBR = ToCanvas(-2.7f, 2.1f);
            painter.fillColor = new Color(0.62f, 0.44f, 0.25f, 0.9f);
            painter.BeginPath();
            painter.MoveTo(cTL);
            painter.LineTo(new Vector2(cBR.x, cTL.y));
            painter.LineTo(cBR);
            painter.LineTo(new Vector2(cTL.x, cBR.y));
            painter.ClosePath();
            painter.Fill();

            // 4. Front Door highlight (4m wide on front wall)
            int fIdx = targetBuilder.FrontDoorPosition;
            float fdMaxX = -2.5f - fIdx;
            float fdMinX = fdMaxX - 4f;
            float fdZ = targetBuilder.Length - 1f;
            Vector2 fdA = ToCanvas(fdMinX, fdZ);
            Vector2 fdB = ToCanvas(fdMaxX, fdZ);
            painter.strokeColor = new Color(0.95f, 0.68f, 0.25f, 1f);
            painter.lineWidth = 4f;
            painter.BeginPath();
            painter.MoveTo(fdA);
            painter.LineTo(fdB);
            painter.Stroke();

            // 5. Right Door highlight (4m wide on right wall)
            int rIdx = targetBuilder.RightDoorPosition;
            float rdX = -(targetBuilder.Width - 1f);
            float rdMinZ = 0.5f + rIdx;
            float rdMaxZ = rdMinZ + 4f;
            Vector2 rdA = ToCanvas(rdX, rdMinZ);
            Vector2 rdB = ToCanvas(rdX, rdMaxZ);
            painter.strokeColor = new Color(0.95f, 0.68f, 0.25f, 1f);
            painter.lineWidth = 4f;
            painter.BeginPath();
            painter.MoveTo(rdA);
            painter.LineTo(rdB);
            painter.Stroke();
        }

        private void CreateNewCafeInScene()
        {
            var go = new GameObject("ModularCafe");
            Undo.RegisterCreatedObjectUndo(go, "Create Modular Cafe");
            var builder = go.AddComponent<ModularCafeBuilder>();
            ModularCafeBuilderEditor.AutoAssignModels(builder);
            builder.Rebuild();
            Selection.activeGameObject = go;
            SetTarget(builder);
        }

        private void RebuildTarget(string undoLabel)
        {
            if (targetBuilder == null) return;
            Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, undoLabel);
            targetBuilder.Rebuild();
            EditorUtility.SetDirty(targetBuilder.gameObject);
            RefreshFromTarget();
        }

        private void ApplyPreset(int w, int l, int ow, int ol, int frontDoor, int rightDoor)
        {
            if (targetBuilder == null || serializedBuilder == null) return;
            serializedBuilder.Update();
            serializedBuilder.FindProperty("width").intValue = w;
            serializedBuilder.FindProperty("length").intValue = l;
            serializedBuilder.FindProperty("extraOutsideWidth").intValue = ow;
            serializedBuilder.FindProperty("extraOutsideLength").intValue = ol;
            serializedBuilder.FindProperty("frontDoorPosition").intValue = frontDoor;
            serializedBuilder.FindProperty("rightDoorPosition").intValue = rightDoor;
            serializedBuilder.ApplyModifiedProperties();
            RebuildTarget("Apply Cafe Preset");
        }

        private void ApplyIntProp(string propName, int value)
        {
            if (targetBuilder == null || serializedBuilder == null) return;
            serializedBuilder.Update();
            SerializedProperty prop = serializedBuilder.FindProperty(propName);
            if (prop != null && prop.intValue != value)
            {
                prop.intValue = value;
                serializedBuilder.ApplyModifiedProperties();
                RebuildTarget($"Change {propName}");
            }
        }

        private void ApplyFloatProp(string propName, float value)
        {
            if (targetBuilder == null || serializedBuilder == null) return;
            serializedBuilder.Update();
            SerializedProperty prop = serializedBuilder.FindProperty(propName);
            if (prop != null && !Mathf.Approximately(prop.floatValue, value))
            {
                prop.floatValue = value;
                serializedBuilder.ApplyModifiedProperties();
                RebuildTarget($"Change {propName}");
            }
        }

        private void ApplyBoolProp(string propName, bool value)
        {
            if (targetBuilder == null || serializedBuilder == null) return;
            serializedBuilder.Update();
            SerializedProperty prop = serializedBuilder.FindProperty(propName);
            if (prop != null && prop.boolValue != value)
            {
                prop.boolValue = value;
                serializedBuilder.ApplyModifiedProperties();
                RebuildTarget($"Toggle {propName}");
            }
        }

        private void ApplyEnumProp(string propName, int enumIndex)
        {
            if (targetBuilder == null || serializedBuilder == null) return;
            serializedBuilder.Update();
            SerializedProperty prop = serializedBuilder.FindProperty(propName);
            if (prop != null && prop.enumValueIndex != enumIndex)
            {
                prop.enumValueIndex = enumIndex;
                serializedBuilder.ApplyModifiedProperties();
                RebuildTarget($"Change {propName}");
            }
        }

        private VisualElement CreateCard(string title)
        {
            var card = new VisualElement();
            card.AddToClassList("mc-card");
            var lbl = new Label(title);
            lbl.AddToClassList("mc-section-title");
            card.Add(lbl);
            return card;
        }

        private Label CreateStatPill()
        {
            var pill = new Label();
            pill.AddToClassList("mc-stat-pill");
            return pill;
        }

        private Button CreatePresetButton(string label, int w, int l, int ow, int ol, int frontDoor, int rightDoor)
        {
            var btn = new Button(() => ApplyPreset(w, l, ow, ol, frontDoor, rightDoor)) { text = label };
            btn.AddToClassList("mc-preset-btn");
            return btn;
        }

        private SliderInt AddIntSliderRow(VisualElement parent, string label, int min, int max, System.Action<int> onChanged)
        {
            var row = new VisualElement();
            row.AddToClassList("mc-slider-row");

            var slider = new SliderInt(label, min, max) { showInputField = true };
            slider.AddToClassList("mc-slider");
            slider.labelElement.style.minWidth = 110;
            slider.RegisterValueChangedCallback(evt =>
            {
                if (!isRefreshing) onChanged(evt.newValue);
            });

            var minusBtn = new Button(() =>
            {
                int next = Mathf.Max(slider.lowValue, slider.value - 1);
                if (next != slider.value) onChanged(next);
            }) { text = "-" };
            minusBtn.AddToClassList("mc-step-btn");

            var plusBtn = new Button(() =>
            {
                int next = Mathf.Min(slider.highValue, slider.value + 1);
                if (next != slider.value) onChanged(next);
            }) { text = "+" };
            plusBtn.AddToClassList("mc-step-btn");

            row.Add(slider);
            row.Add(minusBtn);
            row.Add(plusBtn);
            parent.Add(row);
            return slider;
        }

        private Slider AddFloatSlider(VisualElement parent, string label, float min, float max, System.Action<float> onChanged)
        {
            var slider = new Slider(label, min, max) { showInputField = true };
            slider.style.marginBottom = 4;
            slider.labelElement.style.minWidth = 125;
            slider.RegisterValueChangedCallback(evt =>
            {
                if (!isRefreshing) onChanged(evt.newValue);
            });
            parent.Add(slider);
            return slider;
        }

        private Toggle AddToggle(VisualElement parent, string label, System.Action<bool> onChanged)
        {
            var toggle = new Toggle(label);
            toggle.AddToClassList("mc-toggle-item");
            toggle.labelElement.style.minWidth = 90;
            toggle.RegisterValueChangedCallback(evt =>
            {
                if (!isRefreshing) onChanged(evt.newValue);
            });
            parent.Add(toggle);
            return toggle;
        }

        private void CreateSignPanel(
            VisualElement parent,
            string cardTitle,
            string toggleLabel,
            string showPropName,
            string line1PropName,
            string line2PropName,
            string scalePropName,
            string spacingPropName,
            out Toggle toggle,
            out VisualElement container,
            out TextField line1Field,
            out TextField line2Field,
            out Slider scaleSlider,
            out Slider spacingSlider)
        {
            var card = CreateCard(cardTitle);
            toggle = new Toggle(toggleLabel);
            toggle.style.marginBottom = 6;
            toggle.RegisterValueChangedCallback(evt =>
            {
                if (isRefreshing || targetBuilder == null) return;
                Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, $"Toggle {cardTitle}");
                serializedBuilder.Update();
                serializedBuilder.FindProperty(showPropName).boolValue = evt.newValue;
                serializedBuilder.ApplyModifiedProperties();
                targetBuilder.RebuildCafeSignOnly();
                EditorUtility.SetDirty(targetBuilder.gameObject);
                RefreshFromTarget();
            });
            card.Add(toggle);

            container = new VisualElement();
            line1Field = new TextField("Line 1");
            line1Field.style.marginBottom = 4;
            line1Field.RegisterValueChangedCallback(evt => ApplySignStringProp(line1PropName, evt.newValue));
            container.Add(line1Field);

            line2Field = new TextField("Line 2");
            line2Field.style.marginBottom = 6;
            line2Field.RegisterValueChangedCallback(evt => ApplySignStringProp(line2PropName, evt.newValue));
            container.Add(line2Field);

            scaleSlider = AddFloatSlider(container, "Sign Scale", 0.4f, 1.5f, val => ApplySignFloatProp(scalePropName, val));
            spacingSlider = AddFloatSlider(container, "Letter Spacing", 0.0f, 0.12f, val => ApplySignFloatProp(spacingPropName, val));
            card.Add(container);
            parent.Add(card);
        }

        private void ApplySignStringProp(string propName, string val)
        {
            if (isRefreshing || targetBuilder == null || serializedBuilder == null) return;
            Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, "Edit Cafe Sign Text");
            serializedBuilder.Update();
            serializedBuilder.FindProperty(propName).stringValue = val ?? "";
            serializedBuilder.ApplyModifiedProperties();
            targetBuilder.RebuildCafeSignOnly();
            EditorUtility.SetDirty(targetBuilder.gameObject);
        }

        // DEVELOPER ONLY - Remove before Asset Store release
        private void UpdateDayNightButtonText()
        {
            if (devDayNightBtn == null) return;
            devDayNightBtn.text = ModularCafeBuilderEditor.IsNightMode()
                ? "☀ Day [DEV ONLY]"
                : "🌙 Night [DEV ONLY]";
        }

        private void AddCategorySubheader(VisualElement parent, string title)
        {
            var label = new Label(title);
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.fontSize = 11;
            label.style.marginTop = 4;
            label.style.marginBottom = 2;
            label.style.color = new Color(0.78f, 0.85f, 0.78f, 1f);
            parent.Add(label);
        }

        private void ApplyCategoryBoolProp(string propName, bool val)
        {
            if (isRefreshing || targetBuilder == null || serializedBuilder == null) return;
            Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, "Toggle Cafe Item Category");
            serializedBuilder.Update();
            serializedBuilder.FindProperty(propName).boolValue = val;
            serializedBuilder.ApplyModifiedProperties();
            targetBuilder.ApplyItemCategoryVisibility();
            EditorUtility.SetDirty(targetBuilder.gameObject);
            RefreshFromTarget();
        }

        private void ApplySignFloatProp(string propName, float val)
        {
            if (isRefreshing || targetBuilder == null || serializedBuilder == null) return;
            Undo.RegisterFullObjectHierarchyUndo(targetBuilder.gameObject, "Adjust Cafe Sign");
            serializedBuilder.Update();
            serializedBuilder.FindProperty(propName).floatValue = val;
            serializedBuilder.ApplyModifiedProperties();
            targetBuilder.RebuildCafeSignOnly();
            EditorUtility.SetDirty(targetBuilder.gameObject);
        }
    }
}
