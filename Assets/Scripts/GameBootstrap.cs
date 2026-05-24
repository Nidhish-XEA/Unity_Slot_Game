using UnityEngine;

namespace Underpin.SlotGame
{
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateGame()
        {
            if (Object.FindObjectOfType<SlotMachineController>() != null)
            {
                return;
            }

            GameObject game = new GameObject("SlotMachineController");
            game.AddComponent<SlotMachineController>();
        }
    }
}
