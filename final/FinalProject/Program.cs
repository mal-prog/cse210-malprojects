// Home Network Inventory and Health Monitor
// CSE 210 Final Project (Open-ended)

class Program
{
    static void Main(string[] args)
    {
        NetworkInventory inventory = new NetworkInventory();
        PingService pingService = new PingService(1000);
        FileManager fileManager = new FileManager("network_inventory.txt");

        string choice = "";
        while (choice != "7")
        {
            Console.WriteLine();
            Console.WriteLine("=== Home Network Inventory and Health Monitor ===");
            Console.WriteLine($"Devices tracked: {inventory.GetCount()}");
            Console.WriteLine("1. Add a device");
            Console.WriteLine("2. List devices");
            Console.WriteLine("3. Remove a device");
            Console.WriteLine("4. Check all devices (ping)");
            Console.WriteLine("5. Show health report");
            Console.WriteLine("6. Save / Load inventory");
            Console.WriteLine("7. Quit");
            Console.Write("Select an option: ");
            choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Device device = CreateDevice();
                    if (device != null)
                    {
                        inventory.AddDevice(device);
                        Console.WriteLine($"Added {device.GetName()}.");
                    }
                    break;
                case "2":
                    inventory.DisplayAll();
                    break;
                case "3":
                    inventory.DisplayAll();
                    if (inventory.GetCount() > 0)
                    {
                        Console.Write("Number of the device to remove: ");
                        int.TryParse(Console.ReadLine(), out int number);
                        Console.WriteLine(inventory.RemoveDevice(number) ? "Device removed." : "Invalid number.");
                    }
                    break;
                case "4":
                    inventory.CheckAll(pingService);
                    break;
                case "5":
                    inventory.DisplayHealthReport();
                    break;
                case "6":
                    SaveOrLoad(inventory, fileManager);
                    break;
                case "7":
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Please choose 1-7.");
                    break;
            }
        }
    }

    static Device CreateDevice()
    {
        Console.WriteLine("Device types: 1. Router  2. Switch  3. Computer  4. Printer  5. Smart Device");
        Console.Write("Choose a type: ");
        string type = Console.ReadLine();
        if (type != "1" && type != "2" && type != "3" && type != "4" && type != "5")
        {
            Console.WriteLine("Invalid type.");
            return null;
        }

        string name = Ask("Name: ");
        string ip = Ask("IP address (e.g. 192.168.1.1): ");
        string mac = Ask("MAC address (or leave blank): ");
        string location = Ask("Location (e.g. Office): ");

        switch (type)
        {
            case "1":
                return new Router(name, ip, mac, location, Ask("Is this the main gateway? (y/n): ").ToLower() == "y");
            case "2":
                int.TryParse(Ask("Number of ports: "), out int ports);
                return new Switch(name, ip, mac, location, ports);
            case "3":
                return new Computer(name, ip, mac, location, Ask("Operating system: "));
            case "4":
                return new Printer(name, ip, mac, location, Ask("Color printer? (y/n): ").ToLower() == "y");
            default:
                return new SmartDevice(name, ip, mac, location, Ask("Category (TV, speaker, camera...): "));
        }
    }

    static void SaveOrLoad(NetworkInventory inventory, FileManager fileManager)
    {
        string answer = Ask("Type S to save or L to load: ").ToUpper();
        if (answer == "S")
        {
            fileManager.Save(inventory);
            Console.WriteLine($"Saved {inventory.GetCount()} devices to {fileManager.GetFilename()}.");
        }
        else if (answer == "L")
        {
            inventory.ReplaceAll(fileManager.Load());
            Console.WriteLine($"Loaded {inventory.GetCount()} devices from {fileManager.GetFilename()}.");
        }
        else
        {
            Console.WriteLine("Nothing saved or loaded.");
        }
    }

    static string Ask(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        return input == null ? "" : input.Trim();
    }
}
