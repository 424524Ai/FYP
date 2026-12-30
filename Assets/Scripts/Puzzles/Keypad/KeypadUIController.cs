// Owns one keypad modal and restores captured gameplay/cursor states after the closing Update frame.
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DefaultExecutionOrder(-900), DisallowMultipleComponent]
public sealed class KeypadUIController : MonoBehaviour
{
    [SerializeField] private KeypadDoorController door;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text inputDisplay;
    [SerializeField] private TMP_Text feedback;
    [SerializeField] private Button[] digitButtons = new Button[10];
    [SerializeField] private Button clearButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private ItemInspectionController inspection;
    [SerializeField] private InventoryUI hotbar;
    [SerializeField] private GameObject interactionCanvas;
    [SerializeField] private EventSystem eventSystem;

    public bool IsOpen { get; private set; }
    public string Input => buffer.Input;
    private readonly KeypadInputBuffer buffer = new KeypadInputBuffer();
    private readonly bool[] priorControls = new bool[4];
    private UnityAction[] digitActions;
    private bool listenersRegistered, ownsInput, restorePending, successful;
    private bool priorWheel, priorHud, priorCursorVisible;
    private CursorLockMode priorCursorLock;
    private GameObject priorSelected;
    private int openedFrame, restoreCursorThroughFrame = -1;
    private float successDeadline;

    private Behaviour[] Controls => new Behaviour[] { playerMovement, playerLook, playerInteraction, inspection };

    private void Awake()
    {
        if (panel != null) panel.SetActive(false);
        EnsureListeners();
    }

    private bool ReferencesReady() => door != null && panel != null && panel != gameObject &&
        inputDisplay != null && feedback != null && Controls.All(c => c != null) && hotbar != null &&
        interactionCanvas != null && eventSystem != null && eventSystem.enabled && eventSystem.gameObject.activeInHierarchy;

    private bool EnsureListeners()
    {
        if (digitButtons == null || digitButtons.Length != 10 || digitButtons.Any(b => b == null) ||
            clearButton == null || confirmButton == null ||
            digitButtons.Concat(new[] { clearButton, confirmButton }).Distinct().Count() != 12) return false;
        if (listenersRegistered) return true;
        digitActions = new UnityAction[10];
        for (int i = 0; i < 10; i++)
        {
            int digit = i;
            digitActions[i] = () => PressDigit(digit);
            digitButtons[i].onClick.AddListener(digitActions[i]);
        }
        clearButton.onClick.AddListener(ClearInput);
        confirmButton.onClick.AddListener(Submit);
        listenersRegistered = true;
        return true;
    }

    public bool TryOpen()
    {
        if (!enabled || !gameObject.activeInHierarchy || IsOpen || restorePending || !ReferencesReady() ||
            !playerInteraction.enabled || inspection.IsInspecting || door.IsUnlocked || !door.IsAvailable || !EnsureListeners()) return false;
        var controls = Controls;
        for (int i = 0; i < controls.Length; i++) priorControls[i] = controls[i].enabled;
        priorWheel = hotbar.SelectionInputEnabled; priorHud = interactionCanvas.activeSelf;
        priorCursorLock = Cursor.lockState; priorCursorVisible = Cursor.visible;
        priorSelected = eventSystem.currentSelectedGameObject;
        ownsInput = true;
        foreach (var control in controls) control.enabled = false;
        hotbar.SelectionInputEnabled = false; interactionCanvas.SetActive(false);
        buffer.Clear(); feedback.text = ""; successful = false; UpdateDisplay(); SetButtons(true);
        openedFrame = Time.frameCount; restoreCursorThroughFrame = -1;
        IsOpen = true; panel.SetActive(true); eventSystem.SetSelectedGameObject(null);
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        return true;
    }

    private bool AcceptButtonInput => IsOpen && !successful && !restorePending && Time.frameCount > openedFrame;

    public void PressDigit(int digit)
    {
        if (!AcceptButtonInput) return;
        if (buffer.TryAppendDigit(digit)) { feedback.text = ""; UpdateDisplay(); }
        Deselect();
    }
    public void ClearInput()
    {
        if (!AcceptButtonInput) return;
        buffer.Clear(); feedback.text = ""; UpdateDisplay(); Deselect();
    }
    public void Submit()
    {
        if (!AcceptButtonInput) return;
        Deselect();
        if (!buffer.IsComplete) { feedback.text = "Enter 4 digits"; return; }
        if (door == null || !door.IsAvailable) { feedback.text = "Keypad unavailable"; return; }
        if (door.TrySubmitPassword(buffer.Input))
        {
            feedback.text = "Access Granted"; successful = true; SetButtons(false);
            successDeadline = Time.unscaledTime + .75f;
        }
        else { feedback.text = "Access Denied"; buffer.Clear(); UpdateDisplay(); }
    }

    private void Update()
    {
        if (!IsOpen) return;
        if ((Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (successful && Time.unscaledTime >= successDeadline)) Close();
    }
    public void Close()
    {
        if (!IsOpen && !ownsInput) return;
        Hide(); restorePending = ownsInput;
    }
    private void Hide()
    {
        IsOpen = false; successful = false; buffer.Clear();
        if (inputDisplay != null) UpdateDisplay();
        if (feedback != null) feedback.text = "";
        if (panel != null) panel.SetActive(false);
    }
    private void LateUpdate()
    {
        if (restorePending) RestoreInput();
        // Match inspection's Editor Esc workaround without touching ongoing input ownership.
        if (!IsOpen && Time.frameCount <= restoreCursorThroughFrame && playerInteraction != null && playerInteraction.enabled &&
            (inspection == null || !inspection.IsInspecting))
        { Cursor.lockState = priorCursorLock; Cursor.visible = priorCursorVisible; }
    }
    private void RestoreInput()
    {
        if (!ownsInput) { restorePending = false; return; }
        ownsInput = false; restorePending = false;
        var controls = Controls;
        for (int i = 0; i < controls.Length; i++) if (controls[i] != null) controls[i].enabled = priorControls[i];
        if (hotbar != null) hotbar.SelectionInputEnabled = priorWheel;
        if (interactionCanvas != null) interactionCanvas.SetActive(priorHud);
        Cursor.lockState = priorCursorLock; Cursor.visible = priorCursorVisible;
        if (eventSystem != null) eventSystem.SetSelectedGameObject(priorSelected != null && priorSelected.activeInHierarchy ? priorSelected : null);
        restoreCursorThroughFrame = Time.frameCount + 1;
    }
    private void UpdateDisplay() { inputDisplay.text = buffer.Input.PadRight(4, '_'); }
    private void Deselect() { if (eventSystem != null) eventSystem.SetSelectedGameObject(null); }
    private void SetButtons(bool active)
    {
        foreach (var button in digitButtons) button.interactable = active;
        clearButton.interactable = active; confirmButton.interactable = active;
    }
    private void OnDisable() { Hide(); RestoreInput(); }
    private void OnDestroy()
    {
        RestoreInput();
        if (!listenersRegistered) return;
        for (int i = 0; i < digitButtons.Length; i++) if (digitButtons[i] != null) digitButtons[i].onClick.RemoveListener(digitActions[i]);
        if (clearButton != null) clearButton.onClick.RemoveListener(ClearInput);
        if (confirmButton != null) confirmButton.onClick.RemoveListener(Submit);
    }
}
