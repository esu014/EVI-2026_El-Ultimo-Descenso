using System.Collections.Generic;
using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class RunGenerator : MonoBehaviour
    {
        [SerializeField] RoomLayout[] layouts;
        [SerializeField] EnemyController warrior, watcher, armored;
        [SerializeField] Sprite square;
        [SerializeField] Material material;
        public IReadOnlyList<RoomLayout> Layouts => layouts;
        public RunPlan Build(RunSession session, int seed)
        {
            var plan = RunPlan.Create(seed);
            foreach (var pair in plan.Layouts)
            {
                var variants = new List<EnemyController>();
                foreach (var kind in plan.Encounters[pair.Key]) variants.Add(kind == EnemyKind.Warrior ? warrior : kind == EnemyKind.SpectralWatcher ? watcher : armored);
                session.Rooms[pair.Key].Configure(layouts[pair.Value], variants.ToArray(), square, material, pair.Key != 5);
            }
            for (int i = 0; i < session.Rooms.Count; i++)
            {
                var room = session.Rooms[i];
                foreach (var door in room.Doors) door.Connect(-1, null, null);
                foreach (var link in plan.Links[i])
                    foreach (var door in room.Doors)
                        if (door.Side == link.Side)
                        {
                            var required = new List<RoomController>();
                            if (link.Destination == 4) foreach (int id in RunPlan.UmbralCombats) required.Add(session.Rooms[id]);
                            if (link.Destination == 8) foreach (int id in RunPlan.DepthsCombats) required.Add(session.Rooms[id]);
                            door.Connect(link.Destination, session.Rooms[link.Destination], required.ToArray());
                        }
                room.RefreshDoors();
            }
            return plan;
        }
    }
}
