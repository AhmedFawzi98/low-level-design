namespace ParkingLot;

public class ParkingSpot
{
    private readonly string _id;
    private readonly ParkingSpotType _type;

    public ParkingSpot(string id, ParkingSpotType type)
    {
        _id = id;
        _type = type;
    }

    public string GetId() => _id;

    public ParkingSpotType GetSpotType() => _type;
}
