using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("2. kihívás – színkód")]
    public PuzzleColor[] correctSequence =
        { PuzzleColor.Blue, PuzzleColor.Green, PuzzleColor.Yellow };
    public GameObject chest;
    public GameObject keyOrb;

    [Header("3. kihívás – kijárat")]
    public GameObject pedestalOrb;
    public GameObject exitDoor;
    public GameObject heldOrb;

    public bool HasKey { get; private set; }
    public bool PuzzleSolved { get; private set; }
    public bool Escaped { get; private set; }

    int inputIndex;
    string message = "";
    float messageUntil;

    public string CurrentMessage => Time.time < messageUntil ? message : "";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (keyOrb) keyOrb.SetActive(false);
        if (pedestalOrb) pedestalOrb.SetActive(false);
        if (heldOrb) heldOrb.SetActive(false);
    }

    public void ShowMessage(string text, float seconds = 3f)
    {
        message = text;
        messageUntil = Time.time + seconds;
    }

    public void PressColor(PuzzleColor color)
    {
        if (PuzzleSolved) return;

        if (color == correctSequence[inputIndex])
        {
            inputIndex++;
            if (inputIndex >= correctSequence.Length)
            {
                PuzzleSolved = true;
                chest.SetActive(false);
                keyOrb.SetActive(true);
                ShowMessage("A zár kinyílt! Valami világít a láda helyén.");
            }
            else
            {
                ShowMessage($"Helyes! ({inputIndex}/{correctSequence.Length})", 1.5f);
            }
        }
        else
        {
            inputIndex = 0;
            ShowMessage("Rossz sorrend – a bevitel nullázva.");
        }
    }

    public void PickUpKey()
    {
        HasKey = true;
        if (heldOrb) heldOrb.SetActive(true);
        ShowMessage("Felvetted a kulcsgömböt.", 4f);
    }

    public void TryPlaceKey()
    {
        if (Escaped) return;

        if (!HasKey)
        {
            ShowMessage("A talapzat üres. Valamit ide kell helyezni...");
            return;
        }

        Escaped = true;
        if (heldOrb) heldOrb.SetActive(false);
        pedestalOrb.SetActive(true);
        exitDoor.SetActive(false);
        ShowMessage("Az ajtó kinyílt – kiszabadultál!", 8f);
    }
}