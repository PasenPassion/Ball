using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Triggers : MonoBehaviour
{
    //1收集物2终点3边界
    public int index;
    public RankSystem rankSystem;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            if (index == 1)
            {
                gameObject.SetActive(false);
                rankSystem.collectNum++;
            }
            else if (index == 2)
            {
                rankSystem.GameOver = true;
                rankSystem.isWin = true;
            }
            else if (index == 3)
            {
                rankSystem.GameOver = true;
                rankSystem.isWin = false;
            }
        }
    }
}
