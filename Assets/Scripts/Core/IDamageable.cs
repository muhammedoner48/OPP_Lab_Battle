namespace OopLab
{
    /// <summary>A combat target with observable health.</summary>
    public interface IDamageable
    {
        int CurrentHealth { get; }
        bool IsAlive { get; }
        void TakeDamage(int amount);
    }
}
