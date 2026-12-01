using System;
using System.IO;
using NUnit.Framework;
using SaintSeiya.Game.Save;

namespace SaintSeiya.Game.Tests
{
    public sealed class LocalSaveServiceTests
    {
        private string directory;
        private LocalSaveService service;

        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "SaintSeiyaSaveTests_" + Guid.NewGuid().ToString("N"));
            service = new LocalSaveService(directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }

        [Test]
        public void SaveAndLoadRoundTripPreservesProgress()
        {
            var slot = new LocalSaveSlot
            {
                slotId = "slot_01",
                activeCharacterId = "pegasus_test",
                playerLevel = 12,
                storyChapterIndex = 3
            };

            service.Save(slot);
            LocalSaveSlot loaded = service.Load("slot_01");

            Assert.AreEqual("pegasus_test", loaded.activeCharacterId);
            Assert.AreEqual(12, loaded.playerLevel);
            Assert.AreEqual(3, loaded.storyChapterIndex);
            Assert.IsNotEmpty(loaded.createdUtc);
            Assert.IsNotEmpty(loaded.updatedUtc);
        }

        [Test]
        public void SaveSlotRejectsPathTraversal()
        {
            var slot = new LocalSaveSlot { slotId = "../outside" };
            Assert.Throws<ArgumentException>(() => service.Save(slot));
        }

        [Test]
        public void LoadRejectsUnknownSlot()
        {
            Assert.Throws<FileNotFoundException>(() => service.Load("missing_slot"));
        }

        [Test]
        public void CorruptPrimaryFallsBackToPreviousBackup()
        {
            var first = new LocalSaveSlot { slotId = "slot_02", playerLevel = 2 };
            service.Save(first);
            var second = new LocalSaveSlot { slotId = "slot_02", playerLevel = 8 };
            service.Save(second);

            File.WriteAllText(Path.Combine(directory, "slot_02.json"), "{ broken json");
            LocalSaveSlot recovered = service.Load("slot_02");

            Assert.AreEqual(2, recovered.playerLevel);
        }
    }
}
