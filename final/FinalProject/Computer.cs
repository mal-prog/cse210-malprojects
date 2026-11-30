// A computer is often turned off or asleep, so offline is only a warning.
public class Computer : Device
{
    private string _operatingSystem;

    public Computer(string name, string ipAddress, string macAddress, string location, string operatingSystem)
        : base(name, ipAddress, macAddress, location)
    {
        _operatingSystem = operatingSystem;
    }

    public override string GetDeviceType()
    {
        return "Computer";
    }

    public override string GetHealthStatus()
    {
        if (!HasBeenChecked())
        {
            return "UNKNOWN";
        }
        if (!IsOnline())
        {
            return "WARNING - offline (it may be asleep or turned off)";
        }
        return "OK";
    }

    protected override string GetExtraDetails()
    {
        return _operatingSystem;
    }

    protected override string GetExtraFileData()
    {
        return _operatingSystem;
    }
}
