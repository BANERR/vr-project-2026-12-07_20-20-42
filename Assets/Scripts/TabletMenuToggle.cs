using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TabletMenuToggle : MonoBehaviour
{
    [SerializeField] private GameObject tabletRoot;
    [Tooltip("OVRCameraRig/TrackingSpace/CenterEyeAnchor")]
    [SerializeField] private Transform head;
    [SerializeField] private float distance = 2.2f;
    [SerializeField] private float heightOffset = -0.1f;
    [SerializeField] private bool startHidden = true;

    private void Start()
    {
        tabletRoot.SetActive(!startHidden);
    }

    private void Update()
    {
        bool pressed = OVRInput.GetDown(OVRInput.Button.Start);

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
            pressed = true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.M))
            pressed = true;
#endif

        if (pressed) Toggle();
    }

    public void Toggle()
    {
        if (tabletRoot.activeSelf)
        {
            tabletRoot.SetActive(false);
            return;
        }

        // Позиція перед обличчям, без нахилу вгору/вниз
        Vector3 flatForward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        Vector3 pos = head.position + flatForward * distance;
        pos.y = head.position.y + heightOffset;

        tabletRoot.transform.position = pos;
        // Панель дивиться "від" користувача, тому текст читається з боку голови
        tabletRoot.transform.rotation = Quaternion.LookRotation(flatForward, Vector3.up);

        tabletRoot.SetActive(true);
    }
}