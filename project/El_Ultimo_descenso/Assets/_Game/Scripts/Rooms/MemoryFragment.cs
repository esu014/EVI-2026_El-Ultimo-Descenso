using UnityEngine;

namespace ElUltimoDescenso
{
    public sealed class MemoryFragment : InteractionPoint
    {
        public RoomController Owner { get; private set; }
        public StoryFragmentId Id { get; private set; }
        RunSession session;
        public void Bind(RoomController owner, StoryFragmentId id, RunSession run) { Owner = owner; Id = id; session = run; }
        public override bool IsAvailable => Owner != null && Owner.IsCleared;
        public override string Prompt => "E · " + (session != null && session.Progress.HasStoryFragment(Id) ? "Releer: " : "Fragmento de historia: ") + StoryCatalog.Title(Id);
        public override bool Interact(RunSession run) => run.OpenMemory(this);
    }
}
