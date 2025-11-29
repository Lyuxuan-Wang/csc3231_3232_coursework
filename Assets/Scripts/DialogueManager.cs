using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    public TextMeshProUGUI dialogueTxt;
    public GameObject diaPanel;
    private float _lastDialogueTime;
    private Coroutine activeDiaCor;

    public void Awake()
    {
        Instance = this;
        diaPanel.SetActive(false);
    }
    public void ShowDialog(float duration, string dialogue)
    {
        //if(Time.time - _lastDialogueTime < duration) return;
        _lastDialogueTime = Time.time;
        if(activeDiaCor != null) StopCoroutine(activeDiaCor);

        dialogueTxt.text = dialogue;
        diaPanel.SetActive(true);

        activeDiaCor = StartCoroutine(HideDialogAfterDelay(duration));
    }
    private IEnumerator HideDialogAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);

        if(diaPanel) diaPanel.SetActive(false);
        dialogueTxt.text = string.Empty;
        activeDiaCor = null;
    }
}
