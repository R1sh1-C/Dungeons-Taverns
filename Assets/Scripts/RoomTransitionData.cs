
public static class RoomTransitionData
{
    public static bool IsPending = false;
    public static string ArrivalID = "";

    public static void PrepareTransition(string arrivalID)
    {
        IsPending = true;
        ArrivalID = arrivalID;
    }

    public static bool TryGetArrival(out string arrivalID)
    {
        arrivalID = ArrivalID;

        if (!IsPending)
            return false;

        IsPending = false;
        ArrivalID = "";

        return true;
    }
}
