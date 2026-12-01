using GameBattleSystem.UI;

namespace GameBattleSystem
{
    /// <summary>Entry point. It is kept minimal: all the work is done by the GameApp class.</summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            GameApp app = new GameApp();
            app.Run();
        }
    }
}
