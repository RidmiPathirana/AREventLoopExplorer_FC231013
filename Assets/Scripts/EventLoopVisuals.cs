
using UnityEngine;

public class EventLoopVisuals : MonoBehaviour
{
    public Renderer callStack;
    public Renderer webAPIs;
    public Renderer callbackQueue;
    public Renderer eventLoop;

    public Color activeColor = Color.yellow;

    private Color callStackOriginal;
    private Color webAPIsOriginal;
    private Color callbackQueueOriginal;
    private Color eventLoopOriginal;

    void Start()
    {
        if (callStack != null)
            callStackOriginal = callStack.material.color;

        if (webAPIs != null)
            webAPIsOriginal = webAPIs.material.color;

        if (callbackQueue != null)
            callbackQueueOriginal = callbackQueue.material.color;

        if (eventLoop != null)
            eventLoopOriginal = eventLoop.material.color;

        ResetColors();
    }

    private void OnEnable()
    {
        EventLoopSimulator.OnStepChanged += UpdateVisuals;
    }

    private void OnDisable()
    {
        EventLoopSimulator.OnStepChanged -= UpdateVisuals;
    }

    void UpdateVisuals(int step)
    {
        ResetColors();

        switch (step)
        {
            case 0:
            case 4:
                SetActive(callStack);
                break;

            case 1:
                SetActive(webAPIs);
                break;

            case 2:
                SetActive(callbackQueue);
                break;

            case 3:
                SetActive(eventLoop);
                break;
        }
    }

    void SetActive(Renderer target)
    {
        if (target != null)
            target.material.color = activeColor;
    }

    void ResetColors()
    {
        if (callStack != null)
            callStack.material.color = callStackOriginal;

        if (webAPIs != null)
            webAPIs.material.color = webAPIsOriginal;

        if (callbackQueue != null)
            callbackQueue.material.color = callbackQueueOriginal;

        if (eventLoop != null)
            eventLoop.material.color = eventLoopOriginal;
    }
}
