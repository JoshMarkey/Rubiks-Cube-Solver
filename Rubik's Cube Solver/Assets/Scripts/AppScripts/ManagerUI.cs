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

    [SerializeField] private TextMeshProUGUI moveCounterText;
    [SerializeField] private Image progressFill;

    private int previousCompletedMoves = -1;
    private int previousTotalMoves = -1;

    public void Start()
    {
        defaultSpeed = cubeController.rotationDuration;
    }

    private void Update()
    {
        int completedMoves = cubeController.completedMoves;
        int totalMoves = cubeController.totalMoves;

        if (completedMoves == previousCompletedMoves &&
            totalMoves == previousTotalMoves)
            return;

        previousCompletedMoves = completedMoves;
        previousTotalMoves = totalMoves;

        moveCounterText.text = completedMoves + " / " + totalMoves;

        if (totalMoves == 0)
            progressFill.fillAmount = 0;
        else
            progressFill.fillAmount = (float)completedMoves / totalMoves;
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
            playText.text = "Pause";
        }
        else
        {
            playText.text = "Resume";
        }
    }

    public void speedUp(int buttonIndex)
    {
        cubeController.rotationDuration = defaultSpeed / speedupMultipliers[buttonIndex];

        speedupImages[currentButtonIndex].color = new Color32(39, 51, 65, 255);
        currentButtonIndex = buttonIndex;
        speedupImages[currentButtonIndex].color = new Color32(50, 102, 172, 255);
    }
}
