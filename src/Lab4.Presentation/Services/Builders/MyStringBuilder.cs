namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services.Builders;

public class MyStringBuilder
{
    private char[] Buffer { get; set; }

    private int BufferLength { get; set; }

    public MyStringBuilder(int initialCapacity = 16)
    {
        Buffer = new char[initialCapacity];
        BufferLength = 0;
    }

    public int Length => BufferLength;

    public MyStringBuilder Append(string? text)
    {
        if (text == null)
            return this;

        EnsureCapacity(BufferLength + text.Length);

        for (int i = 0; i < text.Length; i++)
        {
            Buffer[BufferLength + i] = text[i];
        }

        BufferLength += text.Length;
        return this;
    }

    public void Clear()
    {
        BufferLength = 0;
    }

    public override string ToString()
    {
        return new string(Buffer, 0, BufferLength);
    }

    private void EnsureCapacity(int required)
    {
        if (Buffer.Length >= required)
            return;

        int newCapacity = Math.Max(Buffer.Length * 2, required);
        char[] newBuffer = new char[newCapacity];

        Array.Copy(Buffer, newBuffer, BufferLength);
        Buffer = newBuffer;
    }
}