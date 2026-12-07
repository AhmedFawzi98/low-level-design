namespace AmazonLocker;

public class Compartment
{
    private readonly int _id;
    private CompartmentStatus _status;
    private readonly CompartmentSize _size;

    public Compartment(int id, CompartmentSize size)
    {
        _id = id;
        _size = size;
        _status = CompartmentStatus.Available;
    }

    public CompartmentStatus GetStatus() => _status;

    public CompartmentSize GetSize() => _size;

    public bool IsAvailable() => _status == CompartmentStatus.Available;

    public void MarkAsAvailable() => _status = CompartmentStatus.Available;

    public void MarkAsOccupied() => _status = CompartmentStatus.Occupied;

    public void Open()
    {
        // Unlock the door (physical trigger).
    }
}
