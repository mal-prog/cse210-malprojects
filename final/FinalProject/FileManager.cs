// Saves the inventory to a text file and loads it back.
public class FileManager
{
    private string _filename;

    public FileManager(string filename)
    {
        _filename = filename;
    }

    public string GetFilename()
    {
        return _filename;
    }

    public void Save(NetworkInventory inventory)
    {
        using StreamWriter writer = new StreamWriter(_filename);
        foreach (Device device in inventory.GetDevices())
        {
            writer.WriteLine(device.GetFileString());
        }
    }

    public List<Device> Load()
    {
        List<Device> devices = new List<Device>();
        if (!File.Exists(_filename))
        {
            return devices;
        }

        foreach (string line in File.ReadAllLines(_filename))
        {
            Device device = CreateDeviceFromLine(line);
            if (device != null)
            {
                devices.Add(device);
            }
        }
        return devices;
    }

    // Reads one saved line and builds the right kind of device.
    private Device CreateDeviceFromLine(string line)
    {
        string[] parts = line.Split('|');
        if (parts.Length < 6)
        {
            return null;
        }

        string type = parts[0];
        string name = parts[1];
        string ip = parts[2];
        string mac = parts[3];
        string location = parts[4];
        string extra = parts[5];

        switch (type)
        {
            case "Router":
                return new Router(name, ip, mac, location, bool.Parse(extra));
            case "Switch":
                return new Switch(name, ip, mac, location, int.Parse(extra));
            case "Computer":
                return new Computer(name, ip, mac, location, extra);
            case "Printer":
                return new Printer(name, ip, mac, location, bool.Parse(extra));
            case "Smart Device":
                return new SmartDevice(name, ip, mac, location, extra);
            default:
                return null;
        }
    }
}
