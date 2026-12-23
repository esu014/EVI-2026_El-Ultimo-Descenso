using System;
using System.Collections.Generic;
using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class BlessingAltar : InteractionPoint
    {
        [SerializeField] RoomController owner;
        readonly List<BlessingKind> offers = new List<BlessingKind>();
        public IReadOnlyList<BlessingKind> Offers => offers.AsReadOnly();
        public void PrepareOffers(ICollection<BlessingKind> owned, System.Random random)
        {
            var next = BlessingCatalog.Draw(owned, random, offers);
            offers.Clear(); offers.AddRange(next);
        }
        public bool OffersBlessing(BlessingKind kind) => offers.Contains(kind);
        public void ResetOffers() => offers.Clear();
        public RoomController Owner => owner;
        public override bool IsAvailable => owner.IsCleared && !owner.BlessingClaimed;
        public override string Prompt => "E · Elegir bendición";
        public override bool Interact(RunSession session) => session.OpenBlessing(this);
    }
}
