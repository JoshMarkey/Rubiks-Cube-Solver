using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ManagerUI : MonoBehaviour
{
    [SerializeField] private CubeController cubeController;
    [SerializeField] private TextMeshProUGUI playText;
    [SerializeField] private List<Image> speedupImages;
    private int currentButtonIndex = 1;

    private float[] speedupMultipliers = new float[] { 0.5f, 1f, 2f, 4f };
    private float defaultSpeed;

    public void Start()
    {
        defaultSpeed = cubeController.rotationDuration;
    }
    public void Shuffle()
    {
        StartCoroutine(cubeController.Shuffle());
    }

    public void Solve()
    {
        cubeController.Solve();
    }

    public void Pause()
    {
        bool isRunning = cubeController.togglePlay();

        if (isRunning)
        {
            playText.text = "Stop";
        }
        else
        {
            playText.text = "Start";
        }
    }

    public void speedUp(int buttonIndex)
    {
        cubeController.rotationDuration = defaultSpeed / speedupMultipliers[buttonIndex];

        speedupImages[currentButtonIndex].color = new Color32(30, 42, 56, 234);
        currentButtonIndex = buttonIndex;
        speedupImages[currentButtonIndex].color = new Color32(29, 56, 106, 255);
    }
}
