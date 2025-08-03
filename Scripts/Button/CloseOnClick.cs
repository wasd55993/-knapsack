using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseOnClick : MonoBehaviour
{
    public void Backpack_onClick()
    {
        GameManager.Instance.ToForging();
    }
    public void Forging_onClick()
    { 
        GameManager.Instance.ToBackpack();
    }
}
