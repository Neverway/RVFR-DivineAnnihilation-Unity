//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes:
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Neverway.Framework.PawnManagement;
using UnityEngine;

public class Cinemachine_AutoFindTarget : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private CinemachineVirtualCamera virtualCamera;
    private GameInstance gameInstance;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        virtualCamera = GetComponent<CinemachineVirtualCamera>();
        gameInstance = FindObjectOfType<GameInstance>();
    }

    private void Update()
    {
        if (!virtualCamera || !gameInstance)
        {
            virtualCamera = GetComponent<CinemachineVirtualCamera>();
            gameInstance = FindObjectOfType<GameInstance>();
            return;
        }
        if (!virtualCamera.Follow && gameInstance.localPlayerCharacter)
        {
            virtualCamera.Follow = gameInstance.localPlayerCharacter.gameObject.transform;
            gameObject.transform.position = gameInstance.localPlayerCharacter.gameObject.transform.position;
        }
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}
