using System;
using System.Collections.Generic;

namespace ElUltimoDescenso
{
    public enum BlessingKind { Filo, Escarcha, Paso, Vigor, Eco }

    public static class BlessingCatalog
    {
        public static readonly IReadOnlyList<BlessingKind> All = Array.AsReadOnly(new[] {
            BlessingKind.Filo, BlessingKind.Escarcha, BlessingKind.Paso, BlessingKind.Vigor, BlessingKind.Eco });
        public static string Name(BlessingKind kind)
        {
            switch (kind)
            {
                case BlessingKind.Filo: return "Filo del guerrero";
                case BlessingKind.Escarcha: return "Escarcha de Hel";
                case BlessingKind.Paso: return "Paso del cuervo";
                case BlessingKind.Vigor: return "Vigor del caído";
                case BlessingKind.Eco: return "Eco del hacha";
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }
        public static string Description(BlessingKind kind)
        {
            switch (kind)
            {
                case BlessingKind.Filo: return "+15 de daño del hacha.";
                case BlessingKind.Escarcha: return "Ralentiza básicos un 40 % durante 2 s. No afecta a jefes.";
                case BlessingKind.Paso: return "Un 40 % menos de recuperación entre esquivas.";
                case BlessingKind.Vigor: return "+30 de salud máxima y recupera esos 30 puntos.";
                case BlessingKind.Eco: return "Repite el golpe tras 0,55 s, con la mitad de daño, en el lugar original.";
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }
        public static string ButtonName(BlessingKind kind) => "choose-" + kind.ToString().ToLowerInvariant();

        // Keep an altar's existing offer; only replace choices acquired elsewhere.
        public static List<BlessingKind> Draw(ICollection<BlessingKind> owned, Random random, IEnumerable<BlessingKind> previous = null)
        {
            var offer = new List<BlessingKind>();
            if (previous != null)
                foreach (var kind in previous)
                    if (!owned.Contains(kind) && !offer.Contains(kind) && offer.Count < 3) offer.Add(kind);
            var pool = new List<BlessingKind>();
            foreach (var kind in All) if (!owned.Contains(kind) && !offer.Contains(kind)) pool.Add(kind);
            while (offer.Count < 3 && pool.Count > 0)
            {
                int index = random.Next(pool.Count);
                offer.Add(pool[index]); pool.RemoveAt(index);
            }
            return offer;
        }
    }
}
