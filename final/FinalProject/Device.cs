// Base class for every device on the network.
// Holds the data and behavior that all device types share (inheritance),
// and declares the methods each device type answers in its own way (polymorphism).
public abstract class Device
{
    private string _name;
    private string _ipAddress;
    private string _macAddress;
    private string _location;
    private PingResult _lastPing;

    public Device(string name, string ipAddress, string macAddress, string location)
    {
        _name = name;
        _ipAddress = ipAddress;
        _macAddress = macAddress;
        _location = location;
        _lastPing = null;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetIpAddress()
    {
        return _ipAddress;
    }

    public PingResult GetLastPing()
    {
        return _lastPing;
    }

    public void SetLastPing(PingResult result)
    {
        _lastPing = result;
    }

    public bool HasBeenChecked()
    {
        return _lastPing != null;
    }

    public bool IsOnline()
    {
        return _lastPing != null && _lastPing.IsSuccess();
    }

    // Each derived class names its own type.
    public abstract string GetDeviceType();

    // Each derived class decides what "healthy" means for it.
    public abstract string GetHealthStatus();

    // Extra details only the derived class knows about.
    protected abstract string GetExtraDetails();

    // Extra fields only the derived class knows how to save.
    protected abstract string GetExtraFileData();

    // Shared summary line. Derived classes fill in the details through GetExtraDetails().
    public virtual string GetDeviceSummary()
    {
        string status = HasBeenChecked() ? _lastPing.GetDisplayText() : "Not checked yet";
        return $"[{GetDeviceType()}] {_name} - {_ipAddress} ({_location}) | {GetExtraDetails()} | {status}";
    }

    // One line per device in the save file: Type|Name|IP|MAC|Location|Extra
    public string GetFileString()
    {
        return $"{GetDeviceType()}|{_name}|{_ipAddress}|{_macAddress}|{_location}|{GetExtraFileData()}";
    }
}
