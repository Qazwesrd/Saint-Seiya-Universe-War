using System;
using System.IO;
using System.Text;

namespace SaintSeiya.Game.Save
{
    /// <summary>
    /// Offline multi-slot JSON persistence with a previous-version backup.
    /// The directory can be injected for tests; production should use Application.persistentDataPath.
    /// </summary>
    public sealed class LocalSaveService
    {
        private readonly string rootDirectory;

        public LocalSaveService()
            : this(Path.Combine(UnityEngine.Application.persistentDataPath, "SaintSeiyaUniverseWar", "Saves"))
        {
        }

        public LocalSaveService(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
                throw new ArgumentException("Save directory is required.", nameof(directoryPath));
            rootDirectory = directoryPath;
        }

        public void Save(LocalSaveSlot slot)
        {
            if (slot == null) throw new ArgumentNullException(nameof(slot));
            string slotId = NormalizeSlotId(slot.slotId);
            slot.slotId = slotId;

            DateTime now = DateTime.UtcNow;
            if (string.IsNullOrWhiteSpace(slot.createdUtc))
                slot.createdUtc = now.ToString("o");
            slot.updatedUtc = now.ToString("o");

            string path = GetPath(slotId);
            string backup = path + ".bak";
            string temporary = path + ".tmp";
            Directory.CreateDirectory(rootDirectory);

            byte[] bytes = new UTF8Encoding(false).GetBytes(LocalSaveSerializer.ToJson(slot));
            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush();
            }

            try
            {
                if (File.Exists(path))
                    File.Copy(path, backup, true);

                if (File.Exists(path))
                    File.Delete(path);

                File.Move(temporary, path);
            }
            catch
            {
                if (!File.Exists(path) && File.Exists(backup))
                    File.Copy(backup, path, true);
                if (File.Exists(temporary))
                    File.Delete(temporary);
                throw;
            }
        }

        public LocalSaveSlot Load(string slotId)
        {
            string safeId = NormalizeSlotId(slotId);
            string path = GetPath(safeId);
            string backup = path + ".bak";

            if (File.Exists(path))
            {
                try
                {
                    return ReadAndValidate(path, safeId);
                }
                catch (Exception primaryError)
                {
                    if (!File.Exists(backup))
                        throw new InvalidDataException("Primary save is invalid and no backup exists.", primaryError);
                    try
                    {
                        return ReadAndValidate(backup, safeId);
                    }
                    catch (Exception backupError)
                    {
                        throw new InvalidDataException("Both primary save and backup are invalid.",
                            new AggregateException(primaryError, backupError));
                    }
                }
            }

            if (File.Exists(backup))
                return ReadAndValidate(backup, safeId);

            throw new FileNotFoundException("Save slot does not exist.", path);
        }

        public void Delete(string slotId)
        {
            string path = GetPath(NormalizeSlotId(slotId));
            DeleteIfExists(path);
            DeleteIfExists(path + ".bak");
            DeleteIfExists(path + ".tmp");
        }

        private LocalSaveSlot ReadAndValidate(string path, string expectedSlotId)
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            LocalSaveSlot slot = LocalSaveSerializer.FromJson(json);
            if (!string.Equals(NormalizeSlotId(slot.slotId), expectedSlotId, StringComparison.Ordinal))
                throw new InvalidDataException("Save slot ID does not match the requested slot.");
            return slot;
        }

        private string GetPath(string slotId)
        {
            return Path.Combine(rootDirectory, slotId + ".json");
        }

        private static string NormalizeSlotId(string slotId)
        {
            if (string.IsNullOrWhiteSpace(slotId))
                throw new ArgumentException("Save slot ID is required.", nameof(slotId));

            string value = slotId.Trim();
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                bool allowed = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')
                    || (c >= '0' && c <= '9') || c == '_' || c == '-';
                if (!allowed)
                    throw new ArgumentException("Save slot ID may contain only letters, digits, underscore, and hyphen.", nameof(slotId));
            }
            return value;
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
