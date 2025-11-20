using UnityEngine;
using UnityEngine.UI;

public class CustomerController : MonoBehaviour
{
    [Header("UniGif RawImages")]
    public RawImage upGif;
    public RawImage downGif;
    public RawImage leftGif;
    public RawImage rightGif;

    private RawImage currentGif;
    private Vector3 previousPosition;
    public float movementThreshold = 0.01f;

    void Start()
    {
        previousPosition = transform.position;

        // 시작 방향 기본 설정 (예: 아래쪽)
        SetGifVisible(downGif, true);
        currentGif = downGif;
    }

    void Update()
    {
        Vector3 delta = transform.position - previousPosition;

        if (Mathf.Abs(delta.x) > movementThreshold || Mathf.Abs(delta.y) > movementThreshold)
        {
            RawImage toShow = currentGif;

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                toShow = (delta.x > 0) ? rightGif : leftGif;
            }
            else
            {
                toShow = (delta.y > 0) ? upGif : downGif;
            }

            if (toShow != currentGif)
            {
                // 현재 GIF는 alpha 0, 새 GIF는 alpha 1
                if (currentGif != null) SetGifVisible(currentGif, false);
                SetGifVisible(toShow, true);
                currentGif = toShow;
            }
        }

        previousPosition = transform.position;
    }

    private void SetGifVisible(RawImage img, bool visible)
    {
        CanvasGroup cg = img.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = img.gameObject.AddComponent<CanvasGroup>();
        }
        cg.alpha = visible ? 1f : 0f;
        cg.blocksRaycasts = visible; // 필요시
    }
}








