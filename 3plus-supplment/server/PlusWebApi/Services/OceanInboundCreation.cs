using PlusWebApi.Models;

namespace PlusWebApi.Services;

public static class OceanInboundCreation
{
    public static TMemo History(int id, string table, string actor, DateTime now)
    {
        var memo = OceanInboundDocuments.New<TMemo>();
        memo.FTbid = id; memo.FTbname = table; memo.FTitle = "Update History";
        memo.FContents = $"{now:MM/dd/yyyy HH:mm} BY {actor}";
        memo.FU1id = actor; memo.FU2id = actor; memo.FU1date = now; memo.FU2date = now;
        return memo;
    }

    // PLUS expects a PO/goods placeholder for each house container without goods.
    // Never attach another house's containers or duplicate operator-entered goods.
    public static IEnumerable<TOihpono> DefaultGoods(int houseId, IEnumerable<int> allocatedContainers, IEnumerable<int> goodsContainers)
    {
        var covered = goodsContainers.ToHashSet();
        foreach (var containerId in allocatedContainers.Distinct().Where(id => id > 0 && !covered.Contains(id)))
        {
            var goods = OceanInboundDocuments.New<TOihpono>();
            goods.FOihblid = houseId; goods.FCntrlinkId = containerId;
            goods.FPono = "N/A"; goods.FShipUnit = "PLTS";
            yield return goods;
        }
    }
}
