using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndScreenHandler : MonoBehaviour
{
    private void Start()
    {
        SaveState.WipeMainSave();
    }

    void Update()
    {
        if (Input.anyKeyDown) {
            Application.Quit();
        }
    }
}
