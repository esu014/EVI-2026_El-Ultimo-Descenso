using System;
using UnityEngine;

namespace ElUltimoDescenso
{
    [Serializable] public struct RoomObstacle
    {
        public Vector2 position, size;
        public RoomObstacle(Vector2 position, Vector2 size) { this.position = position; this.size = size; }
    }
    [CreateAssetMenu(menuName = "El Último Descenso/Diseño de sala")]
    public sealed class RoomLayout : ScriptableObject
    {
        public string title;
        public int region;
        public RoomObstacle[] obstacles;
        public Vector2[] traps;
        public Vector2[] spawnPoints;
    }
}
