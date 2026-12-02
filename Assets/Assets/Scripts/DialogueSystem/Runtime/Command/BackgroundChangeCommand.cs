using UnityEngine;

namespace DialogueSystem.Runtime.Command
{
    public class BackgroundChangeCommand : DialogueCommand
    {
        private readonly string backgroundName;

        public BackgroundChangeCommand(
            int startPosition,
            bool mustExecute,
            string backgroundName
        ) : base(startPosition, mustExecute)
        {
            this.backgroundName = backgroundName;
        }

        public override void Execute()
        {
            BackgroundManager backgroundManager =
                Object.FindAnyObjectByType<BackgroundManager>();

            if (backgroundManager == null)
            {
                Debug.LogWarning(
                    "BackgroundChangeCommand: BackgroundManager was not found!"
                );

                return;
            }

            backgroundManager.ChangeBackground(backgroundName);
        }
    }
}