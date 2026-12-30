using System;
using System.Security.Cryptography;

public static class IdGenerator
{
    public static uint GenerateRandom32()
    {
        byte[] bytes = new byte[4];
        RandomNumberGenerator.Fill(bytes);
        return BitConverter.ToUInt32(bytes, 0);
    }

    public static ulong GenerateRandom64()
    {
        byte[] bytes = new byte[8];
        RandomNumberGenerator.Fill(bytes);
        return BitConverter.ToUInt64(bytes, 0);
    }
}