using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RankSystem : MonoBehaviour
{
    [Header("关卡")]
    public int level;
    public Transform transition;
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
    public Transform lightStarConditions;

    public bool GameOver = false;
    public bool isWin = false;
    int score = 0;
    bool isRank = true;
    Transform ball;
    void Start()
    {
        ball = GameObject.FindGameObjectWithTag("Ball").transform;
        transition.GetComponent<Transition>().rankSystem = this;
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
        lightStarConditions.GetChild(1).GetChild(0).GetComponent<Text>().text = timeLimit.ToString("F0") + "s内通关游戏";
    }

    void Update()
    {
        if (!GameOver)
            timer += Time.deltaTime;
        else
        {
            if (ball.GetComponent<Rigidbody2D>())
                Destroy(ball.GetComponent<Rigidbody2D>());
        }
        //结算
        if (GameOver && isRank)
        {
            isRank = false;
            rankPanel.SetActive(true);
            if (isWin)
            {
                score++;
                lightStarConditions.GetChild(0).GetComponent<Image>().sprite = lightStar;
                if (collectNum == collectAllNum)
                {
                    score++;
                    lightStarConditions.GetChild(2).GetComponent<Image>().sprite = lightStar;
                }
                if (timer <= timeLimit)
                {
                    score++;
                    lightStarConditions.GetChild(1).GetComponent<Image>().sprite = lightStar;
                }
                //亮星
                for (int i = 0; i < score; i++)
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
