using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Shared
{
    public class MenuWindow : Shared.Window
    {
        public override void UnfocusChild(GameObject childGO)
        {
            throw new System.NotImplementedException();
        }

        protected override void OnClose()
        {
            gameObject.SetActive(false);
        }

        protected override void OnOpen()
        {
            gameObject.SetActive(true);
        }
    }
}