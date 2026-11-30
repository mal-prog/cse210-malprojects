// Stores the result of one ping check.
public class PingResult
{
    private bool _isSuccess;
    private long _roundTripMs;
    private DateTime _checkedAt;

    public PingResult(bool isSuccess, long roundTripMs)
    {
        _isSuccess = isSuccess;
        _roundTripMs = roundTripMs;
        _checkedAt = DateTime.Now;
    }

    public bool IsSuccess()
    {
        return _isSuccess;
    }

    public long GetRoundTripMs()
    {
        return _roundTripMs;
    }

    public string GetDisplayText()
    {
        string time = _checkedAt.ToString("h:mm tt");
        return _isSuccess ? $"Online, {_roundTripMs} ms (checked {time})" : $"Offline (checked {time})";
    }
}
