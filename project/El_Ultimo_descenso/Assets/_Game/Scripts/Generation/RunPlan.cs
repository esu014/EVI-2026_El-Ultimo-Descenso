using System;
using System.Collections.Generic;

namespace ElUltimoDescenso
{
    public enum DoorSide { West, East, North, South }

    public sealed class RunPlan
    {
        public sealed class Link
        {
            public int Destination;
            public DoorSide Side;
        }
        public static readonly int[] UmbralCombats = { 1, 2, 3, 10, 11 };
        public static readonly int[] DepthsCombats = { 5, 6, 7, 13, 14 };
        public readonly Dictionary<int, int> Layouts = new Dictionary<int, int>();
        public readonly Dictionary<int, EnemyKind[]> Encounters = new Dictionary<int, EnemyKind[]>();
        public readonly Dictionary<int, List<Link>> Links = new Dictionary<int, List<Link>>();
        public int Seed { get; private set; }
        public static int RegionOf(int room) => room == 0 ? 0 :
            room == 1 || room == 2 || room == 3 || room == 4 || room == 10 || room == 11 || room == 12 ? 1 : 2;
        public static RunPlan Create(int seed)
        {
            var plan = new RunPlan { Seed = seed }; var random = new Random(seed);
            for (int i = 0; i < 16; i++) plan.Links[i] = new List<Link>();
            Assign(UmbralCombats, 0); Assign(DepthsCombats, 6);
            plan.Encounters[1] = new[] { EnemyKind.Warrior };
            plan.Encounters[2] = new[] { EnemyKind.SpectralWatcher };
            plan.Encounters[3] = new[] { EnemyKind.Warrior, EnemyKind.SpectralWatcher };
            plan.Encounters[5] = new[] { EnemyKind.ArmoredGuardian };
            plan.Encounters[6] = new[] { EnemyKind.Warrior, EnemyKind.SpectralWatcher };
            plan.Encounters[7] = new[] { EnemyKind.ArmoredGuardian, EnemyKind.SpectralWatcher };
            // Variation changes the tactical problem, never the size of each difficulty step.
            plan.Encounters[10] = random.Next(2) == 0 ?
                new[] { EnemyKind.Warrior, EnemyKind.Warrior } :
                new[] { EnemyKind.Warrior, EnemyKind.SpectralWatcher };
            plan.Encounters[11] = new[] { EnemyKind.Warrior, EnemyKind.Warrior, EnemyKind.SpectralWatcher };
            plan.Encounters[13] = random.Next(2) == 0 ?
                new[] { EnemyKind.ArmoredGuardian, EnemyKind.Warrior } :
                new[] { EnemyKind.ArmoredGuardian, EnemyKind.SpectralWatcher };
            plan.Encounters[14] = new[] { EnemyKind.ArmoredGuardian, EnemyKind.SpectralWatcher, EnemyKind.Warrior };
            Connect(0, DoorSide.East, 1); Connect(1, DoorSide.East, 2); Connect(2, DoorSide.East, 12);
            Middle(12, 3, 10, 11);
            Connect(11, DoorSide.East, 4); Connect(4, DoorSide.East, 5);
            Middle(5, 6, 7, 15);
            Connect(15, DoorSide.East, 13); Connect(13, DoorSide.East, 14);
            Connect(14, DoorSide.East, 8); Connect(8, DoorSide.East, 9);
            return plan;

            void Assign(int[] rooms, int offset)
            {
                var pool = new List<int>(); for (int i = 0; i < 6; i++) pool.Add(offset + i);
                foreach (int room in rooms)
                {
                    int index = random.Next(pool.Count); plan.Layouts[room] = pool[index]; pool.RemoveAt(index);
                }
            }
            void Middle(int start, int first, int second, int end)
            {
                if (random.Next(2) == 0) { int swap = first; first = second; second = swap; }
                if (random.Next(3) == 0)
                {
                    Connect(start, DoorSide.East, first); Connect(first, DoorSide.East, second); Connect(second, DoorSide.East, end);
                }
                else
                {
                    DoorSide vertical = random.Next(2) == 0 ? DoorSide.North : DoorSide.South;
                    Connect(start, vertical, first); Connect(start, DoorSide.East, second);
                    Connect(first, DoorSide.East, end); Connect(second, vertical, end);
                }
            }
            void Connect(int from, DoorSide side, int to)
            {
                plan.Links[from].Add(new Link { Destination = to, Side = side });
                plan.Links[to].Add(new Link { Destination = from, Side = Opposite(side) });
            }
        }
        public static DoorSide Opposite(DoorSide side) => side == DoorSide.West ? DoorSide.East :
            side == DoorSide.East ? DoorSide.West : side == DoorSide.North ? DoorSide.South : DoorSide.North;
    }
}
