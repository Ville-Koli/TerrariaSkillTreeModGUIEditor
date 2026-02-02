using System;
using UnityEngine;
using UnityEngine.UIElements;

public class DragZoomArgs : EventArgs
{
    private Vector2 deltaMouse;
    private float scalar;
    private Vector2 panned;
    public DragZoomArgs(float scalar, Vector2 panned, Vector2 deltaMouse)
    {
        this.deltaMouse = deltaMouse;
        this.scalar = scalar;
        this.panned = panned;
    }

    public float GetScalar() => scalar;
    public Vector2 GetPanned() => panned;
    public Vector2 GetDeltaMouse() => deltaMouse;
}

public class DragAndZoomModifier : MonoBehaviour
{
    public event EventHandler<DragZoomArgs> UpdateElements;
    [SerializeField] private UIDocument document;
    [SerializeField] private string element = "skilltree";
    [SerializeField] private float maxScalar = 3;
    [SerializeField] private float minScalar = 0.3f;
    [SerializeField] private float scalar = 1;
    private VisualElement nodeHolder;
    public bool dragging = false;
    public bool canDrag = true;
    public Vector3 onClickedPosition = Vector2.zero;
    public Vector2 panned = Vector3.zero;

    public (float scalar, Vector2 panned) GetData() => (scalar, panned);

    public void DisableDragging()
    {
        dragging = false;
    }
    public void EnableDragging()
    {
        dragging = true;
    }
    public void AllowDragging()
    {
        canDrag = true;
    }
    public void DisallowDragging()
    {
        canDrag = false;
    }
    void Awake()
    {
        nodeHolder = document.rootVisualElement.Q<VisualElement>(element);

        nodeHolder.RegisterCallback<PointerDownEvent>((e) =>
        {
            if (canDrag)
            {
                dragging = true;
                onClickedPosition = e.localPosition;
            }
        });

        nodeHolder.RegisterCallback<PointerMoveEvent>((e) =>
        {
            if(canDrag && dragging)
                UpdateElements?.Invoke(this, new DragZoomArgs(scalar, panned, e.localPosition - onClickedPosition));  
        });

        nodeHolder.RegisterCallback<WheelEvent>((e) =>
        {
            Debug.Log("wheel");
            float newScalar = Mathf.Clamp(scalar - e.delta.y * 0.1f, minScalar, maxScalar);
            Vector2 baseMousePosition = (e.localMousePosition - panned)/scalar;
            Vector2 newMousePosition = newScalar * baseMousePosition + panned;
            scalar = newScalar;
            panned += e.localMousePosition - newMousePosition;

            if(canDrag && dragging)
                UpdateElements?.Invoke(this, new DragZoomArgs(scalar, panned, e.localMousePosition - (Vector2)onClickedPosition));
            else
                UpdateElements?.Invoke(this, new(scalar, panned, Vector3.zero));

        });

        nodeHolder.RegisterCallback<PointerUpEvent>((e) =>
        {
            if (dragging)
            {
                panned += (Vector2) e.localPosition - (Vector2) onClickedPosition;
            }
            dragging = false;
            canDrag = true;
        });
    }
}