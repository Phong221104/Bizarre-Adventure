using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CinemachineCameraManager : MonoBehaviour
{
    public static CinemachineCameraManager Instance { get; private set; }

    [Header("Scene Setup")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string cameraLimitTag = "CameraLimit";
    [SerializeField] private string spawnPointTag = "SpawnPoint";

    [Header("Camera")]
    [SerializeField] private bool snapOnSceneLoaded = true;
    [SerializeField] private bool resetPlayerVelocity = true;

    private CinemachineCamera cinemachineCamera;
    private CinemachineConfiner2D confiner;

    private Coroutine setupCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        cinemachineCamera =
            GetComponent<CinemachineCamera>();

        confiner =
            GetComponent<CinemachineConfiner2D>();

        if (cinemachineCamera == null)
        {
            Debug.LogError(
                "CinemachineCameraManager cần nằm trên GameObject có CinemachineCamera.",
                this
            );
        }

        if (confiner == null)
        {
            Debug.LogWarning(
                "Không tìm thấy CinemachineConfiner2D trên camera.",
                this
            );
        }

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
        StartCameraSetup();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (setupCoroutine != null)
        {
            StopCoroutine(setupCoroutine);
            setupCoroutine = null;
        }
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode
    )
    {
        StartCameraSetup();
    }

    private void StartCameraSetup()
    {
        if (setupCoroutine != null)
        {
            StopCoroutine(setupCoroutine);
        }

        setupCoroutine =
            StartCoroutine(
                SetupCameraAfterSceneLoaded()
            );
    }

    private IEnumerator SetupCameraAfterSceneLoaded()
    {
        /*
         * Player cũng nhận SceneManager.sceneLoaded.
         * Chờ một frame để Player có thời gian:
         *
         * 1. Tìm SpawnPoint.
         * 2. Di chuyển tới SpawnPoint.
         * 3. Reset Rigidbody2D.
         */

        yield return null;

        /*
         * Chờ thêm tới cuối frame để đảm bảo:
         * - Transform đã được cập nhật.
         * - Physics đã nhận vị trí mới.
         * - Scene object đã hoàn tất khởi tạo.
         */
        yield return new WaitForEndOfFrame();

        SetupCamera();

        setupCoroutine = null;
    }

    private void SetupCamera()
    {
        if (cinemachineCamera == null)
        {
            return;
        }

        Transform player = FindPlayer();

        if (player == null)
        {
            Debug.LogWarning(
                "Không tìm thấy Player để camera follow.",
                this
            );

            return;
        }

        MovePlayerToSpawnPoint(player);

        cinemachineCamera.Target.TrackingTarget =
            player;

        SetupConfiner();

        if (snapOnSceneLoaded)
        {
            SnapCamera();
        }
    }

    private Transform FindPlayer()
    {
        if (Player.Instance != null)
        {
            return Player.Instance.transform;
        }

        GameObject playerObject =
            GameObject.FindGameObjectWithTag(playerTag);

        if (playerObject == null)
        {
            return null;
        }

        return playerObject.transform;
    }

    private void MovePlayerToSpawnPoint(
        Transform player
    )
    {
        GameObject spawnPoint =
            GameObject.FindGameObjectWithTag(spawnPointTag);

        if (spawnPoint == null)
        {
            Debug.LogWarning(
                "Không tìm thấy SpawnPoint trong scene mới.",
                this
            );

            return;
        }

        Vector3 spawnPosition =
            spawnPoint.transform.position;

        player.position = spawnPosition;

        if (!resetPlayerVelocity)
        {
            return;
        }

        Rigidbody2D rb =
            player.GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            return;
        }

        rb.position = spawnPosition;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    private void SetupConfiner()
    {
        if (confiner == null)
        {
            return;
        }

        GameObject cameraLimit =
            GameObject.FindGameObjectWithTag(cameraLimitTag);

        if (cameraLimit == null)
        {
            Debug.LogWarning(
                "Không tìm thấy CameraLimit trong scene mới.",
                this
            );

            confiner.BoundingShape2D = null;
            return;
        }

        Collider2D collider =
            cameraLimit.GetComponent<Collider2D>();

        if (collider == null)
        {
            Debug.LogWarning(
                "CameraLimit không có Collider2D.",
                cameraLimit
            );

            confiner.BoundingShape2D = null;
            return;
        }

        confiner.BoundingShape2D = collider;
        confiner.InvalidateBoundingShapeCache();
    }

    private void SnapCamera()
    {
        if (cinemachineCamera == null)
        {
            return;
        }

        /*
         * Bắt Cinemachine bỏ state vị trí cũ.
         * Nếu không reset, camera sẽ damping từ vị trí scene trước
         * tới vị trí Player mới.
         */
        cinemachineCamera.PreviousStateIsValid = false;
    }

    public void RefreshCamera()
    {
        SetupCamera();
    }

    public void SnapToPlayer()
    {
        Transform player = FindPlayer();

        if (player == null)
        {
            Debug.LogWarning(
                "Không tìm thấy Player để snap camera.",
                this
            );

            return;
        }

        cinemachineCamera.Target.TrackingTarget =
            player;

        SetupConfiner();
        SnapCamera();
    }
}