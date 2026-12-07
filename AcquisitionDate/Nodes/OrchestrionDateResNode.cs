using System.Numerics;
using AcquisitionDate.Translation;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Nodes;

namespace AcquisitionDate.Nodes;

internal class OrchestrionDateResNode : ResNode
{
    public const uint NODE_ID           = 105;
    public const uint DATE_TEXT_NODE_ID = NODE_ID + 3;
    
    public readonly TextNode LabelNode;
    public readonly TextNode DateTextNode;
    
    public OrchestrionDateResNode()
    {
        NodeId   = NODE_ID;
        Position = new Vector2(66, -1);
        Size     = new Vector2(360, 18);
        
        LabelNode = new TextNode
        {
            NodeId           = NODE_ID + 1,
            Position         = Vector2.Zero,
            Size             = new Vector2(80, 18),
            String           = Translator.GetLine("AcquiredOn") + ": ",
            AlignmentType    = AlignmentType.Left,
            TextFlags        = TextFlags.Glare,
            TextColor        = new Vector4(0.392f, 0.392f, 0.392f, 1),
            TextOutlineColor = new Vector4(0.933f, 0.882f, 0.773f, 1),
            FontSize         = 14,
            FontType         = FontType.Axis,
        };
        LabelNode.AttachNode(this);
        
        DateTextNode = new TextNode
        {
            NodeId           = DATE_TEXT_NODE_ID,
            Position         = new Vector2(140, 0),
            Size             = new Vector2(80, 18),
            String           = "--/--/----",
            TextFlags        = TextFlags.Glare,
            AlignmentType    = AlignmentType.Right,
            TextColor        = new Vector4(0.392f, 0.392f, 0.392f, 1),
            TextOutlineColor = new Vector4(0.933f, 0.882f, 0.773f, 1),
            FontSize         = 14,
            FontType         = FontType.Axis,
        };
        DateTextNode.AttachNode(this);
    }
}