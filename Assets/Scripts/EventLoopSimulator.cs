
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EventLoopSimulator : MonoBehaviour
{
    public static System.Action<int> OnStepChanged;
    public TMP_Text outputText;

    public Button playButton;
    public Button nextButton;
    public Button previousButton;
    public Button resetButton;

    private int currentStep = -1;
    private Coroutine playRoutine;

    private string[] steps =
    {
        "Console Output:\nStart\n\nStep 1: console.log(\"Start\") executes on the Call Stack.",

        "Console Output:\nStart\nEnd\n\nStep 2: console.log(\"End\") executes. The timer is registered with Web APIs.",

        "Console Output:\nStart\nEnd\n\nStep 3: The 2-second timer finishes. The callback becomes eligible and enters the Callback Queue.",

        "Console Output:\nStart\nEnd\n\nStep 4: The Call Stack is empty. The Event Loop moves the callback onto the Call Stack.",

        "Console Output:\nStart\nEnd\nHello\n\nStep 5: The callback executes and prints Hello."
    };

    void Start()
    {
        playButton.onClick.AddListener(Play);
        nextButton.onClick.AddListener(Next);
        previousButton.onClick.AddListener(Previous);
        resetButton.onClick.AddListener(ResetSimulation);

        ShowCurrentStep();
    }

    public void Next()
    {
        StopPlaying();

        if (currentStep < steps.Length - 1)
        {
            currentStep++;
            ShowCurrentStep();
        }
    }

    public void Previous()
    {
        StopPlaying();

        if (currentStep > 0)
        {
            currentStep--;
            ShowCurrentStep();
        }
        else if (currentStep == 0)
        {
            currentStep = -1;
            ShowCurrentStep();
        }
    }

    public void ResetSimulation()
    {
        StopPlaying();
        currentStep = -1;
        ShowCurrentStep();
    }

    public void Play()
    {
        if (playRoutine == null)
        {
            playRoutine = StartCoroutine(PlaySteps());
        }
    }

    IEnumerator PlaySteps()
    {
        while (currentStep < steps.Length - 1)
        {
            yield return new WaitForSeconds(1.5f);

            currentStep++;
            ShowCurrentStep();
        }

        playRoutine = null;
    }

    void StopPlaying()
    {
        if (playRoutine != null)
        {
            StopCoroutine(playRoutine);
            playRoutine = null;
        }
    }

    void ShowCurrentStep()
    {
        if (currentStep == -1)
        {
            outputText.text =
                "Console Output:\n\nWaiting to execute...";
        }
        else
        {
            outputText.text = steps[currentStep];
        }
        OnStepChanged?.Invoke(currentStep);
    }

}
