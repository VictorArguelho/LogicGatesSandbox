public class ToolManager : Singleton<ToolManager>
{
    public static ToolCode CurrentTool { get; private set; } = ToolCode.Selection;
}