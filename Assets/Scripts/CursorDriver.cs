using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine.InputSystem;

public class CursorDriver : NetworkBehaviour
{
    private bool active;
    private Camera theCamera;
    public GameObject ObjectToCreate;

    // New Input System actions
    private InputAction _altAction;
    private InputAction _mousePositionAction;
    private InputAction _scrollAction;
    private InputAction _spawnAction;

    void Start()
    {
        if (HasAuthority && IsSpawned)
        {
            theCamera = (Camera)GameObject.FindFirstObjectByType(typeof(Camera));
            active = false;
        }
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (HasAuthority)
        {
            _altAction = new InputAction("Alt", InputActionType.Button, "<Keyboard>/leftAlt");
            _mousePositionAction = new InputAction("MousePos", InputActionType.Value, "<Mouse>/position");
            _scrollAction = new InputAction("Scroll", InputActionType.Value, "<Mouse>/scroll/y");
            _spawnAction = new InputAction("Spawn", InputActionType.Button, "<Keyboard>/p");

            _altAction.Enable();
            _mousePositionAction.Enable();
            _scrollAction.Enable();
            _spawnAction.Enable();
        }
    }

    public override void OnNetworkDespawn()
    {
        if (_altAction != null)
        {
            _altAction.Disable(); _altAction.Dispose();
            _mousePositionAction.Disable(); _mousePositionAction.Dispose();
            _scrollAction.Disable(); _scrollAction.Dispose();
            _spawnAction.Disable(); _spawnAction.Dispose();
            _altAction = null;
        }
        base.OnNetworkDespawn();
    }

    void Update()
    {
        if (!HasAuthority || !IsSpawned || _altAction == null)
            return;

        // Alt toggle
        if (_altAction.WasPressedThisFrame())
            active = true;
        if (_altAction.WasReleasedThisFrame())
            active = false;

        // Mouse cursor driving
        if (active)
        {
            Vector2 mousePos = _mousePositionAction.ReadValue<Vector2>();
            float deltaZ = _scrollAction.ReadValue<float>() / 120.0f / 10.0f;

            transform.Translate(0, 0, deltaZ);

            Vector3 point = theCamera.ScreenToWorldPoint(
                new Vector3(mousePos.x, mousePos.y, transform.localPosition.z)
            );
            transform.position = point;
        }

        // Spawn
        if (_spawnAction.WasPressedThisFrame())
        {
            Debug.Log("Spawn requested");
            var myNewCube = Instantiate(ObjectToCreate);
            var myNetworkedNewCube = myNewCube.GetComponent<NetworkObject>();
            Vector3 newPosition = new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z);
            myNewCube.transform.position = newPosition;
            myNetworkedNewCube.Spawn();
        }
    }
}