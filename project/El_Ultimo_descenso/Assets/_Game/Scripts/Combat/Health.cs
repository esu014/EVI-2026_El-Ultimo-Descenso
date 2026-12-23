using System;
using UnityEngine;

namespace ElUltimoDescenso
{
    public enum Faction { Player, Enemy }

    public sealed class Health : MonoBehaviour
    {
        [SerializeField] Faction faction;
        [SerializeField, Min(1)] int maximum = 100;
        [SerializeField, Min(0)] float hitProtection = .45f;
        float protectedUntil;
        int temporaryMaximumBonus;
        public int Current { get; private set; }
        public int Maximum => maximum + temporaryMaximumBonus;
        public int TemporaryMaximumBonus => temporaryMaximumBonus;
        public Faction Faction => faction;
        public bool IsDead => Current <= 0;
        public bool DodgeInvulnerable { get; set; }
        public bool IsInvulnerable => DodgeInvulnerable || Time.time < protectedUntil;
        public event Action<int> Damaged;
        public event Action<int> Healed;
        public event Action DodgeAvoided;
        public event Action Changed;
        public event Action Died;

        void Awake() => Current = maximum;

        public void RestoreFull(int maximumHealth)
        {
            maximum = Mathf.Max(1, maximumHealth); temporaryMaximumBonus = 0; Current = Maximum;
            protectedUntil = 0; DodgeInvulnerable = false;
            foreach (var collider in GetComponents<Collider2D>()) collider.enabled = true;
            Changed?.Invoke();
        }

        public bool SetTemporaryMaximumBonus(int amount)
        {
            amount = Mathf.Clamp(amount, 0, int.MaxValue - maximum);
            if (amount == temporaryMaximumBonus || (IsDead && amount > temporaryMaximumBonus)) return false;
            int added = Mathf.Max(0, amount - temporaryMaximumBonus);
            temporaryMaximumBonus = amount;
            Current = Mathf.Min(Maximum, Current + added);
            Changed?.Invoke(); return true;
        }

        public int Heal(int amount)
        {
            if (amount <= 0 || IsDead || Current >= Maximum) return 0;
            int restored = Mathf.Min(amount, Maximum - Current);
            Current += restored;
            Changed?.Invoke(); Healed?.Invoke(restored);
            return restored;
        }

        public bool TakeDamage(int amount)
        {
            if (amount <= 0 || IsDead) return false;
            if (DodgeInvulnerable) { DodgeAvoided?.Invoke(); return false; }
            if (IsInvulnerable) return false;
            int before = Current;
            Current = Mathf.Max(0, Current - amount);
            protectedUntil = Time.time + hitProtection;
            Changed?.Invoke(); Damaged?.Invoke(before - Current);
            if (IsDead)
            {
                foreach (var collider in GetComponents<Collider2D>()) collider.enabled = false;
                Died?.Invoke();
            }
            return true;
        }
    }
}
