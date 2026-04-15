using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirtualHand : MonoBehaviour
{
  [Header("Placement")]
  [SerializeField] private Camera displayCamera;
  [SerializeField] private Transform leftHandAnchor;
  [SerializeField] private Transform rightHandAnchor;
  [SerializeField] private Vector3 leftHandOffset = new Vector3(-0.5f, -0.2f, 0f);
  [SerializeField] private Vector3 rightHandOffset = new Vector3(0.5f, -0.2f, 0f);
  [SerializeField] private float handScale = 1.5f;
  [SerializeField] private Vector3 leftHandCameraOffset = new Vector3(-0.6f, -0.2f, 3f);
  [SerializeField] private Vector3 rightHandCameraOffset = new Vector3(0.6f, -0.2f, 3f);

  // left hand
  [SerializeField] private GameObject Hand_L;
  [SerializeField] private GameObject Wrist_L;
  [SerializeField] private GameObject ThumbA_L;
  [SerializeField] private GameObject ThumbB_L;
  [SerializeField] private GameObject ThumbC_L;
  [SerializeField] private GameObject ThumbC_L_end;
  [SerializeField] private GameObject IndexA_L;
  [SerializeField] private GameObject IndexB_L;
  [SerializeField] private GameObject IndexC_L;
  [SerializeField] private GameObject IndexC_L_end;
  [SerializeField] private GameObject MiddleA_L;
  [SerializeField] private GameObject MiddleB_L;
  [SerializeField] private GameObject MiddleC_L;
  [SerializeField] private GameObject MiddleC_L_end;
  [SerializeField] private GameObject RingA_L;
  [SerializeField] private GameObject RingB_L;
  [SerializeField] private GameObject RingC_L;
  [SerializeField] private GameObject RingC_L_end;
  [SerializeField] private GameObject PinkyA_L;
  [SerializeField] private GameObject PinkyB_L;
  [SerializeField] private GameObject PinkyC_L;
  [SerializeField] private GameObject PinkyC_L_end;

  // right hand
  [SerializeField] private GameObject Hand_R;
  [SerializeField] private GameObject Wrist_R;
  [SerializeField] private GameObject ThumbA_R;
  [SerializeField] private GameObject ThumbB_R;
  [SerializeField] private GameObject ThumbC_R;
  [SerializeField] private GameObject ThumbC_R_end;
  [SerializeField] private GameObject IndexA_R;
  [SerializeField] private GameObject IndexB_R;
  [SerializeField] private GameObject IndexC_R;
  [SerializeField] private GameObject IndexC_R_end;
  [SerializeField] private GameObject MiddleA_R;
  [SerializeField] private GameObject MiddleB_R;
  [SerializeField] private GameObject MiddleC_R;
  [SerializeField] private GameObject MiddleC_R_end;
  [SerializeField] private GameObject RingA_R;
  [SerializeField] private GameObject RingB_R;
  [SerializeField] private GameObject RingC_R;
  [SerializeField] private GameObject RingC_R_end;
  [SerializeField] private GameObject PinkyA_R;
  [SerializeField] private GameObject PinkyB_R;
  [SerializeField] private GameObject PinkyC_R;
  [SerializeField] private GameObject PinkyC_R_end;

  private readonly int[] landmarkDirectionTargets =
  {
    9, 2, 3, 4, 3,
    6, 7, 8, 7,
    10, 11, 12, 11,
    14, 15, 16, 15,
    18, 19, 20, 19
  };

  private void Awake()
  {
    if (displayCamera == null)
    {
      displayCamera = Camera.main;
    }
  }

  public void SetHandVisible(bool isLeftHand, bool isVisible)
  {
    if (isLeftHand)
    {
      Hand_L.SetActive(isVisible);
    } else
    {
      Hand_R.SetActive(isVisible);
    }
    //foreach (var landmarkObject in GetHandLandmarks(isLeftHand))
    //  {
    //    if (landmarkObject != null)
    //    {
    //      landmarkObject.SetActive(isVisible);
    //    }
    //  }
  }

  public void SetAllHandsVisible(bool isVisible)
  {
    SetHandVisible(true, isVisible);
    SetHandVisible(false, isVisible);
  }

  public void SetHandLandmarks(bool isLeftHand, Vector3[] landmarkPositions)
  {
    if (landmarkPositions == null || landmarkPositions.Length < 21)
    {
      return;
    }

    var landmarkObjects = GetHandLandmarks(isLeftHand);
    if (landmarkObjects.Length < 21)
    {
      return;
    }

    for (int i = 0; i < 21; i++)
    {
      var landmarkObject = landmarkObjects[i];
      if (landmarkObject == null)
      {
        continue;
      }

      landmarkObject.SetActive(true);
      landmarkObject.transform.position = landmarkPositions[i];

      var targetIndex = landmarkDirectionTargets[i];
      if (targetIndex < 0 || targetIndex >= landmarkPositions.Length || targetIndex == i)
      {
        continue;
      }

      var direction = landmarkPositions[targetIndex] - landmarkPositions[i];
      if (direction.sqrMagnitude > 0.0001f)
      {
        landmarkObject.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
      }
    }
  }

  private GameObject[] GetHandLandmarks(bool isLeftHand)
  {
    return isLeftHand
        ? new[]
        {
          Wrist_L,
          ThumbA_L, ThumbB_L, ThumbC_L, ThumbC_L_end,
          IndexA_L, IndexB_L, IndexC_L, IndexC_L_end,
          MiddleA_L, MiddleB_L, MiddleC_L, MiddleC_L_end,
          RingA_L, RingB_L, RingC_L, RingC_L_end,
          PinkyA_L, PinkyB_L, PinkyC_L, PinkyC_L_end
        }
        : new[]
        {
          Wrist_R,
          ThumbA_R, ThumbB_R, ThumbC_R, ThumbC_R_end,
          IndexA_R, IndexB_R, IndexC_R, IndexC_R_end,
          MiddleA_R, MiddleB_R, MiddleC_R, MiddleC_R_end,
          RingA_R, RingB_R, RingC_R, RingC_R_end,
          PinkyA_R, PinkyB_R, PinkyC_R, PinkyC_R_end
        };
  }
}
