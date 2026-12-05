using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MenuWindowTitle : Shared.Singleton<MenuWindowTitle>
{
    [SerializeField] private float resetTitleDelay;
    [SerializeField] private TextMeshProUGUI titleText;

    private Animator _animator;

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        _animator = GetComponent<Animator>();
    }

    public void ResetTitle(string title)
    {
        if(title == titleText.text) {
            return;
        }
        bool isHidden = _animator.GetCurrentAnimatorStateInfo(0).IsName("Hidden");

        if (isHidden) {
            _animator.SetTrigger("SHOW");
            titleText.text = title;
        } else {

            _animator.SetTrigger("HIDE");
            _animator.SetTrigger("SHOW");
            StartCoroutine(Shared.GenericUtils.ExecuteDelayed(() => {
                titleText.text = title;
            }, resetTitleDelay));
        }
    }

}
