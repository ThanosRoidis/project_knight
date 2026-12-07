using Game;
using Shared;
using System;
using System.IO;


[Serializable]
public class GameOptionsContainer : BaseGameOptionsContainer
{
    public int internalResolutionWidth = 640;
    public int internalResolutionHeight = 480;
    public float mouseSensitivity = 1f;

    // Necessary
    public GameOptionsContainer() : base()
    {
    }

    public GameOptionsContainer(BaseGameOptions baseGameOptions) : base(baseGameOptions)
    {
        GameOptions gameOptions = (GameOptions)baseGameOptions;
        this.internalResolutionWidth = gameOptions.internalResolutionWidth;
        this.internalResolutionHeight = gameOptions.internalResolutionHeight;
        this.mouseSensitivity = gameOptions.mouseSensitivity;
    }
}


namespace Game
{
    public class GameOptions : BaseGameOptions
    {
        public static new GameOptions Instance { get => (GameOptions)BaseGameOptions.Instance; }

        public int internalResolutionWidth = 640;
        public int internalResolutionHeight = 480;
        public float mouseSensitivity = 1f;

        // Start
        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject);
        }

        protected override void FromContainer(BaseGameOptionsContainer container)
        {
            base.FromContainer(container);
            GameOptionsContainer gameOptionsContainer = (GameOptionsContainer)container;
            this.internalResolutionWidth = gameOptionsContainer.internalResolutionWidth;
            this.internalResolutionHeight = gameOptionsContainer.internalResolutionHeight;
                        this.mouseSensitivity = gameOptionsContainer.mouseSensitivity;
        }

        protected override BaseGameOptionsContainer LoadContainer(IDataService dataService, string saveFilepath)
        {
            GameOptionsContainer container = dataService.LoadData<GameOptionsContainer>(saveFilepath, false);
            return container;
        }

        protected override bool SaveContainer(IDataService dataService, string saveFilepath)
        {
            GameOptionsContainer data = new GameOptionsContainer(this);
            bool ok = dataService.SaveData(saveFilepath, data, encrypted: false);
            return ok;
        }
    }
}