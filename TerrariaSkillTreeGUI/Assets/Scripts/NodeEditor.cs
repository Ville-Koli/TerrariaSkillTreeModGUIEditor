using Runeforge.Content.SkillTree;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class NodeEditor : MonoBehaviour
{
    [SerializeField] private UIDocument document;
    [SerializeField] private NodeDatabase database;
    public UnityEvent OnNodeChange;
    private Image nodeImage;
    private TextField description;
    private TextField valueDescription;
    private TextField nodeCost;
    private EnumField dirField;
    private NodeUI _selectedNode;
    public NodeUI SelectedNode
    {
        get { return _selectedNode; }
        set
        {
            if(_selectedNode != null && _selectedNode.GetID() >= 0 && _selectedNode.GetImage().ClassListContains("skillnode-editing"))
                _selectedNode.GetImage().RemoveFromClassList("skillnode-editing");
            _selectedNode = value;

            if(_selectedNode != null)
            {
                if(_selectedNode.GetID() >= 0)
                    _selectedNode.GetImage().AddToClassList("skillnode-editing");

                (Texture2D active, Texture2D inactive) textures = InternalTextureLoader.GetTextureManager().GetNode(_selectedNode.GetNodeType());
                nodeImage.image = textures.inactive;
                valueDescription.value = _selectedNode.GetNodeValue();
                description.value = _selectedNode.GetDescription();
                nodeCost.value = _selectedNode.GetCost();
            }
            else
            {
                
            }
            
            OnNodeChange.Invoke();
        }
    }

    public ConnectionDirection GetConnectionDirection()
    {
        return (ConnectionDirection) dirField.value;
    }
    private bool selected = false;

    public void OnEnable()
    {
        VisualElement root = document.rootVisualElement;

        VisualElement main = root.Q<VisualElement>("main");
        
        root.Q<Button>("selector")
        .RegisterCallback<ClickEvent>((e) =>
        {
            if (selected)
            {
                main.style.left = new StyleLength(new Length(40, LengthUnit.Percent));
            }
            else
            {
                main.style.left = 0;
            }
            selected = !selected;
        });

        root.Q<Button>("save")
        .RegisterCallback<ClickEvent>((e) =>
        {
            _selectedNode.SetDescription(description.text);
            _selectedNode.SetNodeValue(valueDescription.text);
            _selectedNode.SetCost(nodeCost.text);
        });
    }

    public void Start()
    {
        VisualElement main = document.rootVisualElement.Q<VisualElement>("main");

        nodeImage = document.rootVisualElement.Q<Image>("nodeImage");
        valueDescription = document.rootVisualElement.Q<TextField>("value");
        description = document.rootVisualElement.Q<TextField>("description");
        nodeCost = document.rootVisualElement.Q<TextField>("cost");
        dirField = document.rootVisualElement.Q<EnumField>("direction");

        dirField.Init(ConnectionDirection.RIGHT);
        dirField.value = ConnectionDirection.RIGHT;

        main.style.left = new StyleLength(new Length(40, LengthUnit.Percent));
    }
}
