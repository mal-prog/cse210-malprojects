# Home Network Inventory and Health Monitor

A C# console program for keeping track of the devices on a home, dorm or small office network and checking whether they are working. You add your devices once, ping them all with one menu option, and get a health report showing what is online, slow or offline.

CSE 210 Final Project (open-ended option) by Malcolm.

## Requirements

- .NET SDK 8.0 or newer
- A network connection (to ping real devices)

## How to run

From the repository root:

```
cd final/FinalProject
dotnet run
```

## Using the menu

| Option | What it does |
|---|---|
| 1. Add a device | Pick a type (Router, Switch, Computer, Printer, Smart Device), then enter its name, IP address, MAC address (optional), location and one detail for that type. |
| 2. List devices | Shows every device with its type, IP, location, details and last ping result. |
| 3. Remove a device | Lists the devices and removes the one whose number you enter. |
| 4. Check all devices (ping) | Pings every device (1-second timeout) and records whether it answered and how fast. |
| 5. Show health report | Shows each device's health status and how many devices are online. |
| 6. Save / Load inventory | Type `S` to save or `L` to load `network_inventory.txt`. |
| 7. Quit | Exits the program. |

### Quick test

1. Add a Router with IP `127.0.0.1` (your own computer, so it always answers).
2. Add a Smart Device with IP `10.255.255.1` (nothing lives there, so it stays offline).
3. Choose `4`, then `5`. The router shows `OK` and the smart device shows `INFO - offline`.

A sample `network_inventory.txt` is included, so you can also choose `6` → `L` to load test devices right away.

To find your real router's IP address: on macOS run `ipconfig getoption en0 router`; on Windows run `ipconfig` and look for "Default Gateway". It is usually `192.168.1.1` or `192.168.0.1`.

## How each device type reports its health

Each device type decides for itself how serious it is to be offline:

| Device type | Extra detail | When offline | Other rules |
|---|---|---|---|
| Router | Main gateway (y/n) | CRITICAL | WARNING if the ping takes over 50 ms |
| Switch | Number of ports | CRITICAL (connected devices may be cut off) | |
| Computer | Operating system | WARNING (may be asleep or turned off) | |
| Printer | Color (y/n) | WARNING | |
| Smart Device | Category (TV, speaker, camera...) | INFO (smart devices often sleep) | |

Devices that have not been pinged yet show `UNKNOWN`.

## Save file format

`network_inventory.txt` stores one device per line, separated by `|`:

```
Type|Name|IP|MAC|Location|Extra
Router|Home Router|127.0.0.1|AA:BB:CC:DD:EE:01|Living Room|True
```

Ping results are not saved; run option 4 again after loading.

## Class design

| Class | Responsibility |
|---|---|
| `Device` (abstract) | Shared data (name, IP, MAC, location, last ping) and the summary and save-file format for every device |
| `Router`, `Switch`, `Computer`, `Printer`, `SmartDevice` | Inherit from `Device`; each adds one field and overrides `GetDeviceType()`, `GetHealthStatus()` and its detail methods |
| `PingResult` | Stores whether a ping succeeded, its round-trip time and when it was checked |
| `PingService` | Sends real pings with `System.Net.NetworkInformation.Ping` |
| `NetworkInventory` | Holds the single `List<Device>` and runs actions across all devices |
| `FileManager` | Saves the inventory to a text file and rebuilds the right device types when loading |

### Principles of Programming with Classes

- **Abstraction:** each class has one clear job, such as `PingService` only pinging and `FileManager` only saving and loading.
- **Encapsulation:** every member variable is private. Other classes use public methods, and `NetworkInventory.GetDevices()` returns a copy of the list so it can't be changed from outside.
- **Inheritance:** the fields and methods every device needs are written once in `Device` and reused by all five device types.
- **Polymorphism:** the health report loops through one `List<Device>` and calls `GetHealthStatus()` on each item; each device type returns its own result.

## Notes

- Some networks or firewalls block ping. A device that blocks ping shows as offline even if it is working.
- An invalid IP address is treated as offline instead of crashing the program.
