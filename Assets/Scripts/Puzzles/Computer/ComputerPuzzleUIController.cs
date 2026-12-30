// Presents image tiles/password-only results and owns a captured, temporary gameplay-input scope.
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

[DefaultExecutionOrder(-800), DisallowMultipleComponent]
public sealed class ComputerPuzzleUIController : MonoBehaviour
{
    [SerializeField] private ComputerPuzzleController controller;
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject boardPanel;
    [SerializeField] private GameObject rewardPanel;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private Button[] cellButtons = new Button[9];
    [SerializeField] private RawImage[] tileImages = new RawImage[9];
    [SerializeField] private Button resetButton;
    [SerializeField] private Button exitButton;
    [FormerlySerializedAs("puzzleExitX"), SerializeField] private float exitX = 230f;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private ItemInspectionController inspection;
    [SerializeField] private InventoryUI hotbar;
    [SerializeField] private GameObject interactionCanvas;
    [SerializeField] private EventSystem eventSystem;
    private readonly bool[] priorControls = new bool[4];
    private bool ownsInput, restorePending, listenersRegistered, priorWheel, priorHud, priorVisible;
    private CursorLockMode priorLock;
    private GameObject priorSelected;
    private UnityAction[] actions;
    private int openedFrame, restoreCursorThroughFrame = -1;
    public bool IsOpen { get; private set; }
    private Behaviour[] Controls => new Behaviour[] { playerMovement, playerLook, playerInteraction, inspection };
    public bool IsBoundTo(ComputerPuzzleController value) => controller == value;

    public bool CanInitialize() => enabled && gameObject.activeInHierarchy && controller != null && panel != null && panel != gameObject &&
        panel.transform.IsChildOf(transform) && boardPanel != null && rewardPanel != null && boardPanel != rewardPanel && rewardText != null &&
        boardPanel.transform.IsChildOf(panel.transform) && rewardPanel.transform.IsChildOf(panel.transform) && rewardText.transform.IsChildOf(rewardPanel.transform) &&
        cellButtons != null && cellButtons.Length == 9 && cellButtons.All(b=>b!=null) &&
        tileImages != null && tileImages.Length == 9 && tileImages.All(i=>i!=null) && tileImages.Distinct().Count()==9 &&
        cellButtons.All(b=>b.transform.IsChildOf(boardPanel.transform)) && tileImages.All(i=>i.transform.IsChildOf(boardPanel.transform)) &&
        resetButton != null && exitButton != null && cellButtons.Concat(new[]{resetButton,exitButton}).Distinct().Count()==11 &&
        Controls.All(c=>c!=null) && hotbar != null && interactionCanvas != null && eventSystem != null &&
        eventSystem.enabled && eventSystem.gameObject.activeInHierarchy;
    private void Awake() { Hide(); RegisterListeners(); }
    private bool RegisterListeners()
    {
        if (!CanInitialize()) return false;
        if (listenersRegistered) return true;
        actions = new UnityAction[9];
        for(int i=0;i<9;i++) { int index=i;actions[i]=()=>MoveTile(index);cellButtons[i].onClick.AddListener(actions[i]); }
        resetButton.onClick.AddListener(ResetPuzzle);exitButton.onClick.AddListener(Close);listenersRegistered=true;return true;
    }
    public bool TryOpen()
    {
        if (!CanInitialize() || IsOpen || restorePending || !playerInteraction.enabled || inspection.IsInspecting ||
            !controller.IsAvailable || !RegisterListeners()) return false;
        var controls=Controls;for(int i=0;i<4;i++)priorControls[i]=controls[i].enabled;
        priorWheel=hotbar.SelectionInputEnabled;priorHud=interactionCanvas.activeSelf;
        priorLock=Cursor.lockState;priorVisible=Cursor.visible;priorSelected=eventSystem.currentSelectedGameObject;
        ownsInput=true;foreach(var c in controls)c.enabled=false;
        hotbar.SelectionInputEnabled=false;interactionCanvas.SetActive(false);
        IsOpen=true;openedFrame=Time.frameCount;restoreCursorThroughFrame=-1;Render();panel.SetActive(true);
        eventSystem.SetSelectedGameObject(null);Cursor.lockState=CursorLockMode.None;Cursor.visible=true;return true;
    }
    private bool AcceptInput => IsOpen && ownsInput && !restorePending && Time.frameCount>openedFrame && controller!=null && controller.IsAvailable;
    public void MoveTile(int index) { if(AcceptInput && controller.TryMove(index))Render();Deselect(); }
    public void ResetPuzzle() { if(AcceptInput && controller.TryReset())Render();Deselect(); }

    // Texture UV origin is bottom-left; board rows are top-left. Identity, not position, chooses the region.
    public static Rect RegionForTile(int tile)
    {
        if(tile<1||tile>8)return new Rect();
        int index=tile-1;return new Rect((index%3)/3f,(2-index/3)/3f,1f/3f,1f/3f);
    }
    private void Render()
    {
        string password;
        bool complete=controller.TryGetReward(out password);
        boardPanel.SetActive(!complete);rewardPanel.SetActive(complete);resetButton.gameObject.SetActive(!complete);
        // Keep the puzzle pair balanced and the shared exit stationary across both views.
        if (!complete)
        {
            var resetRect = (RectTransform)resetButton.transform;
            var resetPosition = resetRect.anchoredPosition;
            resetPosition.x = -exitX;
            resetRect.anchoredPosition = resetPosition;
        }
        var exitRect = (RectTransform)exitButton.transform;
        var exitPosition = exitRect.anchoredPosition;
        exitPosition.x = exitX;
        exitRect.anchoredPosition = exitPosition;
        // Never show location, seed, internal identifiers or a pre-completion password.
        rewardText.text=complete?"ACCESS GRANTED\n\nSecurity verification successful.\n\nEmergency Access Card\nThe emergency access card is secured in a locked storage container.\n\nContainer Access Code\n"+password:"";
        for(int i=0;i<9;i++)
        {
            int tile=controller.State.Cells[i];tileImages[i].texture=controller.Logo;tileImages[i].uvRect=RegionForTile(tile);
            tileImages[i].enabled=tile!=0;cellButtons[i].interactable=!complete&&tile!=0;
        }
    }
    private void Update()
    {
        if(!IsOpen)return;
        if(controller==null||!controller.IsAvailable||(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame))Close();
    }
    public void Close() { if(!IsOpen&&!ownsInput)return;Hide();restorePending=ownsInput; }
    private void Hide()
    {
        IsOpen=false;if(rewardText!=null)rewardText.text="";
        if(rewardPanel!=null)rewardPanel.SetActive(false);if(panel!=null)panel.SetActive(false);
    }
    private void LateUpdate()
    {
        if(restorePending)RestoreInput();
        if(IsOpen&&ownsInput){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        else if(Time.frameCount<=restoreCursorThroughFrame&&playerInteraction!=null&&playerInteraction.enabled&&
            (inspection==null||!inspection.IsInspecting)){Cursor.lockState=priorLock;Cursor.visible=priorVisible;}
    }
    private void RestoreInput()
    {
        if(!ownsInput){restorePending=false;return;}
        ownsInput=false;restorePending=false;var controls=Controls;
        for(int i=0;i<4;i++)if(controls[i]!=null)controls[i].enabled=priorControls[i];
        if(hotbar!=null)hotbar.SelectionInputEnabled=priorWheel;if(interactionCanvas!=null)interactionCanvas.SetActive(priorHud);
        Cursor.lockState=priorLock;Cursor.visible=priorVisible;
        if(eventSystem!=null)eventSystem.SetSelectedGameObject(priorSelected!=null&&priorSelected.activeInHierarchy?priorSelected:null);
        restoreCursorThroughFrame=Time.frameCount+1;
    }
    private void Deselect(){if(IsOpen&&eventSystem!=null)eventSystem.SetSelectedGameObject(null);}
    private void OnDisable(){Hide();RestoreInput();}
    private void OnDestroy()
    {
        RestoreInput();if(!listenersRegistered)return;
        for(int i=0;i<9;i++)if(cellButtons[i]!=null)cellButtons[i].onClick.RemoveListener(actions[i]);
        if(resetButton!=null)resetButton.onClick.RemoveListener(ResetPuzzle);if(exitButton!=null)exitButton.onClick.RemoveListener(Close);
    }
}
