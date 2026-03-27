namespace NetWatch.Core.Collections;

public sealed class RingBuffer<T>
{
    private T[] Buffer { get; }
    private int Head { get; set; }
    private object Lock { get; } = new();

    public int Capacity => Buffer.Length;

    public RingBuffer(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);

        Buffer = new T[capacity];
    }

    public void Write(T value)
    {
        lock (Lock)
        {
            Buffer[Head] = value;
            Head = (Head + 1) % Buffer.Length;
        }
    }

    public void CopyTo(Span<T> destination)
    {
        if (destination.Length < Buffer.Length)
        {
            throw new ArgumentException("Destination too small.", nameof(destination));
        }

        lock (Lock)
        {
            int tail = Head;
            for (int i = 0; i < Buffer.Length; i++)
            {
                destination[i] = Buffer[(tail + i) % Buffer.Length];
            }
        }
    }
}
