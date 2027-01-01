using System.Numerics;

namespace AutoFrontline.Services;

/// <summary>Issues MappingTheRealm movement through IPC.</summary>
internal static class MovementCommands
{
    public static Vector3? LastIssuedMoveTo { get; private set; }

    public static void MoveTo(Vector3 target)
    {
        LastIssuedMoveTo = target;
        MappingTheRealmIpc.MoveTo(target);
    }

    public static void Stop()
    {
        NaviStuckDejonAutomation.NotifyStopped();
        MappingTheRealmIpc.Stop();
    }
}
