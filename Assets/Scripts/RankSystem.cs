using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RankSystem : MonoBehaviour
{
    [Header("关卡")]
    public int level;
    float timer;
    [Header("时限")]
    public float timeLimit = 10f;
    public int collectNum = 0;
    public int collectAllNum;
    public Transform collectRoot;
    public Transform bounderRoot;
    public Transform spikeRoot;

    public Transform EndPoint;

    public Sprite lightStar;
    public GameObject rankPanel;
    public List<GameObject> stars;
    public Transform LevelText_1;
    public Transform LevelText_2;
    public Transform dialogRoot;

    public bool GameOver = false;
    public bool isWin = false;
    int score = 0;
    bool isRank = true;
    void Start()
    {
        LevelText_1.GetComponent<Text>().text = "level " + level;
        LevelText_2.GetComponent<Text>().text = "level " + level;
        collectAllNum = collectRoot.childCount;
        foreach (Transform child in collectRoot)
        {
            child.GetComponent<Triggers>().rankSystem = this;
        }
        foreach (Transform child in bounderRoot)
        {
            child.GetComponent<Triggers>().rankSystem = this;
        }
        foreach (Transform child in spikeRoot)
        {
            child.GetComponent<Triggers>().rankSystem = this;
        }
        EndPoint.GetComponent<Triggers>().rankSystem = this;
    }

    void Update()
    {
        if (!GameOver)
            timer += Time.deltaTime;
        //结算
        if (GameOver && isRank)
        {
            isRank = false;
            rankPanel.SetActive(true);
            if (isWin)
            {
                score++;
                if (collectNum == collectAllNum)
                {
                    score++;
                }
                if (timer <= timeLimit)
                {
                    score++;
                }
                for (int i = 0; i < score - 1; i++)
                {
                    stars[i].GetComponent<Image>().sprite = lightStar;
                }
                dialogRoot.GetChild(0).gameObject.SetActive(true);

            }
            else
            {
                dialogRoot.GetChild(1).gameObject.SetActive(true);
            }
        }
    }
}
