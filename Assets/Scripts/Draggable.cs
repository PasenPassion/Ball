using UnityEngine;
using UnityEngine.EventSystems;

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 originalPosition;
    private Transform draggedTransform;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (Input.touchCount > 1) // 如果当前有双指触摸，直接返回  
            return;
        originalPosition = transform.position; // 存储原始位置  
        draggedTransform = transform; // 设置拖动的物体  
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (draggedTransform != null)
        {
            // 将屏幕坐标转换为世界坐标  
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(eventData.position);
            touchPosition.z = 0; // 在2D空间中，确保z轴为0  
           
            // 更新物体的位置  
            draggedTransform.position = touchPosition;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        draggedTransform = null; // 清空拖动物体  
    }
}
