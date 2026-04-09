using UnityEngine;
using Mirror;
using TMPro;
using Unity.Cinemachine;

public class MynetworkPlayer : NetworkBehaviour
{
    [Header("UI on Head")]
    [SerializeField] private TMP_Text displayNameText;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SyncVar(hook = nameof(OnNameChanged))] private string displayName = "";
    [SyncVar(hook = nameof(OnScoreChanged))] private int score = 0;
    [SyncVar(hook = nameof(OnColorChanged))] private Color playerColor = Color.white;

    public override void OnStartClient()
    {
        base.OnStartClient();
        UpdateDisplay();
    }

    public override void OnStartLocalPlayer()
    {
        var vcam = FindFirstObjectByType<CinemachineCamera>();
        if (vcam != null)
        {
            vcam.Follow = transform;
            vcam.LookAt = transform;
        }

        CmdChangeColor();

        if (GameUIFix.Instance == null)
            GameUIFix.Instance = FindFirstObjectByType<GameUIFix>();
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        float move = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");

        transform.Rotate(0, 0, -turn * 200f * Time.deltaTime);
        transform.Translate(Vector3.up * move * 5f * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space))
            CmdChangeColor();
    }

    // ================= SERVER =================
    [Server] public void SetDisplayName(string n) => displayName = n;
    [Server] public void AddScore(int v) => score += v;

    [Command]
    void CmdChangeColor() => playerColor = Random.ColorHSV();

    // ================= RPC =================
    [ClientRpc]
    public void RpcUpdateTimer(float t)
    {
        if (GameUIFix.Instance == null)
            GameUIFix.Instance = FindFirstObjectByType<GameUIFix>();

        if (GameUIFix.Instance != null)
            GameUIFix.Instance.UpdateTimer(t);
    }

    [ClientRpc]
    public void RpcShowWinner(string n, int s)
    {
        if (GameUIFix.Instance == null)
            GameUIFix.Instance = FindFirstObjectByType<GameUIFix>();

        if (GameUIFix.Instance != null)
            GameUIFix.Instance.ShowWinner(n, s);
    }

    // ================= HOOK =================
    void OnNameChanged(string oldV, string newV) => UpdateDisplay();
    void OnScoreChanged(int oldV, int newV) => UpdateDisplay();

    void OnColorChanged(Color oldV, Color newV)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = newV;
    }

    void UpdateDisplay()
    {
        if (displayNameText == null)
            displayNameText = GetComponentInChildren<TMP_Text>();

        if (displayNameText != null)
            displayNameText.text = $"{displayName} ({score})";
    }

    public int GetScore() => score;
    public string GetName() => displayName;
}