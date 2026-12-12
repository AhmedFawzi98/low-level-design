namespace Elevator;

public class ElevatorController
{
    private readonly Elevator[] _elevators;

    public ElevatorController(Elevator[] elevators)
    {
        ArgumentNullException.ThrowIfNull(elevators);

        if (elevators.Length == 0)
            throw new ArgumentException(
                "At least one elevator is required.", nameof(elevators));

        _elevators = elevators.ToArray();
    }

    public bool TryAssignRequest(int floor, RequestType type) 
    {
        Request request = new Request(floor, type);

        if (type is not (RequestType.HallUp or RequestType.HallDown) || !request.IsValid())
        {
            return false;
        }
     
        Elevator chosenElevator = GetBestElevator(request);

        bool isAssigned = chosenElevator.TryAssignRequest(request);

        return isAssigned;
    }


    public void Step()
    {
        foreach (var elevator in _elevators)
            elevator.Step();
    }

    private Elevator GetBestElevator(Request request)
    {
        Direction desiredElevatorDirection = request.Type is RequestType.HallUp
            ? Direction.Up
            : Direction.Down;

        Elevator? bestElevator;

        //1st priority: closest elevator going same direction as request and towards the requesed floor or past it
        bestElevator = _elevators
            .Where(elevator => elevator.GetCurrentDirection() == desiredElevatorDirection
                &&
                (elevator.GetCurrentDirection() == Direction.Up
                    ? elevator.GetCurrentFloor() <= request.Floor
                    : elevator.GetCurrentFloor() >= request.Floor)
                && elevator.HasRequestsAtOrPastFloor(request.Floor))
            .MinBy(elevator => Math.Abs(elevator.GetCurrentFloor() - request.Floor));
        if (bestElevator is not null)
            return bestElevator;

        //2nd priority: the closest idle one
        bestElevator = _elevators.Where(elevator => elevator.GetCurrentDirection() == Direction.Idle)
            .MinBy(elevator => Math.Abs(elevator.GetCurrentFloor() - request.Floor));
        if (bestElevator is not null)
            return bestElevator;

        //if both not available, select closest elevator in general 
        bestElevator = _elevators
             .MinBy(elevator => Math.Abs(elevator.GetCurrentFloor() - request.Floor));
        return bestElevator!;
    }
}
