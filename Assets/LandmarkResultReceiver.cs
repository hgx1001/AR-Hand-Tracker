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

  public static LandmarkResultReceiver Instance { get; private set; }

  public static Eventkumar testkumar = new Eventkumar();
  public GameObject kumar;

  public GameObject[] spheres = new GameObject[21];

  [Header("World Projection")]
  [SerializeField] private float projectionDepth = 10f;
  [SerializeField] private float relativeDepthScale = 0.5f;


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
        return;
      }

      SetSpheresActive(true);

      var normalizedLandmarks = result.handLandmarks[0].landmarks;
      var worldLandmarks = result.handWorldLandmarks != null && result.handWorldLandmarks.Count > 0
          ? result.handWorldLandmarks[0].landmarks
          : null;

      for (int i = 0; i < spheres.Length; i++)
      {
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
      }
    });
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