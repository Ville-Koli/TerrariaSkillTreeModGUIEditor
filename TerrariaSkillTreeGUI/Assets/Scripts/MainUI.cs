using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MainUI : MonoBehaviour
{
    [SerializeField] private UIDocument document;
    [SerializeField] private NodeEditor editor;
    [SerializeField] private NodeDatabase database;
    [SerializeField] private SkillTreeViewer viewer;
    private VisualElement root;
    private Button currentlySelected;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        root = document.rootVisualElement;
        NodeDatabase.OnDatabaseLoad += CallOnEnable;
    }

    public void CallOnEnable(object source, EventArgs args)
    {
        OnEnable();
    }

    private void SelectionEffect(Button button)
    {
        string classStyle = "selected-button";
        if(!button.ClassListContains(classStyle))
            button.AddToClassList(classStyle);
        else
            button.RemoveFromClassList(classStyle);       
    }

    void OnEnable()
    {
        Button addButton = root.Q<Button>("add");
        Button editButton = root.Q<Button>("edit");
        Button connector = root.Q<Button>("connector");
        Button exportButton = root.Q<Button>("export");

        addButton.RegisterCallback<ClickEvent>((e) =>
        {
            SkillTreeViewer.connectionMode = ConnectionMode.Add;
        });

        editButton.RegisterCallback<ClickEvent>((e) =>
        {
            SkillTreeViewer.connectionMode = ConnectionMode.Edit;
        });

        connector.RegisterCallback<ClickEvent>((e) =>
        {
            SkillTreeViewer.connectionMode = ConnectionMode.Connector;
        });

        exportButton.RegisterCallback<ClickEvent>((e) =>
        {
            viewer.GetExporter().ExportSkillTree();
        });

        ScrollView nodeView = root.Q<ScrollView>("nodeView");
        foreach(var node in database.GetAllNodes())
        {
            Button nodeButton = new Button();
            Debug.Log($"[Main UI] Found node: {node.GetNodeType()} inactive texture size: {node.GetInactive() != null}");

            nodeButton.RegisterCallback<ClickEvent>((e) =>
            {
                editor.SelectedNode = node;

                if(currentlySelected != null)
                    SelectionEffect(currentlySelected);
                
                currentlySelected = nodeButton;
                SelectionEffect(nodeButton);
            });

            nodeButton.iconImage = node.GetInactive();
            nodeButton.AddToClassList("node");
            nodeView.Add(nodeButton);
        }
    }
}
