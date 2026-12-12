namespace Elevator;

public sealed record Request(int Floor, RequestType Type)
{
    private const int MinFloor = 0;
    private const int MaxFloor = 9;

    public bool IsValid()
    {
        if (!Enum.IsDefined(Type))
            return false;

        if (Floor < MinFloor || Floor > MaxFloor)
            return false;

        if((Type == RequestType.HallUp && Floor == MaxFloor)
            || (Type == RequestType.HallDown && Floor == MinFloor))
            return false;

        return true;
    }
}