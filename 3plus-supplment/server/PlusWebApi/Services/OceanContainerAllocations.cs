using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace PlusWebApi.Services;

public sealed record ContainerPackageSource(int AllocationId,int HouseId,string HouseBill,int CustomerId,int ContainerId,string ContainerNo,int Packages);
public sealed record CustomerPackageGroup(int CustomerId,long Packages,int[] HouseIds,string[] HouseBills);
public sealed record ContainerPackageGroup(string ContainerNo,int ContainerId,long Packages,CustomerPackageGroup[] Customers);
public static class OceanContainerAllocations
{
    public static ContainerPackageGroup[] Group(IEnumerable<ContainerPackageSource> source)
    {
        var rows=source.ToList();
        if(rows.Any(row=>row.Packages<0))throw new InboundValidationException("A house container has a negative package count. Correct the shipment before allocating charges.");
        if(rows.Select(row=>row.AllocationId).Distinct().Count()!=rows.Count)throw new InboundValidationException("A container allocation was returned more than once.");
        return rows.GroupBy(row=>row.ContainerNo.Trim().ToUpperInvariant()).OrderBy(group=>group.Key).Select(container=>{
            if(container.Select(row=>row.ContainerId).Distinct().Count()!=1)throw new InboundValidationException("Duplicate container numbers exist under this master. Correct the container records first.");
            return new ContainerPackageGroup(container.Key,container.First().ContainerId,container.Sum(row=>(long)row.Packages),container.GroupBy(row=>row.CustomerId).OrderBy(group=>group.Key)
                .Select(customer=>new CustomerPackageGroup(customer.Key,customer.Sum(row=>(long)row.Packages),customer.Select(row=>row.HouseId).Distinct().Order().ToArray(),customer.Select(row=>row.HouseBill).Distinct().Order().ToArray())).ToArray());
        }).ToArray();
    }
    public static string Revision(int masterId,string reference,string masterBill,string branch,IEnumerable<ContainerPackageSource> source) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {masterId,reference,masterBill,branch,rows=source.OrderBy(row=>row.AllocationId)}))));
}
