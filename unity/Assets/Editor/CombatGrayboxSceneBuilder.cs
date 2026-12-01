using System.IO;
using SaintSeiya.Game.Combat;
using SaintSeiya.Game.Core;
using SaintSeiya.Game.Skills;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaintSeiya.Game.Editor
{
    public static class CombatGrayboxSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Combat/CombatGraybox.unity";

        [MenuItem("Saint Seiya/Build Combat Graybox Scene")]
        public static void Build()
        {
            EnsureFolder("Assets/Scenes");
            EnsureFolder("Assets/Scenes/Combat");
            EnsureFolder("Assets/Art");
            EnsureFolder("Assets/Art/Materials");
            EnsureFolder("Assets/Art/Materials/Graybox");
            EnsureFolder("Assets/Data");
            EnsureFolder("Assets/Data/Prototype");
            EnsureFolder("Assets/Data/Prototype/Skills");

            string scenePath = AssetDatabase.GenerateUniqueAssetPath(ScenePath);
            Material floorMaterial = CreateMaterial("Assets/Art/Materials/Graybox/Floor.mat", new Color(0.16f, 0.18f, 0.22f));
            Material playerMaterial = CreateMaterial("Assets/Art/Materials/Graybox/Player.mat", new Color(0.18f, 0.62f, 0.92f));
            Material dummyMaterial = CreateMaterial("Assets/Art/Materials/Graybox/TrainingDummy.mat", new Color(0.78f, 0.28f, 0.22f));

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.55f);

            var bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<GameBootstrap>();

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "GrayboxFloor";
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(20f, 1f, 3f);
            floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;

            SkillLoadoutDefinition trainingLoadout = CreateTrainingLoadout();
            var player = CreateFighter("Player_Pegasus_Prototype", new Vector3(-3f, 1f, 0f), playerMaterial, true);
            player.transform.rotation = Quaternion.LookRotation(Vector3.right, Vector3.up);
            player.GetComponent<CombatantRuntimeBehaviour>().name = "PlayerCombatant";
            var skillController = player.AddComponent<CombatSkillController>();
            var skillControllerSerialized = new SerializedObject(skillController);
            skillControllerSerialized.FindProperty("loadout").objectReferenceValue = trainingLoadout;
            skillControllerSerialized.ApplyModifiedPropertiesWithoutUndo();

            var dummy = CreateFighter("TrainingDummy", new Vector3(2.5f, 1f, 0f), dummyMaterial, false);
            dummy.transform.rotation = Quaternion.LookRotation(Vector3.left, Vector3.up);
            dummy.GetComponent<CombatantRuntimeBehaviour>().name = "DummyCombatant";
            var dummyAi = dummy.AddComponent<TrainingDummyAI>();
            var dummyAiSerialized = new SerializedObject(dummyAi);
            dummyAiSerialized.FindProperty("target").objectReferenceValue = player.transform;
            dummyAiSerialized.ApplyModifiedPropertiesWithoutUndo();

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 2.2f, -15f);
            cameraObject.transform.LookAt(new Vector3(0f, 1f, 0f));
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.1f, 0.15f);

            var lightObject = new GameObject("Key Light");
            lightObject.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
            lightObject.AddComponent<Light>().type = LightType.Directional;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
            AddSceneToBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Combat Graybox Created",
                "Created a local prototype scene. Move with WASD/arrows, jump with Space, dodge with Left Shift, guard with Left Ctrl, attack with J, use training skill slots with 1-8, and face an enemy dummy that chases and telegraphs its attacks. Skill data is placeholder graybox data, not official character skills.",
                "OK");
        }

        private static GameObject CreateFighter(string objectName, Vector3 position, Material material, bool isPlayer)
        {
            var fighter = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            fighter.name = objectName;
            fighter.transform.position = position;
            var capsule = fighter.GetComponent<CapsuleCollider>();
            Object.DestroyImmediate(capsule);

            var controller = fighter.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            fighter.GetComponent<Renderer>().sharedMaterial = material;
            fighter.AddComponent<CombatantRuntimeBehaviour>();

            if (isPlayer)
            {
                fighter.AddComponent<SideViewCharacterMotor>();
                fighter.AddComponent<TrainingAttackController>();
            }
            return fighter;
        }


        private static SkillLoadoutDefinition CreateTrainingLoadout()
        {
            var skills = new SkillDefinition[SkillLoadoutDefinition.SlotCount];
            for (int i = 0; i < skills.Length; i++)
            {
                string id = "training_skill_" + (i + 1).ToString("00");
                string path = "Assets/Data/Prototype/Skills/" + id + ".asset";
                SkillDefinition skill = AssetDatabase.LoadAssetAtPath<SkillDefinition>(path);
                if (skill == null)
                {
                    skill = ScriptableObject.CreateInstance<SkillDefinition>();
                    AssetDatabase.CreateAsset(skill, path);
                }

                var skillData = new SerializedObject(skill);
                skillData.FindProperty("stableId").stringValue = id;
                skillData.FindProperty("displayName").stringValue = "训练技能槽 " + (i + 1);
                skillData.FindProperty("description").stringValue = "仅用于灰盒战斗验证的占位技能数据，不代表任何正式职业技能。";
                skillData.FindProperty("damageKind").enumValueIndex = i % 2;
                skillData.FindProperty("controlEffect").enumValueIndex = i == 7 ? 2 : (i == 3 ? 1 : 0);
                skillData.FindProperty("basePower").floatValue = 1f + (i * 0.15f);
                skillData.FindProperty("cooldownSeconds").floatValue = 0.8f + (i * 0.2f);
                skillData.FindProperty("resourceCost").floatValue = 5f + (i * 2f);
                skillData.ApplyModifiedPropertiesWithoutUndo();
                skills[i] = skill;
            }

            const string loadoutPath = "Assets/Data/Prototype/TrainingLoadout.asset";
            SkillLoadoutDefinition loadout = AssetDatabase.LoadAssetAtPath<SkillLoadoutDefinition>(loadoutPath);
            if (loadout == null)
            {
                loadout = ScriptableObject.CreateInstance<SkillLoadoutDefinition>();
                AssetDatabase.CreateAsset(loadout, loadoutPath);
            }

            var loadoutData = new SerializedObject(loadout);
            SerializedProperty slots = loadoutData.FindProperty("slots");
            slots.arraySize = SkillLoadoutDefinition.SlotCount;
            for (int i = 0; i < skills.Length; i++)
                slots.GetArrayElementAtIndex(i).objectReferenceValue = skills[i];
            loadoutData.ApplyModifiedPropertiesWithoutUndo();

            if (loadout.Validate().Count > 0)
                throw new System.InvalidOperationException("Generated training loadout is invalid.");
            return loadout;
        }

        private static Material CreateMaterial(string path, Color color)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
                return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            var material = new Material(shader) { color = color };
            AssetDatabase.CreateAsset(material, AssetDatabase.GenerateUniqueAssetPath(path));
            return material;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string folderName = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folderName);
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].path == scenePath)
                    return;
            }
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
