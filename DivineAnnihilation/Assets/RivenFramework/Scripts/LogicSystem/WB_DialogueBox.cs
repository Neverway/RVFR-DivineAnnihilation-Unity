//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes: This is currently CorGeo specific, it should be adopted into the framework
// Reference: https://youtu.be/1qbjmb_1hV4
//
//=============================================================================

using System;
using System.Collections;
using TMPro;
using UnityEngine;
using Neverway;
using Neverway.Framework.PawnManagement;

namespace Neverway.Framework.LogicSystem
{
    public class WB_DialogueBox : MonoBehaviour
    {
        //=-----------------=
        // Public Variables
        //=-----------------=
        public DialogueEvent dialogueEvent;
        public float printSpeed = 0.05f;
        public bool autoProgress;


        //=-----------------=
        // Private Variables
        //=-----------------=
        private int currentIndex;
        private string currentText;


        //=-----------------=
        // Reference Variables
        //=-----------------=
        [SerializeField] private TMP_Text name;
        [SerializeField] private TMP_Text dialogue;


        //=-----------------=
        // Mono Functions
        //=-----------------=
        private void Start()
        {
        }


        //=-----------------=
        // Internal Functions
        //=-----------------=
        public void PrintFrame()
        {
            name.text = dialogueEvent.dialogue[currentIndex].name;
            StartCoroutine(ShowText());
        }

        private IEnumerator ShowText()
        {
            for (int i = 0; i < dialogueEvent.dialogue[currentIndex].text.Length; i++)
            {
                currentText = dialogueEvent.dialogue[currentIndex].text.Substring(0, i + 1);
                dialogue.text = currentText;
                yield return new WaitForSeconds(printSpeed / dialogueEvent.dialogue[currentIndex].textSpeed);
            }
            dialogueEvent.dialogue[currentIndex].OnCompleted.Invoke();

            if (autoProgress)
            {
                StartCoroutine(NextFrame());
            }
        }

        public IEnumerator NextFrame()
        {
            yield return new WaitForSeconds(dialogueEvent.dialogue[currentIndex].endDelay);
            if (dialogueEvent.dialogue.Count - 1 == currentIndex)
            {
                Destroy(gameObject);
            }
            else
            {
                currentIndex++;
                PrintFrame();
            }
        }

        public void QuickNextFrame()
        {
            if (dialogueEvent.dialogue.Count - 1 == currentIndex)
            {
                Destroy(gameObject);
            }
            else
            {
                currentIndex++;
                PrintFrame();
            }
        }


        //=-----------------=
        // External Functions
        //=-----------------=
    }
}