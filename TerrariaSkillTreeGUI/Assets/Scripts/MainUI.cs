using System;
using System.IO;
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
        if(button == null) return;
        string classStyle = "selected-button";
        if(!button.ClassListContains(classStyle))
            button.AddToClassList(classStyle);
        else
            button.RemoveFromClassList(classStyle);       
    }
    private void ApplySelectionEffect(Button button)
    {
        if(button == null) return;
        string classStyle = "selected-button";
        if(!button.ClassListContains(classStyle))
            button.AddToClassList(classStyle);     
    }
    private void RemoveSelectionEffect(Button button)
    {
        if(button == null) return;
        string classStyle = "selected-button";
        if(button.ClassListContains(classStyle))
            button.RemoveFromClassList(classStyle);        
    }

    void OnEnable()
    {
        Debug.Log(Application.persistentDataPath);
        Button addButton = root.Q<Button>("add");
        Button editButton = root.Q<Button>("edit");
        Button removeButton = root.Q<Button>("remove");
        Button connector = root.Q<Button>("connector");
        Button exportButton = root.Q<Button>("export");
        Button importButton = root.Q<Button>("import");

        addButton.RegisterCallback<ClickEvent>((e) =>
        {
            SkillTreeViewer.connectionMode = ConnectionMode.Add;
        });

        editButton.RegisterCallback<ClickEvent>((e) =>
        {
            SkillTreeViewer.connectionMode = ConnectionMode.Edit;
        });

        removeButton.RegisterCallback<ClickEvent>((e) =>
        {
            SkillTreeViewer.connectionMode = ConnectionMode.Remove;
        });

        connector.RegisterCallback<ClickEvent>((e) =>
        {
            SkillTreeViewer.connectionMode = ConnectionMode.Connector;
        });

        exportButton.RegisterCallback<ClickEvent>((e) =>
        {
            viewer.GetExporter().ExportSkillTree();
        });

        importButton.RegisterCallback<ClickEvent>((e) =>
        {
            // somehow import a skill tree from the two files
            viewer.ImportSkillTree(
                Path.Combine(Application.persistentDataPath, "nodes.txt"),
                Path.Combine(Application.persistentDataPath, "connections.txt")
            );
        });

        ScrollView nodeView = root.Q<ScrollView>("nodeView");
        foreach(var node in database.GetAllNodes())
        {
            Button nodeButton = new Button();

            nodeButton.RegisterCallback<ClickEvent>((e) =>
            {
                editor.SelectedNode = node;
                currentlySelected = nodeButton;
                ApplySelectionEffect(nodeButton);
            });
            (Texture2D active, Texture2D inactive) textures = InternalTextureLoader.GetTextureManager().GetNode(node.GetNodeType());
            nodeButton.iconImage = textures.inactive;
            nodeButton.AddToClassList("node");
            editor.OnNodeChange.AddListener(() => RemoveSelectionEffect(currentlySelected));
            nodeView.Add(nodeButton);
        }
    }
}
