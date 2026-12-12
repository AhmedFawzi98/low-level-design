namespace Elevator;

public class Elevator
{
	private readonly HashSet<Request> _requests;

	private int _currentFloor;
	private Direction _currentDirection;

    public Elevator()
	{
		_currentFloor = 0;
		_currentDirection = Direction.Idle;
		_requests = new();
	}

	public bool TryAssignRequest(Request request)
	{
		if (!request.IsValid())
			return false;

		if (request.Type == RequestType.Cabin && request.Floor == _currentFloor)
			return true;

		_requests.Add(request);
		return true;
	}


	public void Step()
	{
        if (_requests.Count == 0)
        {
            _currentDirection = Direction.Idle;
            return;
        }

        if (_currentDirection == Direction.Idle)
            DirectIdleElevator();

        HandleRequestsAtCurrentFloor();

        if (_requests.Count == 0)
        {
            _currentDirection = Direction.Idle;
            return;
        }

        //reverse if needed, and dont move (to handle requests at current floor of different direction that wasn't handled this step)
        if (!HasRequestsAhead(_currentDirection))
        {
            _currentDirection = _currentDirection == Direction.Up
                ? Direction.Down
                : Direction.Up;

            return;
        }

        if (_currentDirection == Direction.Up)
            _currentFloor++;
        else if(_currentDirection == Direction.Down)
            _currentFloor--;
    }


	public Direction GetCurrentDirection() => _currentDirection;


	public int GetCurrentFloor() => _currentFloor;


	public bool HasRequestsAtOrPastFloor(int floor)
	{
		if (_currentDirection == Direction.Up)
			return _requests.Any(request => request.Floor >= floor && request.Type is (RequestType.HallUp or RequestType.Cabin));
		else if (_currentDirection == Direction.Down)
            return _requests.Any(request => request.Floor <= floor && request.Type is (RequestType.HallDown or RequestType.Cabin));
        else
            return false;
	}

    private void HandleRequestsAtCurrentFloor()
    {
        RequestType satisfiableHallRequestType = _currentDirection == Direction.Up
            ? RequestType.HallUp
            : RequestType.HallDown;

        Request hallRequest = new Request(_currentFloor, satisfiableHallRequestType);

        Request cabinRequest = new Request(_currentFloor, RequestType.Cabin);

        bool hallRequestSatsfied = _requests.Remove(hallRequest);
        bool cabinRequestSatsfied = _requests.Remove(cabinRequest);

        if (hallRequestSatsfied || cabinRequestSatsfied)
        {
            //open door (out of scope
        }
    }

    private void DirectIdleElevator()
    {
        //should go to the closest up or down
        Request closestRequest = _requests.MinBy(request => Math.Abs(request.Floor - _currentFloor));
        if (closestRequest.Floor >= _currentFloor)
        {
            _currentDirection = Direction.Up;
        }
        else if (closestRequest.Floor < _currentFloor)
        {
            _currentDirection = Direction.Down;
        }
    }

    private bool HasRequestsAhead(Direction direction)
    {
        return direction == Direction.Up
            ? _requests.Any(request => request.Floor > _currentFloor)
            : _requests.Any(request => request.Floor < _currentFloor);
    }
}
