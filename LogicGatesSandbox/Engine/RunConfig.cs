namespace LogicGatesSandbox.Engine;

public readonly struct RunConfig(string assetsPath, string iconPath)
{
    public readonly string AssetsPath => assetsPath;
    public readonly string IconPath => iconPath;
}