using UnityEngine;
using UnityEngine.UIElements;

public class PopupManager : MonoBehaviour
{
    [SerializeField] private SkillTreeViewer skillTreeViewer;
    [SerializeField] private BranchRemovalPopup branchRemovalPopup;

    public void Start()
    {
        skillTreeViewer.OnConfirmDeletion.AddListener(() =>
        {
            branchRemovalPopup.SetAmount(skillTreeViewer.GetDeletionAmount().ToString());
            branchRemovalPopup.Popup();
        });
        branchRemovalPopup.events.AddListener(skillTreeViewer.ConfirmDeletion);
    }
}