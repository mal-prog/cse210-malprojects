// A printer being offline is an inconvenience, not an emergency.
public class Printer : Device
{
    private bool _isColor;

    public Printer(string name, string ipAddress, string macAddress, string location, bool isColor)
        : base(name, ipAddress, macAddress, location)
    {
        _isColor = isColor;
    }

    public override string GetDeviceType()
    {
        return "Printer";
    }

    public override string GetHealthStatus()
    {
        if (!HasBeenChecked())
        {
            return "UNKNOWN";
        }
        if (!IsOnline())
        {
            return "WARNING - printer is unreachable";
        }
        return "OK";
    }

    protected override string GetExtraDetails()
    {
        return _isColor ? "Color" : "Black and white";
    }

    protected override string GetExtraFileData()
    {
        return _isColor.ToString();
    }
}
