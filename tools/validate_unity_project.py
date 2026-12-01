#!/usr/bin/env python3
"""Fast structural checks for the Unity project; this does not compile C# or run Unity tests."""
from __future__ import annotations

import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
UNITY = ROOT / "unity"


def fail(message: str) -> None:
    print(f"ERROR: {message}", file=sys.stderr)
    raise SystemExit(1)


def read_json(path: Path):
    try:
        return json.loads(path.read_text(encoding="utf-8"))
    except Exception as exc:
        fail(f"Invalid JSON in {path.relative_to(ROOT)}: {exc}")


def main() -> None:
    version_file = UNITY / "ProjectSettings" / "ProjectVersion.txt"
    manifest_file = UNITY / "Packages" / "manifest.json"
    if not version_file.is_file() or "6000.0.86f1" not in version_file.read_text(encoding="utf-8"):
        fail("Unity Editor version must remain pinned to 6000.0.86f1.")

    manifest = read_json(manifest_file)
    dependencies = manifest.get("dependencies", {})
    expected = {
        "com.unity.render-pipelines.universal": "17.0.4",
        "com.unity.inputsystem": "1.14.2",
        "com.unity.test-framework": "1.4.6",
    }
    for package, version in expected.items():
        if dependencies.get(package) != version:
            fail(f"Package {package} must be pinned to {version}.")

    asmdefs = {}
    for path in (UNITY / "Assets").rglob("*.asmdef"):
        data = read_json(path)
        asmdefs[data.get("name")] = data

    runtime = asmdefs.get("SaintSeiya.Game")
    tests = asmdefs.get("SaintSeiya.Game.EditModeTests")
    editor = asmdefs.get("SaintSeiya.Game.Editor")
    if runtime is None or "Unity.InputSystem" not in runtime.get("references", []):
        fail("Runtime assembly must exist and reference Unity.InputSystem.")
    if tests is None or "SaintSeiya.Game" not in tests.get("references", []):
        fail("EditMode test assembly must reference SaintSeiya.Game.")
    if "TestAssemblies" not in tests.get("optionalUnityReferences", []):
        fail("EditMode test assembly must enable Unity Test Framework references.")
    if editor is None or "Editor" not in editor.get("includePlatforms", []):
        fail("Editor tooling assembly must be Editor-only.")

    required = [
        "Assets/Scripts/Combat/CombatRuntime.cs",
        "Assets/Scripts/Combat/CombatHitResolver.cs",
        "Assets/Scripts/Combat/SideViewCharacterMotor.cs",
        "Assets/Scripts/Combat/CombatantRuntimeBehaviour.cs",
        "Assets/Scripts/Combat/TrainingAttackController.cs",
        "Assets/Scripts/Combat/TrainingDummyAI.cs",
        "Assets/Scripts/Skills/SkillDefinition.cs",
        "Assets/Scripts/Skills/SkillSlotRuntime.cs",
        "Assets/Scripts/Skills/CombatSkillController.cs",
        "Assets/Scripts/Skills/SkillLoadoutDefinition.cs",
        "Assets/Scripts/Skills/ComboSequenceDefinition.cs",
        "Assets/Scripts/Save/LocalSaveService.cs",
        "Assets/Editor/CombatGrayboxSceneBuilder.cs",
        "Assets/Editor/SaintSeiya.Game.Editor.asmdef",
        "Assets/Tests/EditMode/CombatRuntimeTests.cs",
        "Assets/Tests/EditMode/LocalSaveServiceTests.cs",
        "Assets/Tests/EditMode/SkillRuntimeTests.cs",
    ]
    missing = [item for item in required if not (UNITY / item).is_file()]
    if missing:
        fail("Missing required Unity project files: " + ", ".join(missing))

    loadout = (UNITY / "Assets/Scripts/Skills/SkillLoadoutDefinition.cs").read_text(encoding="utf-8")
    if "SlotCount = 8" not in loadout:
        fail("Skill loadout must preserve the eight-slot v1.4 design.")

    hit_sources = [
        "Assets/Scripts/Combat/TrainingAttackController.cs",
        "Assets/Scripts/Combat/TrainingDummyAI.cs",
        "Assets/Scripts/Skills/CombatSkillController.cs",
    ]
    for relative_path in hit_sources:
        source = (UNITY / relative_path).read_text(encoding="utf-8")
        if "CombatHitResolver.Apply" not in source:
            fail(f"{relative_path} must use the shared CombatHitResolver pipeline.")

    skill_controller = (UNITY / "Assets/Scripts/Skills/CombatSkillController.cs").read_text(encoding="utf-8")
    if "ComboSequenceRuntime" not in skill_controller or "ComboProgressChanged" not in skill_controller:
        fail("CombatSkillController must expose combo runtime progress to the HUD layer.")

    print("Unity project structure validation passed.")
    print("Pinned editor: 6000.0.86f1; URP 17.0.4; Input System 1.14.2.")
    print("Runtime, Editor, and EditMode test assemblies are present.")
    print("Note: this check does not compile C# or execute Unity EditMode tests.")


if __name__ == "__main__":
    main()
