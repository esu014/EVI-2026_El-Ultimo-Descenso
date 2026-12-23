namespace ElUltimoDescenso
{
    public sealed class UpgradeAltar : InteractionPoint
    {
        public override string Prompt => "E · Mejoras permanentes";
        public override bool Interact(RunSession session) => session.OpenUpgrades();
    }
}
