using Unity.Netcode.Components;
using UnityEngine;
#if UNITY_EDITOR
using Unity.Netcode.Editor;
using UnityEditor;
/// <summary>
/// The custom editor for the <see cref="PlayerController"/> component.
/// </summary>
[CustomEditor(typeof(PlayerController), true)]
public class PlayerControllerEditor : NetworkTransformEditor
{
    private SerializedProperty m_Speed;
    private SerializedProperty m_ApplyVerticalInputToZAxis;
    public Vector3 cameraPositionOffset = new Vector3 (0, 1.6f, 0) ;
    public Quaternion cameraOrientationOffset = new Quaternion () ;
    protected Transform cameraTransform ;
    protected Camera theCamera ;

    public override void OnEnable()
    {
        m_Speed = serializedObject.FindProperty(nameof(PlayerController.Speed));
        m_ApplyVerticalInputToZAxis = serializedObject.FindProperty(nameof(PlayerController.ApplyVerticalInputToZAxis));
        base.OnEnable();
    }

    private void DisplayPlayerControllerProperties()
    {
        EditorGUILayout.PropertyField(m_Speed);
        EditorGUILayout.PropertyField(m_ApplyVerticalInputToZAxis);
    }

    public override void OnInspectorGUI()
    {
        var playerController = target as PlayerController;
        void SetExpanded(bool expanded) { playerController.PlayerControllerPropertiesVisible = expanded; };
        DrawFoldOutGroup<PlayerController>(playerController.GetType(), DisplayPlayerControllerProperties, playerController.PlayerControllerPropertiesVisible, SetExpanded);
        base.OnInspectorGUI();
    }

  
}
#endif


public class PlayerController : NetworkTransform
{
#if UNITY_EDITOR
    // These bool properties ensure that any expanded or collapsed property views
    // within the inspector view will be saved and restored the next time the
    // asset/prefab is viewed.
    public bool PlayerControllerPropertiesVisible;
#endif
    public float Speed = 10;
    public bool ApplyVerticalInputToZAxis;
    private Vector3 m_Motion;
    public Vector3 cameraPositionOffset = new Vector3 (0, 1.6f, 0) ;
    public Quaternion cameraOrientationOffset = new Quaternion () ;
    protected Transform cameraTransform ;
    protected Camera theCamera ;

    public void Start()
    {
        CatchCamera();
    }

    public void CatchCamera()
    {
        if (IsSpawned && HasAuthority)
        {
            theCamera = Camera.main; // au lieu de FindFirstObjectByType
        
            if (theCamera == null) return;

            theCamera.enabled = true;
            cameraTransform = theCamera.transform;
            cameraTransform.SetParent(transform);
            cameraTransform.localPosition = cameraPositionOffset;
            cameraTransform.localRotation = cameraOrientationOffset;
        }
    }

    private void Update()
{
    if (!IsSpawned || !HasAuthority) return;

    // Reprise caméra sur touche C
    if (Input.GetKeyDown(KeyCode.C))
    {
        CatchCamera();
    }

    var x = Input.GetAxis("Horizontal") * Time.deltaTime * 150.0f;
    var z = Input.GetAxis("Vertical") * Time.deltaTime * 3.0f;
    transform.Rotate(0, x, 0);
    transform.Translate(0, 0, z);
}
}
