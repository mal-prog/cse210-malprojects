// Keeps every device in one list and runs actions across all of them.
public class NetworkInventory
{
    private List<Device> _devices = new List<Device>();

    public void AddDevice(Device device)
    {
        _devices.Add(device);
    }

    public bool RemoveDevice(int number)
    {
        int index = number - 1;
        if (index < 0 || index >= _devices.Count)
        {
            return false;
        }
        _devices.RemoveAt(index);
        return true;
    }

    public int GetCount()
    {
        return _devices.Count;
    }

    // Returns a copy so other classes can't change the list directly.
    public List<Device> GetDevices()
    {
        return new List<Device>(_devices);
    }

    public void ReplaceAll(List<Device> devices)
    {
        _devices = new List<Device>(devices);
    }

    public void DisplayAll()
    {
        if (_devices.Count == 0)
        {
            Console.WriteLine("No devices yet. Add one from the menu.");
            return;
        }
        for (int i = 0; i < _devices.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_devices[i].GetDeviceSummary()}");
        }
    }

    public void CheckAll(PingService pingService)
    {
        foreach (Device device in _devices)
        {
            Console.Write($"Pinging {device.GetName()} ({device.GetIpAddress()})... ");
            PingResult result = pingService.PingDevice(device);
            device.SetLastPing(result);
            Console.WriteLine(result.GetDisplayText());
        }
    }

    public void DisplayHealthReport()
    {
        if (_devices.Count == 0)
        {
            Console.WriteLine("No devices to report on.");
            return;
        }

        int online = 0;
        Console.WriteLine("===== Network Health Report =====");
        foreach (Device device in _devices)
        {
            // Polymorphism: each device type decides its own health status.
            Console.WriteLine($"{device.GetName(),-20} {device.GetDeviceType(),-13} {device.GetHealthStatus()}");
            if (device.IsOnline())
            {
                online++;
            }
        }
        Console.WriteLine($"{online} of {_devices.Count} devices online.");
    }
}
