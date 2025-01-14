using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    GameObject targetObject;
    GameObject WindEffect;
    GameObject Ball;
    Animator ZhuanAnimator;
    AreaEffector2D areaEffector2D;
    private float minForceMagnitude;
    private float maxForceMagnitude ;
    [SerializeField] private float minAnimationSpeed = 0.5f;
    [SerializeField] private float maxAnimationSpeed = 2.5f;
    private float width;
    private float height;
    private Collider2D ButtonCollider;
    Image WindEffectImage;
    public GameObject ImageBackGround;
    LayerMask mask;
    bool isOpen;
    [SerializeField] private float a;
    [SerializeField] private float b;
    [SerializeField] private float c;
    void Start()
    {
        Ball = GameObject.FindWithTag("Ball");
        WindEffect = transform.Find("WindEffect").gameObject;
        ZhuanAnimator = transform.Find("Zhuan").GetComponent<Animator>();
        areaEffector2D = WindEffect.GetComponent<AreaEffector2D>();
        //ImageBackGround = GameObject.Find("RankSystem/Rank/FanRange");
        WindEffectImage = ImageBackGround.transform.Find("Image").GetComponent<Image>();
        ZhuanAnimator.speed = minAnimationSpeed;
        ImageBackGround.SetActive(false);
        ButtonCollider = transform.Find("Button").GetComponent<Collider2D>();
        width = transform.Find("Body").GetComponent<SpriteRenderer>().bounds.size.x / 2;
        height = transform.Find("Body").GetComponent<SpriteRenderer>().bounds.size.y / 2;
        mask = LayerMask.GetMask("Ball", "Tile");
        minForceMagnitude = areaEffector2D.forceMagnitude;
        maxForceMagnitude = minForceMagnitude + 10;
    }
    Vector2 Rotate(Vector2 dir)
    {

        Vector3 rotatedDirection = transform.rotation * dir;

        Vector3 rotatedPoint = rotatedDirection + transform.position;

        return new Vector2(rotatedPoint.x, rotatedPoint.y);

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
        Vector3 LeftFinalPos = Rotate(new Vector2(-width + a, b));
        Vector3 RightFinalPos = Rotate(new Vector2(width - a, b));
        Vector3 CenterFinalPos = Rotate(new Vector2(0, height + c));
        Vector2 Direction1 = Ball.transform.position - CenterFinalPos;
        RaycastHit2D hit1 = Physics2D.Raycast(CenterFinalPos, Direction1, 20, mask);
        Vector2 Direction2 = Ball.transform.position - LeftFinalPos;
        Vector2 Direction3 = Ball.transform.position - RightFinalPos;
        RaycastHit2D hit2 = Physics2D.Raycast(LeftFinalPos, Direction2, 20, mask);
        RaycastHit2D hit3 = Physics2D.Raycast(RightFinalPos, Direction3, 20, mask);
        List<RaycastHit2D> hit2Ds = new List<RaycastHit2D> { hit1, hit2, hit3 };

        Debug.Log(this.name + " LeftPos" + LeftFinalPos + " RightPos" + RightFinalPos);
        Debug.Log("Direction2 " + Direction2 + "Direction3 " + Direction3);
        Vector2 FinalDir1 = Direction1.normalized * 20;
        Vector2 FinalDir2 = Direction2.normalized * 20;
        Vector2 FinalDir3 = Direction3.normalized * 20;
        Debug.DrawLine(CenterFinalPos, FinalDir1, Color.red);
        Debug.DrawLine(LeftFinalPos, FinalDir2, Color.green);
        Debug.DrawLine(RightFinalPos, FinalDir3, Color.blue);
        bool hitTile = false;

        foreach (RaycastHit2D hit in hit2Ds)
        {
            int index = hit2Ds.IndexOf(hit);
            if (hit.collider != null)
            {
                if (hit.collider.gameObject.CompareTag("Tile"))
                {
                    hitTile = true;

                }
                Debug.Log($"射线 {index} 碰撞到: {hit.collider.gameObject.name}");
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
                    ImageBackGround.SetActive(false);
                    isOpen = true;
                    
                }
                else
                {
                    ZhuanAnimator.SetBool("isPoke", false);
                    WindEffect.SetActive(false);
                    AudioManager.Instance.PlaySfx("tap_fan");

                    //areaEffector2D.forceMagnitude = minForceMagnitude;
                    //ZhuanAnimator.speed = minAnimationSpeed;
                    ImageBackGround.SetActive(false);
                    isOpen = false;
                   
                }
            }

        }


        if (touchCount == 2 && isOpen) //双指调节风力大小
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);
            Vector3 touch0Position = Camera.main.ScreenToWorldPoint(new Vector3(touch0.position.x, touch0.position.y, Camera.main.nearClipPlane));
            Vector3 touch1Position = Camera.main.ScreenToWorldPoint(new Vector3(touch1.position.x, touch1.position.y, Camera.main.nearClipPlane));

            if (GetComponent<Collider2D>().OverlapPoint(touch0Position) && GetComponent<Collider2D>().OverlapPoint(touch1Position))
            {
                ImageBackGround.SetActive(true);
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
                    WindEffectImage.fillAmount = Mathf.InverseLerp(minForceMagnitude, maxForceMagnitude, areaEffector2D.forceMagnitude);
                    Debug.Log("当前力大小: " + areaEffector2D.forceMagnitude + ", 当前动画速度: " + ZhuanAnimator.speed);
                }
            }
            else
            {
                ImageBackGround.SetActive(false); 
            }
        }
        else
        {
            ImageBackGround.SetActive(false); 
        }
    }
}