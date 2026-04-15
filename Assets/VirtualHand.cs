using UnityEngine;

public class VirtualHand : MonoBehaviour
{
    private const int LandmarkCount = 21;
    private const int WristIndex = 0;
    private const int IndexMcpIndex = 5;
    private const int MiddleMcpIndex = 9;
    private const int RingMcpIndex = 13;
    private const int PinkyMcpIndex = 17;

    [Header("Placement")]
    [SerializeField] private Camera displayCamera;
    [SerializeField] private Transform leftHandAnchor;
    [SerializeField] private Transform rightHandAnchor;
    [SerializeField] private Vector3 leftHandOffset = new Vector3(-0.5f, -0.2f, 0f);
    [SerializeField] private Vector3 rightHandOffset = new Vector3(0.5f, -0.2f, 0f);
    [SerializeField] private Vector3 leftHandCameraOffset = new Vector3(-0.6f, -0.2f, 3f);
    [SerializeField] private Vector3 rightHandCameraOffset = new Vector3(0.6f, -0.2f, 3f);

    [Header("自动匹配真实手大小")]
    [SerializeField] private float scaleMultiplier = 1f;
    [SerializeField] private float scaleSmooth = 8f;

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

    private HandRig leftHandRig;
    private HandRig rightHandRig;

    private float _currentLeftScale = 1f;
    private float _currentRightScale = 1f;

    private sealed class BoneBinding
    {
        public Transform bone;
        public int landmarkIndex;
        public int childLandmarkIndex;
        public Quaternion initialLocalRotation;
        public Vector3 restDirectionInParentSpace;
    }

    private sealed class HandRig
    {
        public GameObject rootObject;
        public Transform root;
        public Transform wrist;
        public Transform indexBase;
        public Transform middleBase;
        public Transform ringBase;
        public Transform pinkyBase;
        public BoneBinding[] bones;
        public Quaternion initialRootLocalRotation;
        public Vector3 initialRootLocalScale;
        public Vector3 restPalmForwardInParentSpace;
        public Vector3 restPalmUpInParentSpace;

        public bool IsValid()
        {
            return rootObject != null
                && root != null
                && wrist != null
                && indexBase != null
                && middleBase != null
                && ringBase != null
                && pinkyBase != null
                && bones != null
                && bones.Length > 0;
        }
    }

    private void Awake()
    {
        if (displayCamera == null)
        {
            displayCamera = Camera.main;
        }

        leftHandRig = CreateHandRig(
            Hand_L,
            Wrist_L,
            IndexA_L,
            MiddleA_L,
            RingA_L,
            PinkyA_L,
            new[]
            {
                CreateBoneBinding(ThumbA_L, 1, 2),
                CreateBoneBinding(ThumbB_L, 2, 3),
                CreateBoneBinding(ThumbC_L, 3, 4),
                CreateBoneBinding(IndexA_L, 5, 6),
                CreateBoneBinding(IndexB_L, 6, 7),
                CreateBoneBinding(IndexC_L, 7, 8),
                CreateBoneBinding(MiddleA_L, 9, 10),
                CreateBoneBinding(MiddleB_L, 10, 11),
                CreateBoneBinding(MiddleC_L, 11, 12),
                CreateBoneBinding(RingA_L, 13, 14),
                CreateBoneBinding(RingB_L, 14, 15),
                CreateBoneBinding(RingC_L, 15, 16),
                CreateBoneBinding(PinkyA_L, 17, 18),
                CreateBoneBinding(PinkyB_L, 18, 19),
                CreateBoneBinding(PinkyC_L, 19, 20)
            });

        rightHandRig = CreateHandRig(
            Hand_R,
            Wrist_R,
            IndexA_R,
            MiddleA_R,
            RingA_R,
            PinkyA_R,
            new[]
            {
                CreateBoneBinding(ThumbA_R, 1, 2),
                CreateBoneBinding(ThumbB_R, 2, 3),
                CreateBoneBinding(ThumbC_R, 3, 4),
                CreateBoneBinding(IndexA_R, 5, 6),
                CreateBoneBinding(IndexB_R, 6, 7),
                CreateBoneBinding(IndexC_R, 7, 8),
                CreateBoneBinding(MiddleA_R, 9, 10),
                CreateBoneBinding(MiddleB_R, 10, 11),
                CreateBoneBinding(MiddleC_R, 11, 12),
                CreateBoneBinding(RingA_R, 13, 14),
                CreateBoneBinding(RingB_R, 14, 15),
                CreateBoneBinding(RingC_R, 15, 16),
                CreateBoneBinding(PinkyA_R, 17, 18),
                CreateBoneBinding(PinkyB_R, 18, 19),
                CreateBoneBinding(PinkyC_R, 19, 20)
            });
    }

    public void SetHandVisible(bool isLeftHand, bool isVisible)
    {
        var handObject = isLeftHand ? Hand_L : Hand_R;
        if (handObject != null)
        {
            handObject.SetActive(isVisible);
        }
    }

    public void SetAllHandsVisible(bool isVisible)
    {
        SetHandVisible(true, isVisible);
        SetHandVisible(false, isVisible);
    }

    public void SetHandLandmarks(bool isLeftHand, Vector3[] landmarkPositions)
    {
        if (landmarkPositions == null || landmarkPositions.Length < LandmarkCount)
        {
            return;
        }

        var handRig = isLeftHand ? leftHandRig : rightHandRig;
        if (handRig == null || !handRig.IsValid())
        {
            return;
        }

        if (handRig.rootObject != null && !handRig.rootObject.activeSelf)
        {
            handRig.rootObject.SetActive(true);
        }

        // 自动计算真实手大小
        UpdateHandScale(isLeftHand, landmarkPositions);

        DriveRoot(handRig, landmarkPositions);
        DriveFingerRotations(handRig, landmarkPositions);
    }

    private HandRig CreateHandRig(
        GameObject rootObject,
        GameObject wristObject,
        GameObject indexBaseObject,
        GameObject middleBaseObject,
        GameObject ringBaseObject,
        GameObject pinkyBaseObject,
        BoneBinding[] bones)
    {
        if (rootObject == null
            || wristObject == null
            || indexBaseObject == null
            || middleBaseObject == null
            || ringBaseObject == null
            || pinkyBaseObject == null)
        {
            return null;
        }

        var handRig = new HandRig
        {
            rootObject = rootObject,
            root = rootObject.transform,
            wrist = wristObject.transform,
            indexBase = indexBaseObject.transform,
            middleBase = middleBaseObject.transform,
            ringBase = ringBaseObject.transform,
            pinkyBase = pinkyBaseObject.transform,
            bones = FilterNullBones(bones)
        };

        CacheRestPose(handRig);
        return handRig;
    }

    private BoneBinding CreateBoneBinding(GameObject boneObject, int landmarkIndex, int childLandmarkIndex)
    {
        if (boneObject == null)
        {
            return null;
        }

        return new BoneBinding
        {
            bone = boneObject.transform,
            landmarkIndex = landmarkIndex,
            childLandmarkIndex = childLandmarkIndex
        };
    }

    private BoneBinding[] FilterNullBones(BoneBinding[] bones)
    {
        if (bones == null || bones.Length == 0)
        {
            return new BoneBinding[0];
        }

        var validCount = 0;
        for (int i = 0; i < bones.Length; i++)
        {
            if (bones[i] != null && bones[i].bone != null)
            {
                validCount++;
            }
        }

        var validBones = new BoneBinding[validCount];
        var index = 0;
        for (int i = 0; i < bones.Length; i++)
        {
            if (bones[i] == null || bones[i].bone == null)
            {
                continue;
            }

            validBones[index++] = bones[i];
        }

        return validBones;
    }

    private void CacheRestPose(HandRig handRig)
    {
        handRig.initialRootLocalRotation = handRig.root.localRotation;
        handRig.initialRootLocalScale = handRig.root.localScale;

        var restPalmForward = ComputePalmForward(
            handRig.wrist.position,
            handRig.indexBase.position,
            handRig.middleBase.position,
            handRig.ringBase.position,
            handRig.pinkyBase.position);
        var restPalmUp = ComputePalmUp(
            handRig.wrist.position,
            handRig.indexBase.position,
            handRig.middleBase.position,
            handRig.pinkyBase.position,
            restPalmForward);

        handRig.restPalmForwardInParentSpace = TransformDirectionToParentSpace(handRig.root, restPalmForward);
        handRig.restPalmUpInParentSpace = TransformDirectionToParentSpace(handRig.root, restPalmUp);

        for (int i = 0; i < handRig.bones.Length; i++)
        {
            var bone = handRig.bones[i];
            bone.initialLocalRotation = bone.bone.localRotation;
            bone.restDirectionInParentSpace = TransformDirectionToParentSpace(
                bone.bone,
                GetRestBoneDirection(bone.bone));
        }
    }

    private void DriveRoot(HandRig handRig, Vector3[] landmarkPositions)
    {
        // 应用自动计算的缩放
        float currentScale = handRig == leftHandRig ? _currentLeftScale : _currentRightScale;
        handRig.root.localScale = handRig.initialRootLocalScale * currentScale;

        var desiredPalmForward = ComputePalmForward(
            landmarkPositions[WristIndex],
            landmarkPositions[IndexMcpIndex],
            landmarkPositions[MiddleMcpIndex],
            landmarkPositions[RingMcpIndex],
            landmarkPositions[PinkyMcpIndex]);
        var desiredPalmUp = ComputePalmUp(
            landmarkPositions[WristIndex],
            landmarkPositions[IndexMcpIndex],
            landmarkPositions[MiddleMcpIndex],
            landmarkPositions[PinkyMcpIndex],
            desiredPalmForward);

        var desiredPalmForwardInParentSpace = ToParentSpaceDirection(handRig.root.parent, desiredPalmForward);
        var desiredPalmUpInParentSpace = ToParentSpaceDirection(handRig.root.parent, desiredPalmUp);
        desiredPalmUpInParentSpace = Vector3.ProjectOnPlane(desiredPalmUpInParentSpace, desiredPalmForwardInParentSpace).normalized;

        if (desiredPalmForwardInParentSpace.sqrMagnitude > 0.0001f
            && desiredPalmUpInParentSpace.sqrMagnitude > 0.0001f)
        {
            var restPalmRotation = Quaternion.LookRotation(handRig.restPalmForwardInParentSpace, handRig.restPalmUpInParentSpace);
            var desiredPalmRotation = Quaternion.LookRotation(desiredPalmForwardInParentSpace, desiredPalmUpInParentSpace);
            var palmDelta = desiredPalmRotation * Quaternion.Inverse(restPalmRotation);
            handRig.root.localRotation = palmDelta * handRig.initialRootLocalRotation;
        }

        var wristTarget = landmarkPositions[WristIndex];
        handRig.root.position += wristTarget - handRig.wrist.position;
    }

    private void DriveFingerRotations(HandRig handRig, Vector3[] landmarkPositions)
    {
        for (int i = 0; i < handRig.bones.Length; i++)
        {
            var binding = handRig.bones[i];
            if (binding.childLandmarkIndex < 0 || binding.childLandmarkIndex >= landmarkPositions.Length)
            {
                continue;
            }

            var desiredWorldDirection = landmarkPositions[binding.childLandmarkIndex] - landmarkPositions[binding.landmarkIndex];
            if (desiredWorldDirection.sqrMagnitude <= 0.0001f)
            {
                continue;
            }

            var desiredDirectionInParentSpace = ToParentSpaceDirection(binding.bone.parent, desiredWorldDirection);
            if (desiredDirectionInParentSpace.sqrMagnitude <= 0.0001f
                || binding.restDirectionInParentSpace.sqrMagnitude <= 0.0001f)
            {
                continue;
            }

            var rotationOffset = Quaternion.FromToRotation(
                binding.restDirectionInParentSpace,
                desiredDirectionInParentSpace);
            binding.bone.localRotation = rotationOffset * binding.initialLocalRotation;
        }
    }

    // ===================== 核心：自动匹配 MediaPipe 真实大小 =====================
    private void UpdateHandScale(bool isLeft, Vector3[] landmarks)
    {
        float palmWidth = Vector3.Distance(landmarks[5], landmarks[17]);
        float targetScale = palmWidth * 12f * scaleMultiplier;

        if (isLeft)
            _currentLeftScale = Mathf.Lerp(_currentLeftScale, targetScale, Time.deltaTime * scaleSmooth);
        else
            _currentRightScale = Mathf.Lerp(_currentRightScale, targetScale, Time.deltaTime * scaleSmooth);
    }

    private Vector3 ComputePalmForward(Vector3 wrist, Vector3 indexBase, Vector3 middleBase, Vector3 ringBase, Vector3 pinkyBase)
    {
        var forward = ((indexBase - wrist)
            + (middleBase - wrist)
            + (ringBase - wrist)
            + (pinkyBase - wrist)) * 0.25f;
        return forward.normalized;
    }

    private Vector3 ComputePalmUp(Vector3 wrist, Vector3 indexBase, Vector3 middleBase, Vector3 pinkyBase, Vector3 palmForward)
    {
        var across = indexBase - pinkyBase;
        across = Vector3.ProjectOnPlane(across, palmForward);
        if (across.sqrMagnitude <= 0.0001f)
        {
            across = middleBase - wrist;
            across = Vector3.ProjectOnPlane(across, palmForward);
        }

        if (across.sqrMagnitude <= 0.0001f)
        {
            return Vector3.up;
        }

        return Vector3.Cross(across.normalized, palmForward).normalized;
    }

    private Vector3 GetRestBoneDirection(Transform bone)
    {
        if (bone.childCount > 0)
        {
            var child = bone.GetChild(0);
            var direction = child.position - bone.position;
            if (direction.sqrMagnitude > 0.0001f)
            {
                return direction.normalized;
            }
        }

        return bone.forward;
    }

    private Vector3 TransformDirectionToParentSpace(Transform transformToConvert, Vector3 worldDirection)
    {
        return ToParentSpaceDirection(transformToConvert.parent, worldDirection);
    }

    private Vector3 ToParentSpaceDirection(Transform parent, Vector3 worldDirection)
    {
        if (parent == null)
        {
            return worldDirection.normalized;
        }

        return parent.InverseTransformDirection(worldDirection).normalized;
    }
}