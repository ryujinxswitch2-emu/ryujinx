using System;
using System.Collections.Generic;
using System.Linq;

namespace RyujinxHelper;

public sealed record LdnRoom(string TitleId, string Host, bool IsPrivate, bool InProgress);

public static class LdnRoomFilter
{
    public static IEnumerable<LdnRoom> FilterOpenOwned(IEnumerable<LdnRoom> rooms, ISet<string> ownedTitleIds) =>
        rooms.Where(r => !r.IsPrivate && !r.InProgress && ownedTitleIds.Contains(r.TitleId));

    public static void Main(string[] args)
    {
        var owned = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "0100F2C0115B6000" };
        if (args.Length >= 2 && args[0] == "--title-id") owned.Add(args[1]);
        var sample = new[]
        {
            new LdnRoom("0100F2C0115B6000", "HostAlpha", false, false),
            new LdnRoom("0100F2C0115B6000", "HostLocked", true, false),
        };
        var visible = FilterOpenOwned(sample, owned).ToList();
        Console.WriteLine($"ryujinx-helper | open_owned_rooms={visible.Count} | backend=Vulkan");
    }
}
