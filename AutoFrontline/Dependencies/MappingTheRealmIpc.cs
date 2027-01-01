using System.Numerics;
using System.Threading.Tasks;
using Dalamud.Plugin;
using Dalamud.Plugin.Ipc;
using Dalamud.Plugin.Ipc.Exceptions;

namespace AutoFrontline.Dependencies;

/// <summary>Thin IPC client for local MappingTheRealm movement.</summary>
internal static class MappingTheRealmIpc
{
    private static readonly MovementOptions FrontlineMoveOptions = new()
    {
        ReplaceOwnRoute = true,
        StayInZone = true,
        UseMount = false,
        UseFlight = false,
        UseAetherytes = false,
        UseAethernet = false,
        UseWarps = false,
        UseChocoboPorter = false,
    };

    private static ICallGateSubscriber<bool> isReady;
    private static ICallGateSubscriber<Vector3, bool, MovementOptions, Task> moveTo;
    private static ICallGateSubscriber<object> stop;

    public static void Init(IDalamudPluginInterface pluginInterface)
    {
        isReady = pluginInterface.GetIpcSubscriber<bool>("MappingTheRealm.IsReady");
        moveTo = pluginInterface.GetIpcSubscriber<Vector3, bool, MovementOptions, Task>(
            "MappingTheRealm.MoveToWithOptions");
        stop = pluginInterface.GetIpcSubscriber<object>("MappingTheRealm.Stop");
    }

    public static void Dispose()
    {
        isReady = null;
        moveTo = null;
        stop = null;
    }

    public static bool IsReady
    {
        get
        {
            if (isReady == null || !isReady.HasFunction)
                return false;

            try
            {
                return isReady.InvokeFunc();
            }
            catch (IpcNotReadyError)
            {
                return false;
            }
        }
    }

    public static void MoveTo(Vector3 target)
    {
        if (moveTo == null || !moveTo.HasFunction)
            return;

        try
        {
            var route = moveTo.InvokeFunc(target, false, FrontlineMoveOptions);
            route.ContinueWith(
                static t => _ = t.Exception,
                TaskContinuationOptions.OnlyOnFaulted);
        }
        catch (IpcNotReadyError)
        {
        }
    }

    public static void Stop()
    {
        if (stop == null || !stop.HasAction)
            return;

        try
        {
            stop.InvokeAction();
        }
        catch (IpcNotReadyError)
        {
        }
    }
}
