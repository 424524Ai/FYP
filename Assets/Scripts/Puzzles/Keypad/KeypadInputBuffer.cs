// Stores entered ASCII digits independently of Unity UI and the authoritative password.
public sealed class KeypadInputBuffer
{
    public string Input { get; private set; } = "";
    public bool IsComplete => Input.Length == 4;
    public bool TryAppendDigit(int digit)
    {
        if (digit < 0 || digit > 9 || IsComplete) return false;
        Input += (char)('0' + digit);
        return true;
    }
    public void Clear() { Input = ""; }
}
