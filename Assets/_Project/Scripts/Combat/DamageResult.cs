namespace Nexus.Combat {
    public readonly struct DamageResult {
        public DamageInfo Damage { get; }
        public int ResolvedDamage { get; }
        public int AppliedDamage { get; }

        public bool WasReduced =>
            ResolvedDamage < Damage.Amount;

        public DamageResult(
            DamageInfo damage,
            int resolvedDamage,
            int appliedDamage) {
            Damage = damage;
            ResolvedDamage = resolvedDamage;
            AppliedDamage = appliedDamage;
        }
    }
}