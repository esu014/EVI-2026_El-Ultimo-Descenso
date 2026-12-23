using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace ElUltimoDescenso
{
    [Serializable]
    public sealed class ProgressData
    {
        public int version;
        public int memories;
        public int vitalityLevel;
        public int damageLevel;
        public bool introductionSeen;
        public bool guidanceSeen;
        public int storyFragments;
        public bool bindingDiscovered;
        public bool gameCompleted;
        public static ProgressData New() => new ProgressData { version = 1 };
        public ProgressData Copy() => new ProgressData { version = version, memories = memories, vitalityLevel = vitalityLevel, damageLevel = damageLevel, introductionSeen = introductionSeen, guidanceSeen = guidanceSeen, storyFragments = storyFragments, bindingDiscovered = bindingDiscovered, gameCompleted = gameCompleted };
    }

    // Only permanent progress is written. An unfinished descent is never serialized.
    public sealed class ProgressStore
    {
        readonly string path;
        public ProgressStore(string path) => this.path = Path.GetFullPath(path);
        public bool HasSavedProgress => File.Exists(path) || File.Exists(path + ".bak");
        public ProgressData Load()
        {
            bool exists = File.Exists(path) || File.Exists(path + ".bak");
            if (!exists) return ProgressData.New();
            foreach (string candidate in new[] { path, path + ".bak" })
            {
                if (!File.Exists(candidate)) continue;
                try
                {
                    var data = JsonUtility.FromJson<ProgressData>(File.ReadAllText(candidate));
                    if (IsValid(data)) return data;
                }
                catch (Exception error) when (error is IOException || error is ArgumentException || error is UnauthorizedAccessException) { }
            }
            throw new IOException("No se pudo leer el progreso ni su copia de seguridad. Los archivos se han conservado.");
        }
        static bool IsValid(ProgressData data) => data != null && data.version == 1 &&
            data.memories >= 0 && data.memories <= 1000000 && data.vitalityLevel >= 0 && data.vitalityLevel <= ProgressService.MaximumLevel &&
            data.damageLevel >= 0 && data.damageLevel <= ProgressService.MaximumLevel && data.storyFragments >= 0 && data.storyFragments <= 7;

        public void Save(ProgressData data)
        {
            if (!IsValid(data)) throw new ArgumentException("Progreso no válido.");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temporary = path + ".tmp";
            try
            {
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                {
                    writer.Write(JsonUtility.ToJson(data, true));
                    writer.Flush(); stream.Flush(true);
                }
                if (File.Exists(path)) File.Replace(temporary, path, path + ".bak");
                else File.Move(temporary, path);
            }
            finally
            {
                try { if (File.Exists(temporary)) File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }

    public sealed class ProgressService
    {
        public const int MaximumLevel = 5;
        readonly ProgressStore store;
        ProgressData data;
        public bool HasSavedProgress => store.HasSavedProgress;
        public bool GuidanceSeen => data.guidanceSeen;
        public void RecordGuidance()
        {
            if (data.guidanceSeen) return;
            var next = data.Copy(); next.guidanceSeen = true; store.Save(next); data = next;
        }
        public void Reset()
        {
            var next = ProgressData.New(); store.Save(next); data = next;
        }
        public bool IntroductionSeen => data.introductionSeen;
        static int StoryBit(StoryFragmentId id)
        {
            if ((int)id < (int)StoryFragmentId.Hearth || (int)id > (int)StoryFragmentId.Choice) throw new ArgumentOutOfRangeException(nameof(id));
            return 1 << ((int)id - 1);
        }
        public bool HasStoryFragment(StoryFragmentId id) => (data.storyFragments & StoryBit(id)) != 0;
        public int StoryFragmentCount
        {
            get { int count = 0; foreach (var id in StoryCatalog.All) if (HasStoryFragment(id)) count++; return count; }
        }
        public void RecordIntroduction()
        {
            if (data.introductionSeen) return;
            var next = data.Copy(); next.introductionSeen = true; store.Save(next); data = next;
        }
        public void RecordStoryFragment(StoryFragmentId id)
        {
            int bit = StoryBit(id); if ((data.storyFragments & bit) != 0) return;
            var next = data.Copy(); next.storyFragments |= bit; store.Save(next); data = next;
        }
        public bool BindingDiscovered => data.bindingDiscovered;
        public bool GameCompleted => data.gameCompleted;
        public void RecordBindingDiscovery()
        {
            if (data.bindingDiscovered) return;
            var next = data.Copy(); next.bindingDiscovered = true;
            store.Save(next); data = next;
        }
        public void RecordCompletion()
        {
            if (data.gameCompleted) return;
            var next = data.Copy(); next.gameCompleted = true;
            store.Save(next); data = next;
        }
        public int Memories => data.memories;
        public int VitalityLevel => data.vitalityLevel;
        public int DamageLevel => data.damageLevel;
        public int DamageBonus => DamageLevel * 5;
        public int WeaponDamage => 25 + DamageBonus;
        public int NextDamageUpgradeCost => DamageLevel < MaximumLevel ? 40 * (DamageLevel + 1) : 0;
        public bool CanBuyDamage => DamageLevel < MaximumLevel && Memories >= NextDamageUpgradeCost;
        public int MaximumHealth => 100 + VitalityLevel * 20;
        public int NextUpgradeCost => VitalityLevel < MaximumLevel ? 30 * (VitalityLevel + 1) : 0;
        public bool CanBuyVitality => VitalityLevel < MaximumLevel && Memories >= NextUpgradeCost;
        public ProgressService(ProgressStore store) { this.store = store; data = store.Load(); }
        public void Credit(int amount)
        {
            if (amount <= 0 || amount > 1000000 - Memories) throw new ArgumentOutOfRangeException(nameof(amount));
            var next = data.Copy(); next.memories += amount;
            store.Save(next); data = next;
        }
        public bool TryBuyVitality()
        {
            if (!CanBuyVitality) return false;
            var next = data.Copy(); next.memories -= NextUpgradeCost; next.vitalityLevel++;
            store.Save(next); data = next;
            return true;
        }
        public bool TryBuyDamage()
        {
            if (!CanBuyDamage) return false;
            var next = data.Copy(); next.memories -= NextDamageUpgradeCost; next.damageLevel++;
            store.Save(next); data = next;
            return true;
        }
    }
}
