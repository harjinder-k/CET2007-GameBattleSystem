namespace GameBattleSystem.Interfaces
{
    /// <summary>
    /// Observer interface (Week 5 - Observer pattern). Any class that wants to be told
    /// about battle events implements this interface.
    /// </summary>
    public interface IBattleObserver
    {
        void Update(string message);
    }
}
