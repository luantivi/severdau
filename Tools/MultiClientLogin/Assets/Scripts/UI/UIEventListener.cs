using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIEventListener : EventTrigger {

    public delegate void VoidDelegate(GameObject go);
    public delegate void VoidDelegate_1(GameObject go, PointerEventData eventData);
    public delegate void VoidDelegate_2(GameObject go, BaseEventData eventData);
    public delegate void VoidDelegate_3(GameObject go, AxisEventData eventData);
    
    // 用于只需要传递 GameObject的监听
    public VoidDelegate onBeginDrag;
    public VoidDelegate onDrag;
    public VoidDelegate onDrop;
    public VoidDelegate onEndDrag;
    public VoidDelegate onInitializePotentialDrag;
    public VoidDelegate onClick;
    public VoidDelegate onDown;
    public VoidDelegate onEnter;
    public VoidDelegate onExit;
    public VoidDelegate onUp;
    public VoidDelegate onScroll;

    public VoidDelegate onCancel;
    public VoidDelegate onDeselect;
    public VoidDelegate onSelect;
    public VoidDelegate onSubmit;
    public VoidDelegate onUpdateSelected;

    public VoidDelegate onMove;

    // 以下用于需要传递 GameObject和EventData的监听
    public VoidDelegate_1 onBeginDragWithData;
    public VoidDelegate_1 onDragWithData;
    public VoidDelegate_1 onDropWithData;
    public VoidDelegate_1 onEndDragWithData;
    public VoidDelegate_1 onInitializePotentialDragWithData;
    public VoidDelegate_1 onClickWithData;
    public VoidDelegate_1 onDownWithData;
    public VoidDelegate_1 onEnterWithData;
    public VoidDelegate_1 onExitWithData;
    public VoidDelegate_1 onUpWithData;
    public VoidDelegate_1 onScrollWithData;

    public VoidDelegate_2 onCancelWithData;
    public VoidDelegate_2 onDeselectWithData;
    public VoidDelegate_2 onSelectWithData;
    public VoidDelegate_2 onSubmitWithData;
    public VoidDelegate_2 onUpdateSelectedWithData;

    public VoidDelegate_3 onMoveWithData;

    private ScrollRect rect;
    private UIEventListener rectEventListener;

    private bool isDragBegin;
    private Vector3 dragStartPos = Vector3.zero;

    public static UIEventListener Get(GameObject go)
    {
        UIEventListener listener = go.GetComponent<UIEventListener>();
        if (listener == null)
        {
            listener = go.AddComponent<UIEventListener>();
        }
        return listener;
    }

    void Start()
    {

    }

    /// <summary>
    /// 在ScrollView中使用EventTrigger会影响拖拽事件，需要调用此方法设置ScrollRect恢复拖拽事件
    /// </summary>
    /// <param name="rect"></param>
    public void SetScrollRect(ScrollRect rect)
    {
        this.rect = rect;
        rectEventListener = rect.GetComponent<UIEventListener>();
    }

    public void SetScrollRect(GameObject scrollView)
    {
        if (scrollView == null) return;
        rect = scrollView.GetComponent<ScrollRect>();
    }

    public void ClearScrollRect()
    {
        if(rect != null)
        {
            rect = null;
        }
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if(onBeginDrag != null)
        {
            onBeginDrag(gameObject);
        }

        if (onBeginDragWithData != null)
        {
            onBeginDragWithData(gameObject, eventData);
        }
        if (rect != null)
        {
            isDragBegin = true;
            dragStartPos = eventData.position;
            rect.OnBeginDrag(eventData);
            if (rectEventListener != null)
            {
                rectEventListener.OnBeginDrag(eventData);
            }
        }
    }
    public override void OnCancel(BaseEventData eventData)
    {
        if (onCancel != null)
        {
            onCancel(gameObject);
        }

        if (onCancelWithData != null)
        {
            onCancelWithData(gameObject, eventData);
        }
    }

    public override void OnDeselect(BaseEventData eventData)
    {
        if (onDeselect != null)
        {
            onDeselect(gameObject);
        }

        if (onDeselectWithData != null)
        {
            onDeselectWithData(gameObject, eventData);
        }
    }
    public override void OnDrag(PointerEventData eventData)
    {
        if (onDrag != null)
        {
            onDrag(gameObject);
        }

        if (onDragWithData != null)
        {
            onDragWithData(gameObject, eventData);
        }

        if (rect != null)
        {
            rect.OnDrag(eventData);
            if (rectEventListener != null)
            {
                rectEventListener.OnDrag(eventData);
            }
        }
    }
    public override void OnDrop(PointerEventData eventData)
    {
        if (onDrop != null)
        {
            onDrop(gameObject);
        }

        if (onDropWithData != null)
        {
            onDropWithData(gameObject, eventData);
        }
    }
    public override void OnEndDrag(PointerEventData eventData)
    {
        if (onEndDrag != null)
        {
            onEndDrag(gameObject);
        }

        if (onEndDragWithData != null)
        {
            onEndDragWithData(gameObject, eventData);
        }

        if (rect != null)
        {
            rect.OnEndDrag(eventData);
            if(rectEventListener != null)
            {
                rectEventListener.OnEndDrag(eventData);
            }
        }
        isDragBegin = false;
        dragStartPos = Vector3.zero;
    }
    public override void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if (onInitializePotentialDrag != null)
        {
            onInitializePotentialDrag(gameObject);
        }

        if (onInitializePotentialDragWithData != null)
        {
            onInitializePotentialDragWithData(gameObject, eventData);
        }

        if (rect != null)
        {
            rect.OnInitializePotentialDrag(eventData);
        }
    }
    public override void OnMove(AxisEventData eventData)
    {
        if (onMove != null)
        {
            onMove(gameObject);
        }

        if (onMoveWithData != null)
        {
            onMoveWithData(gameObject, eventData);
        }
    }
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (isDragBegin && (Mathf.Abs(dragStartPos.x - eventData.position.x) > 10f || Mathf.Abs(dragStartPos.y - eventData.position.y) > 10f))
        {
            isDragBegin = false;
            dragStartPos = Vector3.zero;
            return;
        }
        if (onClick != null)
        {
            onClick(gameObject);
        }
        if (onClickWithData != null)
        {
            onClickWithData(gameObject, eventData);
        }

        isDragBegin = false;
        dragStartPos = Vector3.zero;
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (onDown != null)
        {
            onDown(gameObject);
        }

        if (onDownWithData != null)
        {
            onDownWithData(gameObject, eventData);
        }
    }
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (onEnter != null)
        {
            onEnter(gameObject);
        }

        if (onEnterWithData != null)
        {
            onEnterWithData(gameObject, eventData);
        }
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        if (onExit != null)
        {
            onExit(gameObject);
        }

        if (onExitWithData != null)
        {
            onExitWithData(gameObject, eventData);
        }
    }
    public override void OnPointerUp(PointerEventData eventData)
    {
        if (onUp != null)
        {
            onUp(gameObject);
        }

        if (onUpWithData != null)
        {
            onUpWithData(gameObject, eventData);
        }
    }
    public override void OnScroll(PointerEventData eventData)
    {
        if (onScroll != null)
        {
            onScroll(gameObject);
        }

        if (onScrollWithData != null)
        {
            onScrollWithData(gameObject, eventData);
        }

        if (rect != null)
        {
            rect.OnScroll(eventData);
        }
    }
    public override void OnSelect(BaseEventData eventData)
    {
        if (onSelect != null)
        {
            onSelect(gameObject);
        }

        if (onSelectWithData != null)
        {
            onSelectWithData(gameObject, eventData);
        }
    }
    public override void OnSubmit(BaseEventData eventData)
    {
        if (onSubmit != null)
        {
            onSubmit(gameObject);
        }

        if (onSubmitWithData != null)
        {
            onSubmitWithData(gameObject, eventData);
        }
    }
    public override void OnUpdateSelected(BaseEventData eventData)
    {
        if (onUpdateSelected != null)
        {
            onUpdateSelected(gameObject);
        }

        if (onUpdateSelectedWithData != null)
        {
            onUpdateSelectedWithData(gameObject, eventData);
        }
    }
}
