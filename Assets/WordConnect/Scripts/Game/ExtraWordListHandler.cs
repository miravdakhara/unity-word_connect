using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WordConnect;
using UnityEngine.UI;
using BBG;

public class ExtraWordListHandler : Popup
{
    public GameObject wordPrefeb;
    public GameObject wordParent;
    public GameObject noBonusWord;

    private List<GameObject> extraWordsList = new List<GameObject>();

    GameController gameController;

    private void Awake()
    {
        gameController = FindObjectOfType<GameController>();
    }

    private void OnEnable()
    {
        foreach (GameObject item in extraWordsList)
        {
            Destroy(item);
        }
        extraWordsList.Clear();
        List<string> allWords = new List<string>();
        allWords = gameController.CurrentActiveLevel.levelSaveData.extraWordsList;
        Debug.Log(allWords.Count);

        if (allWords.Count > 0 )
        {
            noBonusWord.SetActive(false);
        }
        else
        {
            noBonusWord.SetActive(true);
        }
        for (int i = 0; i < allWords.Count; i++)
        {
            GameObject word = Instantiate(wordPrefeb, wordParent.transform);
            word.transform.GetChild(0).GetComponent<Text>().text = allWords[i];
            extraWordsList.Add(word);
        }
    }

}
