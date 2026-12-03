using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

public class CinemachineCameraManager : MonoBehaviour
{
    public static CinemachineCameraManager Instance { get; private set; }

    private CinemachineCamera cinemachineCamera;
    private CinemachineConfiner2D confiner;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        cinemachineCamera = GetComponent<CinemachineCamera>();
        confiner = GetComponent<CinemachineConfiner2D>();

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        SetupCamera();
    }

    private void Update()
    {
        Transform player = FindPlayer();

        if (player != null && cinemachineCamera.Target.TrackingTarget != player)
            cinemachineCamera.Target.TrackingTarget = player;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetupCamera();
    }

    private void SetupCamera()
    {
        Transform player = FindPlayer();

        if (player != null)
            cinemachineCamera.Target.TrackingTarget = player;

        SetupConfiner();
    }

    private Transform FindPlayer()
    {
        if (Player.Instance != null)
            return Player.Instance.transform;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        return playerObject != null ? playerObject.transform : null;
    }

    private void SetupConfiner()
    {
        GameObject cameraLimit =
            GameObject.FindGameObjectWithTag("CameraLimit");

        if (cameraLimit == null)
        {
            Debug.LogWarning("Không tìm thấy CameraLimit!");
            return;
        }

        Collider2D collider = cameraLimit.GetComponent<Collider2D>();

        if (collider == null)
        {
            Debug.LogWarning("CameraLimit không có Collider2D!");
            return;
        }

        confiner.BoundingShape2D = collider;
        confiner.InvalidateBoundingShapeCache();
    }
}