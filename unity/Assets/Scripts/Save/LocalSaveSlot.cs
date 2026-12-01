using System;
using UnityEngine;

namespace SaintSeiya.Game.Save
{
    [Serializable]
    public sealed class LocalSaveSlot
    {
        public int schemaVersion = 1;
        public string slotId = "slot_01";
        public string createdUtc;
        public string updatedUtc;
        public string activeCharacterId;
        public int playerLevel = 1;
        public int storyChapterIndex;
        public string[] unlockedContentIds = Array.Empty<string>();
    }

    /// <summary>Local JSON serialization helper. Slot orchestration and atomic writes are implemented next.</summary>
    public static class LocalSaveSerializer
    {
        public static string ToJson(LocalSaveSlot slot, bool prettyPrint = true)
        {
            if (slot == null) throw new ArgumentNullException(nameof(slot));
            return JsonUtility.ToJson(slot, prettyPrint);
        }

        public static LocalSaveSlot FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("Save JSON cannot be empty.", nameof(json));

            var slot = JsonUtility.FromJson<LocalSaveSlot>(json);
            if (slot == null || slot.schemaVersion <= 0 || string.IsNullOrWhiteSpace(slot.slotId))
                throw new FormatException("Save data is invalid or unsupported.");

            return slot;
        }
    }
}
