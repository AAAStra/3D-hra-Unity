using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogDisplayer : MonoBehaviour
{
    public bool IsInDialog => dialogCanvas.enabled;

    [SerializeField] private Canvas dialogCanvas;

    [SerializeField] private TMP_Text dialogHeader;
    [SerializeField] private TMP_Text dialogContent;

    private string[] dialogTexts;
    private int curDialogInd;

    private NPCDialog curNPC;

    public static DialogDisplayer Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }


    private void Start()
    {
        dialogCanvas.enabled = false;
    }

    public void StartDialog(NPCDialog npc)
    {
        Debug.Log("хочу грибы");
        dialogCanvas.enabled = true;
        curDialogInd = 0;

        dialogHeader.text = npc.Dialog.Name;
        dialogTexts = npc.Dialog.Texts;
        dialogContent.text = dialogTexts[curDialogInd];

        curNPC = npc;
        curNPC.UpdateDialigStatus(true);
        curNPC.SetAnimation(curDialogInd);

        Cursor.lockState = CursorLockMode.None;
    }

    public void NextDialog()
    {
        curDialogInd++;

        if(curDialogInd >= dialogTexts.Length)
        {
            CloseDialog();
            return;
        }

       dialogContent.text = dialogTexts[curDialogInd];
       curNPC.SetAnimation(curDialogInd);

    }

    public void CloseDialog()
    {
        if (curNPC)
            curNPC.UpdateDialigStatus(false);

        dialogCanvas.enabled = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
