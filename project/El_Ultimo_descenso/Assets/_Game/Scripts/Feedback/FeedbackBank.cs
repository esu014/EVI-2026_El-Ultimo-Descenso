using UnityEngine;

namespace ElUltimoDescenso
{
    public enum FeedbackCue
    {
        Swing, EnemySwing, Echo, Dodge, Avoid, EnemyHit, PlayerHurt, EnemyDeath, PlayerDeath, BossDeath,
        Heal, Collect, Blessing, Purchase, Door, RoomClear, WarningMelee, WarningShot, WarningCharge,
        WarningWave, Shot, Charge, Wave, TrapWarning, TrapActive, WallHit, Story, Ending, Ui
    }
    public sealed class FeedbackBank : ScriptableObject
    {
        [SerializeField] AudioClip[] effects;
        [SerializeField] AudioClip ambient, boss;
        public AudioClip Ambient => ambient;
        public AudioClip Boss => boss;
        public AudioClip Clip(FeedbackCue cue) => effects != null && (int)cue >= 0 && (int)cue < effects.Length ? effects[(int)cue] : null;
    }
}
