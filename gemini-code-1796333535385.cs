using UnityEngine;

public class AtlasRigMapper : MonoBehaviour
{
    [Header("VR Targets")]
    public Transform vrHead;
    public Transform vrLeftHand;
    public Transform vrRightHand;

    [Header("Gorilla Rig Bones")]
    public Transform rigBody;
    public Transform rigHead;
    public Transform rigLeftHand;
    public Transform rigRightHand;

    [Header("Offsets")]
    public Vector3 bodyOffset = new Vector3(0f, -0.45f, 0f);
    public Vector3 leftHandRotationOffset;
    public Vector3 rightHandRotationOffset;

    void LateUpdate()
    {
        if (vrHead != null && rigBody != null)
        {
            rigBody.position = vrHead.position + bodyOffset;
            Vector3 flatForward = Vector3.ProjectOnPlane(vrHead.forward, Vector3.up).normalized;
            if (flatForward.sqrMagnitude > 0.001f)
                rigBody.rotation = Quaternion.LookRotation(flatForward, Vector3.up);
        }

        if (vrHead != null && rigHead != null)
            rigHead.rotation = vrHead.rotation;

        if (vrLeftHand != null && rigLeftHand != null)
        {
            rigLeftHand.position = vrLeftHand.position;
            rigLeftHand.rotation = vrLeftHand.rotation * Quaternion.Euler(leftHandRotationOffset);
        }

        if (vrRightHand != null && rigRightHand != null)
        {
            rigRightHand.position = vrRightHand.position;
            rigRightHand.rotation = vrRightHand.rotation * Quaternion.Euler(rightHandRotationOffset);
        }
    }
}