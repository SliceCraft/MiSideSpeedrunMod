namespace SpeedrunMod.Performance.Settings;

// One PERFORMANCE row. Apply writes what the row's config asks for, or restores when it asks for the game's value.
// Restore puts back only what this row changed.
internal interface IPerformanceSetting
{
    void Apply();
    void Restore();
}
