#nullable disable
using BiggerTrappers;
using MelonLoader;

namespace BiggerTrappers
{
    public class Main : MelonMod
    {
        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("[BiggerTrappers] Bigger Trapper's mod initialized");
            DebugHelper.Init();
        }
        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            SceneHandler.HandleScene(sceneName);
        }
    }
}