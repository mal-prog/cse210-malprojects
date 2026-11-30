// A router is the gateway to the internet, so being offline is critical.
public class Router : Device
{
    private bool _isGateway;

    public Router(string name, string ipAddress, string macAddress, string location, bool isGateway)
        : base(name, ipAddress, macAddress, location)
    {
        _isGateway = isGateway;
    }

    public override string GetDeviceType()
    {
        return "Router";
    }

    public override string GetHealthStatus()
    {
        if (!HasBeenChecked())
        {
            return "UNKNOWN";
        }
        if (!IsOnline())
        {
            return _isGateway ? "CRITICAL - internet gateway is down" : "CRITICAL - router is down";
        }
        if (GetLastPing().GetRoundTripMs() > 50)
        {
            return "WARNING - router is responding slowly";
        }
        return "OK";
    }

    protected override string GetExtraDetails()
    {
        return _isGateway ? "Main gateway" : "Secondary router";
    }

    protected override string GetExtraFileData()
    {
        return _isGateway.ToString();
    }
}
