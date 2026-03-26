using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CubeController : MonoBehaviour
{
    private CubeState cubeState;
    [SerializeField] private CubeView cubeView;

    [SerializeField] private MiniCubeView[] frontFace;
    [SerializeField] private MiniCubeView[] backFace;
    [SerializeField] private MiniCubeView[] upFace;
    [SerializeField] private MiniCubeView[] downFace;
    [SerializeField] private MiniCubeView[] leftFace;
    [SerializeField] private MiniCubeView[] rightFace;
    [SerializeField] private MiniCubeView[] udWedge;
    [SerializeField] private MiniCubeView[] lrWedge;
    [SerializeField] private MiniCubeView[] fbWedge;

    public float rotationDuration;

    [SerializeField] private int shuffleAmount;

    private bool isMoving = false;
    private bool isRunning = true;

    //Set the cube as solved by default
    void Start()
    {
        cubeState = CubeState.CreateSolved();
        Debug.Log(cubeState.ToDebugString());
        cubeView.SyncFromState(cubeState);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(Shuffle());
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Solve();
        }

    }

    public bool togglePlay()
    {
        isRunning = !isRunning;
        return isRunning;
    }

    public void Solve()
    {
        if (!isRunning)
            return;
        if (isMoving)
            return;
        Solver solver = new Solver();
        StartCoroutine(ApplyMoveList(solver.SolveCube(cubeState)));
    }

    public IEnumerator Shuffle()
    {
        if (!isRunning)
            yield break;

        if (isMoving)
            yield break;

        isMoving = true;

        int previousFace = -1;

        for (int i = 0; i < shuffleAmount; i++)
        {
            int randomFace = Random.Range(0, 6);

            //Ensure the same face cannot be rotated twice in a row
            if (randomFace == previousFace)
                randomFace = (randomFace + 1) % 6;

            previousFace = randomFace;

            int randomMove = randomFace * 3 + Random.Range(0, 3);

            FaceMove move = (FaceMove)randomMove;

            yield return StartCoroutine(ApplyMove(move));
        }

        isMoving = false;
    }

    private IEnumerator ApplyMove(FaceMove move)
    {
        while (!isRunning)
            yield return 0;


        MiniCubeView[] face = upFace;
        MiniCubeView[] wedge = null;
        Vector3 rotation = Vector3.zero;

        switch (move)
        {
            case FaceMove.U:
                face = upFace;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Ui:
                face = upFace;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.U2:
                face = upFace;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.D:
                face = downFace;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Di:
                face = downFace;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.D2:
                face = downFace;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.L:
                face = leftFace;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Li:
                face = leftFace;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.L2:
                face = leftFace;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.R:
                face = rightFace;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Ri:
                face = rightFace;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.R2:
                face = rightFace;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.F:
                face = frontFace;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Fi:
                face = frontFace;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.F2:
                face = frontFace;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.B:
                face = backFace;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Bi:
                face = backFace;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.B2:
                face = backFace;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.Uw:
                face = upFace;
                wedge = udWedge;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Uwi:
                face = upFace;
                wedge = udWedge;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.Uw2:
                face = upFace;
                wedge = udWedge;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.Dw:
                face = downFace;
                wedge = udWedge;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Dwi:
                face = downFace;
                wedge = udWedge;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.Dw2:
                face = downFace;
                wedge = udWedge;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.Lw:
                face = leftFace;
                wedge = lrWedge;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Lwi:
                face = leftFace;
                wedge = lrWedge;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.Lw2:
                face = leftFace;
                wedge = lrWedge;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.Rw:
                face = rightFace;
                wedge = lrWedge;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Rwi:
                face = rightFace;
                wedge = lrWedge;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.Rw2:
                face = rightFace;
                wedge = lrWedge;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.Fw:
                face = frontFace;
                wedge = fbWedge;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Fwi:
                face = frontFace;
                wedge = fbWedge;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.Fw2:
                face = frontFace;
                wedge = fbWedge;
                rotation = new Vector3(0, 0, 180);
                break;
            case FaceMove.Bw:
                face = backFace;
                wedge = fbWedge;
                rotation = new Vector3(0, 0, -90);
                break;
            case FaceMove.Bwi:
                face = backFace;
                wedge = fbWedge;
                rotation = new Vector3(0, 0, 90);
                break;
            case FaceMove.Bw2:
                face = backFace;
                wedge = fbWedge;
                rotation = new Vector3(0, 0, 180);
                break;
        }


        for (int i = 1; i < 9; i++)
        {
            face[i].transform.SetParent(face[0].transform);
        }

        if (wedge != null)
        {
            for (int i = 0; i < 8; i++)
            {
                wedge[i].transform.SetParent(face[0].transform);
            }
        }

        Quaternion originalRotation = face[0].transform.rotation;

        yield return StartCoroutine(AnimateMove(face[0].transform, rotation.x, rotation.y, rotation.z));


        face[0].transform.rotation = originalRotation;

        cubeState.ApplyMove(move);
        cubeView.SyncFromState(cubeState);

        for (int i = 1; i < 9; i++)
        {
            face[i].transform.SetParent(transform);
        }

        if (wedge != null)
        {
            for (int i = 0; i < 8; i++)
            {
                wedge[i].transform.SetParent(transform);
            }
        }
    }

    private IEnumerator AnimateMove(Transform pivot, float x, float y, float z)
    {
        float elapsed = 0f;

        Quaternion startRot = pivot.rotation;
        Quaternion endRot = startRot * Quaternion.Euler(x, y, z);

        while (elapsed < rotationDuration)
        {
            //Half the speed in which a double turn will take - makes each move take the same amount of time
            if (z == 180 || z == -180)
                elapsed += Time.deltaTime / 2;
            else
                elapsed += Time.deltaTime;
            float t = elapsed / rotationDuration;


            pivot.rotation = Quaternion.Slerp(startRot, endRot, t);

            yield return 0;
        }

        pivot.rotation = endRot;
    }



    private IEnumerator ApplyMoveList(List<FaceMove> list)
    {
        if (isMoving)
            yield break;
        isMoving = true;
        foreach (var move in list)
        {
            yield return StartCoroutine(ApplyMove(move));
        }
        isMoving = false;
    }

}
