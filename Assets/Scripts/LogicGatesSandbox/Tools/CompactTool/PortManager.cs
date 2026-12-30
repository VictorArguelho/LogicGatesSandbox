using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public static partial class PortManger
{
    private static readonly HashSet<Port> _ports = new();

    public static void Register(Port port) =>
        _ports.Add(port);

    public static void Unregister(Port port) =>
        _ports.Remove(port);
}