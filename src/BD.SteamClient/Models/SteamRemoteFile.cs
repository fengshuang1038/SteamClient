namespace BD.SteamClient.Models;

public class SteamRemoteFile : ReactiveObject
{
    public string Name { get; private set; }

    public bool Exists { get; }

    public bool IsPersisted { get; }

    public long Size { get; }

    public DateTimeOffset Timestamp { get; }

#if (WINDOWS || MACCATALYST || MACOS || LINUX) && !(IOS || ANDROID)

    /// <summary>
    /// 同步平台标志位。原先使用 SteamKit2 的 <c>ERemoteStoragePlatform</c> 枚举，
    /// 二改版已移除 SteamKit2 依赖，改用等价的底层整型标志。
    /// </summary>
    public int SyncPlatforms { get; set; }

#endif

    public SteamRemoteFile(string name)
    {
        Name = name;
    }

    public SteamRemoteFile(string name, long length, bool exists, bool isPersisted, long timestamp)
    {
        Name = name;
        Size = length;
        Exists = exists;
        IsPersisted = isPersisted;
        Timestamp = timestamp.ToDateTimeOffsetS();
    }

    public int Read(byte[] buffer)
    {
        return ISteamworksLocalApiService.Instance.FileRead(Name, buffer);
    }

    public byte[] ReadAllBytes()
    {
        byte[] buffer = new byte[Size];
        int read = Read(buffer);
        if (read != buffer.Length)
            throw new IOException("Could not read entire file.");
        return buffer;
    }

    public bool WriteAllBytes(byte[] buffer)
    {
        return ISteamworksLocalApiService.Instance.FileWrite(Name, buffer);
    }

    public bool Forget()
    {
        return ISteamworksLocalApiService.Instance.FileForget(Name);
    }

    public bool Delete()
    {
        return ISteamworksLocalApiService.Instance.FileDelete(Name);
    }
}