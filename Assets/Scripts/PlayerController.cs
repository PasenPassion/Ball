using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    GameObject targetObject;
    GameObject WindEffect;
    GameObject Ball;
    Animator ZhuanAnimator;
    AreaEffector2D areaEffector2D;
    [SerializeField] private float minForceMagnitude = 12f;
    [SerializeField] private float maxForceMagnitude = 22f;
    [SerializeField] private float minAnimationSpeed = 1f;
    [SerializeField] private float maxAnimationSpeed = 2f;
    public float distance;
    private Collider2D ButtonCollider;
    LayerMask mask;
    bool isOpen;
    [SerializeField] private float a;   //调节左右两个射线源点的纵坐标
    void Start()
    {
        Ball = GameObject.FindWithTag("Ball");
        WindEffect = transform.Find("WindEffect").gameObject;
        ZhuanAnimator = transform.Find("Zhuan").GetComponent<Animator>();
        areaEffector2D = WindEffect.GetComponent<AreaEffector2D>();
        areaEffector2D.forceMagnitude = minForceMagnitude;
        ZhuanAnimator.speed = minAnimationSpeed;

        ButtonCollider = transform.Find("Button").GetComponent<Collider2D>();
        mask = ~LayerMask.GetMask("Fan");
    }
    Vector2 Rotate(Vector2 point)
    {

        float angle = transform.eulerAngles.z;

        float radian = angle * Mathf.Deg2Rad;

        float newX = point.x * Mathf.Cos(radian) - point.y * Mathf.Sin(radian);
        float newY = point.x * Mathf.Sin(radian) + point.y * Mathf.Cos(radian);

        return new Vector3(newX, newY, 0);
    }
    void Update()
    {

        HandleTouches();
        if (isOpen)
        {
            Test();   //当打开时判断风力效果是否生效
        }
    }
    void Test()
    {
        Vector2 Direction1 = this.transform.position - Ball.transform.position;
        Vector2 CToLDir = -new Vector2(GetComponent<Collider2D>().bounds.size.x / 2, 0);
        Vector2 CToRDir = new Vector2(GetComponent<Collider2D>().bounds.size.x / 2, 0);
        Vector2 newCToLDir = Rotate(CToLDir);
        Vector2 newCToRDir = Rotate(CToRDir);
        Vector3 LeftFinalPos = new Vector2(transform.position.x, transform.position.y) + newCToLDir;
        LeftFinalPos.y += a;
        Vector3 RightFinalPos = new Vector2(transform.position.x, transform.position.y) + newCToRDir;
        RightFinalPos.y += a;
        RaycastHit2D hit1 = Physics2D.Raycast(transform.position, Direction1, distance, mask);
        Vector2 Direction2 = Ball.transform.position - LeftFinalPos;
        Vector2 Direction3 = Ball.transform.position - RightFinalPos;
        RaycastHit2D hit2 = Physics2D.Raycast(LeftFinalPos, Direction2, distance, mask);
        RaycastHit2D hit3 = Physics2D.Raycast(RightFinalPos, Direction3, distance, mask);
        List<RaycastHit2D> hit2Ds = new List<RaycastHit2D> { hit1, hit2, hit3 };
        //Debug.Log("newCToLDir " + newCToLDir + "newCToRDir " + newCToRDir);
        //Debug.Log(this.name + " LeftPos" + LeftFinalPos + " RightPos" + RightFinalPos);
        //Debug.Log("Direction2 " + Direction2 + "Direction3 " + Direction3);
        bool hitTile = false;

        foreach (RaycastHit2D hit in hit2Ds)
        {
            if (hit.collider != null)
            {
                if (hit.collider.gameObject.CompareTag("Tile"))
                {
                    hitTile = true;

                }
            }

        }

        if (hitTile)
        {
            WindEffect.SetActive(false);
        }
        else
        {
            WindEffect.SetActive(true);
            areaEffector2D.forceMagnitude = minForceMagnitude;
        }
    }

    private float MapForceToSpeed(float forceMagnitude)
    {

        float t = Mathf.InverseLerp(minForceMagnitude, maxForceMagnitude, forceMagnitude);
        return Mathf.Lerp(minAnimationSpeed, maxAnimationSpeed, t);
    }

    private void HandleTouches()
    {

        int touchCount = Input.touchCount;

        if (touchCount == 1) // 单指点击  
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, Camera.main.nearClipPlane));
            touchPosition.z = 0;

            if (touch.phase == TouchPhase.Began && ButtonCollider.OverlapPoint(touchPosition))
            {

                if (!ZhuanAnimator.GetBool("isPoke"))
                {
                    ZhuanAnimator.SetBool("isPoke", true);
                    AudioManager.Instance.PlaySfx("tap_fan");

                    isOpen = true;
                    Debug.Log(isOpen);
                }
                else
                {
                    ZhuanAnimator.SetBool("isPoke", false);
                    WindEffect.SetActive(false);
                    AudioManager.Instance.PlaySfx("tap_fan");

                    areaEffector2D.forceMagnitude = minForceMagnitude;
                    ZhuanAnimator.speed = minAnimationSpeed;
                    isOpen = false;
                    Debug.Log(isOpen);
                }
            }

        }


        if (touchCount == 2 && isOpen) //双指调节风力大小
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);
            Vector3 touch0Position = Camera.main.ScreenToWorldPoint(new Vector3(touch0.position.x, touch0.position.y, Camera.main.nearClipPlane));
            Vector3 touch1Position = Camera.main.ScreenToWorldPoint(new Vector3(touch1.position.x, touch1.position.y, Camera.main.nearClipPlane));

            // Check if both touches are within the collider  
            if (GetComponent<Collider2D>().OverlapPoint(touch0Position) && GetComponent<Collider2D>().OverlapPoint(touch1Position))
            {
                if (touch0.phase == TouchPhase.Moved || touch1.phase == TouchPhase.Moved)
                {
                    float previousDistance = (touch0.position - touch0.deltaPosition).magnitude - (touch1.position - touch1.deltaPosition).magnitude;
                    float currentDistance = (touch0.position - touch1.position).magnitude;

                    float scaleFactor = currentDistance / previousDistance;
                    if (scaleFactor > 1)
                    {
                        areaEffector2D.forceMagnitude = Mathf.Clamp(areaEffector2D.forceMagnitude + 0.5f, minForceMagnitude, maxForceMagnitude);
                    }
                    else if (scaleFactor < 1)
                    {
                        areaEffector2D.forceMagnitude = Mathf.Clamp(areaEffector2D.forceMagnitude - 0.5f, minForceMagnitude, maxForceMagnitude);
                    }

                    ZhuanAnimator.speed = MapForceToSpeed(areaEffector2D.forceMagnitude);

                    //Debug.Log("当前力大小: " + areaEffector2D.forceMagnitude + ", 当前动画速度: " + ZhuanAnimator.speed);
                }
            }
        }
    }
}