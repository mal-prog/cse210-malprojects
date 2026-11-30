// A network switch connects many devices, so an outage affects all of them.
public class Switch : Device
{
    private int _portCount;

    public Switch(string name, string ipAddress, string macAddress, string location, int portCount)
        : base(name, ipAddress, macAddress, location)
    {
        _portCount = portCount;
    }

    public override string GetDeviceType()
    {
        return "Switch";
    }

    public override string GetHealthStatus()
    {
        if (!HasBeenChecked())
        {
            return "UNKNOWN";
        }
        if (!IsOnline())
        {
            return $"CRITICAL - up to {_portCount} connected devices may be cut off";
        }
        return "OK";
    }

    protected override string GetExtraDetails()
    {
        return $"{_portCount} ports";
    }

    protected override string GetExtraFileData()
    {
        return _portCount.ToString();
    }
}
