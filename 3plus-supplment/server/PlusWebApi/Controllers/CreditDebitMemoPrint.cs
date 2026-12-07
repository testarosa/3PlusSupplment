using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PlusWebApi.Controllers;

public sealed partial class CreditDebitMemosController
{
    private const string OceanHouse = "T_OIHMAIN", OceanMaster = "T_OIMMAIN";
    private const string AirHouse = "T_AIHMAIN", AirMaster = "T_AIMMAIN";

    [HttpGet("memos/{id:int}/print-data")]
    public async Task<IActionResult> GetMemoPrintData(int id, CancellationToken token)
    {
        var memo = await GetMemoDto(id, token);
        if (memo is null) return NotFound();

        var printIssuer = await (from user in dbContext.TUsers.AsNoTracking()
                                 join branch in dbContext.TCodebranches.AsNoTracking()
                                     on user.FBranch equals branch.FBranch
                                 where user.FUserId == memo.CreatedBy
                                 select new {
                                     Branch = branch.FBranch, Name = branch.FName, Address = branch.FAddress,
                                     Phone = branch.FPhone, Fax = branch.FFax, Email = user.FEmail,
                                     Remarks = branch.FCrDrRemarks
                                 }).SingleOrDefaultAsync(token);
        var printRemarks = printIssuer?.Remarks;
        if (string.IsNullOrWhiteSpace(printRemarks))
            printRemarks = await dbContext.TCodedata.AsNoTracking().OrderBy(code => code.FId)
                .Select(code => code.FCrdrremarks).FirstOrDefaultAsync(token);
        var agent = await (from company in dbContext.TCompanies.AsNoTracking()
                           where company.FId == memo.AgentCompanyId
                           from contact in dbContext.TCompanycontacts.AsNoTracking()
                               .Where(contact => contact.FCompanyId == company.FId)
                               .OrderByDescending(contact => contact.FPrimary == "1" || contact.FPrimary == "Y")
                               .ThenBy(contact => contact.FId).Take(1).DefaultIfEmpty()
                           select new {
                               company.FId, company.FSname, company.FFname,
                               company.FAddr, company.FCity, company.FState, company.FZipCode, company.FCountry,
                               FContact = contact == null ? null : contact.FContact,
                               FPhone = contact == null ? null : contact.FPhone,
                               FFax = contact == null ? null : contact.FFax,
                               FEmail = contact == null ? null : contact.FEmail
                           }).SingleOrDefaultAsync(token);
        var lines = await dbContext.TCrdbdetails.AsNoTracking().Where(line => line.FCrDbHdid == id)
            .OrderBy(line => line.FId)
            .Select(line => new { line.FStbname, line.FStbid, line.FDescription,
                line.FRevenue, line.FCost, line.FPpcc, line.FDebit, line.FCredit,
                BillNumber = line.FStbname.Trim() == OceanHouse
                    ? dbContext.TOihmains.Where(bill => bill.FId == line.FStbid).Select(bill => bill.FHblno).FirstOrDefault()
                    : line.FStbname.Trim() == OceanMaster
                    ? dbContext.TOimmains.Where(bill => bill.FId == line.FStbid).Select(bill => bill.FMblno).FirstOrDefault()
                    : line.FStbname.Trim() == AirHouse
                    ? dbContext.TAihmains.Where(bill => bill.FId == line.FStbid).Select(bill => bill.FHawbNo).FirstOrDefault()
                    : line.FStbname.Trim() == AirMaster
                    ? dbContext.TAimmains.Where(bill => bill.FId == line.FStbid).Select(bill => bill.FMawbNo).FirstOrDefault()
                    : null })
            .ToListAsync(token);
        var shipment = await GetPrintShipment(memo.SourceTable, memo.SourceId, token);
        return Ok(new { memo, agent, shipment, lines, printIssuer, printRemarks });
    }

    private async Task<PrintShipment?> GetPrintShipment(string? table, int id, CancellationToken token)
    {
        if (id <= 0) return null;
        if (table?.Trim().ToUpperInvariant() == OceanHouse)
            return await (from house in dbContext.TOihmains.AsNoTracking()
                          where house.FId == id
                          join parent in dbContext.TOimmains.AsNoTracking() on house.FOimblid equals parent.FId into parents
                          from master in parents.DefaultIfEmpty()
                          select new PrintShipment {
                              Reference = master == null ? "" : master.FRefNo, MasterBill = master == null ? "" : master.FMblno,
                              HouseBill = house.FHblno, Commodity = house.FCommodity,
                              LoadingPort = master == null ? "" : master.FLoadingPort, DischargePort = master == null ? "" : master.FDisCharge,
                              FinalDestination = house.FFinalDest, Vessel = master == null ? "" : master.FVessel,
                              Voyage = master == null ? "" : master.FVoyage, Packages = house.FPkgs, Unit = house.FPunit,
                              Etd = master == null ? null : master.FEtd, Eta = master == null ? null : master.FEta,
                              FinalEta = house.FFeta, Kgs = house.FKgs, Lbs = house.FLbs, Cbm = house.FCbm
                          }).SingleOrDefaultAsync(token);
        if (table?.Trim().ToUpperInvariant() == OceanMaster)
            return await dbContext.TOimmains.AsNoTracking().Where(master => master.FId == id)
                .Select(master => new PrintShipment {
                    Reference = master.FRefNo, MasterBill = master.FMblno, Commodity = master.FMCommodity,
                    LoadingPort = master.FLoadingPort, DischargePort = master.FDisCharge, FinalDestination = master.FFinalDest,
                    Vessel = master.FVessel, Voyage = master.FVoyage, Etd = master.FEtd, Eta = master.FEta, FinalEta = master.FFeta
                }).SingleOrDefaultAsync(token);
        if (table?.Trim().ToUpperInvariant() == AirHouse)
            return await (from house in dbContext.TAihmains.AsNoTracking()
                          where house.FId == id
                          join parent in dbContext.TAimmains.AsNoTracking() on house.FAimblid equals parent.FId into parents
                          from master in parents.DefaultIfEmpty()
                          select new PrintShipment {
                              Reference = master == null ? "" : master.FRefNo, MasterBill = master == null ? "" : master.FMawbNo,
                              HouseBill = house.FHawbNo, Commodity = house.FCommodity, FinalDestination = house.FFinalDest,
                              LoadingPort = master == null ? "" : master.FLoadingPort, DischargePort = master == null ? "" : master.FDischarge,
                              Vessel = master == null ? "" : master.FFltno, Packages = house.FPkgs, Unit = house.FPunit,
                              Etd = master == null ? null : master.FEtd, Eta = master == null ? null : master.FEta,
                              FinalEta = house.FFeta
                          }).SingleOrDefaultAsync(token);
        if (table?.Trim().ToUpperInvariant() == AirMaster)
            return await dbContext.TAimmains.AsNoTracking().Where(master => master.FId == id)
                .Select(master => new PrintShipment {
                    Reference = master.FRefNo, MasterBill = master.FMawbNo, LoadingPort = master.FLoadingPort,
                    DischargePort = master.FDischarge, Vessel = master.FFltno, Etd = master.FEtd, Eta = master.FEta, Packages = master.FPkgs
                }).SingleOrDefaultAsync(token);
        return null;
    }

    private sealed record PrintShipment
    {
        public string? Reference { get; init; }
        public string? MasterBill { get; init; }
        public string? HouseBill { get; init; }
        public string? Commodity { get; init; }
        public string? LoadingPort { get; init; }
        public string? DischargePort { get; init; }
        public string? FinalDestination { get; init; }
        public string? Vessel { get; init; }
        public string? Voyage { get; init; }
        public double? Packages { get; init; }
        public string? Unit { get; init; }
        public DateTime? Etd { get; init; }
        public DateTime? Eta { get; init; }
        public DateTime? FinalEta { get; init; }
        public double? Kgs { get; init; }
        public double? Lbs { get; init; }
        public double? Cbm { get; init; }
    }
}
