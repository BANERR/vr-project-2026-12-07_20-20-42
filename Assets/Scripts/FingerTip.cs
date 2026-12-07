using Oculus.Interaction.Input;
using UnityEngine;

public class FingerTip : MonoBehaviour
{
    [SerializeField] private Hand hand;
    [SerializeField] private HandJointId joint = HandJointId.HandIndexTip;

    private Collider col;
    private Renderer rend;

    private void Awake()
    {
        col = GetComponent<Collider>();
        rend = GetComponent<Renderer>();
    }

    private void Update()
    {
        bool tracked = hand != null && hand.GetJointPose(joint, out Pose pose);
        if (tracked)
        {
            hand.GetJointPose(joint, out Pose p);
            transform.position = p.position;
        }
        col.enabled = tracked;
        if (rend != null) rend.enabled = tracked;
    }
}