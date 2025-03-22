//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes:
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Neverway.Framework.PawnManagement;

namespace Neverway.Framework.LogicSystem
{
    public class Volume_LevelWarp : Volume
    {
        //=-----------------=
        // Public Variables
        //=-----------------=
        public Transform exitPosition;



        //=-----------------=
        // Private Variables
        //=-----------------=


        //=-----------------=
        // Reference Variables
        //=-----------------=
        private WorldLoader worldLoader;


        //=-----------------=
        // Mono Functions
        //=-----------------=
        private new void OnTriggerEnter2D(Collider2D _other)
        {
            if (_other.transform.parent.GetComponent<Pawn>())
            {
                _other.transform.parent.position = exitPosition.position;
            }
        }

        private new void OnTriggerEnter(Collider _other)
        {
            if (_other.GetComponent<Pawn>())
            {
                _other.transform.position = exitPosition.position;
            }
        }

        //=-----------------=
        // Internal Functions
        //=-----------------=


        //=-----------------=
        // External Functions
        //=-----------------=
    }
}