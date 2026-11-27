using System.Numerics;
using AcquisitionDate.Translation;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Nodes;

namespace AcquisitionDate.Nodes;

internal class MinionGuideDateResNode : ResNode
{
    public readonly TextNode LabelNode;
    public readonly TextNode DateTextNode;
    
    public MinionGuideDateResNode()
    {
        Size      = new Vector2(280, 14);
        Position  = new Vector2(550, 42);
        
        LabelNode = new TextNode
        {
            Size             = new Vector2(120, 18),
            AlignmentType    = AlignmentType.Left,
            String           = Translator.GetLine("AcquiredOn") + ": ",
            TextColor        = new Vector4(0.451f, 0.180f, 0.035f, 1.0f),
            TextFlags        = TextFlags.None,
            FontSize         = 14,
            FontType         = FontType.Jupiter,
        };
        LabelNode.AttachNode(this);
        
        DateTextNode = new TextNode
        {
            Position         = new Vector2(0, 18),
            Size             = new Vector2(80, 18),
            AlignmentType    = AlignmentType.Left,
            String           = string.Empty,
            TextColor        = new Vector4(0.451f, 0.180f, 0.035f, 1.0f),
            TextFlags        = TextFlags.None,
            FontSize         = 14,
            FontType         = FontType.Jupiter,
        };
        DateTextNode.AttachNode(this);
    }
}