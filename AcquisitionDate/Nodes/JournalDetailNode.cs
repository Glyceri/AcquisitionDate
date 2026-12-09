using System.Numerics;
using AcquisitionDate.Translation;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Nodes;

namespace AcquisitionDate.Nodes;

internal class JournalDetailNode : ResNode
{
    public readonly TextNode LabelNode;
    public readonly TextNode DateTextNode;
    public readonly TextNode AltNameNode;
    
    private bool _currentState = false;
    private bool _lastState    = true;

    public JournalDetailNode()
    {
        Size          = new Vector2(600, 18);
        Position      = new Vector2(40, 102);
        IsVisible     = false;
        
        LabelNode = new TextNode
        {
            Size             = new Vector2(120, 18),
            AlignmentType    = AlignmentType.Left,
            String           = Translator.GetLine("CompletedOn") + ": ",
            TextColor        = new Vector4(0.2f, 0.2f, 0.2f, 1.0f),
            TextFlags        = TextFlags.None,
            FontSize         = 14,
            FontType         = FontType.Axis,
        };
        LabelNode.AttachNode(this);
        
        DateTextNode = new TextNode
        {
            Position         = new Vector2(120, 0),
            Size             = new Vector2(80, 18),
            AlignmentType    = AlignmentType.Right,
            String           = string.Empty,
            TextColor        = new Vector4(0.2f, 0.2f, 0.2f, 1.0f),
            TextFlags        = TextFlags.None,
            FontSize         = 14,
            FontType         = FontType.Axis,
        };
        DateTextNode.AttachNode(this);
        
        AltNameNode  = new TextNode
        {
            Position         = new Vector2(320, 2),
            Size             = new Vector2(80, 18),
            AlignmentType    = AlignmentType.Right,
            String           = string.Empty,
            TextColor        = new Vector4(0.2f, 0.2f, 0.2f, 1.0f),
            TextFlags        = TextFlags.None,
            FontSize         = 11,
            FontType         = FontType.Axis,
        };
        AltNameNode.AttachNode(this);
    }
}