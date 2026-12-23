using System.Collections.Generic;
using UnityEngine;

namespace ElUltimoDescenso
{
    // Only an open exit in an entered room can reveal its other end.
    internal sealed class DescentMap
    {
        internal readonly Dictionary<int, Vector2Int> Positions = new Dictionary<int, Vector2Int>();
        internal readonly List<(int from, int to)> Paths = new List<(int, int)>();
        internal readonly List<(int from, Vector2Int direction)> Locks = new List<(int, Vector2Int)>();
        internal readonly List<int> Route = new List<int>();
        internal readonly List<int> Order = new List<int>();
        internal readonly int Current;
        internal readonly string Hint, Overview;
        readonly List<string> lines = new List<string>();
        internal string RoomLine(int id) => lines[Order.IndexOf(id)];
        // Rendering can finish after the run has already been torn down.
        internal readonly struct Node
        {
            public readonly bool IsCleared, Pending, HasMapAltar, HasMapLoot, RequiresNarrative;
            public Node(RoomController room, bool combat)
            {
                IsCleared = room.IsCleared;
                Pending = combat && !IsCleared;
                HasMapAltar = room.HasMapAltar;
                HasMapLoot = room.HasMapLoot;
                RequiresNarrative = room.RequiresNarrative;
            }
        }
        internal readonly Dictionary<int,Node> Nodes = new Dictionary<int,Node>();
        internal static bool Boss(int id) => id == 4 || id == 9;
        internal static bool Refuge(int id) => id == 12 || id == 15;
        internal DescentMap(RunSession session)
        {
            Current = session.CurrentRoomIndex;
            var rooms = session.Rooms;
            var queue = new Queue<int>();
            Positions.Add(0, Vector2Int.zero);
            queue.Enqueue(0);
            while (queue.Count > 0)
            {
                int id = queue.Dequeue();
                var room = rooms[id];
                if (!room.WasEntered) continue;
                foreach (var door in room.Doors)
                {
                    int next = door.Destination;
                    if (next < 0) continue;
                    var dir = Vector2Int.RoundToInt(door.Outward);
                    if (!door.IsOpen)
                    {
                        if (room.IsCleared && !Positions.ContainsKey(next)) Locks.Add((id, dir));
                        continue;
                    }
                    if (!Positions.ContainsKey(next))
                    {
                        Positions.Add(next, Positions[id] + dir);
                        queue.Enqueue(next);
                    }
                    if (!Paths.Contains((next, id))) Paths.Add((id, next));
                }
            }
            Order.AddRange(Positions.Keys);
            Order.Sort((a,b) => Positions[a].x == Positions[b].x ?
                Positions[b].y.CompareTo(Positions[a].y) : Positions[a].x.CompareTo(Positions[b].x));
            Hint = FindRoute(session);
            foreach (int id in Order)
            {
                var room = rooms[id];
                var node = new Node(room, Boss(id) || session.Plan.Encounters.ContainsKey(id));
                Nodes.Add(id, node);
                string state = node.Pending ? (Boss(id) ? "Jefe" : "Combate") :
                    !room.WasEntered ? "Por explorar" :
                    room.RequiresNarrative && !room.NarrativeAcknowledged ? "Leer inscripción" : "Superada";
                string extras = room.MapRewards;
                lines.Add($"{Order.IndexOf(id)+1:00}  {(id == Current ? "AQUÍ · " : "")}{room.DisplayName}  ·  {state}" +
                    (extras.Length == 0 ? "" : "  ·  " + extras));
            }
            Overview = string.Join("\n", lines);
        }

        string FindRoute(RunSession session)
        {
            var room = session.CurrentRoom;
            if (!room.IsCleared) return "Derrota a los enemigos de esta sala para abrir las puertas.";
            if (room.RequiresNarrative && !room.NarrativeAcknowledged) return "Lee la inscripción con E para romper el sello.";
            if (Current == 9) return "Acércate al sello del Vínculo.";
            var queue = new Queue<int>();
            var prev = new Dictionary<int,int> { [Current] = -1 };
            queue.Enqueue(Current);
            int goal = -1;
            while (queue.Count > 0)
            {
                int id = queue.Dequeue();
                if (!session.Rooms[id].WasEntered) { goal = id; break; }
                foreach (var door in session.Rooms[id].Doors)
                {
                    int next = door.Destination;
                    if (!door.IsOpen || next <= 0 || !Positions.ContainsKey(next) || prev.ContainsKey(next)) continue;
                    prev.Add(next, id);
                    queue.Enqueue(next);
                }
            }
            if (goal < 0) return "Recorrido explorado";
            for (int id = goal; id >= 0; id = prev[id]) Route.Add(id);
            Route.Reverse();
            Vector2Int step = Positions[Route[1]] - Positions[Current];
            string side = step.x > 0 ? "derecha" : step.x < 0 ? "izquierda" : step.y > 0 ? "superior" : "inferior";
            string gate = "";
            foreach (var door in room.Doors)
                if (door.RemainingRequirements > 0)
                    gate = $"Paso sellado · Combates pendientes: {door.RemainingRequirements}. ";
            return gate + $"Puerta {side} hacia {session.Rooms[goal].DisplayName}.";
        }
    }
}
