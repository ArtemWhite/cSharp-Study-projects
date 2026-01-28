using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services.OutPutModels;

public class TreeRenderer
{
    private string FileSymbol { get; }

    private string DirectorySymbol { get; }

    private bool UseAscii { get; }

    private string PrefixLast => UseAscii ? "`-- " : "└── ";

    private string PrefixMid => UseAscii ? "|-- " : "├── ";

    private string PrefixVertical => UseAscii ? "|   " : "│   ";

    private string PrefixEmpty => "    ";

    public string RenderTree(FileSystemNode root, int maxDepth)
    {
        if (root == null)
            return string.Empty;

        var output = new MyStringBuilder();
        RenderNode(root, maxDepth, new List<bool>(), output, isRoot: true);
        return output.ToString();
    }

    public TreeRenderer(
        string fileSymbol = "📄",
        string directorySymbol = "📁",
        bool useAscii = false)
    {
        FileSymbol = fileSymbol;
        DirectorySymbol = directorySymbol;
        UseAscii = useAscii;
    }

    private void RenderNode(
        FileSystemNode node,
        int maxDepth,
        List<bool> isLastStack,
        MyStringBuilder output,
        bool isRoot = false)
    {
        if (isLastStack.Count >= maxDepth)
            return;

        string indent = BuildIndent(isLastStack, isRoot);

        string icon = node.IsDirectory ? DirectorySymbol : FileSymbol;
        output.Append($"{indent}{icon} {node.Name}");

        if (node.IsDirectory && isLastStack.Count + 1 < maxDepth)
        {
            var children = node.Children.ToList();
            for (int i = 0; i < children.Count; i++)
            {
                bool isLastChild = i == children.Count - 1;
                var newStack = new List<bool>(isLastStack) { isLastChild };
                RenderNode(children[i], maxDepth, newStack, output);
            }
        }
    }

    private string BuildIndent(List<bool> isLastStack, bool isRoot)
    {
        if (isRoot)
            return string.Empty;

        var indentBuilder = new MyStringBuilder();

        for (int i = 0; i < isLastStack.Count - 1; i++)
        {
            indentBuilder.Append(isLastStack[i] ? PrefixEmpty : PrefixVertical);
        }

        if (isLastStack.Count > 0)
        {
            indentBuilder.Append(isLastStack.Last() ? PrefixLast : PrefixMid);
        }

        return indentBuilder.ToString();
    }
}