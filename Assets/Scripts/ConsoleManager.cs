using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ConsoleManager : MonoBehaviour
{
    public GameManager gameManager;
    public ComputerCamManager computerCamManager;
    public UIAudioManager uiAudioManager;
    public TMP_Text outputText;
    public TMP_InputField inputField;
    public TMP_Text strikeCooldownText;
    public int maxLines = 20;
    public GameObject airstrikePrefab;
    public bool isStrikeOnCooldown;
    public float strikeCooldownDuration;

    private readonly List<string> lines = new List<string>();

    // Define min and max coordinates
    private const float validMinX = 300f;
    private const float validMaxX = 700f;
    private const float validMinZ = 700f;
    private const float validMaxZ = 1100f;

    void Start()
    {
        if (inputField != null)
        {
            inputField.onSubmit.AddListener(OnCommandSubmitted);
        }
        RefreshOutput();
        isStrikeOnCooldown = false;
        gameManager = GameManager.gameManager;
        computerCamManager = ComputerCamManager.computerCamManager;
    }

    void OnDestroy()
    {
        if (inputField != null)
            inputField.onSubmit.RemoveListener(OnCommandSubmitted);
    }

    void Update()
    {
        if (inputField == null)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            var es = EventSystem.current;
            if (es == null)
                return;

            if (!es.IsPointerOverGameObject())
            {
                if (inputField.isFocused)
                {
                    inputField.DeactivateInputField();
                    es.SetSelectedGameObject(null);
                    StoppedTyping();
                }
                return;
            }

            var pointer = new PointerEventData(es) { position = Input.mousePosition };
            var results = new List<RaycastResult>();
            es.RaycastAll(pointer, results);

            bool hitInputOrChild = false;
            foreach (var r in results)
            {
                if (r.gameObject == inputField.gameObject || r.gameObject.transform.IsChildOf(inputField.transform) || r.gameObject.GetComponentInParent<TMP_InputField>() != null)
                {
                    hitInputOrChild = true;
                    break;
                }
            }

            if (!hitInputOrChild)
            {
                if (inputField.isFocused)
                {
                    inputField.DeactivateInputField();
                    es.SetSelectedGameObject(null);
                    StoppedTyping();
                }
            }
        }
    }

    public void StartedTyping()
    {
        ComputerCamManager.isTyping = true;
    }
    
    public void StoppedTyping()
    {
        ComputerCamManager.isTyping = false;
    }

    public void OnCommandSubmitted(string raw)
    {
        if (inputField == null)
            return;

        var input = (raw ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(input))
        {
            inputField.text = string.Empty;
            inputField.DeactivateInputField();
            EventSystem.current?.SetSelectedGameObject(null);
            StoppedTyping();
            return;
        }

        AppendLine("> " + input);
        ParseAndExecute(input);

        inputField.text = string.Empty;
        inputField.DeactivateInputField();
        EventSystem.current?.SetSelectedGameObject(null);
        StoppedTyping();
    }

    void AppendLine(string line)
    {
        lines.Add(line);
        if (lines.Count > maxLines)
            lines.RemoveAt(0);
        RefreshOutput();
    }

    void RefreshOutput()
    {
        if (outputText != null)
            outputText.text = string.Join("\n", lines);
    }

    void ParseAndExecute(string input)
    {
        var parts = input.Split(new char[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return;

        var cmd = parts[0].ToLowerInvariant();
        if (cmd == "move")
        {
            if (parts.Length != 4)
            {
                AppendLine("Error: 'move' requires 3 numeric arguments");
                return;
            }

            if (TryParseInt(parts[1], out int a) && TryParseFloat(parts[2], out float b) && TryParseFloat(parts[3], out float c))
            {
                if (!IsWithinValidArea(b, c))
                {
                    AppendLine($"Error: Coordinates out of bounds.");
                    return;
                }
                HandleMove(a, b, c);
            }
            else
            {
                AppendLine("Error: 'move' requires 3 numeric arguments");
            }
        }
        else if (cmd == "strike")
        {
            if (parts.Length != 3)
            {
                AppendLine("Error: 'strike' requires 2 numeric arguments");
                return;
            }

            if (TryParseFloat(parts[1], out float x) && TryParseFloat(parts[2], out float y))
            {
                if (!IsWithinValidArea(x, y))
                {
                    AppendLine($"Error: Coordinates out of bounds.");
                    return;
                }

                if (!isStrikeOnCooldown)
                {
                    HandleStrike(x, y);
                }
                else
                {
                    AppendLine("Error: Strike is still on cooldown");
                }
            }
            else
            {
                AppendLine("Error: 'strike' arguments must be numbers");
            }
        }
        else if (cmd == "plinko")
        {
            computerCamManager.ViewCamera(4);
        }
        else
        {
            AppendLine("Error: Unrecognized command");
        }
    }

    bool TryParseFloat(string s, out float value)
    {
        return float.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out value);
    }

    bool TryParseInt(string s, out int value)
    {
        return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }

    private bool IsWithinValidArea(float x, float z)
    {
        return x >= validMinX && x <= validMaxX && z >= validMinZ && z <= validMaxZ;
    }

    void HandleMove(int x, float y, float z)
    {
        AppendLine($"Move directive given to scout #{x}");

        if (gameManager != null && gameManager.scouts != null)
        {
            foreach (var scout in gameManager.scouts)
            {
                if (scout.scoutID == x)
                {
                    ControllerAI_Scout controller = scout.controller as ControllerAI_Scout;
                    if (controller == null)
                        controller = scout.GetComponent<ControllerAI_Scout>();
                    if (controller != null)
                    {
                        controller.seekingLocation = new Vector3(y, 0f, z);
                        controller.ChangeState(AIState.Seek);
                        break;
                    }
                }
            }
        }
    }

    void HandleStrike(float a, float b)
    {
        isStrikeOnCooldown = true;
        Vector3 strikeLocation = new Vector3 (a, 20, b);
        StartCoroutine(StrikeWithDelay(strikeLocation));
        StartCoroutine(CountdownCooldown(strikeCooldownDuration));
        AppendLine($"Aerial strike sent on ({a}, {b})");
    }

    private System.Collections.IEnumerator StrikeWithDelay(Vector3 strikeLocation, float delay = 2f)
    {
        uiAudioManager.PlayAirstrikeBeepingAudio();
        yield return new WaitForSeconds(delay);
        uiAudioManager.PlayAirstrikeExplosionAudio();
        Instantiate(airstrikePrefab, strikeLocation, Quaternion.identity);
    }

    private System.Collections.IEnumerator CountdownCooldown(float duration)
    {
        strikeCooldownText.text = "Cooldown: " + duration.ToString() + "s";
        for (float t = duration; t > 0; t--)
        {
            strikeCooldownText.text = "Cooldown: " + t.ToString() + "s";
            yield return new WaitForSeconds(1);
        }
        isStrikeOnCooldown = false;
        strikeCooldownText.text = "READY";
    }
}
