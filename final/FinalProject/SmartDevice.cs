// Smart home devices (TVs, speakers, cameras) drop off often, so offline is just informational.
public class SmartDevice : Device
{
    private string _category;

    public SmartDevice(string name, string ipAddress, string macAddress, string location, string category)
        : base(name, ipAddress, macAddress, location)
    {
        _category = category;
    }

    public override string GetDeviceType()
    {
        return "Smart Device";
    }

    public override string GetHealthStatus()
    {
        if (!HasBeenChecked())
        {
            return "UNKNOWN";
        }
        if (!IsOnline())
        {
            return "INFO - offline (smart devices often sleep to save power)";
        }
        return "OK";
    }

    protected override string GetExtraDetails()
    {
        return _category;
    }

    protected override string GetExtraFileData()
    {
        return _category;
    }
}
