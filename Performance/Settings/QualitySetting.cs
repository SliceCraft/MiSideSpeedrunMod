using System.Collections.Generic;

namespace SpeedrunMod.Performance.Settings;

// One Unity value. Holds the game's value to restore and the value this setting wrote last.
internal abstract class QualitySetting<T> : IPerformanceSetting where T : struct
{
    private static readonly EqualityComparer<T> Comparer = EqualityComparer<T>.Default;

    private T? _gameValue;
    private T? _writtenValue;

    protected abstract T Read();
    protected abstract void Write(T value);

    // What the row wants written, from the game's value. Null = leave the game's value.
    protected abstract T? Target(T gameValue);

    public void Apply()
    {
        T current = Read();

        // Still holds our last write: the game's value is the one saved before. Otherwise the game (or the player
        // in the game's options) wrote since, and the current value is the game's value to restore later.
        bool holdsOurValue = HoldsOurValue(current);
        T gameValue = holdsOurValue && _gameValue != null ? _gameValue.Value : current;

        T? target = Target(gameValue);

        if (target == null)
        {
            Restore(holdsOurValue);
            return;
        }

        _gameValue = gameValue;

        if (!Comparer.Equals(current, target.Value))
        {
            Write(target.Value);
        }

        _writtenValue = target.Value;
    }

    public void Restore() => Restore(HoldsOurValue(Read()));

    private bool HoldsOurValue(T current) => _writtenValue != null && Comparer.Equals(_writtenValue.Value, current);

    // Writes back only while the setting still holds our value; a value someone else wrote after us stays.
    private void Restore(bool holdsOurValue)
    {
        if (_gameValue == null) return;

        if (holdsOurValue)
        {
            Write(_gameValue.Value);
        }

        _gameValue = null;
        _writtenValue = null;
    }
}
