using Mediapipe.Tasks.Vision.HandLandmarker;
using Mediapipe.Unity;
using Mediapipe.Unity.CoordinateSystem;
using Mediapipe.Unity.Sample.HandLandmarkDetection;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Eventkumar : UnityEvent<HandLandmarkerResult> { }

public class LandmarkResultReceiver : MonoBehaviour
{
  private HandLandmarkerRunner handLandmarkerRunner;
  private HandLandmarkerResultAnnotationController annotationController;
  private RectTransform annotationRectTransform;
  private Camera mainCamera;
  private Camera uiCamera;
  private readonly int[] fingertipIndices = { 4, 8, 12, 16, 20 };
  private readonly Vector3[] currentLandmarkWorldPositions = new Vector3[21];
  private readonly Vector3[] previousLandmarkWorldPositions = new Vector3[21];
  private readonly bool[] currentLandmarkWorldPositionValid = new bool[21];
  private readonly bool[] previousLandmarkWorldPositionValid = new bool[21];
  private Vector3 ballInitialPosition;
  private Quaternion ballInitialRotation;
  private Vector3 ballMoveDirection;
  private float ballRollStartTime = -1f;
  private bool ballInitialized;
  private bool ballRolling;

  public static LandmarkResultReceiver Instance { get; private set; }

  public static Eventkumar testkumar = new Eventkumar();
  public GameObject kumar;

  public GameObject[] spheres = new GameObject[21];

  [Header("World Projection")]
  [SerializeField] private float projectionDepth = 10f;
  [SerializeField] private float relativeDepthScale = 0.5f;

  [Header("Interactive Ball")]
  [SerializeField] private GameObject rollingBall;
  [SerializeField] private float ballRadius = 0.35f;
  [SerializeField] private float ballRollSpeed = 2.5f;
  [SerializeField] private float ballRotationSpeed = 360f;
  [SerializeField] private float ballResetDelay = 5f;


  private void Awake()
  {
    if (Instance == null)
    {
      Instance = this;
      UnityThread.initUnityThread();
    }
    else
    {
      Destroy(this);
    }
  }

  private void OnDestroy()
  {
    if (Instance == this)
    {
      Instance = null;
    }
  }

  void Start()
  {
    handLandmarkerRunner = FindObjectOfType<HandLandmarkerRunner>();
    annotationController = FindObjectOfType<HandLandmarkerResultAnnotationController>();
    annotationRectTransform = annotationController != null ? annotationController.GetComponent<RectTransform>() : null;
    mainCamera = Camera.main;

    var canvas = FindObjectOfType<Canvas>();
    uiCamera = canvas != null ? canvas.worldCamera : null;

    if (handLandmarkerRunner == null)
    {
      Debug.LogError("HandLandmarkerRunner not found in the scene.");
    }

    if (annotationRectTransform == null)
    {
      Debug.LogError("HandLandmarkerResultAnnotationController RectTransform not found in the scene.");
    }

    if (mainCamera == null)
    {
      Debug.LogError("Main Camera not found in the scene.");
    }

    InitializeRollingBall();
  }

  private void Update()
  {
    UpdateRollingBall();
  }

  public void ReceiveLandmarkResult(HandLandmarkerResult result)
  {
    UnityThread.executeInUpdate(() =>
    {
      if (annotationRectTransform == null || mainCamera == null)
      {
        return;
      }

      if (result.handLandmarks == null || result.handLandmarks.Count == 0)
      {
        SetSpheresActive(false);
        ClearLandmarkWorldPositions();
        return;
      }

      SetSpheresActive(true);

      var normalizedLandmarks = result.handLandmarks[0].landmarks;
      var worldLandmarks = result.handWorldLandmarks != null && result.handWorldLandmarks.Count > 0
          ? result.handWorldLandmarks[0].landmarks
          : null;

      for (int i = 0; i < spheres.Length; i++)
      {
        currentLandmarkWorldPositionValid[i] = false;

        if (spheres[i] == null)
        {
          continue;
        }

        if (i >= normalizedLandmarks.Count)
        {
          spheres[i].SetActive(false);
          continue;
        }

        var normalizedLandmark = normalizedLandmarks[i];
        var localPoint = annotationRectTransform.rect.GetPoint(
            in normalizedLandmark,
            annotationController.rotationAngle,
            annotationController.isMirrored);

        var annotationWorldPoint = annotationRectTransform.TransformPoint(localPoint);
        var screenPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, annotationWorldPoint);

        var depthOffset = 0f;
        if (worldLandmarks != null && i < worldLandmarks.Count)
        {
          depthOffset = -worldLandmarks[i].z * relativeDepthScale;
        }

        var worldPoint = mainCamera.ScreenToWorldPoint(new Vector3(
            screenPoint.x,
            screenPoint.y,
            projectionDepth + depthOffset));

        spheres[i].SetActive(true);
        spheres[i].transform.position = worldPoint;
        CacheLandmarkWorldPosition(i, worldPoint);
      }
    });
  }

  private void InitializeRollingBall()
  {
    if (mainCamera == null)
    {
      return;
    }

    if (rollingBall == null)
    {
      rollingBall = GameObject.CreatePrimitive(PrimitiveType.Sphere);
      rollingBall.name = "InteractiveBall";
      rollingBall.transform.localScale = Vector3.one * (ballRadius * 2f);
    }

    ballInitialPosition = mainCamera.ScreenToWorldPoint(new Vector3(
        UnityEngine.Screen.width * 0.5f,
        UnityEngine.Screen.height * 0.5f,
        projectionDepth));
    ballInitialRotation = rollingBall.transform.rotation;
    rollingBall.transform.position = ballInitialPosition;
    rollingBall.SetActive(true);
    ballInitialized = true;
  }

  private void UpdateRollingBall()
  {
    if (!ballInitialized || rollingBall == null)
    {
      return;
    }

    if (!ballRolling)
    {
      TryStartBallRoll();
      return;
    }

    rollingBall.transform.position += ballMoveDirection * (ballRollSpeed * Time.deltaTime);

    var planeNormal = mainCamera != null ? mainCamera.transform.forward : Vector3.forward;
    var rotationAxis = Vector3.Cross(planeNormal, ballMoveDirection);
    if (rotationAxis.sqrMagnitude > 0.0001f)
    {
      rollingBall.transform.Rotate(rotationAxis.normalized, ballRotationSpeed * Time.deltaTime, Space.World);
    }

    if (Time.time - ballRollStartTime >= ballResetDelay)
    {
      ResetRollingBall();
    }
  }

  private void TryStartBallRoll()
  {
    foreach (var fingertipIndex in fingertipIndices)
    {
      if (!currentLandmarkWorldPositionValid[fingertipIndex])
      {
        continue;
      }

      var fingertipPosition = currentLandmarkWorldPositions[fingertipIndex];
      if ((fingertipPosition - rollingBall.transform.position).sqrMagnitude > ballRadius * ballRadius)
      {
        continue;
      }

      var movement = Vector3.zero;
      if (previousLandmarkWorldPositionValid[fingertipIndex])
      {
        movement = fingertipPosition - previousLandmarkWorldPositions[fingertipIndex];
      }

      var planeNormal = mainCamera != null ? mainCamera.transform.forward : Vector3.forward;
      var direction = Vector3.ProjectOnPlane(movement, planeNormal);
      if (direction.sqrMagnitude <= 0.0001f)
      {
        direction = Vector3.ProjectOnPlane(rollingBall.transform.position - fingertipPosition, planeNormal);
      }

      if (direction.sqrMagnitude <= 0.0001f)
      {
        direction = mainCamera != null ? mainCamera.transform.right : Vector3.right;
      }

      ballMoveDirection = direction.normalized;
      ballRollStartTime = Time.time;
      ballRolling = true;
      return;
    }
  }

  private void ResetRollingBall()
  {
    ballRolling = false;
    ballRollStartTime = -1f;
    ballMoveDirection = Vector3.zero;
    rollingBall.transform.position = ballInitialPosition;
    rollingBall.transform.rotation = ballInitialRotation;
  }

  private void CacheLandmarkWorldPosition(int index, Vector3 worldPoint)
  {
    previousLandmarkWorldPositions[index] = currentLandmarkWorldPositions[index];
    previousLandmarkWorldPositionValid[index] = currentLandmarkWorldPositionValid[index];
    currentLandmarkWorldPositions[index] = worldPoint;
    currentLandmarkWorldPositionValid[index] = true;
  }

  private void ClearLandmarkWorldPositions()
  {
    for (int i = 0; i < currentLandmarkWorldPositionValid.Length; i++)
    {
      currentLandmarkWorldPositionValid[i] = false;
      previousLandmarkWorldPositionValid[i] = false;
    }
  }

  private void SetSpheresActive(bool isActive)
  {
    foreach (var sphere in spheres)
    {
      if (sphere != null)
      {
        sphere.SetActive(isActive);
      }
    }
  }

}
