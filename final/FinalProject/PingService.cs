using System.Net.NetworkInformation;

// Sends real pings to devices and turns the answer into a PingResult.
public class PingService
{
    private int _timeoutMs;

    public PingService(int timeoutMs)
    {
        _timeoutMs = timeoutMs;
    }

    public PingResult PingDevice(Device device)
    {
        try
        {
            using Ping ping = new Ping();
            PingReply reply = ping.Send(device.GetIpAddress(), _timeoutMs);
            bool success = reply.Status == IPStatus.Success;
            return new PingResult(success, success ? reply.RoundtripTime : 0);
        }
        catch (Exception)
        {
            // A bad IP address or a blocked ping counts as unreachable.
            return new PingResult(false, 0);
        }
    }
}
