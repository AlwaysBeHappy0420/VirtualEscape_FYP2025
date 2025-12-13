using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour
{
    [SerializeField] GameObject Pages;
    [SerializeField] Button CloseButton;
    [SerializeField] TMP_Text CurrentPageText;
    [SerializeField] Button NextButton;
    [SerializeField] Button PrevButton;
    [SerializeField] Button LevelButton;

    [SerializeField] Sprite GreyDot;
    [SerializeField] Sprite WhiteDot;
    [SerializeField] Image bonus;
    List<GameObject> LevelsPages = new();
    
    int currentPage = 0;
    
    [SerializeField] Sprite[] LevelImages = new Sprite[9];

    string[] LevelText = {"Tutorial",
            "Level1Stage1",
            "Level1Stage2",
            "Level1Stage3",
            "Level2Stage1",
            "Level2Stage2",
            "Level2Stage3",
            "Level3Stage1",
            "Level3Stage2"};

    string [] LevelNameText =
    {
        "Tutorial",
        "Level 1-1 ",
        "Level 1-2",
        "Level 1-3",
        "Level 2-1",
        "Level 2-2",
        "Level 2-3",
        "Level 3-1",
        "Level 3-2"
    };
    void Start()
    {
        CloseButton.onClick.AddListener(()=> ClosePage());
        NextButton.onClick.AddListener(()=> NextPage());
        PrevButton.onClick.AddListener(()=> PrevPage());
        LevelButton.onClick.AddListener(()=> LoadLevel());

        currentPage = 0;
        for(int i = 0;i<=GameSaveData.GameProgression;i++) //Level Counts
        {
            LevelsPages.Add(Instantiate(Resources.Load<GameObject>("New/Prefabs/UI_Prefabs/Page"), Pages.transform));

            if(i == currentPage) LevelsPages[i].GetComponent<Image>().sprite = WhiteDot;
            else LevelsPages[i].GetComponent<Image>().sprite = GreyDot;
        }

        PrevButton.gameObject.SetActive(false);
        if(GameSaveData.GameProgression <= 0)
        NextButton.gameObject.SetActive(false);
        else
        NextButton.gameObject.SetActive(true);
        CurrentPageText.text = LevelNameText[currentPage];
        
        LevelButton.image.sprite = LevelImages[currentPage];
        if(LevelText[currentPage] == "Tutorial") 
        {
            bonus.gameObject.SetActive(false);
            return;
        }
        bonus.gameObject.SetActive(true);
        if(GameSaveData.CollectedSkull.Contains(LevelText[currentPage])) bonus.color = new Color(1,1,1,1);
        else  bonus.color = new Color(0,0,0,1);
        
        
    }

    void ClosePage()
    {
        Destroy(this.gameObject);
    }

    void NextPage()
    {
        currentPage++;
        PrevButton.gameObject.SetActive(true);
        LevelButton.image.sprite = LevelImages[currentPage];
        if(currentPage == GameSaveData.GameProgression)
        {
            NextButton.gameObject.SetActive(false);

        }

        CurrentPageText.text = LevelNameText[currentPage];
        for(int i = 0;i<=GameSaveData.GameProgression;i++) //Level Counts
        {
            if(i == currentPage) LevelsPages[i].GetComponent<Image>().sprite = WhiteDot;
            else LevelsPages[i].GetComponent<Image>().sprite = GreyDot;
        }
        if(LevelText[currentPage] == "Tutorial") 
        {
            bonus.gameObject.SetActive(false);
            return;
        }
        bonus.gameObject.SetActive(true);
        if(GameSaveData.CollectedSkull.Contains(LevelText[currentPage])) bonus.color = new Color(1,1,1,1);
        else  bonus.color = new Color(0,0,0,1);
    }

    void PrevPage()
    {
        currentPage--;
                    NextButton.gameObject.SetActive(true);
        LevelButton.image.sprite = LevelImages[currentPage];
        if(currentPage == 0)
        {
            PrevButton.gameObject.SetActive(false);
        }

        CurrentPageText.text = LevelNameText[currentPage];
        for(int i = 0;i<=GameSaveData.GameProgression;i++) //Level Counts
        {
            if(i == currentPage) LevelsPages[i].GetComponent<Image>().sprite = WhiteDot;
            else LevelsPages[i].GetComponent<Image>().sprite = GreyDot;
        }
        if(LevelText[currentPage] == "Tutorial") 
        {
            bonus.gameObject.SetActive(false);
            return;
        }
        bonus.gameObject.SetActive(true);
        if(GameSaveData.CollectedSkull.Contains(LevelText[currentPage])) bonus.color = new Color(1,1,1,1);
        else  bonus.color = new Color(0,0,0,1);
    }

    void LoadLevel()
    {
        SceneManager.LoadScene(LevelText[currentPage]);
    }

}
