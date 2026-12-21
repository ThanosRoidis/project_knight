using Game;
using Shared;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ExofrenonGameController : Shared.BaseGameController
{
    public static new GameController Instance { get => (GameController)BaseGameController.Instance; }
    [SerializeField] private float showDelay = 2f;
    [SerializeField] private float exitDelay = 8f;

    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private RawImage renderImage;

    InputMaster controls;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        renderImage.gameObject.SetActive(false);


        controls = new InputMaster();
        controls.UI.Any.performed += context => {
            ExitSplashScreen();
        };

        StartCoroutine(GenericUtils.ExecuteDelayed(() => {
            renderImage.gameObject.SetActive(true);
            videoPlayer.Play();
        }, showDelay));
        StartCoroutine(GenericUtils.ExecuteDelayed(() => {
            ExitSplashScreen();
        }, exitDelay + showDelay));

    }


    public void ExitSplashScreen()
    {
        SceneController.Instance.LoadMainMenuScene();
    }


    public void OnEnable()
    {
        controls.Enable();
    }
    public void OnDisable()
    {
        controls.Disable();
    }

    public override void LockPlayerControl()
    {
        throw new System.NotImplementedException();
    }

    public override void UnlockPlayerControl()
    {
        throw new System.NotImplementedException();
    }
}
