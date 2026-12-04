public static class TransitionData
{
    public static string targetSpawnId = "";

    public static bool IsPortalTransition()
    {
        return !string.IsNullOrEmpty(targetSpawnId);
    }

    public static void Clear()
    {
        targetSpawnId = "";
    }
}