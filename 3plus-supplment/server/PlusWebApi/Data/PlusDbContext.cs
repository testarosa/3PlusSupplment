using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Models;

namespace PlusWebApi.Data;

public partial class PlusDbContext : DbContext
{
    public PlusDbContext(DbContextOptions<PlusDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<TAbireqdet> TAbireqdets { get; set; }

    public virtual DbSet<TAbireqhd> TAbireqhds { get; set; }

    public virtual DbSet<TAescommodity> TAescommodities { get; set; }

    public virtual DbSet<TAesmain> TAesmains { get; set; }

    public virtual DbSet<TAesveh> TAesvehs { get; set; }

    public virtual DbSet<TAesvid> TAesvids { get; set; }

    public virtual DbSet<TAihacct> TAihaccts { get; set; }

    public virtual DbSet<TAihmain> TAihmains { get; set; }

    public virtual DbSet<TAihpono> TAihponos { get; set; }

    public virtual DbSet<TAimacct> TAimaccts { get; set; }

    public virtual DbSet<TAimmain> TAimmains { get; set; }

    public virtual DbSet<TAmemo> TAmemos { get; set; }

    public virtual DbSet<TAohacct> TAohaccts { get; set; }

    public virtual DbSet<TAohchg> TAohchgs { get; set; }

    public virtual DbSet<TAohmain> TAohmains { get; set; }

    public virtual DbSet<TAohpono> TAohponos { get; set; }

    public virtual DbSet<TAohquodetail> TAohquodetails { get; set; }

    public virtual DbSet<TAohquotation> TAohquotations { get; set; }

    public virtual DbSet<TAoinv> TAoinvs { get; set; }

    public virtual DbSet<TAommain> TAommains { get; set; }

    public virtual DbSet<TAotherinfo> TAotherinfos { get; set; }

    public virtual DbSet<TAotherlocal> TAotherlocals { get; set; }

    public virtual DbSet<TApdetail> TApdetails { get; set; }

    public virtual DbSet<TAphd> TAphds { get; set; }

    public virtual DbSet<TAutochgdetail> TAutochgdetails { get; set; }

    public virtual DbSet<TAutochghd> TAutochghds { get; set; }

    public virtual DbSet<TBatchdetail> TBatchdetails { get; set; }

    public virtual DbSet<TBatchmainhd> TBatchmainhds { get; set; }

    public virtual DbSet<TBlinfo> TBlinfos { get; set; }

    public virtual DbSet<TBnxbldetail> TBnxbldetails { get; set; }

    public virtual DbSet<TCabkreq> TCabkreqs { get; set; }

    public virtual DbSet<TCabkrsp> TCabkrsps { get; set; }

    public virtual DbSet<TCaclause> TCaclauses { get; set; }

    public virtual DbSet<TCacntr> TCacntrs { get; set; }

    public virtual DbSet<TCahz> TCahzs { get; set; }

    public virtual DbSet<TCali> TCalis { get; set; }

    public virtual DbSet<TCaparty> TCaparties { get; set; }

    public virtual DbSet<TCaref> TCarefs { get; set; }

    public virtual DbSet<TCasireq> TCasireqs { get; set; }

    public virtual DbSet<TCasirsp> TCasirsps { get; set; }

    public virtual DbSet<TCfschgdetail> TCfschgdetails { get; set; }

    public virtual DbSet<TCfschghd> TCfschghds { get; set; }

    public virtual DbSet<TCodeairline> TCodeairlines { get; set; }

    public virtual DbSet<TCodeairport> TCodeairports { get; set; }

    public virtual DbSet<TCodeairrate> TCodeairrates { get; set; }

    public virtual DbSet<TCodeantitle> TCodeantitles { get; set; }

    public virtual DbSet<TCodebank> TCodebanks { get; set; }

    public virtual DbSet<TCodebltype> TCodebltypes { get; set; }

    public virtual DbSet<TCodebranch> TCodebranches { get; set; }

    public virtual DbSet<TCodebranchbank> TCodebranchbanks { get; set; }

    public virtual DbSet<TCodecargostatus> TCodecargostatuses { get; set; }

    public virtual DbSet<TCodecharge> TCodecharges { get; set; }

    public virtual DbSet<TCodecommodity> TCodecommodities { get; set; }

    public virtual DbSet<TCodecontainer> TCodecontainers { get; set; }

    public virtual DbSet<TCodecountry> TCodecountries { get; set; }

    public virtual DbSet<TCodecurrency> TCodecurrencies { get; set; }

    public virtual DbSet<TCodedatum> TCodedata { get; set; }

    public virtual DbSet<TCodeeic> TCodeeics { get; set; }

    public virtual DbSet<TCodeglno> TCodeglnos { get; set; }

    public virtual DbSet<TCodegroup> TCodegroups { get; set; }

    public virtual DbSet<TCodelic> TCodelics { get; set; }

    public virtual DbSet<TCodemovetype> TCodemovetypes { get; set; }

    public virtual DbSet<TCodeoceanport> TCodeoceanports { get; set; }

    public virtual DbSet<TCodeoceanunport> TCodeoceanunports { get; set; }

    public virtual DbSet<TCodeothertype> TCodeothertypes { get; set; }

    public virtual DbSet<TCodepkg> TCodepkgs { get; set; }

    public virtual DbSet<TCodescac> TCodescacs { get; set; }

    public virtual DbSet<TCodeschdb> TCodeschdbs { get; set; }

    public virtual DbSet<TCodesman> TCodesmen { get; set; }

    public virtual DbSet<TCodestate> TCodestates { get; set; }

    public virtual DbSet<TCodevessel> TCodevessels { get; set; }

    public virtual DbSet<TCompany> TCompanies { get; set; }

    public virtual DbSet<TCompanybroker> TCompanybrokers { get; set; }

    public virtual DbSet<TCompanycontact> TCompanycontacts { get; set; }

    public virtual DbSet<TCompanygroup> TCompanygroups { get; set; }

    public virtual DbSet<TCorrdetail> TCorrdetails { get; set; }

    public virtual DbSet<TCorrhd> TCorrhds { get; set; }

    public virtual DbSet<TCrdbdetail> TCrdbdetails { get; set; }

    public virtual DbSet<TCrdbhd> TCrdbhds { get; set; }

    public virtual DbSet<TDepodetail> TDepodetails { get; set; }

    public virtual DbSet<TDepohd> TDepohds { get; set; }

    public virtual DbSet<TDocattach> TDocattaches { get; set; }

    public virtual DbSet<TDoccomment> TDoccomments { get; set; }

    public virtual DbSet<TDocdt> TDocdts { get; set; }

    public virtual DbSet<TDochd> TDochds { get; set; }

    public virtual DbSet<TDocmemo> TDocmemos { get; set; }

    public virtual DbSet<TDocto> TDoctos { get; set; }

    public virtual DbSet<TDomain> TDomains { get; set; }

    public virtual DbSet<TEdiacdetail> TEdiacdetails { get; set; }

    public virtual DbSet<TEdiachd> TEdiachds { get; set; }

    public virtual DbSet<TGencontainer> TGencontainers { get; set; }

    public virtual DbSet<TGenmain> TGenmains { get; set; }

    public virtual DbSet<TGlSubcodej> TGlSubcodejs { get; set; }

    public virtual DbSet<TIftman> TIftmen { get; set; }

    public virtual DbSet<TInitclient> TInitclients { get; set; }

    public virtual DbSet<TIntuserdetail> TIntuserdetails { get; set; }

    public virtual DbSet<TIntuserhd> TIntuserhds { get; set; }

    public virtual DbSet<TInvendetail> TInvendetails { get; set; }

    public virtual DbSet<TInvenhd> TInvenhds { get; set; }

    public virtual DbSet<TInvodetail> TInvodetails { get; set; }

    public virtual DbSet<TInvohd> TInvohds { get; set; }

    public virtual DbSet<TJourdetail> TJourdetails { get; set; }

    public virtual DbSet<TJourhd> TJourhds { get; set; }

    public virtual DbSet<TLogattach> TLogattaches { get; set; }

    public virtual DbSet<TLogdetail> TLogdetails { get; set; }

    public virtual DbSet<TLogfile> TLogfiles { get; set; }

    public virtual DbSet<TLogmain> TLogmains { get; set; }

    public virtual DbSet<TMemo> TMemos { get; set; }

    public virtual DbSet<TMergehistory> TMergehistories { get; set; }

    public virtual DbSet<TNlogBackup> TNlogBackups { get; set; }

    public virtual DbSet<TNlogattach> TNlogattaches { get; set; }

    public virtual DbSet<TNlogdetail> TNlogdetails { get; set; }

    public virtual DbSet<TNlogfile> TNlogfiles { get; set; }

    public virtual DbSet<TNlogmain> TNlogmains { get; set; }

    public virtual DbSet<TOdtcUom> TOdtcUoms { get; set; }

    public virtual DbSet<TOdtcUsmlcat> TOdtcUsmlcats { get; set; }

    public virtual DbSet<TOihacct> TOihaccts { get; set; }

    public virtual DbSet<TOihcontainer> TOihcontainers { get; set; }

    public virtual DbSet<TOihmain> TOihmains { get; set; }

    public virtual DbSet<TOihpono> TOihponos { get; set; }

    public virtual DbSet<TOimacct> TOimaccts { get; set; }

    public virtual DbSet<TOimcontainer> TOimcontainers { get; set; }

    public virtual DbSet<TOimmain> TOimmains { get; set; }

    public virtual DbSet<TOohacct> TOohaccts { get; set; }

    public virtual DbSet<TOohcontainer> TOohcontainers { get; set; }

    public virtual DbSet<TOohmain> TOohmains { get; set; }

    public virtual DbSet<TOohpono> TOohponos { get; set; }

    public virtual DbSet<TOohquodetail> TOohquodetails { get; set; }

    public virtual DbSet<TOohquotation> TOohquotations { get; set; }

    public virtual DbSet<TOomacct> TOomaccts { get; set; }

    public virtual DbSet<TOomcontainer> TOomcontainers { get; set; }

    public virtual DbSet<TOommain> TOommains { get; set; }

    public virtual DbSet<TOtherinfo> TOtherinfos { get; set; }

    public virtual DbSet<TPickupinfo> TPickupinfos { get; set; }

    public virtual DbSet<TPodetail> TPodetails { get; set; }

    public virtual DbSet<TPohd> TPohds { get; set; }

    public virtual DbSet<TPoshipdetail> TPoshipdetails { get; set; }

    public virtual DbSet<TPoshiphd> TPoshiphds { get; set; }

    public virtual DbSet<TRateBuy> TRateBuys { get; set; }

    public virtual DbSet<TRateOther> TRateOthers { get; set; }

    public virtual DbSet<TRateSell> TRateSells { get; set; }

    public virtual DbSet<TSecuritycontrol> TSecuritycontrols { get; set; }

    public virtual DbSet<TSecuritygrant> TSecuritygrants { get; set; }

    public virtual DbSet<TSecuritygroup> TSecuritygroups { get; set; }

    public virtual DbSet<TSecuritystate> TSecuritystates { get; set; }

    public virtual DbSet<TSecuritytask> TSecuritytasks { get; set; }

    public virtual DbSet<TSetting> TSettings { get; set; }

    public virtual DbSet<TSitelog> TSitelogs { get; set; }

    public virtual DbSet<TSlipdetail> TSlipdetails { get; set; }

    public virtual DbSet<TSliphd> TSliphds { get; set; }

    public virtual DbSet<TSqlerrorlog> TSqlerrorlogs { get; set; }

    public virtual DbSet<TTloaddetail> TTloaddetails { get; set; }

    public virtual DbSet<TTloadhd> TTloadhds { get; set; }

    public virtual DbSet<TTrukdetail1> TTrukdetail1s { get; set; }

    public virtual DbSet<TTrukdetail2> TTrukdetail2s { get; set; }

    public virtual DbSet<TTrukhd> TTrukhds { get; set; }

    public virtual DbSet<TUser> TUsers { get; set; }

    public virtual DbSet<TWebCenter> TWebCenters { get; set; }

    public virtual DbSet<TWebShipment> TWebShipments { get; set; }

    public virtual DbSet<TWitem> TWitems { get; set; }

    public virtual DbSet<TWlocation> TWlocations { get; set; }

    public virtual DbSet<TWreceivehd> TWreceivehds { get; set; }

    public virtual DbSet<TWreceiveitem> TWreceiveitems { get; set; }

    public virtual DbSet<TWshiphd> TWshiphds { get; set; }

    public virtual DbSet<TWshipitem> TWshipitems { get; set; }

    public virtual DbSet<VAcB> VAcBs { get; set; }

    public virtual DbSet<VAcGl> VAcGls { get; set; }

    public virtual DbSet<VAcGlaging> VAcGlagings { get; set; }

    public virtual DbSet<VAcI> VAcIs { get; set; }

    public virtual DbSet<VAcIsmonth> VAcIsmonths { get; set; }

    public virtual DbSet<VAcPgldetail> VAcPgldetails { get; set; }

    public virtual DbSet<VAcPglsummary> VAcPglsummaries { get; set; }

    public virtual DbSet<VAcTb> VAcTbs { get; set; }

    public virtual DbSet<VAcmetrack2Auth> VAcmetrack2Auths { get; set; }

    public virtual DbSet<VAcmetrack2Container> VAcmetrack2Containers { get; set; }

    public virtual DbSet<VAcmetrack2ContainersA> VAcmetrack2ContainersAs { get; set; }

    public virtual DbSet<VAcmetrack2ContainersC> VAcmetrack2ContainersCs { get; set; }

    public virtual DbSet<VAcmetrack2ContainersO> VAcmetrack2ContainersOes1 { get; set; }

    public virtual DbSet<VAcmetrack2ContainersOe> VAcmetrack2ContainersOes { get; set; }

    public virtual DbSet<VAcmetrack2ContainersOeA> VAcmetrack2ContainersOeAs { get; set; }

    public virtual DbSet<VAcmetrack2ContainersOeC> VAcmetrack2ContainersOeCs { get; set; }

    public virtual DbSet<VAcmetrack2ContainersOeU> VAcmetrack2ContainersOeUs { get; set; }

    public virtual DbSet<VAcmetrack2ContainersS> VAcmetrack2ContainersSes { get; set; }

    public virtual DbSet<VAcmetrack2ContainersU> VAcmetrack2ContainersUs { get; set; }

    public virtual DbSet<VAcmetrack2Tracklist> VAcmetrack2Tracklists { get; set; }

    public virtual DbSet<VAcmetrack2Tracklist1> VAcmetrack2Tracklists1 { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAe> VAcmetrack2TracklistAes { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAe1> VAcmetrack2TracklistAes1 { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAeA> VAcmetrack2TracklistAeAs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAeC> VAcmetrack2TracklistAeCs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAeU> VAcmetrack2TracklistAeUs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAi> VAcmetrack2TracklistAis { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAi1> VAcmetrack2TracklistAis1 { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAiC> VAcmetrack2TracklistAiCs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAiU> VAcmetrack2TracklistAiUs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistAium> VAcmetrack2TracklistAiAs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistC> VAcmetrack2TracklistCs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistO> VAcmetrack2TracklistOes1 { get; set; }

    public virtual DbSet<VAcmetrack2TracklistOe> VAcmetrack2TracklistOes { get; set; }

    public virtual DbSet<VAcmetrack2TracklistOeA> VAcmetrack2TracklistOeAs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistOeC> VAcmetrack2TracklistOeCs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistOeU> VAcmetrack2TracklistOeUs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistU> VAcmetrack2TracklistUs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistWhr> VAcmetrack2TracklistWhrs { get; set; }

    public virtual DbSet<VAcmetrack2TracklistWhrC> VAcmetrack2TracklistWhrCs { get; set; }

    public virtual DbSet<VAcmetrack2Tracklistum> VAcmetrack2TracklistAs { get; set; }

    public virtual DbSet<VAp> VAps { get; set; }

    public virtual DbSet<VArcollect> VArcollects { get; set; }

    public virtual DbSet<VBlrelation> VBlrelations { get; set; }

    public virtual DbSet<VBlsumm> VBlsumms { get; set; }

    public virtual DbSet<VCMemo> VCMemos { get; set; }

    public virtual DbSet<VCrdb> VCrdbs { get; set; }

    public virtual DbSet<VCustomerBalance> VCustomerBalances { get; set; }

    public virtual DbSet<VDepositj> VDepositjs { get; set; }

    public virtual DbSet<VHMemo> VHMemos { get; set; }

    public virtual DbSet<VInventory> VInventories { get; set; }

    public virtual DbSet<VInventoryByLoc> VInventoryByLocs { get; set; }

    public virtual DbSet<VInvo> VInvos { get; set; }

    public virtual DbSet<VMAimemo> VMAimemos { get; set; }

    public virtual DbSet<VMAomemo> VMAomemos { get; set; }

    public virtual DbSet<VMMemo> VMMemos { get; set; }

    public virtual DbSet<VMOimemo> VMOimemos { get; set; }

    public virtual DbSet<VMOomemo> VMOomemos { get; set; }

    public virtual DbSet<VMemoAll> VMemoAlls { get; set; }

    public virtual DbSet<VNewcrdb> VNewcrdbs { get; set; }

    public virtual DbSet<VOimTeu> VOimTeus { get; set; }

    public virtual DbSet<VProfitH> VProfitHs { get; set; }

    public virtual DbSet<VProfitHouse> VProfitHouses { get; set; }

    public virtual DbSet<VProfitHwt> VProfitHwts { get; set; }

    public virtual DbSet<VProfitM> VProfitMs { get; set; }

    public virtual DbSet<VProfitMaster> VProfitMasters { get; set; }

    public virtual DbSet<VProfitMwt> VProfitMwts { get; set; }

    public virtual DbSet<VSlipComName> VSlipComNames { get; set; }

    public virtual DbSet<VSlipComNameEx> VSlipComNameExes { get; set; }

    public virtual DbSet<VWrmmain> VWrmmains { get; set; }

    public virtual DbSet<VWsmmain> VWsmmains { get; set; }

    public virtual DbSet<VwaccountsReceivable> VwaccountsReceivables { get; set; }

    public virtual DbSet<Vwfreight> Vwfreights { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Invoice");

            entity.Property(e => e.BillingCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Branch)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.CompanyName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Mblnumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MBLNumber");
            entity.Property(e => e.PostDate).HasColumnType("smalldatetime");
        });

        modelBuilder.Entity<TAbireqdet>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_ABIREQ__2C6EC7C32CB44D6B");

            entity.ToTable("T_ABIREQDET", tb =>
                {
                    tb.HasTrigger("MSmerge_del_D47A24B42D6346B6A108AE40CF2E67D5");
                    tb.HasTrigger("MSmerge_ins_D47A24B42D6346B6A108AE40CF2E67D5");
                    tb.HasTrigger("MSmerge_upd_D47A24B42D6346B6A108AE40CF2E67D5");
                });

            entity.HasIndex(e => e.FAbireqhdid, "I_ABIREQDETF_ABIREQHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_718013689")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAbireqhdid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ABIREQHDID");
            entity.Property(e => e.FMessage)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MESSAGE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAbireqhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_ABIREQ__2C6EC7C321429ABF");

            entity.ToTable("T_ABIREQHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C512E88D13C84315AC3BA6D4A24F24CA");
                    tb.HasTrigger("MSmerge_ins_C512E88D13C84315AC3BA6D4A24F24CA");
                    tb.HasTrigger("MSmerge_upd_C512E88D13C84315AC3BA6D4A24F24CA");
                });

            entity.HasIndex(e => e.FTbid, "I_ABIREQHDF_TBID");

            entity.HasIndex(e => e.FTbname, "I_ABIREQHDF_TBNAME");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_526013005")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAbiid).HasColumnName("F_ABIID");
            entity.Property(e => e.FArrive)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ARRIVE");
            entity.Property(e => e.FCarrier)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CARRIER");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVessel)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VESSEL");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VOYAGE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAescommodity>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AESCOM__2C6EC7C305AF8EE3");

            entity.ToTable("T_AESCOMMODITY", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7534D0E9A51C4A1EB538940AB586461E");
                    tb.HasTrigger("MSmerge_ins_7534D0E9A51C4A1EB538940AB586461E");
                    tb.HasTrigger("MSmerge_upd_7534D0E9A51C4A1EB538940AB586461E");
                });

            entity.HasIndex(e => e.FAesmainid, "I_AESCOMMODITYF_AESMAINID");

            entity.HasIndex(e => e.FId, "I_AESCOMMODITYF_ID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_63391345")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAesmainid).HasColumnName("F_AESMAINID");
            entity.Property(e => e.FCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CODE");
            entity.Property(e => e.FFd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FD");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FMarks)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MARKS");
            entity.Property(e => e.FPrice).HasColumnName("F_PRICE");
            entity.Property(e => e.FQty1).HasColumnName("F_QTY1");
            entity.Property(e => e.FQty2).HasColumnName("F_QTY2");
            entity.Property(e => e.FQualifier)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_QUALIFIER");
            entity.Property(e => e.FUnit1)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UNIT1");
            entity.Property(e => e.FUnit2)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UNIT2");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAesmain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AESMAI__2C6EC7C353240F16");

            entity.ToTable("T_AESMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C229C0CF675A49BAAF85EE54D6B6848B");
                    tb.HasTrigger("MSmerge_ins_C229C0CF675A49BAAF85EE54D6B6848B");
                    tb.HasTrigger("MSmerge_upd_C229C0CF675A49BAAF85EE54D6B6848B");
                });

            entity.HasIndex(e => e.FId, "I_AESMAINF_ID");

            entity.HasIndex(e => e.FTbid, "I_AESMAINF_TBID");

            entity.HasIndex(e => e.FTbname, "I_AESMAINF_TBNAME");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1362871972")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBondtype)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BONDTYPE");
            entity.Property(e => e.FCarrier).HasColumnName("F_CARRIER");
            entity.Property(e => e.FCnaddr)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CNADDR");
            entity.Property(e => e.FCncity)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CNCITY");
            entity.Property(e => e.FCncountry)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CNCOUNTRY");
            entity.Property(e => e.FCnname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CNNAME");
            entity.Property(e => e.FCnstate)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CNSTATE");
            entity.Property(e => e.FDcode).HasColumnName("F_DCODE");
            entity.Property(e => e.FDestcountry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DESTCOUNTRY");
            entity.Property(e => e.FEccnno)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ECCNNO");
            entity.Property(e => e.FEic)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EIC");
            entity.Property(e => e.FEntryno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ENTRYNO");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FExaddr)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXADDR");
            entity.Property(e => e.FExcity)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXCITY");
            entity.Property(e => e.FExcontact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXCONTACT");
            entity.Property(e => e.FExcountry)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXCOUNTRY");
            entity.Property(e => e.FExid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXID");
            entity.Property(e => e.FExidtype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXIDTYPE");
            entity.Property(e => e.FExname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXNAME");
            entity.Property(e => e.FExphone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXPHONE");
            entity.Property(e => e.FExportcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXPORTCODE");
            entity.Property(e => e.FExportno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXPORTNO");
            entity.Property(e => e.FExstate)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXSTATE");
            entity.Property(e => e.FExzipcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXZIPCODE");
            entity.Property(e => e.FIcaddr)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ICADDR");
            entity.Property(e => e.FIccity)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ICCITY");
            entity.Property(e => e.FIccountry)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ICCOUNTRY");
            entity.Property(e => e.FIcname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ICNAME");
            entity.Property(e => e.FIcstate)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ICSTATE");
            entity.Property(e => e.FIndication)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_INDICATION");
            entity.Property(e => e.FLcode).HasColumnName("F_LCODE");
            entity.Property(e => e.FLocationid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LOCATIONID");
            entity.Property(e => e.FOriginstate)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ORIGINSTATE");
            entity.Property(e => e.FQq)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_QQ");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REFNO");
            entity.Property(e => e.FRz)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RZ");
            entity.Property(e => e.FSegment)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SEGMENT");
            entity.Property(e => e.FStateName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_StateName");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBname");
            entity.Property(e => e.FTflag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TFLAG");
            entity.Property(e => e.FTitleno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TITLENO");
            entity.Property(e => e.FTitlestate)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TITLESTATE");
            entity.Property(e => e.FTmode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TMODE");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVesselflag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VESSELFLAG");
            entity.Property(e => e.FVesselname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VESSELNAME");
            entity.Property(e => e.FVinno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VINNO");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAesveh>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AESVEH__2C6EC7C31B9ED002");

            entity.ToTable("T_AESVEH", tb =>
                {
                    tb.HasTrigger("MSmerge_del_68516CB4DF0A48BD88901F78BC1227BD");
                    tb.HasTrigger("MSmerge_ins_68516CB4DF0A48BD88901F78BC1227BD");
                    tb.HasTrigger("MSmerge_upd_68516CB4DF0A48BD88901F78BC1227BD");
                });

            entity.HasIndex(e => e.FAesmainid, "I_AESVEHF_AESMAINID");

            entity.HasIndex(e => e.FId, "I_AESVEHF_ID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_431392656")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAesmainid).HasColumnName("F_AESMAINID");
            entity.Property(e => e.FTitleno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TITLENO");
            entity.Property(e => e.FTitlestate)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TITLESTATE");
            entity.Property(e => e.FVehid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VEHID");
            entity.Property(e => e.FVehidqual)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VEHIDQUAL");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAesvid>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AESVID__2C6EC7C313FDAE3A");

            entity.ToTable("T_AESVID", tb =>
                {
                    tb.HasTrigger("MSmerge_del_4FC77B18CE374AA794E5326F988DEB7F");
                    tb.HasTrigger("MSmerge_ins_4FC77B18CE374AA794E5326F988DEB7F");
                    tb.HasTrigger("MSmerge_upd_4FC77B18CE374AA794E5326F988DEB7F");
                });

            entity.HasIndex(e => e.FAesmainid, "I_AESVIDF_AESMAINID");

            entity.HasIndex(e => e.FId, "I_AESVIDF_ID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_303392200")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAesmainid).HasColumnName("F_AESMAINID");
            entity.Property(e => e.FEqno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EQNO");
            entity.Property(e => e.FInitial)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_INITIAL");
            entity.Property(e => e.FSealno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SEALNO");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAihacct>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AIHACC__2C6EC7C33BB699D9");

            entity.ToTable("T_AIHACCT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_CB0DA8FC4827446A9FEB4899ABCBED5A");
                    tb.HasTrigger("MSmerge_ins_CB0DA8FC4827446A9FEB4899ABCBED5A");
                    tb.HasTrigger("MSmerge_upd_CB0DA8FC4827446A9FEB4899ABCBED5A");
                });

            entity.HasIndex(e => e.FAihblid, "I_AIHACCTF_AIHBLID");

            entity.HasIndex(e => e.FChgCode, "I_AIHACCTF_ChgCode");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_969822567")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgentShow)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentShow");
            entity.Property(e => e.FAihblid).HasColumnName("F_AIHBLID");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FChgCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgCode");
            entity.Property(e => e.FColCost).HasColumnName("F_ColCost");
            entity.Property(e => e.FColRevenue).HasColumnName("F_ColRevenue");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FPreCost).HasColumnName("F_PreCost");
            entity.Property(e => e.FPreRevenue).HasColumnName("F_PreRevenue");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAihmain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AIHMAI__2C6EC7C30095D40B");

            entity.ToTable("T_AIHMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_DC76F5CEFD41407ABCE7BE7D2B1BFB65");
                    tb.HasTrigger("MSmerge_ins_DC76F5CEFD41407ABCE7BE7D2B1BFB65");
                    tb.HasTrigger("MSmerge_upd_DC76F5CEFD41407ABCE7BE7D2B1BFB65");
                });

            entity.HasIndex(e => e.FAimblid, "I_AIHMAINF_AIMBLID");

            entity.HasIndex(e => e.FAgent, "I_AIHMAINF_Agent");

            entity.HasIndex(e => e.FCustomer, "I_AIHMAINF_Customer");

            entity.HasIndex(e => e.FHawbNo, "I_AIHMAINF_HawbNo");

            entity.HasIndex(e => e.FPimsLinkId, "I_AIHMAINF_PimsLinkID");

            entity.HasIndex(e => e.FU1date, "I_AIHMAINF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2125302681")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FAgentRefNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentRefNo");
            entity.Property(e => e.FAimblid).HasColumnName("F_AIMBLID");
            entity.Property(e => e.FAmsblno)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSBLNO");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FBcontact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BContact");
            entity.Property(e => e.FBemail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BEMail");
            entity.Property(e => e.FBfax)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BFax");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BName");
            entity.Property(e => e.FBroker).HasColumnName("F_Broker");
            entity.Property(e => e.FBtel)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BTel");
            entity.Property(e => e.FCfslocation).HasColumnName("F_CFSLocation");
            entity.Property(e => e.FChgWeight).HasColumnName("F_ChgWeight");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CName");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FConsignee).HasColumnName("F_Consignee");
            entity.Property(e => e.FCustRefNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CustRefNo");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FDcodeCustom)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DCodeCustom");
            entity.Property(e => e.FDefaultRate).HasColumnName("F_DefaultRate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FDocPickupBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DocPickupBy");
            entity.Property(e => e.FDocPickupDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DocPickupDate");
            entity.Property(e => e.FFcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FCode");
            entity.Property(e => e.FFcodeCustom)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FCodeCustom");
            entity.Property(e => e.FFeta)
                .HasColumnType("datetime")
                .HasColumnName("F_FETA");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FFinalDest)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FinalDest");
            entity.Property(e => e.FForeignDest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ForeignDest");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_GODate");
            entity.Property(e => e.FGrossWeight).HasColumnName("F_GrossWeight");
            entity.Property(e => e.FHawbNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HawbNo");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IMemo");
            entity.Property(e => e.FIncoTerms)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IncoTerms");
            entity.Property(e => e.FInvoiceto).HasColumnName("F_INVOICETO");
            entity.Property(e => e.FItcarrier).HasColumnName("F_ITCarrier");
            entity.Property(e => e.FItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITClass");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ITDate");
            entity.Property(e => e.FItno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITNo");
            entity.Property(e => e.FItplace)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITPlace");
            entity.Property(e => e.FLchgWeight).HasColumnName("F_LChgWeight");
            entity.Property(e => e.FLgrossWeight).HasColumnName("F_LGrossWeight");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mark");
            entity.Property(e => e.FMultiNameId).HasColumnName("F_MultiNameID");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NName");
            entity.Property(e => e.FNomi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Nomi");
            entity.Property(e => e.FNoticedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_NOTICEDATE");
            entity.Property(e => e.FNotify).HasColumnName("F_Notify");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FOtherDescript)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherDescript");
            entity.Property(e => e.FPickupDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PickupDate");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPimspoid).HasColumnName("F_PIMSPOID");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PMemo");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FProfit).HasColumnName("F_Profit");
            entity.Property(e => e.FProjectno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PROJECTNO");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUnit");
            entity.Property(e => e.FReleasedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Released_By");
            entity.Property(e => e.FShipmentid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SHIPMENTID");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManID");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SName");
            entity.Property(e => e.FSono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SONO");
            entity.Property(e => e.FStorageDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_StorageDate");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FWhArrival)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_WH_Arrival");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
            entity.Property(e => e.XPaid).HasColumnName("X_PAID");
            entity.Property(e => e.XPaiddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("X_PAIDDATE");
            entity.Property(e => e.XPchkno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("X_PCHKNO");
        });

        modelBuilder.Entity<TAihpono>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AIHPON__2C6EC7C3491094F7");

            entity.ToTable("T_AIHPONO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_43A03416E1C04B8C940CCAE68EAF7833");
                    tb.HasTrigger("MSmerge_ins_43A03416E1C04B8C940CCAE68EAF7833");
                    tb.HasTrigger("MSmerge_upd_43A03416E1C04B8C940CCAE68EAF7833");
                });

            entity.HasIndex(e => e.FAihblid, "I_AIHPONOF_AIHBLID");

            entity.HasIndex(e => e.FPimsLinkId, "I_AIHPONOF_PimsLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1193823365")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAihblid).HasColumnName("F_AIHBLID");
            entity.Property(e => e.FCkgs).HasColumnName("F_CKGS");
            entity.Property(e => e.FClbs).HasColumnName("F_CLBS");
            entity.Property(e => e.FCoo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_COO");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_description");
            entity.Property(e => e.FHtscode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HTSCODE");
            entity.Property(e => e.FItemno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMNO");
            entity.Property(e => e.FKgs).HasColumnName("F_kgs");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPimsPodetlinkId).HasColumnName("F_PimsPODETLinkID");
            entity.Property(e => e.FPimsPohdlinkId).HasColumnName("F_PimsPOHDLinkID");
            entity.Property(e => e.FPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PONO");
            entity.Property(e => e.FRemark)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FShipQty).HasColumnName("F_ShipQty");
            entity.Property(e => e.FShipUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShipUnit");
            entity.Property(e => e.FSkuno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SKUNO");
            entity.Property(e => e.FStyleno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STYLENO");
            entity.Property(e => e.FUprice).HasColumnName("F_UPRICE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAimacct>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AIMACC__2C6EC7C37524215F");

            entity.ToTable("T_AIMACCT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_179027ED40C44C33AED22C8E07CB1414");
                    tb.HasTrigger("MSmerge_ins_179027ED40C44C33AED22C8E07CB1414");
                    tb.HasTrigger("MSmerge_upd_179027ED40C44C33AED22C8E07CB1414");
                });

            entity.HasIndex(e => e.FAimblid, "I_AIMACCTF_AIMBLID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1933301997")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAimblid).HasColumnName("F_AIMBLID");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FCarrierAp)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierAP");
            entity.Property(e => e.FChgCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgCode");
            entity.Property(e => e.FCollect).HasColumnName("F_Collect");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FPrepaid).HasColumnName("F_Prepaid");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAimmain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AIMMAI__2C6EC7C354B751CD");

            entity.ToTable("T_AIMMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7DAB1293D2594E639B258E16CD6F028B");
                    tb.HasTrigger("MSmerge_ins_7DAB1293D2594E639B258E16CD6F028B");
                    tb.HasTrigger("MSmerge_upd_7DAB1293D2594E639B258E16CD6F028B");
                });

            entity.HasIndex(e => e.FAgent, "I_AIMMAINF_Agent");

            entity.HasIndex(e => e.FMawbNo, "I_AIMMAINF_MawbNo");

            entity.HasIndex(e => e.FPimsLinkId, "I_AIMMAINF_PimsLinkID");

            entity.HasIndex(e => e.FPostDate, "I_AIMMAINF_PostDate");

            entity.HasIndex(e => e.FRefNo, "I_AIMMAINF_RefNo");

            entity.HasIndex(e => e.FU1date, "I_AIMMAINF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1389300059")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FAgentRefNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentRefNo");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FAta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ATA");
            entity.Property(e => e.FAtaloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATALOC");
            entity.Property(e => e.FAtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ATD");
            entity.Property(e => e.FAtdloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATDLOC");
            entity.Property(e => e.FAvail)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AVAIL");
            entity.Property(e => e.FAvailloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AVAILLOC");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCarrier).HasColumnName("F_Carrier");
            entity.Property(e => e.FChgWeight).HasColumnName("F_ChgWeight");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCountry)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Country");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FCustmrlsloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CUSTMRLSLOC");
            entity.Property(e => e.FCustomrls)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CUSTOMRLS");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DCode");
            entity.Property(e => e.FDelivery)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DELIVERY");
            entity.Property(e => e.FDelvloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELVLOC");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FFlocation).HasColumnName("F_FLocation");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FLTno");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_GODate");
            entity.Property(e => e.FGrossWeight).HasColumnName("F_GrossWeight");
            entity.Property(e => e.FLchgWeight).HasColumnName("F_LChgWeight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LCode");
            entity.Property(e => e.FLgrossWeight).HasColumnName("F_LGrossWeight");
            entity.Property(e => e.FLoadingPort)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadingPort");
            entity.Property(e => e.FManifestNo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ManifestNo");
            entity.Property(e => e.FMawbNo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MawbNo");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FPickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PICKUPDATE");
            entity.Property(e => e.FPickuploc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PICKUPLOC");
            entity.Property(e => e.FPickupno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PICKUPNO");
            entity.Property(e => e.FPimsAgentName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsAgentName");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FSmawbNo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SMawbNo");
            entity.Property(e => e.FStorageDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_StorageDate");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVesselFlag)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VesselFlag");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAmemo>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AMEMO__2C6EC7C32216C367");

            entity.ToTable("T_AMEMO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C25B5147342B4722A4C52A70934F6C4D");
                    tb.HasTrigger("MSmerge_ins_C25B5147342B4722A4C52A70934F6C4D");
                    tb.HasTrigger("MSmerge_upd_C25B5147342B4722A4C52A70934F6C4D");
                });

            entity.HasIndex(e => e.FId, "I_AMEMOF_ID");

            entity.HasIndex(e => e.FSeq, "I_AMEMOF_SEQ");

            entity.HasIndex(e => e.FTbid, "I_AMEMOF_TBID");

            entity.HasIndex(e => e.FTbname, "I_AMEMOF_TBNAME");

            entity.HasIndex(e => e.FType, "I_AMEMOF_TYPE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_539917045")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FContents)
                .HasMaxLength(3800)
                .HasDefaultValue("")
                .HasColumnName("F_Contents");
            entity.Property(e => e.FSeq).HasColumnName("F_SEQ");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FType).HasColumnName("F_TYPE");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAohacct>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOHACC__2C6EC7C3058F9352");

            entity.ToTable("T_AOHACCT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_F9423BF61FF84811BF11498D03AE4353");
                    tb.HasTrigger("MSmerge_ins_F9423BF61FF84811BF11498D03AE4353");
                    tb.HasTrigger("MSmerge_upd_F9423BF61FF84811BF11498D03AE4353");
                });

            entity.HasIndex(e => e.FAohblid, "I_AOHACCTF_AOHBLID");

            entity.HasIndex(e => e.FChgCode, "I_AOHACCTF_ChgCode");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_61295328")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgentShow)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentShow");
            entity.Property(e => e.FAohblid).HasColumnName("F_AOHBLID");
            entity.Property(e => e.FChgCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgCode");
            entity.Property(e => e.FColCost).HasColumnName("F_ColCost");
            entity.Property(e => e.FColRevenue).HasColumnName("F_ColRevenue");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FPreCost).HasColumnName("F_PreCost");
            entity.Property(e => e.FPreRevenue).HasColumnName("F_PreRevenue");
            entity.Property(e => e.FSeq).HasColumnName("F_Seq");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAohchg>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOHCHG__2C6EC7C311F56A37");

            entity.ToTable("T_AOHCHG", tb =>
                {
                    tb.HasTrigger("MSmerge_del_71FC3CCA05AA438CB381035BA6B099DA");
                    tb.HasTrigger("MSmerge_ins_71FC3CCA05AA438CB381035BA6B099DA");
                    tb.HasTrigger("MSmerge_upd_71FC3CCA05AA438CB381035BA6B099DA");
                });

            entity.HasIndex(e => e.FAohblid, "I_AOHCHGF_AOHBLID");

            entity.HasIndex(e => e.FCode, "I_AOHCHGF_Code");

            entity.HasIndex(e => e.FSeq, "I_AOHCHGF_Seq");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_269296069")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAohblid).HasColumnName("F_AOHBLID");
            entity.Property(e => e.FCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FCollect).HasColumnName("F_Collect");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FPrepaid).HasColumnName("F_Prepaid");
            entity.Property(e => e.FSeq).HasColumnName("F_Seq");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAohmain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOHMAI__2C6EC7C33573B09E");

            entity.ToTable("T_AOHMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_B1B8109119974526B00B58EFE9F9110F");
                    tb.HasTrigger("MSmerge_ins_B1B8109119974526B00B58EFE9F9110F");
                    tb.HasTrigger("MSmerge_upd_B1B8109119974526B00B58EFE9F9110F");
                });

            entity.HasIndex(e => e.FAomblid, "I_AOHMAINF_AOMBLID");

            entity.HasIndex(e => e.FAgent, "I_AOHMAINF_Agent");

            entity.HasIndex(e => e.FCustomer, "I_AOHMAINF_Customer");

            entity.HasIndex(e => e.FHawbno, "I_AOHMAINF_HAWBNo");

            entity.HasIndex(e => e.FPimsLinkId, "I_AOHMAINF_PimsLinkID");

            entity.HasIndex(e => e.FU1date, "I_AOHMAINF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_864774188")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAamount).HasColumnName("F_AAmount");
            entity.Property(e => e.FAccountInfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AccountInfo");
            entity.Property(e => e.FAcurr)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ACurr");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FAkl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AKL");
            entity.Property(e => e.FAomblid).HasColumnName("F_AOMBLID");
            entity.Property(e => e.FArate).HasColumnName("F_ARate");
            entity.Property(e => e.FBldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BLDate");
            entity.Property(e => e.FBltype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BLType");
            entity.Property(e => e.FCagtchg).HasColumnName("F_CAGTChg");
            entity.Property(e => e.FCamount).HasColumnName("F_CAmount");
            entity.Property(e => e.FCarVal)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarVal");
            entity.Property(e => e.FCcarchg).HasColumnName("F_CCARChg");
            entity.Property(e => e.FCchgWeight).HasColumnName("F_CChgWeight");
            entity.Property(e => e.FCcurr)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CCurr");
            entity.Property(e => e.FCgrossWeight).HasColumnName("F_CGrossWeight");
            entity.Property(e => e.FChgWeight).HasColumnName("F_ChgWeight");
            entity.Property(e => e.FCkl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CKL");
            entity.Property(e => e.FClchgWeight).HasColumnName("F_CLChgWeight");
            entity.Property(e => e.FClgrossWeight).HasColumnName("F_CLGrossWeight");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CName");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FConsignee).HasColumnName("F_Consignee");
            entity.Property(e => e.FCorigin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_COrigin");
            entity.Property(e => e.FCrate).HasColumnName("F_CRate");
            entity.Property(e => e.FCtax).HasColumnName("F_CTAX");
            entity.Property(e => e.FCtotal).HasColumnName("F_CTotal");
            entity.Property(e => e.FCusVal)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CusVal");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FCvalchg).HasColumnName("F_CVALChg");
            entity.Property(e => e.FCwtchg).HasColumnName("F_CWTChg");
            entity.Property(e => e.FDefaultRate).HasColumnName("F_DefaultRate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FExpRefNo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ExpRefNo");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FGrossWeight).HasColumnName("F_GrossWeight");
            entity.Property(e => e.FHandInfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HandInfo");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HAWBNo");
            entity.Property(e => e.FHdischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Hdischarge");
            entity.Property(e => e.FHloadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Hloadingport");
            entity.Property(e => e.FIamount).HasColumnName("F_IAmount");
            entity.Property(e => e.FIncoTerms)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IncoTerms");
            entity.Property(e => e.FInvoiceto).HasColumnName("F_INVOICETO");
            entity.Property(e => e.FIssuedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IssuedBy");
            entity.Property(e => e.FKl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_KL");
            entity.Property(e => e.FLchgWeight).HasColumnName("F_LChgWeight");
            entity.Property(e => e.FLgrossWeight).HasColumnName("F_LGrossWeight");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mark");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NName");
            entity.Property(e => e.FNomi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Nomi");
            entity.Property(e => e.FNoticedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_NOTICEDATE");
            entity.Property(e => e.FNotify).HasColumnName("F_Notify");
            entity.Property(e => e.FOohblid).HasColumnName("F_OOHBLID");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OPERATOR");
            entity.Property(e => e.FOtherInfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherInfo");
            entity.Property(e => e.FPagtchg).HasColumnName("F_PAGTChg");
            entity.Property(e => e.FPcarchg).HasColumnName("F_PCARChg");
            entity.Property(e => e.FPimsConsigneeId).HasColumnName("F_PimsConsigneeID");
            entity.Property(e => e.FPimsImporterId).HasColumnName("F_PimsImporterID");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPimsShipperId).HasColumnName("f_PimsShipperID");
            entity.Property(e => e.FPimspoid).HasColumnName("F_PIMSPOID");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FProfitShare).HasColumnName("F_ProfitShare");
            entity.Property(e => e.FProjectno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PROJECTNO");
            entity.Property(e => e.FPtax).HasColumnName("F_PTAX");
            entity.Property(e => e.FPtotal).HasColumnName("F_PTotal");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUnit");
            entity.Property(e => e.FPvalchg).HasColumnName("F_PVALChg");
            entity.Property(e => e.FPwtchg).HasColumnName("F_PWTChg");
            entity.Property(e => e.FQuoteId).HasColumnName("F_QuoteID");
            entity.Property(e => e.FRecInvoice)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RecInvoice");
            entity.Property(e => e.FRemark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FRider)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Rider");
            entity.Property(e => e.FShipmentid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SHIPMENTID");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FShowCharge)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowCharge");
            entity.Property(e => e.FShowKl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowKL");
            entity.Property(e => e.FShowOther)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowOther");
            entity.Property(e => e.FShowOtherAmt)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowOtherAmt");
            entity.Property(e => e.FShowPrepaid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowPrepaid");
            entity.Property(e => e.FShowToBy)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowToBy");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManID");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SName");
            entity.Property(e => e.FSono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SONO");
            entity.Property(e => e.FThirdParty).HasColumnName("F_ThirdParty");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FUkshipper).HasColumnName("F_UKShipper");
            entity.Property(e => e.FUksname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UKSName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAohpono>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOHPON__2C6EC7C349FA978F");

            entity.ToTable("T_AOHPONO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1BFE2AE19FF84A6C83C823DAF62007D7");
                    tb.HasTrigger("MSmerge_ins_1BFE2AE19FF84A6C83C823DAF62007D7");
                    tb.HasTrigger("MSmerge_upd_1BFE2AE19FF84A6C83C823DAF62007D7");
                });

            entity.HasIndex(e => e.FAohblid, "I_AOHPONOF_AOHBLID");

            entity.HasIndex(e => e.FPimsLinkId, "I_AOHPONOF_PimsLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1209159453")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAohblid).HasColumnName("F_AOHBLID");
            entity.Property(e => e.FCkgs).HasColumnName("F_CKGS");
            entity.Property(e => e.FClbs).HasColumnName("F_CLBS");
            entity.Property(e => e.FCoo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_COO");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_description");
            entity.Property(e => e.FHtscode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HTSCODE");
            entity.Property(e => e.FItemno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMNO");
            entity.Property(e => e.FKgs).HasColumnName("F_kgs");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPimsPodetlinkId).HasColumnName("F_PimsPODETLinkID");
            entity.Property(e => e.FPimsPohdlinkId).HasColumnName("F_PimsPOHDLinkID");
            entity.Property(e => e.FPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PONO");
            entity.Property(e => e.FShipQty).HasColumnName("F_ShipQty");
            entity.Property(e => e.FShipUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShipUnit");
            entity.Property(e => e.FSkuno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SKUNO");
            entity.Property(e => e.FStyleno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STYLENO");
            entity.Property(e => e.FUprice).HasColumnName("F_UPRICE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAohquodetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOHQUO__2C6EC7C346693276");

            entity.ToTable("T_AOHQUODETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_00A174AAC1724E5D800C076492E70277");
                    tb.HasTrigger("MSmerge_ins_00A174AAC1724E5D800C076492E70277");
                    tb.HasTrigger("MSmerge_upd_00A174AAC1724E5D800C076492E70277");
                });

            entity.HasIndex(e => e.FQuoteHdid, "I_AOHQUODETAILF_QuoteHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1149299204")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBuying).HasColumnName("F_Buying");
            entity.Property(e => e.FCarQuote)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarQuote");
            entity.Property(e => e.FCarrier)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Carrier");
            entity.Property(e => e.FChargeDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChargeDesc");
            entity.Property(e => e.FMode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mode");
            entity.Property(e => e.FQty).HasColumnName("F_Qty");
            entity.Property(e => e.FQuoteHdid).HasColumnName("F_QuoteHDID");
            entity.Property(e => e.FSelling).HasColumnName("F_Selling");
            entity.Property(e => e.FSeq).HasColumnName("F_Seq");
            entity.Property(e => e.FTt)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TT");
            entity.Property(e => e.FUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Unit");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAohquotation>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOHQUO__2C6EC7C31D671CE3");

            entity.ToTable("T_AOHQUOTATION", tb =>
                {
                    tb.HasTrigger("MSmerge_del_44817080906D42508A3EE34600A73D2F");
                    tb.HasTrigger("MSmerge_ins_44817080906D42508A3EE34600A73D2F");
                    tb.HasTrigger("MSmerge_upd_44817080906D42508A3EE34600A73D2F");
                });

            entity.HasIndex(e => e.FAgent, "I_AOHQUOTATIONF_Agent");

            entity.HasIndex(e => e.FCustomer, "I_AOHQUOTATIONF_Customer");

            entity.HasIndex(e => e.FQuoteNo, "I_AOHQUOTATIONF_QuoteNo");

            entity.HasIndex(e => e.FU1date, "I_AOHQUOTATIONF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_461296753")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FDcode).HasColumnName("F_DCode");
            entity.Property(e => e.FDisCharge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DisCharge");
            entity.Property(e => e.FFinalDest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FinalDest");
            entity.Property(e => e.FFreeFormChk)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FreeFormChk");
            entity.Property(e => e.FFreeFormText)
                .HasMaxLength(4100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FreeFormText");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FLcode).HasColumnName("F_LCode");
            entity.Property(e => e.FLoadingPort)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadingPort");
            entity.Property(e => e.FMoveType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MoveType");
            entity.Property(e => e.FOchargeAmt1).HasColumnName("F_OChargeAmt1");
            entity.Property(e => e.FOchargeAmt2).HasColumnName("F_OChargeAmt2");
            entity.Property(e => e.FOchargeAmt3).HasColumnName("F_OChargeAmt3");
            entity.Property(e => e.FOchargeAmt4).HasColumnName("F_OChargeAmt4");
            entity.Property(e => e.FOchargeAmt5).HasColumnName("F_OChargeAmt5");
            entity.Property(e => e.FOchargeAmt6).HasColumnName("F_OChargeAmt6");
            entity.Property(e => e.FOchargeDesc1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc1");
            entity.Property(e => e.FOchargeDesc2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc2");
            entity.Property(e => e.FOchargeDesc3)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc3");
            entity.Property(e => e.FOchargeDesc4)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc4");
            entity.Property(e => e.FOchargeDesc5)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc5");
            entity.Property(e => e.FOchargeDesc6)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc6");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFDEL");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFREC");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUnit");
            entity.Property(e => e.FQuoteDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_QuoteDate");
            entity.Property(e => e.FQuoteNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_QuoteNO");
            entity.Property(e => e.FRateQuoteText)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RateQuoteText");
            entity.Property(e => e.FRemark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FRemark2)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark2");
            entity.Property(e => e.FServiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ServiceType");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManID");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FValidityDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ValidityDate");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAoinv>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOINV__2C6EC7C3290DD9B9");

            entity.ToTable("T_AOINV", tb =>
                {
                    tb.HasTrigger("MSmerge_del_9CF93B109F33456F90110CFDC7C65A56");
                    tb.HasTrigger("MSmerge_ins_9CF93B109F33456F90110CFDC7C65A56");
                    tb.HasTrigger("MSmerge_upd_9CF93B109F33456F90110CFDC7C65A56");
                });

            entity.HasIndex(e => e.FSeq, "I_AOINVF_SEQ");

            entity.HasIndex(e => e.FTbid, "I_AOINVF_TBID");

            entity.HasIndex(e => e.FTbname, "I_AOINVF_TBName");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_656773447")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FChgWeight).HasColumnName("F_ChgWeight");
            entity.Property(e => e.FHeight).HasColumnName("F_Height");
            entity.Property(e => e.FLchgWeight).HasColumnName("F_LChgWeight");
            entity.Property(e => e.FLength).HasColumnName("F_Length");
            entity.Property(e => e.FPcs).HasColumnName("F_Pcs");
            entity.Property(e => e.FSeq).HasColumnName("F_Seq");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FWidth).HasColumnName("F_Width");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAommain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOMMAI__2C6EC7C36A1C8307");

            entity.ToTable("T_AOMMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_20AA34CDF6BF48EEBC287ABA0FAF4089");
                    tb.HasTrigger("MSmerge_ins_20AA34CDF6BF48EEBC287ABA0FAF4089");
                    tb.HasTrigger("MSmerge_upd_20AA34CDF6BF48EEBC287ABA0FAF4089");
                });

            entity.HasIndex(e => e.FAgent, "I_AOMMAINF_Agent");

            entity.HasIndex(e => e.FMawbNo, "I_AOMMAINF_MAWBNo");

            entity.HasIndex(e => e.FPimsLinkId, "I_AOMMAINF_PimsLinkID");

            entity.HasIndex(e => e.FPostDate, "I_AOMMAINF_PostDate");

            entity.HasIndex(e => e.FRefNo, "I_AOMMAINF_RefNo");

            entity.HasIndex(e => e.FU1date, "I_AOMMAINF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1748253333")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAccountInfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AccountInfo");
            entity.Property(e => e.FAccountNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AccountNo");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FAta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ATA");
            entity.Property(e => e.FAtaloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATALOC");
            entity.Property(e => e.FAtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ATD");
            entity.Property(e => e.FAtdloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATDLOC");
            entity.Property(e => e.FAvail)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AVAIL");
            entity.Property(e => e.FAvailloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AVAILLOC");
            entity.Property(e => e.FBamount).HasColumnName("F_BAmount");
            entity.Property(e => e.FBcurr)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BCurr");
            entity.Property(e => e.FBkl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BKL");
            entity.Property(e => e.FBldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BLDate");
            entity.Property(e => e.FBltype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BLType");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FBrate).HasColumnName("F_BRate");
            entity.Property(e => e.FBy1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_By1");
            entity.Property(e => e.FBy2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_By2");
            entity.Property(e => e.FCagtchg).HasColumnName("F_CAGTChg");
            entity.Property(e => e.FCarVal)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarVal");
            entity.Property(e => e.FCarrier).HasColumnName("F_Carrier");
            entity.Property(e => e.FCarrierSpotNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierSpotNo");
            entity.Property(e => e.FCcarChg).HasColumnName("F_CCarChg");
            entity.Property(e => e.FChgWeight).HasColumnName("F_ChgWeight");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FCtaxchg).HasColumnName("F_CTAXChg");
            entity.Property(e => e.FCtotal).HasColumnName("F_CTotal");
            entity.Property(e => e.FCusVal)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CusVal");
            entity.Property(e => e.FCustmrlsloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CUSTMRLSLOC");
            entity.Property(e => e.FCustomrls)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CUSTOMRLS");
            entity.Property(e => e.FCutOff)
                .HasColumnType("datetime")
                .HasColumnName("F_CutOff");
            entity.Property(e => e.FCvalchg).HasColumnName("F_CVALChg");
            entity.Property(e => e.FCwtchg).HasColumnName("F_CWTChg");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Dcode");
            entity.Property(e => e.FDelivery)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DELIVERY");
            entity.Property(e => e.FDelvloc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELVLOC");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FLTNo");
            entity.Property(e => e.FGrossWeight).HasColumnName("F_GrossWeight");
            entity.Property(e => e.FHandInfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HandInfo");
            entity.Property(e => e.FIamount).HasColumnName("F_IAmount");
            entity.Property(e => e.FIataamount).HasColumnName("F_IATAAmount");
            entity.Property(e => e.FIatacode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IATACode");
            entity.Property(e => e.FIatacurr)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IATAcurr");
            entity.Property(e => e.FIatakl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IATAKL");
            entity.Property(e => e.FIatarate).HasColumnName("F_IATArate");
            entity.Property(e => e.FIssuingCarrier).HasColumnName("F_IssuingCarrier");
            entity.Property(e => e.FKl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_KL");
            entity.Property(e => e.FLchgWeight).HasColumnName("F_LChgWeight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LCode");
            entity.Property(e => e.FLgrossWeight).HasColumnName("F_LGrossWeight");
            entity.Property(e => e.FLoadingPort)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadingPort");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mark");
            entity.Property(e => e.FMawbNo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MawbNo");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FOtherInfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherInfo");
            entity.Property(e => e.FPagtchg).HasColumnName("F_PAGTChg");
            entity.Property(e => e.FPcarchg).HasColumnName("F_PCARChg");
            entity.Property(e => e.FPickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PICKUPDATE");
            entity.Property(e => e.FPickuploc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PICKUPLOC");
            entity.Property(e => e.FPickupno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PICKUPNO");
            entity.Property(e => e.FPimsAgentName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsAgentName");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FPtaxchg).HasColumnName("F_PTAXChg");
            entity.Property(e => e.FPtotal).HasColumnName("F_PTotal");
            entity.Property(e => e.FPvalchg).HasColumnName("F_PVALChg");
            entity.Property(e => e.FPwtchg).HasColumnName("F_PWTChg");
            entity.Property(e => e.FRateclass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RATECLASS");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FRemark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FTo1)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_To1");
            entity.Property(e => e.FTo2)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_To2");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAotherinfo>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOTHER__2C6EC7C32C9451DA");

            entity.ToTable("T_AOTHERINFO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_68E4998A897840FD8B451E0D34F7212E");
                    tb.HasTrigger("MSmerge_ins_68E4998A897840FD8B451E0D34F7212E");
                    tb.HasTrigger("MSmerge_upd_68E4998A897840FD8B451E0D34F7212E");
                });

            entity.HasIndex(e => e.FId, "I_AOTHERINFOF_ID");

            entity.HasIndex(e => e.FTbid, "I_AOTHERINFOF_TBID");

            entity.HasIndex(e => e.FTbname, "I_AOTHERINFOF_TBNAME");

            entity.HasIndex(e => e.FType, "I_AOTHERINFOF_TYPE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_715917672")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FC1)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C1");
            entity.Property(e => e.FC10)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C10");
            entity.Property(e => e.FC2)
                .HasMaxLength(250)
                .HasDefaultValue("")
                .HasColumnName("F_C2");
            entity.Property(e => e.FC3)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C3");
            entity.Property(e => e.FC4)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C4");
            entity.Property(e => e.FC5)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C5");
            entity.Property(e => e.FC6)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C6");
            entity.Property(e => e.FC7)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C7");
            entity.Property(e => e.FC8)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C8");
            entity.Property(e => e.FC9)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_C9");
            entity.Property(e => e.FD1)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D1");
            entity.Property(e => e.FD10)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D10");
            entity.Property(e => e.FD2)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D2");
            entity.Property(e => e.FD3)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D3");
            entity.Property(e => e.FD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D4");
            entity.Property(e => e.FD5)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D5");
            entity.Property(e => e.FD6)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D6");
            entity.Property(e => e.FD7)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D7");
            entity.Property(e => e.FD8)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D8");
            entity.Property(e => e.FD9)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_D9");
            entity.Property(e => e.FF1).HasColumnName("F_F1");
            entity.Property(e => e.FF10).HasColumnName("F_F10");
            entity.Property(e => e.FF2).HasColumnName("F_F2");
            entity.Property(e => e.FF3).HasColumnName("F_F3");
            entity.Property(e => e.FF4).HasColumnName("F_F4");
            entity.Property(e => e.FF5).HasColumnName("F_F5");
            entity.Property(e => e.FF6).HasColumnName("F_F6");
            entity.Property(e => e.FF7).HasColumnName("F_F7");
            entity.Property(e => e.FF8).HasColumnName("F_F8");
            entity.Property(e => e.FF9).HasColumnName("F_F9");
            entity.Property(e => e.FN1).HasColumnName("F_N1");
            entity.Property(e => e.FN10).HasColumnName("F_N10");
            entity.Property(e => e.FN2).HasColumnName("F_N2");
            entity.Property(e => e.FN3).HasColumnName("F_N3");
            entity.Property(e => e.FN4).HasColumnName("F_N4");
            entity.Property(e => e.FN5).HasColumnName("F_N5");
            entity.Property(e => e.FN6).HasColumnName("F_N6");
            entity.Property(e => e.FN7).HasColumnName("F_N7");
            entity.Property(e => e.FN8).HasColumnName("F_N8");
            entity.Property(e => e.FN9).HasColumnName("F_N9");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FType).HasColumnName("F_TYPE");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAotherlocal>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AOTHER__2C6EC7C3110C32F6");

            entity.ToTable("T_AOTHERLOCAL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_371BBDF93F49415DB2147C4C728DA95C");
                    tb.HasTrigger("MSmerge_ins_371BBDF93F49415DB2147C4C728DA95C");
                    tb.HasTrigger("MSmerge_upd_371BBDF93F49415DB2147C4C728DA95C");
                });

            entity.HasIndex(e => e.FId, "I_AOTHERLOCALF_ID");

            entity.HasIndex(e => e.FTbid, "I_AOTHERLOCALF_TBID");

            entity.HasIndex(e => e.FTbname, "I_AOTHERLOCALF_TBNAME");

            entity.HasIndex(e => e.FType, "I_AOTHERLOCALF_TYPE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_254012036")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FC1)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C1");
            entity.Property(e => e.FC10)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C10");
            entity.Property(e => e.FC2)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C2");
            entity.Property(e => e.FC3)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C3");
            entity.Property(e => e.FC4)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C4");
            entity.Property(e => e.FC5)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C5");
            entity.Property(e => e.FC6)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C6");
            entity.Property(e => e.FC7)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C7");
            entity.Property(e => e.FC8)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C8");
            entity.Property(e => e.FC9)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_C9");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FType).HasColumnName("F_TYPE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TApdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_APDETA__2C6EC7C30080C572");

            entity.ToTable("T_APDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_9942FC7A85424231BAA61F7E24E24B7D");
                    tb.HasTrigger("MSmerge_ins_9942FC7A85424231BAA61F7E24E24B7D");
                    tb.HasTrigger("MSmerge_upd_9942FC7A85424231BAA61F7E24E24B7D");
                });

            entity.HasIndex(e => e.FAphdid, "I_APDETAILF_APHDID");

            entity.HasIndex(e => e.FPostDate, "I_APDETAILF_PostDate");

            entity.HasIndex(e => e.FStbid, "I_APDETAILF_STBID");

            entity.HasIndex(e => e.FStbname, "I_APDETAILF_STBNAME");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2123922688")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FAphdid).HasColumnName("F_APHDID");
            entity.Property(e => e.FBillingCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BillingCode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FExpAmount).HasColumnName("F_ExpAmount");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FStbid).HasColumnName("F_STBID");
            entity.Property(e => e.FStbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STBName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAphd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_APHD__2C6EC7C36D6DF0FE");

            entity.ToTable("T_APHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7ED1BBC3AB6E418EA432565BD54FA51A");
                    tb.HasTrigger("MSmerge_ins_7ED1BBC3AB6E418EA432565BD54FA51A");
                    tb.HasTrigger("MSmerge_upd_7ED1BBC3AB6E418EA432565BD54FA51A");
                });

            entity.HasIndex(e => e.FPayTo, "I_APHDF_PayTo");

            entity.HasIndex(e => e.FPostDate, "I_APHDF_PostDate");

            entity.HasIndex(e => e.FTbid, "I_APHDF_TBID");

            entity.HasIndex(e => e.FTbname, "I_APHDF_TBName");

            entity.HasIndex(e => e.FU1date, "I_APHDF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1803921548")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBlock)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Block");
            entity.Property(e => e.FCheckNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CheckNo");
            entity.Property(e => e.FContainerid).HasColumnName("F_CONTAINERID");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDescript)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Descript");
            entity.Property(e => e.FDueDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DueDate");
            entity.Property(e => e.FInvoiceAmt).HasColumnName("F_InvoiceAmt");
            entity.Property(e => e.FInvoiceDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_InvoiceDate");
            entity.Property(e => e.FInvoiceNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoiceNo");
            entity.Property(e => e.FInvoiced)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Invoiced");
            entity.Property(e => e.FPaidAmt).HasColumnName("F_PaidAmt");
            entity.Property(e => e.FPaidDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PaidDate");
            entity.Property(e => e.FPayTo).HasColumnName("F_PayTo");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FPrimary)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Primary");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FTerms).HasColumnName("F_Terms");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAutochgdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AUTOCH__2C6EC7C3418481C8");

            entity.ToTable("T_AUTOCHGDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_AF2EB2EC91A9475B9E5EF69ADC83359A");
                    tb.HasTrigger("MSmerge_ins_AF2EB2EC91A9475B9E5EF69ADC83359A");
                    tb.HasTrigger("MSmerge_upd_AF2EB2EC91A9475B9E5EF69ADC83359A");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1067202902")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FChgCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgCode");
            entity.Property(e => e.FChgType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgType");
            entity.Property(e => e.FHdid).HasColumnName("F_HDID");
            entity.Property(e => e.FLevel1).HasColumnName("F_Level1");
            entity.Property(e => e.FLevel2).HasColumnName("F_Level2");
            entity.Property(e => e.FLevel3).HasColumnName("F_Level3");
            entity.Property(e => e.FLevel4).HasColumnName("F_Level4");
            entity.Property(e => e.FLevel5).HasColumnName("F_Level5");
            entity.Property(e => e.FLevel6).HasColumnName("F_Level6");
            entity.Property(e => e.FLevel7).HasColumnName("F_Level7");
            entity.Property(e => e.FLevel8).HasColumnName("F_Level8");
            entity.Property(e => e.FMinCharge).HasColumnName("F_MinCharge");
            entity.Property(e => e.FOrigin)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Origin");
            entity.Property(e => e.FOriginAgentId).HasColumnName("F_OriginAgentID");
            entity.Property(e => e.FRate1).HasColumnName("F_Rate1");
            entity.Property(e => e.FRate2).HasColumnName("F_Rate2");
            entity.Property(e => e.FRate3).HasColumnName("F_Rate3");
            entity.Property(e => e.FRate4).HasColumnName("F_Rate4");
            entity.Property(e => e.FRate5).HasColumnName("F_Rate5");
            entity.Property(e => e.FRate6).HasColumnName("F_Rate6");
            entity.Property(e => e.FRate7).HasColumnName("F_Rate7");
            entity.Property(e => e.FRate8).HasColumnName("F_Rate8");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TAutochghd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_AUTOCH__2C6EC7C33706F355");

            entity.ToTable("T_AUTOCHGHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_620CEBE827694C6394E6C402A03EE56C");
                    tb.HasTrigger("MSmerge_ins_620CEBE827694C6394E6C402A03EE56C");
                    tb.HasTrigger("MSmerge_upd_620CEBE827694C6394E6C402A03EE56C");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_891202275")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCustomerId).HasColumnName("F_CustomerID");
            entity.Property(e => e.FDestination)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Destination");
            entity.Property(e => e.FEffectDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_EffectDate");
            entity.Property(e => e.FExpireDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ExpireDate");
            entity.Property(e => e.FImport)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Import");
            entity.Property(e => e.FIncoterms)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Incoterms");
            entity.Property(e => e.FPayType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PayType");
            entity.Property(e => e.FShipType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShipType");
            entity.Property(e => e.FWgtType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WgtType");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TBatchdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_BATCHD__2C6EC7C346A92998");

            entity.ToTable("T_BATCHDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_42D6E64F265B443A8B770881411BC1DD");
                    tb.HasTrigger("MSmerge_ins_42D6E64F265B443A8B770881411BC1DD");
                    tb.HasTrigger("MSmerge_upd_42D6E64F265B443A8B770881411BC1DD");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1153491238")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAttach)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATTACH");
            entity.Property(e => e.FBcc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BCC");
            entity.Property(e => e.FBody)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BODY");
            entity.Property(e => e.FCc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CC");
            entity.Property(e => e.FHdid).HasColumnName("F_HDID");
            entity.Property(e => e.FSubtitle)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SUBTITLE");
            entity.Property(e => e.FT0)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_T0");
            entity.Property(e => e.FWrittenby)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WRITTENBY");
            entity.Property(e => e.FWrittendate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_WRITTENDATE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TBatchmainhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_BATCHM__2C6EC7C33E13E397");

            entity.ToTable("T_BATCHMAINHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_B351A58EB8C243968AD245D3D75D1B3B");
                    tb.HasTrigger("MSmerge_ins_B351A58EB8C243968AD245D3D75D1B3B");
                    tb.HasTrigger("MSmerge_upd_B351A58EB8C243968AD245D3D75D1B3B");
                });

            entity.HasIndex(e => e.FSent, "I_BATCHMAINHDf_sent");

            entity.HasIndex(e => e.FTo, "I_BATCHMAINHDf_to");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1009490725")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBy)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_By");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_sent");
            entity.Property(e => e.FTo).HasColumnName("F_To");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TBlinfo>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_BLINFO__2C6EC7C35106BC7A");

            entity.ToTable("T_BLINFO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_E78978F34DD44F8A8D41D71DD352125F");
                    tb.HasTrigger("MSmerge_ins_E78978F34DD44F8A8D41D71DD352125F");
                    tb.HasTrigger("MSmerge_upd_E78978F34DD44F8A8D41D71DD352125F");
                });

            entity.HasIndex(e => e.FId, "I_BLINFOF_ID");

            entity.HasIndex(e => e.FTbid, "I_BLINFOF_TBID");

            entity.HasIndex(e => e.FTbname, "I_BLINFOF_TBNAME");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1327395848")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FFirstcarrier)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FIRSTCARRIER");
            entity.Property(e => e.FSigcarrier)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SIGCARRIER");
            entity.Property(e => e.FSigshipper)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SIGSHIPPER");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TBnxbldetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_BNXBLD__2C6EC7C3259D3B88");

            entity.ToTable("T_BNXBLDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1D067A3847EF4EF5AF57996576081605");
                    tb.HasTrigger("MSmerge_ins_1D067A3847EF4EF5AF57996576081605");
                    tb.HasTrigger("MSmerge_upd_1D067A3847EF4EF5AF57996576081605");
                });

            entity.HasIndex(e => e.FStbid, "I_BNXBLDETAILF_Stbid");

            entity.HasIndex(e => e.FStbname, "I_BNXBLDETAILF_Stbname");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_599061270")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAdvances).HasColumnName("F_Advances");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FCod).HasColumnName("F_COD");
            entity.Property(e => e.FDescription)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FQty).HasColumnName("F_Qty");
            entity.Property(e => e.FRate).HasColumnName("F_Rate");
            entity.Property(e => e.FStbid).HasColumnName("F_STBID");
            entity.Property(e => e.FStbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STBName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCabkreq>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CABKRE__2C6EC7C348E677C5");

            entity.ToTable("T_CABKREQ", tb =>
                {
                    tb.HasTrigger("MSmerge_del_03D486C8DD0B4EB48D69951A02B91FB6");
                    tb.HasTrigger("MSmerge_ins_03D486C8DD0B4EB48D69951A02B91FB6");
                    tb.HasTrigger("MSmerge_upd_03D486C8DD0B4EB48D69951A02B91FB6");
                });

            entity.HasIndex(e => e.FOomid, "I_CABKREQF_OOMID");

            entity.HasIndex(e => e.FSid, "I_CABKREQF_SID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1191063379")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAction)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Action");
            entity.Property(e => e.FCallSign)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CallSign");
            entity.Property(e => e.FCargoNature)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CargoNature");
            entity.Property(e => e.FCel).HasColumnName("F_Cel");
            entity.Property(e => e.FContactEm)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactEM");
            entity.Property(e => e.FContactFx)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactFX");
            entity.Property(e => e.FContactName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactName");
            entity.Property(e => e.FContactTe)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactTE");
            entity.Property(e => e.FDeclineCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DeclineCode");
            entity.Property(e => e.FDeliverDate)
                .HasColumnType("datetime")
                .HasColumnName("F_DeliverDate");
            entity.Property(e => e.FExpDeclare)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ExpDeclare");
            entity.Property(e => e.FFah).HasColumnName("F_Fah");
            entity.Property(e => e.FHumidity).HasColumnName("F_Humidity");
            entity.Property(e => e.FIccontrolNo)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ICControlNo");
            entity.Property(e => e.FOomid).HasColumnName("F_OOMID");
            entity.Property(e => e.FPickupDate)
                .HasColumnType("datetime")
                .HasColumnName("F_PickupDate");
            entity.Property(e => e.FPlodcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLODCode");
            entity.Property(e => e.FPlodname)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLODName");
            entity.Property(e => e.FPlorcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLORCode");
            entity.Property(e => e.FPlorname)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLORName");
            entity.Property(e => e.FReefer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Reefer");
            entity.Property(e => e.FRemark)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FRequested)
                .HasColumnType("datetime")
                .HasColumnName("F_Requested");
            entity.Property(e => e.FScac)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Scac");
            entity.Property(e => e.FSid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SID");
            entity.Property(e => e.FSpecialHandle)
                .HasMaxLength(180)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SpecialHandle");
            entity.Property(e => e.FSplited)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Splited");
            entity.Property(e => e.FStatus)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Status");
            entity.Property(e => e.FSvcType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SvcType");
            entity.Property(e => e.FU1date)
                .HasColumnType("datetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCabkrsp>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CABKRS__2C6EC7C36676DAAC");

            entity.ToTable("T_CABKRSP", tb =>
                {
                    tb.HasTrigger("MSmerge_del_010DFF0E45394F7088701C53BE7CE0D1");
                    tb.HasTrigger("MSmerge_ins_010DFF0E45394F7088701C53BE7CE0D1");
                    tb.HasTrigger("MSmerge_upd_010DFF0E45394F7088701C53BE7CE0D1");
                });

            entity.HasIndex(e => e.FBookingNo, "I_CABKRSPF_BookingNo");

            entity.HasIndex(e => e.FSid, "I_CABKRSPF_SID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1687065146")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBookingNo)
                .HasMaxLength(17)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BookingNo");
            entity.Property(e => e.FCacem)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CACEM");
            entity.Property(e => e.FCacfx)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CACFX");
            entity.Property(e => e.FCacname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CACName");
            entity.Property(e => e.FCacte)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CACTE");
            entity.Property(e => e.FCallSign)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CallSign");
            entity.Property(e => e.FCel).HasColumnName("F_Cel");
            entity.Property(e => e.FCutoffDate)
                .HasColumnType("datetime")
                .HasColumnName("F_CutoffDate");
            entity.Property(e => e.FDeliverDate)
                .HasColumnType("datetime")
                .HasColumnName("F_DeliverDate");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FFah).HasColumnName("F_Fah");
            entity.Property(e => e.FHumidity).HasColumnName("F_Humidity");
            entity.Property(e => e.FLloyds)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Lloyds");
            entity.Property(e => e.FPickupDate)
                .HasColumnType("datetime")
                .HasColumnName("F_PickupDate");
            entity.Property(e => e.FPlodcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLODCode");
            entity.Property(e => e.FPlodcountry)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLODCountry");
            entity.Property(e => e.FPlodname)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLODName");
            entity.Property(e => e.FPlorcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLORCode");
            entity.Property(e => e.FPlorcountry)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLORCountry");
            entity.Property(e => e.FPlorname)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLORName");
            entity.Property(e => e.FPodcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PODCode");
            entity.Property(e => e.FPodcountry)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PODCountry");
            entity.Property(e => e.FPodname)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PODName");
            entity.Property(e => e.FPolcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_POLCode");
            entity.Property(e => e.FPolcountry)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_POLCountry");
            entity.Property(e => e.FPolname)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_POLName");
            entity.Property(e => e.FReefer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Reefer");
            entity.Property(e => e.FRemark)
                .HasMaxLength(600)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FResponse)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Response");
            entity.Property(e => e.FRspDate)
                .HasColumnType("datetime")
                .HasColumnName("F_RspDate");
            entity.Property(e => e.FScac)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Scac");
            entity.Property(e => e.FSid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SID");
            entity.Property(e => e.FSpecialHandle)
                .HasMaxLength(180)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SpecialHandle");
            entity.Property(e => e.FSvcType)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SvcType");
            entity.Property(e => e.FU1date)
                .HasColumnType("datetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FVesselName)
                .HasMaxLength(28)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VesselName");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Voyage");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCaclause>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CACLAU__2C6EC7C30A7F30F8");

            entity.ToTable("T_CACLAUSE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_435E23C8F7404A798DDE19995ED433EF");
                    tb.HasTrigger("MSmerge_ins_435E23C8F7404A798DDE19995ED433EF");
                    tb.HasTrigger("MSmerge_upd_435E23C8F7404A798DDE19995ED433EF");
                });

            entity.HasIndex(e => e.FTbid, "I_CACLAUSEF_TBID");

            entity.HasIndex(e => e.FTbname, "I_CACLAUSEF_TBName");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_144107654")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FSeqNo).HasColumnName("F_SeqNo");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FText)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Text");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCacntr>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CACNTR__2C6EC7C307D7CE77");

            entity.ToTable("T_CACNTR", tb =>
                {
                    tb.HasTrigger("MSmerge_del_ECC4976961874080A86AEE3A7B8E2055");
                    tb.HasTrigger("MSmerge_ins_ECC4976961874080A86AEE3A7B8E2055");
                    tb.HasTrigger("MSmerge_upd_ECC4976961874080A86AEE3A7B8E2055");
                });

            entity.HasIndex(e => e.FTbid, "I_CACNTRF_TBID");

            entity.HasIndex(e => e.FTbname, "I_CACNTRF_TBName");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_99583493")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAirflow).HasColumnName("F_Airflow");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCft).HasColumnName("F_CFT");
            entity.Property(e => e.FCntrNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CntrNo");
            entity.Property(e => e.FFstype)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FSType");
            entity.Property(e => e.FGrossKgs).HasColumnName("F_GrossKGS");
            entity.Property(e => e.FGrossLbs).HasColumnName("F_GrossLBS");
            entity.Property(e => e.FHumidity).HasColumnName("F_Humidity");
            entity.Property(e => e.FIsotype)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ISOType");
            entity.Property(e => e.FMaxCel).HasColumnName("F_MaxCel");
            entity.Property(e => e.FMaxFah).HasColumnName("F_MaxFah");
            entity.Property(e => e.FMinCel).HasColumnName("F_MinCel");
            entity.Property(e => e.FMinFah).HasColumnName("F_MinFah");
            entity.Property(e => e.FPickup)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_Pickup");
            entity.Property(e => e.FQty).HasColumnName("F_Qty");
            entity.Property(e => e.FReefer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Reefer");
            entity.Property(e => e.FReqType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ReqType");
            entity.Property(e => e.FSealNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SealNo");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FTrafficMode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TrafficMode");
            entity.Property(e => e.FVent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Vent");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCahz>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CAHZ__2C6EC7C34A99B60D");

            entity.ToTable("T_CAHZ", tb =>
                {
                    tb.HasTrigger("MSmerge_del_0F7D5EE1E1354F858F8B1952F14F3CA7");
                    tb.HasTrigger("MSmerge_ins_0F7D5EE1E1354F858F8B1952F14F3CA7");
                    tb.HasTrigger("MSmerge_upd_0F7D5EE1E1354F858F8B1952F14F3CA7");
                });

            entity.HasIndex(e => e.FLiid, "I_CAHZF_LIID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1219587483")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCflashPoint).HasColumnName("F_CFlashPoint");
            entity.Property(e => e.FContactName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactName");
            entity.Property(e => e.FContactPhone)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactPhone");
            entity.Property(e => e.FFflashPoint).HasColumnName("F_FFlashPoint");
            entity.Property(e => e.FHmcomment)
                .HasMaxLength(480)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HMComment");
            entity.Property(e => e.FHmpage)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HMPage");
            entity.Property(e => e.FImdgclass)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IMDGCLass");
            entity.Property(e => e.FLiid).HasColumnName("F_LIID");
            entity.Property(e => e.FPackGroup)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PackGroup");
            entity.Property(e => e.FPlacard)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Placard");
            entity.Property(e => e.FProperName)
                .HasMaxLength(90)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ProperName");
            entity.Property(e => e.FUndgno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UNDGNo");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCali>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CALI__2C6EC7C334AA74EE");

            entity.ToTable("T_CALI", tb =>
                {
                    tb.HasTrigger("MSmerge_del_2AF947481F8E4D07AB6BE74E2CA2F0DE");
                    tb.HasTrigger("MSmerge_ins_2AF947481F8E4D07AB6BE74E2CA2F0DE");
                    tb.HasTrigger("MSmerge_upd_2AF947481F8E4D07AB6BE74E2CA2F0DE");
                });

            entity.HasIndex(e => e.FHblno, "I_CALIF_HBLNo");

            entity.HasIndex(e => e.FOhid, "I_CALIF_OHID");

            entity.HasIndex(e => e.FTbid, "I_CALIF_TBID");

            entity.HasIndex(e => e.FTbname, "I_CALIF_TBName");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_851586172")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCft).HasColumnName("F_CFT");
            entity.Property(e => e.FCheight).HasColumnName("F_CHeight");
            entity.Property(e => e.FClength).HasColumnName("F_CLength");
            entity.Property(e => e.FCommDesc)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CommDesc");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FCwidth).HasColumnName("F_CWidth");
            entity.Property(e => e.FGrossKgs).HasColumnName("F_GrossKGS");
            entity.Property(e => e.FGrossLbs).HasColumnName("F_GrossLBS");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HBLNo");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mark");
            entity.Property(e => e.FNheight).HasColumnName("F_NHeight");
            entity.Property(e => e.FNlength).HasColumnName("F_NLength");
            entity.Property(e => e.FNwidth).HasColumnName("F_NWidth");
            entity.Property(e => e.FOhid).HasColumnName("F_OHID");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPunit)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUnit");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCaparty>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CAPART__2C6EC7C31FAF5808");

            entity.ToTable("T_CAPARTY", tb =>
                {
                    tb.HasTrigger("MSmerge_del_87AFC9623C05422A95A3EFD60DB19EDF");
                    tb.HasTrigger("MSmerge_ins_87AFC9623C05422A95A3EFD60DB19EDF");
                    tb.HasTrigger("MSmerge_upd_87AFC9623C05422A95A3EFD60DB19EDF");
                });

            entity.HasIndex(e => e.FTbid, "I_CAPARTYF_TBID");

            entity.HasIndex(e => e.FTbname, "I_CAPARTYF_TBName");

            entity.HasIndex(e => e.FType, "I_CAPARTYF_Type");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_499584918")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAddr1)
                .HasMaxLength(110)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Addr1");
            entity.Property(e => e.FAddr2)
                .HasMaxLength(110)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Addr2");
            entity.Property(e => e.FCem)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CEM");
            entity.Property(e => e.FCfunc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CFunc");
            entity.Property(e => e.FCfx)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CFX");
            entity.Property(e => e.FCity)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_City");
            entity.Property(e => e.FCname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CName");
            entity.Property(e => e.FCountry)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Country");
            entity.Property(e => e.FCte)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CTE");
            entity.Property(e => e.FIdbyRcvr)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IDByRcvr");
            entity.Property(e => e.FIdbySndr)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IDBySndr");
            entity.Property(e => e.FLocCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LocCode");
            entity.Property(e => e.FName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Name");
            entity.Property(e => e.FState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_State");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Type");
            entity.Property(e => e.FZip)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Zip");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCaref>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CAREF__2C6EC7C301E9EAF7");

            entity.ToTable("T_CAREF", tb =>
                {
                    tb.HasTrigger("MSmerge_del_3B75785D220E44CCA2926FCD874DF0D5");
                    tb.HasTrigger("MSmerge_ins_3B75785D220E44CCA2926FCD874DF0D5");
                    tb.HasTrigger("MSmerge_upd_3B75785D220E44CCA2926FCD874DF0D5");
                });

            entity.HasIndex(e => e.FTbid, "I_CAREFF_TBID");

            entity.HasIndex(e => e.FTbname, "I_CAREFF_TBName");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_107141")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FNumber)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Number");
            entity.Property(e => e.FSeqNo).HasColumnName("F_SeqNo");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCasireq>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CASIRE__2C6EC7C359DBF99D");

            entity.ToTable("T_CASIREQ", tb =>
                {
                    tb.HasTrigger("MSmerge_del_A094452D72704283A788692E4EBF8327");
                    tb.HasTrigger("MSmerge_ins_A094452D72704283A788692E4EBF8327");
                    tb.HasTrigger("MSmerge_upd_A094452D72704283A788692E4EBF8327");
                });

            entity.HasIndex(e => e.FOomid, "I_CASIREQF_OOMID");

            entity.HasIndex(e => e.FSid, "I_CASIREQF_SID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1475588395")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAction)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Action");
            entity.Property(e => e.FBlcopy).HasColumnName("F_BLCopy");
            entity.Property(e => e.FBlcopy2).HasColumnName("F_BLCopy2");
            entity.Property(e => e.FBldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BLDate");
            entity.Property(e => e.FBloriginal).HasColumnName("F_BLOriginal");
            entity.Property(e => e.FBloriginal2).HasColumnName("F_BLOriginal2");
            entity.Property(e => e.FCallSign)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CallSign");
            entity.Property(e => e.FContactEm)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactEM");
            entity.Property(e => e.FContactFx)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactFX");
            entity.Property(e => e.FContactName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactName");
            entity.Property(e => e.FContactTe)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContactTE");
            entity.Property(e => e.FCurCountry)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CurCountry");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDraftBl).HasColumnName("F_DraftBL");
            entity.Property(e => e.FHbl).HasColumnName("F_HBL");
            entity.Property(e => e.FIccontrolNo)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ICControlNo");
            entity.Property(e => e.FLcexpire)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LCExpire");
            entity.Property(e => e.FLcissue)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LCIssue");
            entity.Property(e => e.FLcno)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LCNo");
            entity.Property(e => e.FOomid).HasColumnName("F_OOMID");
            entity.Property(e => e.FPlodcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLODCode");
            entity.Property(e => e.FPlodname)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLODName");
            entity.Property(e => e.FPlorcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLORCode");
            entity.Property(e => e.FPlorname)
                .HasMaxLength(24)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLORName");
            entity.Property(e => e.FRemark)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FRequested)
                .HasColumnType("datetime")
                .HasColumnName("F_Requested");
            entity.Property(e => e.FSeaWayBill).HasColumnName("F_SeaWayBill");
            entity.Property(e => e.FSeaWayBill2).HasColumnName("F_SeaWayBill2");
            entity.Property(e => e.FSid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SID");
            entity.Property(e => e.FSpecialHandle)
                .HasMaxLength(180)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SpecialHandle");
            entity.Property(e => e.FStatus)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Status");
            entity.Property(e => e.FTotalCbm).HasColumnName("F_TotalCBM");
            entity.Property(e => e.FTotalCft).HasColumnName("F_TotalCFT");
            entity.Property(e => e.FTotalKgs).HasColumnName("F_TotalKGS");
            entity.Property(e => e.FTotalLbs).HasColumnName("F_TotalLBS");
            entity.Property(e => e.FU1date)
                .HasColumnType("datetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCasirsp>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CASIRS__2C6EC7C37C3111A1");

            entity.ToTable("T_CASIRSP", tb =>
                {
                    tb.HasTrigger("MSmerge_del_30ACFD6120DE4FEE84465D1E77B25CB8");
                    tb.HasTrigger("MSmerge_ins_30ACFD6120DE4FEE84465D1E77B25CB8");
                    tb.HasTrigger("MSmerge_upd_30ACFD6120DE4FEE84465D1E77B25CB8");
                });

            entity.HasIndex(e => e.FSid, "I_CASIRSPF_SID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2051590447")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FResponse)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Response");
            entity.Property(e => e.FRspDate)
                .HasColumnType("datetime")
                .HasColumnName("F_RspDate");
            entity.Property(e => e.FSid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SID");
            entity.Property(e => e.FU1date)
                .HasColumnType("datetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCfschgdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CFSCHG__2C6EC7C3600908E8");

            entity.ToTable("T_CFSCHGDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_99D39588EBE14CF09CDD5EF0842E96BA");
                    tb.HasTrigger("MSmerge_ins_99D39588EBE14CF09CDD5EF0842E96BA");
                    tb.HasTrigger("MSmerge_upd_99D39588EBE14CF09CDD5EF0842E96BA");
                });

            entity.HasIndex(e => e.FHdid, "I_CFSCHGDETAILF_HDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1579204726")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FChargeRate).HasColumnName("F_ChargeRate");
            entity.Property(e => e.FCompany).HasColumnName("F_Company");
            entity.Property(e => e.FCostRate).HasColumnName("F_CostRate");
            entity.Property(e => e.FDestination).HasColumnName("F_Destination");
            entity.Property(e => e.FFinalWhse).HasColumnName("F_FinalWhse");
            entity.Property(e => e.FHdid).HasColumnName("F_HDID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCfschghd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CFSCHG__2C6EC7C35A502F92");

            entity.ToTable("T_CFSCHGHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_556DD5AFAAE74189B7058B391AAF947C");
                    tb.HasTrigger("MSmerge_ins_556DD5AFAAE74189B7058B391AAF947C");
                    tb.HasTrigger("MSmerge_upd_556DD5AFAAE74189B7058B391AAF947C");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1483204384")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCfsLocation).HasColumnName("F_CfsLocation");
            entity.Property(e => e.FEffectDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_EffectDate");
            entity.Property(e => e.FExpireDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ExpireDate");
            entity.Property(e => e.FRateType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RateType");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeairline>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEAI__2C6EC7C349F9CC38");

            entity.ToTable("T_CODEAIRLINE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_4CB2255CF9DD4864996378D98BBA987F");
                    tb.HasTrigger("MSmerge_ins_4CB2255CF9DD4864996378D98BBA987F");
                    tb.HasTrigger("MSmerge_upd_4CB2255CF9DD4864996378D98BBA987F");
                });

            entity.HasIndex(e => e.FPrefix, "I_CODEAIRLINEF_Prefix");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1209107398")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAbbr)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Abbr");
            entity.Property(e => e.FAccountNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AccountNo");
            entity.Property(e => e.FAefscmin).HasColumnName("F_AEFSCMIN");
            entity.Property(e => e.FAefscrate).HasColumnName("F_AEFSCRATE");
            entity.Property(e => e.FAesscmin).HasColumnName("F_AESSCMIN");
            entity.Property(e => e.FAesscrate).HasColumnName("F_AESSCRATE");
            entity.Property(e => e.FCompanyId).HasColumnName("F_CompanyID");
            entity.Property(e => e.FCountry)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Country");
            entity.Property(e => e.FEndBlno)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EndBLNo");
            entity.Property(e => e.FName)
                .HasMaxLength(65)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Name");
            entity.Property(e => e.FNextBlno)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NextBLNo");
            entity.Property(e => e.FPrefix)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Prefix");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeairport>(entity =>
        {
            entity.HasKey(e => e.FCode).HasName("PK__T_CODEAI__25500CA1593C0FC8");

            entity.ToTable("T_CODEAIRPORT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_27B10D433BC34838949596BC9BA3EEB9");
                    tb.HasTrigger("MSmerge_ins_27B10D433BC34838949596BC9BA3EEB9");
                    tb.HasTrigger("MSmerge_upd_27B10D433BC34838949596BC9BA3EEB9");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1465108310")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FPortName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PortName");
            entity.Property(e => e.FUscode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_USCode");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeairrate>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEAI__2C6EC7C320589827");

            entity.ToTable("T_CODEAIRRATE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_58ACC6561D374A92B1876D18800F41C9");
                    tb.HasTrigger("MSmerge_ins_58ACC6561D374A92B1876D18800F41C9");
                    tb.HasTrigger("MSmerge_upd_58ACC6561D374A92B1876D18800F41C9");
                });

            entity.HasIndex(e => e.FAirline, "I_CODEAIRRATEF_Airline");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_510676917")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAirline).HasColumnName("F_Airline");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DCODE");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LCODE");
            entity.Property(e => e.FMin).HasColumnName("F_MIN");
            entity.Property(e => e.FOver100).HasColumnName("F_OVER100");
            entity.Property(e => e.FOver1000).HasColumnName("F_OVER1000");
            entity.Property(e => e.FOver300).HasColumnName("F_OVER300");
            entity.Property(e => e.FOver45).HasColumnName("F_OVER45");
            entity.Property(e => e.FOver500).HasColumnName("F_OVER500");
            entity.Property(e => e.FUnder45).HasColumnName("F_UNDER45");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeantitle>(entity =>
        {
            entity.HasKey(e => e.FAntitle).HasName("PK__T_CODEAN__64B7738C71139959");

            entity.ToTable("T_CODEANTITLE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_F0F15B1AA18746549FFDEF1664F7DF21");
                    tb.HasTrigger("MSmerge_ins_F0F15B1AA18746549FFDEF1664F7DF21");
                    tb.HasTrigger("MSmerge_upd_F0F15B1AA18746549FFDEF1664F7DF21");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1865109735")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FAntitle)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ANTitle");
            entity.Property(e => e.FAntitle1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ANTitle1");
            entity.Property(e => e.FAntitle2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ANTitle2");
            entity.Property(e => e.FAntitle3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ANTitle3");
            entity.Property(e => e.FAntitle4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ANTitle4");
            entity.Property(e => e.FAntitle5)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ANTitle5");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodebank>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEBA__2C6EC7C35FE90D57");

            entity.ToTable("T_CODEBANK", tb =>
                {
                    tb.HasTrigger("MSmerge_del_CE2F03E9FF8C4826AA9BAEA3D743B6AB");
                    tb.HasTrigger("MSmerge_ins_CE2F03E9FF8C4826AA9BAEA3D743B6AB");
                    tb.HasTrigger("MSmerge_upd_CE2F03E9FF8C4826AA9BAEA3D743B6AB");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1577108709")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBank)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Bank");
            entity.Property(e => e.FBankAcc)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BankAcc");
            entity.Property(e => e.FBankBal).HasColumnName("F_BankBal");
            entity.Property(e => e.FBankName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BankName");
            entity.Property(e => e.FBendBal).HasColumnName("F_BendBal");
            entity.Property(e => e.FBendBook).HasColumnName("F_BendBook");
            entity.Property(e => e.FBendDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BendDate");
            entity.Property(e => e.FEndCheckNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EndCheckNo");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FNextCheckNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NextCheckNo");
            entity.Property(e => e.FStDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_StDate");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodebltype>(entity =>
        {
            entity.HasKey(e => e.FMbltype).HasName("PK__T_CODEBL__BB8F9EB86C4EE43C");

            entity.ToTable("T_CODEBLTYPE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_436331C7E3374990B34396446700A8C2");
                    tb.HasTrigger("MSmerge_ins_436331C7E3374990B34396446700A8C2");
                    tb.HasTrigger("MSmerge_upd_436331C7E3374990B34396446700A8C2");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1785109450")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FMbltype)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MBLType");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodebranch>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEBR__2C6EC7C370A98505");

            entity.ToTable("T_CODEBRANCH", tb =>
                {
                    tb.HasTrigger("MSmerge_del_56CF57E0E0E44BAC896E0E1F8CE99D95");
                    tb.HasTrigger("MSmerge_ins_56CF57E0E0E44BAC896E0E1F8CE99D95");
                    tb.HasTrigger("MSmerge_upd_56CF57E0E0E44BAC896E0E1F8CE99D95");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1858157715")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAddress)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Address");
            entity.Property(e => e.FAgentStmtRemarks)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_AgentStmtRemarks");
            entity.Property(e => e.FAirefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIRefNo");
            entity.Property(e => e.FAirefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIRefPrefix");
            entity.Property(e => e.FAohawbNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOHawbNo");
            entity.Property(e => e.FAohawbPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOHawbPreFix");
            entity.Property(e => e.FAorefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AORefNo");
            entity.Property(e => e.FAorefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AORefPrefix");
            entity.Property(e => e.FAreaCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AreaCode");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCrDbNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CrDbNo");
            entity.Property(e => e.FCrDbPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CrDbPrefix");
            entity.Property(e => e.FCrDrRemarks)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_CrDrRemarks");
            entity.Property(e => e.FFax)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Fax");
            entity.Property(e => e.FIatano)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IATANo");
            entity.Property(e => e.FInvoRemarks)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_InvoRemarks");
            entity.Property(e => e.FInvoiceNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoiceNo");
            entity.Property(e => e.FInvoicePrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoicePrefix");
            entity.Property(e => e.FIssuePlace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IssuePlace");
            entity.Property(e => e.FLocalAddress)
                .HasMaxLength(200)
                .HasDefaultValue("")
                .HasColumnName("F_LocalAddress");
            entity.Property(e => e.FLocalStmtRemarks)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_LocalStmtRemarks");
            entity.Property(e => e.FName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Name");
            entity.Property(e => e.FOirefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIRefNo");
            entity.Property(e => e.FOirefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIRefPrefix");
            entity.Property(e => e.FOobookNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOBookNo");
            entity.Property(e => e.FOobookPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOBookPreFix");
            entity.Property(e => e.FOohblno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBLNo");
            entity.Property(e => e.FOohblpreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBLPreFix");
            entity.Property(e => e.FOoquoteNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOQuoteNo");
            entity.Property(e => e.FOoquotePreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOQuotePreFix");
            entity.Property(e => e.FOorefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OORefNo");
            entity.Property(e => e.FOorefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OORefPrefix");
            entity.Property(e => e.FPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Phone");
            entity.Property(e => e.FTloadNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TLoadNo");
            entity.Property(e => e.FTloadPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TLoadPreFix");
            entity.Property(e => e.FWhrcptNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WHRcptNo");
            entity.Property(e => e.FWhrcptPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WHRcptPreFix");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodebranchbank>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEBR__2C6EC7C313F2C142");

            entity.ToTable("T_CODEBRANCHBANK", tb =>
                {
                    tb.HasTrigger("MSmerge_del_4117707B75FD424AB278E65262AE0824");
                    tb.HasTrigger("MSmerge_ins_4117707B75FD424AB278E65262AE0824");
                    tb.HasTrigger("MSmerge_upd_4117707B75FD424AB278E65262AE0824");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_302676176")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBankId).HasColumnName("F_BankID");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FEndCheckNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EndCheckNo");
            entity.Property(e => e.FNextCheckNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NextCheckNo");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodecargostatus>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODECA__2C6EC7C37FB6BE6B");

            entity.ToTable("T_CODECARGOSTATUS", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C2A1076105F64ECA96098BE0975CAC0D");
                    tb.HasTrigger("MSmerge_ins_C2A1076105F64ECA96098BE0975CAC0D");
                    tb.HasTrigger("MSmerge_upd_C2A1076105F64ECA96098BE0975CAC0D");
                });

            entity.HasIndex(e => e.FCode, "I_CODECARGOSTATUSF_CODE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2110682617")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FDescription)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodecharge>(entity =>
        {
            entity.HasKey(e => e.FCode).HasName("PK__T_CODECH__25500CA17A9D0393");

            entity.ToTable("T_CODECHARGE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_057AF7F23A6141E1A4806DF6C2E657CB");
                    tb.HasTrigger("MSmerge_ins_057AF7F23A6141E1A4806DF6C2E657CB");
                    tb.HasTrigger("MSmerge_upd_057AF7F23A6141E1A4806DF6C2E657CB");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2025110305")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FAgent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Agent");
            entity.Property(e => e.FAi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AI");
            entity.Property(e => e.FAihdefault)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIHdefault");
            entity.Property(e => e.FAimdefault)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIMdefault");
            entity.Property(e => e.FAo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AO");
            entity.Property(e => e.FAohdefault)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOHdefault");
            entity.Property(e => e.FAomdefault)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOMdefault");
            entity.Property(e => e.FAp)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AP");
            entity.Property(e => e.FApglno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_APGLNo");
            entity.Property(e => e.FAr)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AR");
            entity.Property(e => e.FCodeFs30)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CodeFs30");
            entity.Property(e => e.FCrdb)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CRDB");
            entity.Property(e => e.FCrdbglno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CRDBGLNo");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FGeneral)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_General");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FOi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OI");
            entity.Property(e => e.FOihdefault)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIHdefault");
            entity.Property(e => e.FOimdefault)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIMdefault");
            entity.Property(e => e.FOo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OO");
            entity.Property(e => e.FOohdefault)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHdefault");
            entity.Property(e => e.FOomdefault)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOMdefault");
            entity.Property(e => e.FOther)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OTHER");
            entity.Property(e => e.FRcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RCode");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodecommodity>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODECO__2C6EC7C31B93E30A");

            entity.ToTable("T_CODECOMMODITY", tb =>
                {
                    tb.HasTrigger("MSmerge_del_E6BE9D2D1217449EA353F32982CA2D07");
                    tb.HasTrigger("MSmerge_ins_E6BE9D2D1217449EA353F32982CA2D07");
                    tb.HasTrigger("MSmerge_upd_E6BE9D2D1217449EA353F32982CA2D07");
                });

            entity.HasIndex(e => e.FDescription, "I_CODECOMMODITYF_Description");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_430676632")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FDescription)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodecontainer>(entity =>
        {
            entity.HasKey(e => e.FType).HasName("PK__T_CODECO__FAD1784817394241");

            entity.ToTable("T_CODECONTAINER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_2EB3D7C61E1E486A97DFD298E4389B9E");
                    tb.HasTrigger("MSmerge_ins_2EB3D7C61E1E486A97DFD298E4389B9E");
                    tb.HasTrigger("MSmerge_upd_2EB3D7C61E1E486A97DFD298E4389B9E");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_357628367")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Type");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodecountry>(entity =>
        {
            entity.HasKey(e => e.FCountryName).HasName("PK__T_CODECO__5159765C1BFDF75E");

            entity.ToTable("T_CODECOUNTRY", tb =>
                {
                    tb.HasTrigger("MSmerge_del_A8DCB745671941AC89817EC968BDE549");
                    tb.HasTrigger("MSmerge_ins_A8DCB745671941AC89817EC968BDE549");
                    tb.HasTrigger("MSmerge_upd_A8DCB745671941AC89817EC968BDE549");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_437628652")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCountryName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CountryName");
            entity.Property(e => e.FIsocode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ISOCode");
            entity.Property(e => e.FUscode)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_USCode");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodecurrency>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODECU__2C6EC7C379FDE515");

            entity.ToTable("T_CODECURRENCY", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C975929ECF3744058B553D1055CA0A62");
                    tb.HasTrigger("MSmerge_ins_C975929ECF3744058B553D1055CA0A62");
                    tb.HasTrigger("MSmerge_upd_C975929ECF3744058B553D1055CA0A62");
                });

            entity.HasIndex(e => e.FCurrency, "I_CODECURRENCYF_CURRENCY");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2014682275")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCountry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_COUNTRY");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CURRENCY");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodedatum>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEDA__2C6EC7C37F2CAE86");

            entity.ToTable("T_CODEDATA", tb =>
                {
                    tb.HasTrigger("MSmerge_del_932110B60119490798F255AAA46781FD");
                    tb.HasTrigger("MSmerge_ins_932110B60119490798F255AAA46781FD");
                    tb.HasTrigger("MSmerge_upd_932110B60119490798F255AAA46781FD");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2101634580")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAcmeId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AcmeID");
            entity.Property(e => e.FAddress)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Address");
            entity.Property(e => e.FAgentGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentGLNo");
            entity.Property(e => e.FAgentRevGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentRevGLno");
            entity.Property(e => e.FAgentStmtFontSize).HasColumnName("F_AgentStmtFontSize");
            entity.Property(e => e.FAgentStmtRemarks)
                .HasMaxLength(600)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentStmtRemarks");
            entity.Property(e => e.FAgr1).HasColumnName("F_AGR1");
            entity.Property(e => e.FAgr2).HasColumnName("F_AGR2");
            entity.Property(e => e.FAgr3).HasColumnName("F_AGR3");
            entity.Property(e => e.FAianfontSize).HasColumnName("F_AIANFontSize");
            entity.Property(e => e.FAianremarks)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIANRemarks");
            entity.Property(e => e.FAihchg)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIHChg");
            entity.Property(e => e.FAirefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIRefNo");
            entity.Property(e => e.FAirefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIRefPrefix");
            entity.Property(e => e.FAohawbNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOHawbNo");
            entity.Property(e => e.FAohawbPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOHawbPreFix");
            entity.Property(e => e.FAohchg)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOHChg");
            entity.Property(e => e.FAomchg)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOMChg");
            entity.Property(e => e.FAorefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AORefNo");
            entity.Property(e => e.FAorefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AORefPrefix");
            entity.Property(e => e.FApglno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_APGLNo");
            entity.Property(e => e.FAreaCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AreaCode");
            entity.Property(e => e.FArglno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ARGLNo");
            entity.Property(e => e.FBlremarks)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_BLRemarks");
            entity.Property(e => e.FCheckForm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CheckForm");
            entity.Property(e => e.FCheckPrintDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CheckPrintDate");
            entity.Property(e => e.FCity)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_City");
            entity.Property(e => e.FCloseDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CloseDate");
            entity.Property(e => e.FComid1).HasColumnName("F_COMID1");
            entity.Property(e => e.FComid2).HasColumnName("F_COMID2");
            entity.Property(e => e.FComid3).HasColumnName("F_COMID3");
            entity.Property(e => e.FComid4).HasColumnName("F_COMID4");
            entity.Property(e => e.FComid5).HasColumnName("F_COMID5");
            entity.Property(e => e.FContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Contact");
            entity.Property(e => e.FCountry)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Country");
            entity.Property(e => e.FCrDbNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CrDbNo");
            entity.Property(e => e.FCrDbPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CrDbPrefix");
            entity.Property(e => e.FCrdrfontSize).HasColumnName("F_CRDRFontSize");
            entity.Property(e => e.FCrdrremarks)
                .HasMaxLength(600)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CRDRRemarks");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FEarningGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EarningGLNo");
            entity.Property(e => e.FEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Email");
            entity.Property(e => e.FEmailSignature)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EmailSignature");
            entity.Property(e => e.FEmailSmtpserver)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EmailSMTPServer");
            entity.Property(e => e.FEndItno).HasColumnName("F_EndITNo");
            entity.Property(e => e.FEurrate).HasColumnName("F_EURRATE");
            entity.Property(e => e.FFax)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Fax");
            entity.Property(e => e.FFaxServer)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FaxServer");
            entity.Property(e => e.FFcountry)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FCOUNTRY");
            entity.Property(e => e.FFileServer)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileServer");
            entity.Property(e => e.FFmcno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FMCNo");
            entity.Property(e => e.FHawbpsize).HasColumnName("F_HAWBPSize");
            entity.Property(e => e.FHblBodyDesc1)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HblBodyDesc1");
            entity.Property(e => e.FHblBodyDesc2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HblBodyDesc2");
            entity.Property(e => e.FHblBodyLport)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HblBodyLport");
            entity.Property(e => e.FHblBodyVsl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HblBodyVsl");
            entity.Property(e => e.FHeadtype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HEADTYPE");
            entity.Property(e => e.FIatano)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IATANo");
            entity.Property(e => e.FInternational)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_International");
            entity.Property(e => e.FInvoiceFontSize).HasColumnName("F_InvoiceFontSize");
            entity.Property(e => e.FInvoiceNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoiceNo");
            entity.Property(e => e.FInvoicePrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoicePrefix");
            entity.Property(e => e.FInvoremarks)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_INVORemarks");
            entity.Property(e => e.FIrsno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IRSNo");
            entity.Property(e => e.FIrstype)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IRSType");
            entity.Property(e => e.FIssuePlace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IssuePlace");
            entity.Property(e => e.FLabelForm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LabelForm");
            entity.Property(e => e.FLocalAddress)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("F_LocalAddress");
            entity.Property(e => e.FLocalStmtFontSize).HasColumnName("F_LocalStmtFontSize");
            entity.Property(e => e.FLocalStmtRemarks)
                .HasMaxLength(600)
                .HasDefaultValue("")
                .HasColumnName("F_LocalStmtRemarks");
            entity.Property(e => e.FMaxUser).HasColumnName("F_MaxUser");
            entity.Property(e => e.FMpword)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mpword");
            entity.Property(e => e.FMultipleName)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MultipleName");
            entity.Property(e => e.FName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Name");
            entity.Property(e => e.FNextItno).HasColumnName("F_NextITNo");
            entity.Property(e => e.FNotifyLoc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NotifyLoc");
            entity.Property(e => e.FOianfontSize).HasColumnName("F_OIANFontSize");
            entity.Property(e => e.FOianremarks)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIANRemarks");
            entity.Property(e => e.FOihchg)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIHChg");
            entity.Property(e => e.FOihfrtChg)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIHFrtChg");
            entity.Property(e => e.FOimfrtChg)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIMFrtChg");
            entity.Property(e => e.FOirefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIRefNo");
            entity.Property(e => e.FOirefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIRefPrefix");
            entity.Property(e => e.FOobookNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOBookNo");
            entity.Property(e => e.FOobookPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOBookPreFix");
            entity.Property(e => e.FOohOfrtCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OohOfrtCode");
            entity.Property(e => e.FOohblcopyForm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBLCopyForm");
            entity.Property(e => e.FOohblform)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBLForm");
            entity.Property(e => e.FOohblno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBLNo");
            entity.Property(e => e.FOohblpreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBLPreFix");
            entity.Property(e => e.FOohbookremark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBOOKREMARK");
            entity.Property(e => e.FOoquoteNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOQuoteNo");
            entity.Property(e => e.FOoquotePreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOQuotePreFix");
            entity.Property(e => e.FOorefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OORefNo");
            entity.Property(e => e.FOorefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OORefPrefix");
            entity.Property(e => e.FOtherFlag1)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag1");
            entity.Property(e => e.FOtherFlag2)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag2");
            entity.Property(e => e.FOtherFlag3)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag3");
            entity.Property(e => e.FOtherFlag4)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag4");
            entity.Property(e => e.FOtherFlag5)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag5");
            entity.Property(e => e.FPaperSize)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PaperSize");
            entity.Property(e => e.FPartyType)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PartyType");
            entity.Property(e => e.FPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Phone");
            entity.Property(e => e.FPodofontSize).HasColumnName("F_PODOFontSize");
            entity.Property(e => e.FPodoremarks)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PODORemarks");
            entity.Property(e => e.FSaddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SAddress");
            entity.Property(e => e.FSname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SName");
            entity.Property(e => e.FSpword)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Spword");
            entity.Property(e => e.FState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_State");
            entity.Property(e => e.FTloadNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TLoadNo");
            entity.Property(e => e.FTloadPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TLoadPreFix");
            entity.Property(e => e.FUrl)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_URL");
            entity.Property(e => e.FUseBranch)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UseBranch");
            entity.Property(e => e.FUseFcr)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UseFCR");
            entity.Property(e => e.FWhrcptNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WHRcptNo");
            entity.Property(e => e.FWhrcptPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WHRcptPreFix");
            entity.Property(e => e.FZipCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ZipCode");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeeic>(entity =>
        {
            entity.HasKey(e => e.FCode).HasName("PK__T_CODEEI__25500CA122AAF4ED");

            entity.ToTable("T_CODEEIC", tb =>
                {
                    tb.HasTrigger("MSmerge_del_28F7733861C54F72846170CAB6434366");
                    tb.HasTrigger("MSmerge_ins_28F7733861C54F72846170CAB6434366");
                    tb.HasTrigger("MSmerge_upd_28F7733861C54F72846170CAB6434366");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_549629051")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FDescription)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeglno>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEGL__2C6EC7C32863CE43");

            entity.ToTable("T_CODEGLNO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7B364BB6680B4710A8B56404E964B7A1");
                    tb.HasTrigger("MSmerge_ins_7B364BB6680B4710A8B56404E964B7A1");
                    tb.HasTrigger("MSmerge_upd_7B364BB6680B4710A8B56404E964B7A1");
                });

            entity.HasIndex(e => e.FGlgroup, "I_CODEGLNOF_GLGroup");

            entity.HasIndex(e => e.FGlno, "I_CODEGLNOF_GLNo");

            entity.HasIndex(e => e.FGltype, "I_CODEGLNOF_GLType");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_645629393")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FGldescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLDescription");
            entity.Property(e => e.FGlgroup)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLGroup");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FGlsubGroup)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLSubGroup");
            entity.Property(e => e.FGltype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLType");
            entity.Property(e => e.FInactive)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Inactive");
            entity.Property(e => e.FLocaltax)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LOCALTAX");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodegroup>(entity =>
        {
            entity.HasKey(e => e.FGroupId).HasName("PK__T_CODEGR__0B8B1D0632E15CB6");

            entity.ToTable("T_CODEGROUP", tb =>
                {
                    tb.HasTrigger("MSmerge_del_AAE231A5ED0947919B118BC97510087B");
                    tb.HasTrigger("MSmerge_ins_AAE231A5ED0947919B118BC97510087B");
                    tb.HasTrigger("MSmerge_upd_AAE231A5ED0947919B118BC97510087B");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_821630020")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FGroupId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GroupID");
            entity.Property(e => e.FGroupName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GroupName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodelic>(entity =>
        {
            entity.HasKey(e => e.FCode).HasName("PK__T_CODELI__25500CA1389A360C");

            entity.ToTable("T_CODELIC", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C407800B5C704590A00F7B151542823F");
                    tb.HasTrigger("MSmerge_ins_C407800B5C704590A00F7B151542823F");
                    tb.HasTrigger("MSmerge_upd_C407800B5C704590A00F7B151542823F");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_917630362")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FDescription)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodemovetype>(entity =>
        {
            entity.HasKey(e => e.FMoveType).HasName("PK__T_CODEMO__A7EAEC7F3E530F62");

            entity.ToTable("T_CODEMOVETYPE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_74C7588FF2694CC59106E3FC440B037A");
                    tb.HasTrigger("MSmerge_ins_74C7588FF2694CC59106E3FC440B037A");
                    tb.HasTrigger("MSmerge_upd_74C7588FF2694CC59106E3FC440B037A");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1013630704")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FMoveType)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MoveType");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeoceanport>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEOC__2C6EC7C34317C47F");

            entity.ToTable("T_CODEOCEANPORT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_A5C6A519B8B44BE188859E461A417C0B");
                    tb.HasTrigger("MSmerge_ins_A5C6A519B8B44BE188859E461A417C0B");
                    tb.HasTrigger("MSmerge_upd_A5C6A519B8B44BE188859E461A417C0B");
                });

            entity.HasIndex(e => e.FCode, "I_CODEOCEANPORTF_Code");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1093630989")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCfs).HasColumnName("F_CFS");
            entity.Property(e => e.FCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FCy).HasColumnName("F_CY");
            entity.Property(e => e.FPortName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PortName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeoceanunport>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEOC__2C6EC7C34AB8E647");

            entity.ToTable("T_CODEOCEANUNPORT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_77C9ED7C4208466396332BF005DEC982");
                    tb.HasTrigger("MSmerge_ins_77C9ED7C4208466396332BF005DEC982");
                    tb.HasTrigger("MSmerge_upd_77C9ED7C4208466396332BF005DEC982");
                });

            entity.HasIndex(e => e.FUncode, "I_CODEOCEANUNPORTF_UNCode");

            entity.HasIndex(e => e.FUscode, "I_CODEOCEANUNPORTF_USCode");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1221631445")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FUncode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UNCode");
            entity.Property(e => e.FUncountry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UNCOUNTRY");
            entity.Property(e => e.FUnportName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UNPortName");
            entity.Property(e => e.FUscode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_USCODE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeothertype>(entity =>
        {
            entity.HasKey(e => e.FType).HasName("PK__T_CODEOT__FAD17848525A080F");

            entity.ToTable("T_CODEOTHERTYPE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_45BF806F9AA6485183A43954919C8291");
                    tb.HasTrigger("MSmerge_ins_45BF806F9AA6485183A43954919C8291");
                    tb.HasTrigger("MSmerge_upd_45BF806F9AA6485183A43954919C8291");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1349631901")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Type");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FOtherNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherNo");
            entity.Property(e => e.FOtherPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherPrefix");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodepkg>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODEPK__2C6EC7C3131476F9");

            entity.ToTable("T_CODEPKG", tb =>
                {
                    tb.HasTrigger("MSmerge_del_2233DE6C4BFF4BDA8D49CD6B5F5B07EC");
                    tb.HasTrigger("MSmerge_ins_2233DE6C4BFF4BDA8D49CD6B5F5B07EC");
                    tb.HasTrigger("MSmerge_upd_2233DE6C4BFF4BDA8D49CD6B5F5B07EC");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_288108167")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FDesc)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Desc");
            entity.Property(e => e.FEdifact)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Edifact");
            entity.Property(e => e.FX12)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_X12");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodescac>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CODESC__2C6EC7C359FB29D7");

            entity.ToTable("T_CODESCAC", tb =>
                {
                    tb.HasTrigger("MSmerge_del_A5BA70D83B144E088157A698117AD8B1");
                    tb.HasTrigger("MSmerge_ins_A5BA70D83B144E088157A698117AD8B1");
                    tb.HasTrigger("MSmerge_upd_A5BA70D83B144E088157A698117AD8B1");
                });

            entity.HasIndex(e => e.FCode, "I_CODESCACF_Code");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1477632357")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCarrierName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierName");
            entity.Property(e => e.FCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FCompanyId).HasColumnName("F_CompanyID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodeschdb>(entity =>
        {
            entity.HasKey(e => e.FCode).HasName("PK__T_CODESC__25500CA160A82766");

            entity.ToTable("T_CODESCHDB", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1D5E9F0EFA4A4A83A121EB3A032A7235");
                    tb.HasTrigger("MSmerge_ins_1D5E9F0EFA4A4A83A121EB3A032A7235");
                    tb.HasTrigger("MSmerge_upd_1D5E9F0EFA4A4A83A121EB3A032A7235");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1589632756")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCode)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FLdescription)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LDescription");
            entity.Property(e => e.FSdescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SDescription");
            entity.Property(e => e.FUnit1)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Unit1");
            entity.Property(e => e.FUnit2)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Unit2");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodesman>(entity =>
        {
            entity.HasKey(e => e.FSmanId).HasName("PK__T_CODESM__059D97B8693D6D67");

            entity.ToTable("T_CODESMAN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_51BFB5FBD96D4682B61B3BC3A362B27B");
                    tb.HasTrigger("MSmerge_ins_51BFB5FBD96D4682B61B3BC3A362B27B");
                    tb.HasTrigger("MSmerge_upd_51BFB5FBD96D4682B61B3BC3A362B27B");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1733633269")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManID");
            entity.Property(e => e.FSmanGroup)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManGroup");
            entity.Property(e => e.FSmanName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodestate>(entity =>
        {
            entity.HasKey(e => new { e.FCode, e.FCountry }).HasName("PK__T_CODEST__6438FE9F6FEA6AF6");

            entity.ToTable("T_CODESTATE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1C853084260F44BBAB8792846BC9A907");
                    tb.HasTrigger("MSmerge_ins_1C853084260F44BBAB8792846BC9A907");
                    tb.HasTrigger("MSmerge_upd_1C853084260F44BBAB8792846BC9A907");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1845633668")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FCountry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Country");
            entity.Property(e => e.FStateName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_StateName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCodevessel>(entity =>
        {
            entity.HasKey(e => e.FVesselName).HasName("PK__T_CODEVE__E5BB05EE76976885");

            entity.ToTable("T_CODEVESSEL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_2852B0E9D5AA45E296388D5B2AA3B6A0");
                    tb.HasTrigger("MSmerge_ins_2852B0E9D5AA45E296388D5B2AA3B6A0");
                    tb.HasTrigger("MSmerge_upd_2852B0E9D5AA45E296388D5B2AA3B6A0");
                });

            entity.HasIndex(e => e.FLloyds, "I_CODEVESSELF_LLOYDS");

            entity.HasIndex(e => e.FVgroup, "I_CODEVESSELF_VGROUP");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1957634067")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FVesselName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VesselName");
            entity.Property(e => e.FCountry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Country");
            entity.Property(e => e.FLloyds)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LLOYDS");
            entity.Property(e => e.FVesselFlag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VesselFlag");
            entity.Property(e => e.FVgroup)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VGroup");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCompany>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_COMPAN__2C6EC7C3713394EA");

            entity.ToTable("T_COMPANY", tb =>
                {
                    tb.HasTrigger("MSmerge_del_8ECCD1403B5044B1960A8E7579D57B9D");
                    tb.HasTrigger("MSmerge_ins_8ECCD1403B5044B1960A8E7579D57B9D");
                    tb.HasTrigger("MSmerge_upd_8ECCD1403B5044B1960A8E7579D57B9D");
                });

            entity.HasIndex(e => e.FPimsid, "I_COMPANYF_PIMSID");

            entity.HasIndex(e => e.FSname, "I_COMPANYF_SName");

            entity.HasIndex(e => e.FU1date, "I_COMPANYF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1867205752")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAccountNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AccountNo");
            entity.Property(e => e.FAddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Addr");
            entity.Property(e => e.FAihchg).HasColumnName("F_AIHChg");
            entity.Property(e => e.FAirefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIRefNo");
            entity.Property(e => e.FAirefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AIRefPrefix");
            entity.Property(e => e.FAllowemail)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ALLOWEMAIL");
            entity.Property(e => e.FAohawbNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOHawbNo");
            entity.Property(e => e.FAohawbPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AOHawbPreFix");
            entity.Property(e => e.FAorefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AORefNo");
            entity.Property(e => e.FAorefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AORefPrefix");
            entity.Property(e => e.FBondActivity)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BondActivity");
            entity.Property(e => e.FBondNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BondNo");
            entity.Property(e => e.FBondType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BondType");
            entity.Property(e => e.FCity)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_City");
            entity.Property(e => e.FCountry)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Country");
            entity.Property(e => e.FCreditHold)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CreditHold");
            entity.Property(e => e.FCreditLimit).HasColumnName("F_CreditLimit");
            entity.Property(e => e.FDeladdr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELAddr");
            entity.Property(e => e.FDelcity)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELCity");
            entity.Property(e => e.FDelcountry)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELCountry");
            entity.Property(e => e.FDelfname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELFName");
            entity.Property(e => e.FDelstate)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELState");
            entity.Property(e => e.FDelzipCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELZipCode");
            entity.Property(e => e.FFfbmsid).HasColumnName("F_FFBMSID");
            entity.Property(e => e.FFname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FName");
            entity.Property(e => e.FIatano)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IATANo");
            entity.Property(e => e.FInActive)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InActive");
            entity.Property(e => e.FIrsno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IRSNo");
            entity.Property(e => e.FIrstype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IRSType");
            entity.Property(e => e.FLocalAddr)
                .HasMaxLength(200)
                .HasDefaultValue("")
                .HasColumnName("F_LocalAddr");
            entity.Property(e => e.FLocalName)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("F_LocalName");
            entity.Property(e => e.FOihchg).HasColumnName("F_OIHChg");
            entity.Property(e => e.FOirefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIRefNo");
            entity.Property(e => e.FOirefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OIRefPrefix");
            entity.Property(e => e.FOohblno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBLNo");
            entity.Property(e => e.FOohblpreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OOHBLPreFix");
            entity.Property(e => e.FOorefNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OORefNo");
            entity.Property(e => e.FOorefPrefix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OORefPrefix");
            entity.Property(e => e.FOtherFlag1)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag1");
            entity.Property(e => e.FOtherFlag2)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag2");
            entity.Property(e => e.FOtherFlag3)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag3");
            entity.Property(e => e.FOtherFlag4)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag4");
            entity.Property(e => e.FOtherFlag5)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherFlag5");
            entity.Property(e => e.FPassportCntry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PassportCntry");
            entity.Property(e => e.FPassportDob)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PassportDOB");
            entity.Property(e => e.FPimscntry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PIMSCNTRY");
            entity.Property(e => e.FPimsid).HasColumnName("F_PIMSID");
            entity.Property(e => e.FPimsrparty).HasColumnName("F_PIMSRPARTY");
            entity.Property(e => e.FPimstype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PIMSTYPE");
            entity.Property(e => e.FPoa)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_POA");
            entity.Property(e => e.FPoaexpire)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_POAExpire");
            entity.Property(e => e.FPoamemo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_POAMemo");
            entity.Property(e => e.FSaddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Saddr");
            entity.Property(e => e.FSchdbNo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SchdbNo");
            entity.Property(e => e.FScity)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Scity");
            entity.Property(e => e.FScountry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SCountry");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManID");
            entity.Property(e => e.FSname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SName");
            entity.Property(e => e.FSstate)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Sstate");
            entity.Property(e => e.FState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_State");
            entity.Property(e => e.FSzipCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SzipCode");
            entity.Property(e => e.FTerms).HasColumnName("F_Terms");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FWhrcptNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WHRcptNo");
            entity.Property(e => e.FWhrcptPreFix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WHRcptPreFix");
            entity.Property(e => e.FZipCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ZipCode");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCompanybroker>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_COMPAN__2C6EC7C32A6C1246");

            entity.ToTable("T_COMPANYBROKER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_589195B1DA504601965BD704CCB33E48");
                    tb.HasTrigger("MSmerge_ins_589195B1DA504601965BD704CCB33E48");
                    tb.HasTrigger("MSmerge_upd_589195B1DA504601965BD704CCB33E48");
                });

            entity.HasIndex(e => e.FBrokerId, "I_COMPANYBROKERF_BrokerID");

            entity.HasIndex(e => e.FCompanyId, "I_COMPANYBROKERF_CompanyID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_679725524")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBrokerAddress)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BrokerAddress");
            entity.Property(e => e.FBrokerId).HasColumnName("F_BrokerID");
            entity.Property(e => e.FBrokerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BrokerName");
            entity.Property(e => e.FCompanyId).HasColumnName("F_CompanyID");
            entity.Property(e => e.FContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Contact");
            entity.Property(e => e.FDestination)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Destination");
            entity.Property(e => e.FEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EMail");
            entity.Property(e => e.FFax)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Fax");
            entity.Property(e => e.FPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Phone");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCompanycontact>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_COMPAN__2C6EC7C336D1E92B");

            entity.ToTable("T_COMPANYCONTACT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_B61523FD299D42E4B25ED237324450A0");
                    tb.HasTrigger("MSmerge_ins_B61523FD299D42E4B25ED237324450A0");
                    tb.HasTrigger("MSmerge_upd_B61523FD299D42E4B25ED237324450A0");
                });

            entity.HasIndex(e => e.FCompanyId, "I_COMPANYCONTACTF_CompanyID");

            entity.HasIndex(e => e.FContact, "I_COMPANYCONTACTF_Contact");

            entity.HasIndex(e => e.FEmail, "I_COMPANYCONTACTF_EMail");

            entity.HasIndex(e => e.FFax, "I_COMPANYCONTACTF_Fax");

            entity.HasIndex(e => e.FPhone, "I_COMPANYCONTACTF_Phone");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_887726265")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCompanyId).HasColumnName("F_CompanyID");
            entity.Property(e => e.FContact)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasColumnName("F_Contact");
            entity.Property(e => e.FDept)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Dept");
            entity.Property(e => e.FEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EMail");
            entity.Property(e => e.FEvent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EVENT");
            entity.Property(e => e.FFax)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Fax");
            entity.Property(e => e.FPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Phone");
            entity.Property(e => e.FPrimary)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Primary");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCompanygroup>(entity =>
        {
            entity.HasKey(e => new { e.FCompanyId, e.FGroupId }).HasName("PK__T_COMPAN__6187BF6624B338F0");

            entity.ToTable("T_COMPANYGROUP", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C4D217B45A5D4F8EB4F5C94E34CC973F");
                    tb.HasTrigger("MSmerge_ins_C4D217B45A5D4F8EB4F5C94E34CC973F");
                    tb.HasTrigger("MSmerge_upd_C4D217B45A5D4F8EB4F5C94E34CC973F");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_583725182")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCompanyId).HasColumnName("F_CompanyID");
            entity.Property(e => e.FGroupId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GroupID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCorrdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CORRDE__2C6EC7C36E971F61");

            entity.ToTable("T_CORRDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_91F358D36DA14DB497F921390DA56D22");
                    tb.HasTrigger("MSmerge_ins_91F358D36DA14DB497F921390DA56D22");
                    tb.HasTrigger("MSmerge_upd_91F358D36DA14DB497F921390DA56D22");
                });

            entity.HasIndex(e => e.FCorrhdid, "I_CORRDETAILF_CORRHDID");

            entity.HasIndex(e => e.FId, "I_CORRDETAILF_ID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1823397615")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAfter)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_After");
            entity.Property(e => e.FBefore)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Before");
            entity.Property(e => e.FCorrhdid).HasColumnName("F_CORRHDID");
            entity.Property(e => e.FItem)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEM");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCorrhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CORRHD__2C6EC7C3641990EE");

            entity.ToTable("T_CORRHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_56F5A9EA7F4040828FC0D7B9863BB459");
                    tb.HasTrigger("MSmerge_ins_56F5A9EA7F4040828FC0D7B9863BB459");
                    tb.HasTrigger("MSmerge_upd_56F5A9EA7F4040828FC0D7B9863BB459");
                });

            entity.HasIndex(e => e.FId, "I_CORRHDF_ID");

            entity.HasIndex(e => e.FTbid, "I_CORRHDF_TBID");

            entity.HasIndex(e => e.FTbname, "I_CORRHDF_TBNAME");

            entity.HasIndex(e => e.FMemoType, "I_CORRHDF_memoType");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1647396988")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FMemoType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_memoType");
            entity.Property(e => e.FRemark)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FTitle)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TITLE");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCrdbdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CRDBDE__2C6EC7C31FF970CB");

            entity.ToTable("T_CRDBDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_DDA39147E91B4CF8A4777596488D7728");
                    tb.HasTrigger("MSmerge_ins_DDA39147E91B4CF8A4777596488D7728");
                    tb.HasTrigger("MSmerge_upd_DDA39147E91B4CF8A4777596488D7728");
                });

            entity.HasIndex(e => e.FCrdbcode, "I_CRDBDETAILF_CRDBCODE");

            entity.HasIndex(e => e.FCrDbHdid, "I_CRDBDETAILF_CrDbHDID");

            entity.HasIndex(e => e.FStbid, "I_CRDBDETAILF_STBID");

            entity.HasIndex(e => e.FStbname, "I_CRDBDETAILF_STBname");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_504440921")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCost).HasColumnName("F_Cost");
            entity.Property(e => e.FCrDbHdid).HasColumnName("F_CrDbHDID");
            entity.Property(e => e.FCrdbcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CRDBCODE");
            entity.Property(e => e.FCredit).HasColumnName("F_Credit");
            entity.Property(e => e.FDebit).HasColumnName("F_Debit");
            entity.Property(e => e.FDescription)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FPshare)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PShare");
            entity.Property(e => e.FPshareField)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PShareField");
            entity.Property(e => e.FRevenue).HasColumnName("F_Revenue");
            entity.Property(e => e.FStbid).HasColumnName("F_STBID");
            entity.Property(e => e.FStbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STBName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TCrdbhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_CRDBHD__2C6EC7C30AFE53E5");

            entity.ToTable("T_CRDBHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_CA6B1F93AF174B22B2296A691927CC17");
                    tb.HasTrigger("MSmerge_ins_CA6B1F93AF174B22B2296A691927CC17");
                    tb.HasTrigger("MSmerge_upd_CA6B1F93AF174B22B2296A691927CC17");
                });

            entity.HasIndex(e => e.FAgent, "I_CRDBHDF_Agent");

            entity.HasIndex(e => e.FCrDbNo, "I_CRDBHDF_CrDbNo");

            entity.HasIndex(e => e.FPostDate, "I_CRDBHDF_PostDate");

            entity.HasIndex(e => e.FTbid, "I_CRDBHDF_TBID");

            entity.HasIndex(e => e.FTbname, "I_CRDBHDF_TBName");

            entity.HasIndex(e => e.FU1date, "I_CRDBHDF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_152439667")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FBranchcrdbid).HasColumnName("F_BRANCHCRDBID");
            entity.Property(e => e.FBranchdb)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCHDB");
            entity.Property(e => e.FCheckNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CheckNo");
            entity.Property(e => e.FCrDbNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CrDbNo");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDueDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DueDate");
            entity.Property(e => e.FInvoiceDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_InvoiceDate");
            entity.Property(e => e.FMultiNameId).HasColumnName("F_MultiNameID");
            entity.Property(e => e.FNotShow)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NotShow");
            entity.Property(e => e.FPaidAmt).HasColumnName("F_PaidAmt");
            entity.Property(e => e.FPaidDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PaidDate");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FProfitShare).HasColumnName("F_ProfitShare");
            entity.Property(e => e.FSettled)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Settled");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FTerms).HasColumnName("F_Terms");
            entity.Property(e => e.FTotal).HasColumnName("F_Total");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FYourRef)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_YourRef");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDepodetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DEPODE__2C6EC7C35EEAC77D");

            entity.ToTable("T_DEPODETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_350DF911ACF6414EB15CB606CD9C3444");
                    tb.HasTrigger("MSmerge_ins_350DF911ACF6414EB15CB606CD9C3444");
                    tb.HasTrigger("MSmerge_upd_350DF911ACF6414EB15CB606CD9C3444");
                });

            entity.HasIndex(e => e.FDepohdid, "I_DEPODETAILF_DEPOHDID");

            entity.HasIndex(e => e.FTbid, "I_DEPODETAILF_TBID");

            entity.HasIndex(e => e.FTbname, "I_DEPODETAILF_TBName");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1560444683")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Branch");
            entity.Property(e => e.FDepohdid).HasColumnName("F_DEPOHDID");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLno");
            entity.Property(e => e.FOthInvNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OthInvNo");
            entity.Property(e => e.FSeq).HasColumnName("F_Seq");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDepohd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DEPOHD__2C6EC7C34DC03B7B");

            entity.ToTable("T_DEPOHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_6871852A9E4844D58D41A5ADEB35BAF6");
                    tb.HasTrigger("MSmerge_ins_6871852A9E4844D58D41A5ADEB35BAF6");
                    tb.HasTrigger("MSmerge_upd_6871852A9E4844D58D41A5ADEB35BAF6");
                });

            entity.HasIndex(e => e.FBillTo, "I_DEPOHDF_BillTo");

            entity.HasIndex(e => e.FPostDate, "I_DEPOHDF_PostDate");

            entity.HasIndex(e => e.FU1date, "I_DEPOHDF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1272443657")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBillTo).HasColumnName("F_BillTo");
            entity.Property(e => e.FBlock)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Block");
            entity.Property(e => e.FCheckNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CheckNo");
            entity.Property(e => e.FChkPrint)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChkPrint");
            entity.Property(e => e.FChkPrtDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ChkPrtDate");
            entity.Property(e => e.FChkPrtId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChkPrtID");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDepositBank).HasColumnName("F_DepositBank");
            entity.Property(e => e.FDepositDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DepositDate");
            entity.Property(e => e.FPaidTo).HasColumnName("F_PaidTo");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FReceivedFrom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ReceivedFrom");
            entity.Property(e => e.FRemark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVoid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Void");
            entity.Property(e => e.FVoidDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_VoidDate");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDocattach>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DOCATT__2C6EC7C3709F6364");

            entity.ToTable("T_DOCATTACH", tb =>
                {
                    tb.HasTrigger("MSmerge_del_0E35CA46F13F426BA25B1F115BA0FF2A");
                    tb.HasTrigger("MSmerge_ins_0E35CA46F13F426BA25B1F115BA0FF2A");
                    tb.HasTrigger("MSmerge_upd_0E35CA46F13F426BA25B1F115BA0FF2A");
                });

            entity.HasIndex(e => e.FDocDtid, "I_DOCATTACHF_DocDTID");

            entity.HasIndex(e => e.FLogFileId, "I_DOCATTACHF_LogFileID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1857493746")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAttachType).HasColumnName("F_AttachType");
            entity.Property(e => e.FDocDtid).HasColumnName("F_DocDTID");
            entity.Property(e => e.FLogFileId).HasColumnName("F_LogFileID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDoccomment>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DOCCom__2C6EC7C3774C60F3");

            entity.ToTable("T_DOCComments", tb =>
                {
                    tb.HasTrigger("MSmerge_del_968F565F8845490CA705AF7997662EB3");
                    tb.HasTrigger("MSmerge_ins_968F565F8845490CA705AF7997662EB3");
                    tb.HasTrigger("MSmerge_upd_968F565F8845490CA705AF7997662EB3");
                });

            entity.HasIndex(e => e.FDocLinkId, "I_DOCCommentsF_DocLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1969494145")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCmemo)
                .HasMaxLength(3800)
                .HasDefaultValue("")
                .HasColumnName("F_CMemo");
            entity.Property(e => e.FCsubject)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("F_CSubject");
            entity.Property(e => e.FCtype).HasColumnName("F_CType");
            entity.Property(e => e.FDocLinkId).HasColumnName("F_DocLinkID");
            entity.Property(e => e.FDocLinkType).HasColumnName("F_DocLinkType");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDocdt>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DOCDT__2C6EC7C35F74D762");

            entity.ToTable("T_DOCDT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7170E244C5A141568F3BD239A3E9D013");
                    tb.HasTrigger("MSmerge_ins_7170E244C5A141568F3BD239A3E9D013");
                    tb.HasTrigger("MSmerge_upd_7170E244C5A141568F3BD239A3E9D013");
                });

            entity.HasIndex(e => e.FDocHdid, "I_DOCDTF_DocHDID");

            entity.HasIndex(e => e.FSubject, "I_DOCDTF_Subject");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1569492720")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FDocHdid).HasColumnName("F_DocHDID");
            entity.Property(e => e.FEditingBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EditingBy");
            entity.Property(e => e.FEditingDateTime)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_EditingDateTime");
            entity.Property(e => e.FLastSent).HasColumnName("F_LastSent");
            entity.Property(e => e.FSubject)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("F_Subject");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDochd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DOCHD__2C6EC7C3521ADC44");

            entity.ToTable("T_DOCHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_BD0CDCD3603E4273B71F142C04A65016");
                    tb.HasTrigger("MSmerge_ins_BD0CDCD3603E4273B71F142C04A65016");
                    tb.HasTrigger("MSmerge_upd_BD0CDCD3603E4273B71F142C04A65016");
                });

            entity.HasIndex(e => e.FDefaultToId, "I_DOCHDF_DefaultToID");

            entity.HasIndex(e => e.FSubject, "I_DOCHDF_Subject");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1345491922")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAssignedUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AssignedUserID");
            entity.Property(e => e.FConfirmedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ConfirmedBy");
            entity.Property(e => e.FConfirmedDateTime)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ConfirmedDateTime");
            entity.Property(e => e.FDefaultToId).HasColumnName("F_DefaultToID");
            entity.Property(e => e.FDocLevel).HasColumnName("F_DocLevel");
            entity.Property(e => e.FSentBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SentBy");
            entity.Property(e => e.FSentDateTime)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_SentDateTime");
            entity.Property(e => e.FSentType).HasColumnName("F_SentType");
            entity.Property(e => e.FStatus).HasColumnName("F_Status");
            entity.Property(e => e.FSubject)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("F_Subject");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDocmemo>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DOCMEM__2C6EC7C368FE419C");

            entity.ToTable("T_DOCMEMO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_342BF24E475C4EDABAFBC73BD2C96E46");
                    tb.HasTrigger("MSmerge_ins_342BF24E475C4EDABAFBC73BD2C96E46");
                    tb.HasTrigger("MSmerge_upd_342BF24E475C4EDABAFBC73BD2C96E46");
                });

            entity.HasIndex(e => e.FDocDtid, "I_DOCMEMOF_DocDTID");

            entity.HasIndex(e => e.FSeqNo, "I_DOCMEMOF_SeqNo");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1729493290")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FDocDtid).HasColumnName("F_DocDTID");
            entity.Property(e => e.FMemo)
                .HasMaxLength(3800)
                .HasDefaultValue("")
                .HasColumnName("F_Memo");
            entity.Property(e => e.FMemoType).HasColumnName("F_MemoType");
            entity.Property(e => e.FSeqNo).HasColumnName("F_SeqNo");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDocto>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DOCTO__2C6EC7C301C9EF66");

            entity.ToTable("T_DOCTO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_AC2A7B053C194A7794F0DF4C82F30CC4");
                    tb.HasTrigger("MSmerge_ins_AC2A7B053C194A7794F0DF4C82F30CC4");
                    tb.HasTrigger("MSmerge_upd_AC2A7B053C194A7794F0DF4C82F30CC4");
                });

            entity.HasIndex(e => e.FContactCompanyId, "I_DOCTOF_ContactCompanyID");

            entity.HasIndex(e => e.FContactId, "I_DOCTOF_ContactID");

            entity.HasIndex(e => e.FDocHdid, "I_DOCTOF_DocHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2145494772")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FContactCompanyAddress)
                .HasMaxLength(150)
                .HasDefaultValue("")
                .HasColumnName("F_ContactCompanyAddress");
            entity.Property(e => e.FContactCompanyId).HasColumnName("F_ContactCompanyID");
            entity.Property(e => e.FContactCompanyName)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasColumnName("F_ContactCompanyName");
            entity.Property(e => e.FContactId).HasColumnName("F_ContactID");
            entity.Property(e => e.FContactName)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasColumnName("F_ContactName");
            entity.Property(e => e.FDocHdid).HasColumnName("F_DocHDID");
            entity.Property(e => e.FEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Email");
            entity.Property(e => e.FFaxNumber)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FaxNumber");
            entity.Property(e => e.FOtherNumber1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherNumber1");
            entity.Property(e => e.FOtherNumber2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherNumber2");
            entity.Property(e => e.FOtherNumber3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherNumber3");
            entity.Property(e => e.FSendType).HasColumnName("F_SendType");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TDomain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_DOMAIN__2C6EC7C351C5D689");

            entity.ToTable("T_DOMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_91F369D3244A4475B7C67FB3BB66EA7C");
                    tb.HasTrigger("MSmerge_ins_91F369D3244A4475B7C67FB3BB66EA7C");
                    tb.HasTrigger("MSmerge_upd_91F369D3244A4475B7C67FB3BB66EA7C");
                });

            entity.HasIndex(e => e.FDeliverydate, "I_DOMAINF_DELIVERYDATE");

            entity.HasIndex(e => e.FDeliveryto, "I_DOMAINF_DELIVERYTO");

            entity.HasIndex(e => e.FId, "I_DOMAINF_ID");

            entity.HasIndex(e => e.FTbid, "I_DOMAINF_TBID");

            entity.HasIndex(e => e.FTbname, "I_DOMAINF_TBNAME");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1339919895")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CARRIER");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCfslocation)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CFSLocation");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_COMMODITY");
            entity.Property(e => e.FCustomer).HasColumnName("F_CUSTOMER");
            entity.Property(e => e.FDeliveryaddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELIVERYADDR");
            entity.Property(e => e.FDeliverydate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DELIVERYDATE");
            entity.Property(e => e.FDeliveryto)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELIVERYTO");
            entity.Property(e => e.FDischargeport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DISCHARGEPORT");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HBLNo");
            entity.Property(e => e.FItno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITNo");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LOADINGPORT");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MBLNo");
            entity.Property(e => e.FPkgs).HasColumnName("F_PKGS");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Punit");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REFNO");
            entity.Property(e => e.FRemark)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FTruckingco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TRUCKINGCO");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVessel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VESSEL");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TEdiacdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_EDIACD__2C6EC7C30F8DFED8");

            entity.ToTable("T_EDIACDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_5F16BD5B60FD4F41AA04A9BA4C6629D8");
                    tb.HasTrigger("MSmerge_ins_5F16BD5B60FD4F41AA04A9BA4C6629D8");
                    tb.HasTrigger("MSmerge_upd_5F16BD5B60FD4F41AA04A9BA4C6629D8");
                });

            entity.HasIndex(e => e.FEdihdid, "I_EDIACDETAILF_EDIHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_228963942")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAcctNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AcctNo");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FEdihdid).HasColumnName("F_EDIHDID");
            entity.Property(e => e.FSeqno).HasColumnName("F_SEQNo");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TEdiachd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_EDIACH__2C6EC7C37F57970F");

            entity.ToTable("T_EDIACHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_8429449F344F4917B6F60C18EEC6C071");
                    tb.HasTrigger("MSmerge_ins_8429449F344F4917B6F60C18EEC6C071");
                    tb.HasTrigger("MSmerge_upd_8429449F344F4917B6F60C18EEC6C071");
                });

            entity.HasIndex(e => e.FEdiDate, "I_EDIACHDF_EdiDate");

            entity.HasIndex(e => e.FInvoId, "I_EDIACHDF_InvoID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2104446621")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FCompanyBranch)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CompanyBranch");
            entity.Property(e => e.FCompanyNo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CompanyNo");
            entity.Property(e => e.FCustId).HasColumnName("F_CustID");
            entity.Property(e => e.FCustNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CustNo");
            entity.Property(e => e.FDueDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DueDate");
            entity.Property(e => e.FEdiDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_EdiDate");
            entity.Property(e => e.FEdiId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EdiID");
            entity.Property(e => e.FInvoDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_InvoDate");
            entity.Property(e => e.FInvoId).HasColumnName("F_InvoID");
            entity.Property(e => e.FInvoNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoNo");
            entity.Property(e => e.FInvoPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_InvoPostDate");
            entity.Property(e => e.FInvoType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoType");
            entity.Property(e => e.FLotNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LotNo");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FPostId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PostID");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FTerms)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Terms");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TGencontainer>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_GENCON__2C6EC7C319817D66");

            entity.ToTable("T_GENCONTAINER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7781B8D9B5EF4FCBB1F1E8546782DFD5");
                    tb.HasTrigger("MSmerge_ins_7781B8D9B5EF4FCBB1F1E8546782DFD5");
                    tb.HasTrigger("MSmerge_upd_7781B8D9B5EF4FCBB1F1E8546782DFD5");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_395916532")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FConType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ConType");
            entity.Property(e => e.FContainerNo)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContainerNo");
            entity.Property(e => e.FGenmainid).HasColumnName("F_GENMAINID");
            entity.Property(e => e.FPkgs).HasColumnName("F_PKGS");
            entity.Property(e => e.FSealNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SealNo");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TGenmain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_GENMAI__2C6EC7C37BF11A7F");

            entity.ToTable("T_GENMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_E94E5BEB10584BD2AD6E69C850BD8009");
                    tb.HasTrigger("MSmerge_ins_E94E5BEB10584BD2AD6E69C850BD8009");
                    tb.HasTrigger("MSmerge_upd_E94E5BEB10584BD2AD6E69C850BD8009");
                });

            entity.HasIndex(e => e.FCustRefNo, "I_GENMAINF_CustRefno");

            entity.HasIndex(e => e.FCustomer, "I_GENMAINF_Customer");

            entity.HasIndex(e => e.FHblno, "I_GENMAINF_Hblno");

            entity.HasIndex(e => e.FMblno, "I_GENMAINF_MBLno");

            entity.HasIndex(e => e.FPostDate, "I_GENMAINF_PostDate");

            entity.HasIndex(e => e.FRefNo, "I_GENMAINF_Refno");

            entity.HasIndex(e => e.FType, "I_GENMAINF_Type");

            entity.HasIndex(e => e.FU1date, "I_GENMAINF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2047398413")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FCustRefNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CustRefNo");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FDcode).HasColumnName("F_DCode");
            entity.Property(e => e.FDisCharge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DisCharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FFcode).HasColumnName("F_FCode");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_FETA");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FFinalDest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FinalDest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Hblno");
            entity.Property(e => e.FImemo)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IMemo");
            entity.Property(e => e.FKgs).HasColumnName("F_Kgs");
            entity.Property(e => e.FLbs).HasColumnName("F_Lbs");
            entity.Property(e => e.FLcode).HasColumnName("F_LCode");
            entity.Property(e => e.FLoadingPort)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadingPort");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mblno");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PMemo");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Punit");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SmanID");
            entity.Property(e => e.FType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Vessel");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TGlSubcodej>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_GL_SUB__2C6EC7C3326D26C1");

            entity.ToTable("T_GL_SUBCODEJ", tb =>
                {
                    tb.HasTrigger("MSmerge_del_EDD001D30C47439B9FF222561751967A");
                    tb.HasTrigger("MSmerge_ins_EDD001D30C47439B9FF222561751967A");
                    tb.HasTrigger("MSmerge_upd_EDD001D30C47439B9FF222561751967A");
                });

            entity.HasIndex(e => e.FCode, "I_GL_SUBCODEJF_Code").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_814014031")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FDesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Desc");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TIftman>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_IFTMAN__2C6EC7C319C17488");

            entity.ToTable("T_IFTMAN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_6309E133A02E43898009190FE84B2D3B");
                    tb.HasTrigger("MSmerge_ins_6309E133A02E43898009190FE84B2D3B");
                    tb.HasTrigger("MSmerge_upd_6309E133A02E43898009190FE84B2D3B");
                });

            entity.HasIndex(e => e.FTbid, "I_IFTMANF_TBID");

            entity.HasIndex(e => e.FTbname, "I_IFTMANF_TBName");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_400108566")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAction)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Action");
            entity.Property(e => e.FCustomerCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CustomerCode");
            entity.Property(e => e.FIccontrolNo)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ICControlNo");
            entity.Property(e => e.FReceiver)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Receiver");
            entity.Property(e => e.FRequested)
                .HasColumnType("datetime")
                .HasColumnName("F_Requested");
            entity.Property(e => e.FSender)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Sender");
            entity.Property(e => e.FShowCharge)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowCharge");
            entity.Property(e => e.FStatus)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Status");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FU1date)
                .HasColumnType("datetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TInitclient>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_INITCL__2C6EC7C310E14A6D");

            entity.ToTable("T_INITCLIENT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_E36DC8FB791443D8A43EA0F1514A4505");
                    tb.HasTrigger("MSmerge_ins_E36DC8FB791443D8A43EA0F1514A4505");
                    tb.HasTrigger("MSmerge_upd_E36DC8FB791443D8A43EA0F1514A4505");
                });

            entity.HasIndex(e => e.FMacId, "I_INITCLIENTF_MacID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_251199995")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FFaxServer)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FaxServer");
            entity.Property(e => e.FFileServer)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileServer");
            entity.Property(e => e.FMacId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MacID");
            entity.Property(e => e.FPrintAirLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintAirLabel");
            entity.Property(e => e.FPrintAwbH)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintAwbH");
            entity.Property(e => e.FPrintAwbM)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintAwbM");
            entity.Property(e => e.FPrintBankDraft)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintBankDraft");
            entity.Property(e => e.FPrintCheck)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintCheck");
            entity.Property(e => e.FPrintDo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintDO");
            entity.Property(e => e.FPrintExtra1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintExtra1");
            entity.Property(e => e.FPrintExtra2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintExtra2");
            entity.Property(e => e.FPrintExtra3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintExtra3");
            entity.Property(e => e.FPrintExtra4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintExtra4");
            entity.Property(e => e.FPrintExtra5)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintExtra5");
            entity.Property(e => e.FPrintFolderLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFolderLabel");
            entity.Property(e => e.FPrintFontAirLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontAirLabel");
            entity.Property(e => e.FPrintFontAwbH)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontAwbH");
            entity.Property(e => e.FPrintFontAwbM)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontAwbM");
            entity.Property(e => e.FPrintFontBankDraft)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontBankDraft");
            entity.Property(e => e.FPrintFontCheck)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontCheck");
            entity.Property(e => e.FPrintFontDo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontDO");
            entity.Property(e => e.FPrintFontExtra1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontExtra1");
            entity.Property(e => e.FPrintFontExtra2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontExtra2");
            entity.Property(e => e.FPrintFontExtra3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontExtra3");
            entity.Property(e => e.FPrintFontExtra4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontExtra4");
            entity.Property(e => e.FPrintFontExtra5)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontExtra5");
            entity.Property(e => e.FPrintFontFolderLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontFolderLabel");
            entity.Property(e => e.FPrintFontHawaiiBl)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontHawaiiBL");
            entity.Property(e => e.FPrintFontIt)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontIT");
            entity.Property(e => e.FPrintFontLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontLabel");
            entity.Property(e => e.FPrintFontOceanBl)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintFontOceanBL");
            entity.Property(e => e.FPrintHawaiiBl)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintHawaiiBL");
            entity.Property(e => e.FPrintIt)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintIT");
            entity.Property(e => e.FPrintLabel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintLabel");
            entity.Property(e => e.FPrintOceanBl)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrintOceanBL");
            entity.Property(e => e.FServerName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ServerName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TIntuserdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_INTUSE__2C6EC7C348C67C34");

            entity.ToTable("T_INTUSERDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_38A7ED973FDB4775A475C35D5547C265");
                    tb.HasTrigger("MSmerge_ins_38A7ED973FDB4775A475C35D5547C265");
                    tb.HasTrigger("MSmerge_upd_38A7ED973FDB4775A475C35D5547C265");
                });

            entity.HasIndex(e => e.FIuserHdid, "I_INTUSERDETAILF_IUSERHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1188967362")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCompanyId).HasColumnName("F_CompanyID");
            entity.Property(e => e.FIuserHdid).HasColumnName("F_IUserHDID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TIntuserhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_INTUSE__2C6EC7C342197EA5");

            entity.ToTable("T_INTUSERHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_E8C5B08FCF6041B2BAC0F4BEA18BC493");
                    tb.HasTrigger("MSmerge_ins_E8C5B08FCF6041B2BAC0F4BEA18BC493");
                    tb.HasTrigger("MSmerge_upd_E8C5B08FCF6041B2BAC0F4BEA18BC493");
                });

            entity.HasIndex(e => e.FId, "I_INTUSERHDF_ID");

            entity.HasIndex(e => e.FUserName, "I_INTUSERHDF_UserName");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1076966963")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FPassword)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Password");
            entity.Property(e => e.FUserName)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UserName");
            entity.Property(e => e.FUserType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UserType");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TInvendetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_INVEND__2C6EC7C36B1B9438");

            entity.ToTable("T_INVENDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_0BD8E8E31DFA493790BBDC72D26267DF");
                    tb.HasTrigger("MSmerge_ins_0BD8E8E31DFA493790BBDC72D26267DF");
                    tb.HasTrigger("MSmerge_upd_0BD8E8E31DFA493790BBDC72D26267DF");
                });

            entity.HasIndex(e => e.FInvenhdid, "I_INVENDETAILF_INVENHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1764969414")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAweight).HasColumnName("F_AWeight");
            entity.Property(e => e.FBlno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BLNo");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FDimKgs).HasColumnName("F_DimKGS");
            entity.Property(e => e.FHeight).HasColumnName("F_Height");
            entity.Property(e => e.FInvenhdid).HasColumnName("F_INVENHDID");
            entity.Property(e => e.FLength).HasColumnName("F_Length");
            entity.Property(e => e.FMode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mode");
            entity.Property(e => e.FPcs).HasColumnName("F_PCS");
            entity.Property(e => e.FSeq).HasColumnName("F_Seq");
            entity.Property(e => e.FShipped)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Shipped");
            entity.Property(e => e.FShippedDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ShippedDate");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Unit");
            entity.Property(e => e.FWidth).HasColumnName("F_Width");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TInvenhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_INVENH__2C6EC7C34E7F558A");

            entity.ToTable("T_INVENHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1B29CADE48BE4DCFA2EA4AD9E428672D");
                    tb.HasTrigger("MSmerge_ins_1B29CADE48BE4DCFA2EA4AD9E428672D");
                    tb.HasTrigger("MSmerge_upd_1B29CADE48BE4DCFA2EA4AD9E428672D");
                });

            entity.HasIndex(e => e.FRefNo, "I_INVENHDF_RefNo");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1284967704")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FBookNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BookNo");
            entity.Property(e => e.FCheckNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CheckNo");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FConsignee).HasColumnName("F_Consignee");
            entity.Property(e => e.FDcarrier)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DCarrier");
            entity.Property(e => e.FDeliveredBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DeliveredBy");
            entity.Property(e => e.FHazGoods)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HazGoods");
            entity.Property(e => e.FIe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IE");
            entity.Property(e => e.FIpiwrno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IPIWRNo");
            entity.Property(e => e.FLc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LC");
            entity.Property(e => e.FLocation)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Location");
            entity.Property(e => e.FMaker)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Maker");
            entity.Property(e => e.FMarking)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Marking");
            entity.Property(e => e.FPod)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_POD");
            entity.Property(e => e.FPol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_POL");
            entity.Property(e => e.FPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PONo");
            entity.Property(e => e.FProno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PRONO");
            entity.Property(e => e.FReceivedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ReceivedBy");
            entity.Property(e => e.FReceivedDate)
                .HasColumnType("datetime")
                .HasColumnName("F_ReceivedDate");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FRemark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FReturnCargo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ReturnCargo");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FSignDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_SignDate");
            entity.Property(e => e.FTruckBlno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TruckBLNo");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TInvodetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_INVODE__2C6EC7C3424E88CF");

            entity.ToTable("T_INVODETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7D45B6502C85444DACEBE418E749B013");
                    tb.HasTrigger("MSmerge_ins_7D45B6502C85444DACEBE418E749B013");
                    tb.HasTrigger("MSmerge_upd_7D45B6502C85444DACEBE418E749B013");
                });

            entity.HasIndex(e => e.FInvohdid, "I_INVODETAILF_INVOHDID");

            entity.HasIndex(e => e.FStbid, "I_INVODETAILF_Stbid");

            entity.HasIndex(e => e.FStbname, "I_INVODETAILF_Stbname");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1080442973")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FBillingCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BillingCode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FInvohdid).HasColumnName("F_INVOHDID");
            entity.Property(e => e.FQty).HasColumnName("F_Qty");
            entity.Property(e => e.FRate).HasColumnName("F_Rate");
            entity.Property(e => e.FStbid).HasColumnName("F_STBID");
            entity.Property(e => e.FStbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STBName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TInvohd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_INVOHD__2C6EC7C32F3BB45B");

            entity.ToTable("T_INVOHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_3E748AE451D54CDC81870D236316B215");
                    tb.HasTrigger("MSmerge_ins_3E748AE451D54CDC81870D236316B215");
                    tb.HasTrigger("MSmerge_upd_3E748AE451D54CDC81870D236316B215");
                });

            entity.HasIndex(e => e.FBillTo, "I_INVOHDF_BillTo");

            entity.HasIndex(e => e.FInvoiceNo, "I_INVOHDF_InvoiceNo");

            entity.HasIndex(e => e.FPostDate, "I_INVOHDF_PostDate");

            entity.HasIndex(e => e.FTbid, "I_INVOHDF_TBID");

            entity.HasIndex(e => e.FTbname, "I_INVOHDF_TBName");

            entity.HasIndex(e => e.FU1date, "I_INVOHDF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_760441833")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBillTo).HasColumnName("F_BillTo");
            entity.Property(e => e.FCheckNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CheckNo");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDefaultRate).HasColumnName("F_DefaultRate");
            entity.Property(e => e.FDueDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DueDate");
            entity.Property(e => e.FInvoiceAmt).HasColumnName("F_InvoiceAmt");
            entity.Property(e => e.FInvoiceDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_InvoiceDate");
            entity.Property(e => e.FInvoiceNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoiceNo");
            entity.Property(e => e.FMultiNameId).HasColumnName("F_MultiNameID");
            entity.Property(e => e.FPaidAmt).HasColumnName("F_PaidAmt");
            entity.Property(e => e.FPaidDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PaidDate");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FPrimary)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Primary");
            entity.Property(e => e.FShipTo).HasColumnName("F_ShipTo");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FTerms).HasColumnName("F_Terms");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FYourRef)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_YourRef");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TJourdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_JOURDE__2C6EC7C376C2510E");

            entity.ToTable("T_JOURDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_DE66F98BF58D41D081369A33D65015FA");
                    tb.HasTrigger("MSmerge_ins_DE66F98BF58D41D081369A33D65015FA");
                    tb.HasTrigger("MSmerge_upd_DE66F98BF58D41D081369A33D65015FA");
                });

            entity.HasIndex(e => e.FGlno, "I_JOURDETAILF_GLNO");

            entity.HasIndex(e => e.FJourhdid, "I_JOURDETAILF_JOURHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1960446108")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCredit).HasColumnName("F_CREDIT");
            entity.Property(e => e.FDebit).HasColumnName("F_DEBIT");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DESCRIPTION");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLNO");
            entity.Property(e => e.FJourhdid).HasColumnName("F_JOURHDID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TJourhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_JOURHD__2C6EC7C36B509E62");

            entity.ToTable("T_JOURHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C9E70D7735814559BE0CCAD67E8F1B72");
                    tb.HasTrigger("MSmerge_ins_C9E70D7735814559BE0CCAD67E8F1B72");
                    tb.HasTrigger("MSmerge_upd_C9E70D7735814559BE0CCAD67E8F1B72");
                });

            entity.HasIndex(e => e.FPostDate, "I_JOURHDF_PostDate");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1768445424")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDescript)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Descript");
            entity.Property(e => e.FGcredit).HasColumnName("F_Gcredit");
            entity.Property(e => e.FGdebit).HasColumnName("F_Gdebit");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FType).HasColumnName("F_TYPE");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TLogattach>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_LOGATT__7B08F3133766E608");

            entity.ToTable("T_LOGATTACH", tb =>
                {
                    tb.HasTrigger("MSmerge_del_F3353EDAFDD04C81B80FCE0137328623");
                    tb.HasTrigger("MSmerge_ins_F3353EDAFDD04C81B80FCE0137328623");
                    tb.HasTrigger("MSmerge_upd_F3353EDAFDD04C81B80FCE0137328623");
                });

            entity.HasIndex(e => e.FLogFileId, "I_LOGATTACHF_LogFileID").HasFillFactor(80);

            entity.HasIndex(e => e.FLogHdid, "I_LOGATTACHF_LogHDID").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_897490326")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FLogFileId).HasColumnName("F_LogFileID");
            entity.Property(e => e.FLogHdid).HasColumnName("F_LogHDID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TLogdetail>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_LOGDET__7B08F3132918C6B1");

            entity.ToTable("T_LOGDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_A83CA61F3A2E4CDE87041402221B3A1B");
                    tb.HasTrigger("MSmerge_ins_A83CA61F3A2E4CDE87041402221B3A1B");
                    tb.HasTrigger("MSmerge_upd_A83CA61F3A2E4CDE87041402221B3A1B");
                });

            entity.HasIndex(e => e.FLogHdid, "I_LOGDETAILF_LogHDID").HasFillFactor(80);

            entity.HasIndex(e => e.FSdeid, "I_LOGDETAILF_SDEID").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_657489471")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FCoverPage)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CoverPage");
            entity.Property(e => e.FLogHdid).HasColumnName("F_LogHDID");
            entity.Property(e => e.FPostDate)
                .HasColumnType("datetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRecCompanyId).HasColumnName("F_RecCompanyID");
            entity.Property(e => e.FRecCompanyName)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasColumnName("F_RecCompanyName");
            entity.Property(e => e.FRecNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RecNo");
            entity.Property(e => e.FRecipient)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("F_Recipient");
            entity.Property(e => e.FRepeatCount).HasColumnName("F_RepeatCount");
            entity.Property(e => e.FSdeid).HasColumnName("F_SDEID");
            entity.Property(e => e.FState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_State");
            entity.Property(e => e.FStype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SType");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TLogfile>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_LOGFIL__7B08F31311413D20");

            entity.ToTable("T_LOGFILE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_38793B37A5B14D71B398A59A2B3116CE");
                    tb.HasTrigger("MSmerge_ins_38793B37A5B14D71B398A59A2B3116CE");
                    tb.HasTrigger("MSmerge_upd_38793B37A5B14D71B398A59A2B3116CE");
                });

            entity.HasIndex(e => e.FIdex, "I_LOGFILEF_IDEX").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_257488046")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FFileName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileName");
            entity.Property(e => e.FFileSize).HasColumnName("F_FileSize");
            entity.Property(e => e.FFileType).HasColumnName("F_FileType");
            entity.Property(e => e.FOfileName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OFileName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TLogmain>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_LOGMAI__7B08F31319D68321");

            entity.ToTable("T_LOGMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_CAD575D0AEC041DA838D4EC44DC59ECD");
                    tb.HasTrigger("MSmerge_ins_CAD575D0AEC041DA838D4EC44DC59ECD");
                    tb.HasTrigger("MSmerge_upd_CAD575D0AEC041DA838D4EC44DC59ECD");
                });

            entity.HasIndex(e => e.FLogFileId, "I_LOGMAINF_LogFileID").HasFillFactor(80);

            entity.HasIndex(e => e.FPostDate, "I_LOGMAINF_POSTDATE").HasFillFactor(80);

            entity.HasIndex(e => e.FShdid, "I_LOGMAINF_SHDID").HasFillFactor(80);

            entity.HasIndex(e => e.FTbid, "I_LOGMAINF_TBID").HasFillFactor(80);

            entity.HasIndex(e => e.FTbname, "I_LOGMAINF_TBNAME").HasFillFactor(80);

            entity.HasIndex(e => e.FTitle, "I_LOGMAINF_TITLE").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_401488559")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FBody)
                .HasMaxLength(3500)
                .HasDefaultValue("")
                .HasColumnName("F_Body");
            entity.Property(e => e.FLogFileId).HasColumnName("F_LogFileID");
            entity.Property(e => e.FPostDate)
                .HasColumnType("datetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSenderId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SenderID");
            entity.Property(e => e.FSenderInfo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SenderInfo");
            entity.Property(e => e.FShdid).HasColumnName("F_SHDID");
            entity.Property(e => e.FSid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SID");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FTitle)
                .HasMaxLength(120)
                .HasDefaultValue("")
                .HasColumnName("F_Title");
            entity.Property(e => e.FType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Type");
            entity.Property(e => e.FWait)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WAIT");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TMemo>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_MEMO__2C6EC7C3599C027B");

            entity.ToTable("T_MEMO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_6E8A00ED5E9C43B5BFA1CB9CA3D5A547");
                    tb.HasTrigger("MSmerge_ins_6E8A00ED5E9C43B5BFA1CB9CA3D5A547");
                    tb.HasTrigger("MSmerge_upd_6E8A00ED5E9C43B5BFA1CB9CA3D5A547");
                });

            entity.HasIndex(e => e.FTbid, "I_MEMOF_TBID");

            entity.HasIndex(e => e.FTbname, "I_MEMOF_TBNAME");

            entity.HasIndex(e => e.FTitle, "I_MEMOF_Title");

            entity.HasIndex(e => e.FU1date, "I_MEMOF_U1Date");

            entity.HasIndex(e => e.FMemoType, "I_MEMOF_memoType");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1471396361")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasDefaultValue("")
                .HasColumnName("F_Contents");
            entity.Property(e => e.FMemoType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_memoType");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Title");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TMergehistory>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_MERGEH__2C6EC7C34DA009F1");

            entity.ToTable("T_MERGEHISTORY");

            entity.HasIndex(e => e.FActionDate, "I_MERGEHISTORYF_ActionDate");

            entity.HasIndex(e => e.FFromName, "I_MERGEHISTORYF_FromName");

            entity.HasIndex(e => e.FToName, "I_MERGEHISTORYF_ToName");

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FActionDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ActionDate");
            entity.Property(e => e.FFromId).HasColumnName("F_FromId");
            entity.Property(e => e.FFromName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FromName");
            entity.Property(e => e.FMemo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Memo");
            entity.Property(e => e.FOptions)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Options");
            entity.Property(e => e.FToId).HasColumnName("F_ToId");
            entity.Property(e => e.FToName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ToName");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
        });

        modelBuilder.Entity<TNlogBackup>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_NLogBa__7B08F3134DFF6746");

            entity.ToTable("T_NLogBackup", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7310E6F03C864723A4C38F688C92B1A4");
                    tb.HasTrigger("MSmerge_ins_7310E6F03C864723A4C38F688C92B1A4");
                    tb.HasTrigger("MSmerge_upd_7310E6F03C864723A4C38F688C92B1A4");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1276583636")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FBackupName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_BackupName");
            entity.Property(e => e.FBackupType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_BackupType");
            entity.Property(e => e.FDescription)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Description");
            entity.Property(e => e.FDeviceType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_DeviceType");
            entity.Property(e => e.FPeriodFrom)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PeriodFrom");
            entity.Property(e => e.FPeriodTo)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PeriodTo");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TNlogattach>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_NLOGAT__7B08F3136A9BA5F4");

            entity.ToTable("T_NLOGATTACH", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C1D7B498794C440CB2301FA920B50602");
                    tb.HasTrigger("MSmerge_ins_C1D7B498794C440CB2301FA920B50602");
                    tb.HasTrigger("MSmerge_upd_C1D7B498794C440CB2301FA920B50602");
                });

            entity.HasIndex(e => e.FLogFileId, "I_NLOGATTACHF_LogFileID");

            entity.HasIndex(e => e.FLogHdid, "I_NLOGATTACHF_LogHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1756585346")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FLogFileId).HasColumnName("F_LogFileID");
            entity.Property(e => e.FLogHdid).HasColumnName("F_LogHDID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TNlogdetail>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_NLOGDE__7B08F31355A0890E");

            entity.ToTable("T_NLOGDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_9240F05058B042A1BC5E73F7D83B7A8F");
                    tb.HasTrigger("MSmerge_ins_9240F05058B042A1BC5E73F7D83B7A8F");
                    tb.HasTrigger("MSmerge_upd_9240F05058B042A1BC5E73F7D83B7A8F");
                });

            entity.HasIndex(e => e.FLogHdid, "I_NLOGDETAILF_LogHDID");

            entity.HasIndex(e => e.FPostDate, "I_NLOGDETAILF_PostDate");

            entity.HasIndex(e => e.FSdeid, "I_NLOGDETAILF_SDEID");

            entity.HasIndex(e => e.FStype, "I_NLOGDETAILF_SType");

            entity.HasIndex(e => e.FState, "I_NLOGDETAILF_State");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1404584092")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FCoverPage)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_CoverPage");
            entity.Property(e => e.FLogHdid).HasColumnName("F_LogHDID");
            entity.Property(e => e.FPostDate)
                .HasColumnType("datetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRecCompanyId).HasColumnName("F_RecCompanyID");
            entity.Property(e => e.FRecCompanyName)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_RecCompanyName");
            entity.Property(e => e.FRecNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_RecNo");
            entity.Property(e => e.FRecipient)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Recipient");
            entity.Property(e => e.FRepeatCount).HasColumnName("F_RepeatCount");
            entity.Property(e => e.FSdeid).HasColumnName("F_SDEID");
            entity.Property(e => e.FState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_State");
            entity.Property(e => e.FStype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_SType");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TNlogfile>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_NLOGFI__7B08F31362FA842C");

            entity.ToTable("T_NLOGFILE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_A9EF33C224474707B88F2F70FE094F68");
                    tb.HasTrigger("MSmerge_ins_A9EF33C224474707B88F2F70FE094F68");
                    tb.HasTrigger("MSmerge_upd_A9EF33C224474707B88F2F70FE094F68");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1628584890")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FFileName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_FileName");
            entity.Property(e => e.FFileSize).HasColumnName("F_FileSize");
            entity.Property(e => e.FFileType).HasColumnName("F_FileType");
            entity.Property(e => e.FOfileName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_OFileName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TNlogmain>(entity =>
        {
            entity.HasKey(e => e.FIdex).HasName("PK__T_NLOGMA__7B08F3133DC8FF7D");

            entity.ToTable("T_NLOGMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_51A72A6536EE444E87B9B25163A7E486");
                    tb.HasTrigger("MSmerge_ins_51A72A6536EE444E87B9B25163A7E486");
                    tb.HasTrigger("MSmerge_upd_51A72A6536EE444E87B9B25163A7E486");
                });

            entity.HasIndex(e => e.FBackupId, "I_NLOGMAINF_BackupID");

            entity.HasIndex(e => e.FLogFileId, "I_NLOGMAINF_LogFileID");

            entity.HasIndex(e => e.FPostDate, "I_NLOGMAINF_PostDate");

            entity.HasIndex(e => e.FShdid, "I_NLOGMAINF_SHDID");

            entity.HasIndex(e => e.FTbid, "I_NLOGMAINF_TBID");

            entity.HasIndex(e => e.FTbname, "I_NLOGMAINF_TBNAME");

            entity.HasIndex(e => e.FTitle, "I_NLOGMAINF_Title");

            entity.HasIndex(e => e.FType, "I_NLOGMAINF_Type");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1004582667")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIdex).HasColumnName("F_IDEX");
            entity.Property(e => e.FBackup)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Backup");
            entity.Property(e => e.FBackupId).HasColumnName("F_BackupID");
            entity.Property(e => e.FBody)
                .HasMaxLength(3500)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Body");
            entity.Property(e => e.FLogFileId).HasColumnName("F_LogFileID");
            entity.Property(e => e.FPostDate)
                .HasColumnType("datetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSenderId)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_SenderID");
            entity.Property(e => e.FSenderInfo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_SenderInfo");
            entity.Property(e => e.FShdid).HasColumnName("F_SHDID");
            entity.Property(e => e.FSid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_SID");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FTitle)
                .HasMaxLength(120)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Title");
            entity.Property(e => e.FType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Type");
            entity.Property(e => e.FWait)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_WAIT");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOdtcUom>(entity =>
        {
            entity.HasKey(e => e.FCode).HasName("PK__T_ODTC_U__25500CA1056F97C1");

            entity.ToTable("T_ODTC_UOM", tb =>
                {
                    tb.HasTrigger("MSmerge_del_4F4574A8733F4F5781B17FE673DC5364");
                    tb.HasTrigger("MSmerge_ins_4F4574A8733F4F5781B17FE673DC5364");
                    tb.HasTrigger("MSmerge_upd_4F4574A8733F4F5781B17FE673DC5364");
                });

            entity.HasIndex(e => e.FCode, "I_ODTC_UOMF_CODE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_59199311")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOdtcUsmlcat>(entity =>
        {
            entity.HasKey(e => e.FCode).HasName("PK__T_ODTC_U__25500CA10B287117");

            entity.ToTable("T_ODTC_USMLCAT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_95B5886EDC584777B3DAE3FF0B7087E8");
                    tb.HasTrigger("MSmerge_ins_95B5886EDC584777B3DAE3FF0B7087E8");
                    tb.HasTrigger("MSmerge_upd_95B5886EDC584777B3DAE3FF0B7087E8");
                });

            entity.HasIndex(e => e.FCode, "I_ODTC_USMLCATF_CODE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_155199653")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Code");
            entity.Property(e => e.FDescription)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOihacct>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OIHACC__2C6EC7C3542D41E8");

            entity.ToTable("T_OIHACCT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_EB6228F8FA0D4688804C671EA6683410");
                    tb.HasTrigger("MSmerge_ins_EB6228F8FA0D4688804C671EA6683410");
                    tb.HasTrigger("MSmerge_upd_EB6228F8FA0D4688804C671EA6683410");
                });

            entity.HasIndex(e => e.FOihblid, "I_OIHACCTF_OIHBLID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1380252022")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgentShow)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentShow");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FChgCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgCode");
            entity.Property(e => e.FColCost).HasColumnName("F_ColCost");
            entity.Property(e => e.FColRevenue).HasColumnName("F_ColRevenue");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FOihblid).HasColumnName("F_OIHBLID");
            entity.Property(e => e.FPreCost).HasColumnName("F_PreCost");
            entity.Property(e => e.FPreRevenue).HasColumnName("F_PreRevenue");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOihcontainer>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OIHCON__2C6EC7C34B97FBE7");

            entity.ToTable("T_OIHCONTAINER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_58F12A71D3BF40A8B0935E9AC0A4F724");
                    tb.HasTrigger("MSmerge_ins_58F12A71D3BF40A8B0935E9AC0A4F724");
                    tb.HasTrigger("MSmerge_upd_58F12A71D3BF40A8B0935E9AC0A4F724");
                });

            entity.HasIndex(e => e.FAmslinkId, "I_OIHCONTAINERF_AMSLinkID");

            entity.HasIndex(e => e.FOihblid, "I_OIHCONTAINERF_OIHBLID");

            entity.HasIndex(e => e.FOimcntId, "I_OIHCONTAINERF_OIMCntID");

            entity.HasIndex(e => e.FPimsLinkId, "I_OIHCONTAINERF_PimsLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1236251509")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCft).HasColumnName("F_CFT");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FOihblid).HasColumnName("F_OIHBLID");
            entity.Property(e => e.FOimcntId).HasColumnName("F_OIMCntID");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPkgs).HasColumnName("F_PKGS");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOihmain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OIHMAI__2C6EC7C304115F34");

            entity.ToTable("T_OIHMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1370E233EB524C53A994A609EC596521");
                    tb.HasTrigger("MSmerge_ins_1370E233EB524C53A994A609EC596521");
                    tb.HasTrigger("MSmerge_upd_1370E233EB524C53A994A609EC596521");
                });

            entity.HasIndex(e => e.FAmslinkId, "I_OIHMAINF_AMSLinkID");

            entity.HasIndex(e => e.FCustomer, "I_OIHMAINF_Customer");

            entity.HasIndex(e => e.FEhblno, "I_OIHMAINF_EHBLNO");

            entity.HasIndex(e => e.FFeta, "I_OIHMAINF_FETA");

            entity.HasIndex(e => e.FHblno, "I_OIHMAINF_HBLNo");

            entity.HasIndex(e => e.FIsflinkId, "I_OIHMAINF_ISFLinkID");

            entity.HasIndex(e => e.FOimblid, "I_OIHMAINF_OIMBLID");

            entity.HasIndex(e => e.FPimsLinkId, "I_OIHMAINF_PimsLinkID");

            entity.HasIndex(e => e.FU1date, "I_OIHMAINF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_36247234")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmsDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AmsDate");
            entity.Property(e => e.FAmsStatus)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AmsStatus");
            entity.Property(e => e.FAmsblno)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSBLNO");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FApvendor).HasColumnName("F_APVendor");
            entity.Property(e => e.FApyn)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_APYN");
            entity.Property(e => e.FAvialDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AvialDate");
            entity.Property(e => e.FBcontact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BContact");
            entity.Property(e => e.FBemail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BEMail");
            entity.Property(e => e.FBfax)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BFax");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BName");
            entity.Property(e => e.FBroker).HasColumnName("F_Broker");
            entity.Property(e => e.FBtel)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BTel");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCfrmCharge)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CfrmCharge");
            entity.Property(e => e.FCfslocation).HasColumnName("F_CFSLocation");
            entity.Property(e => e.FClearDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ClearDate");
            entity.Property(e => e.FClearPort)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClearPort");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CName");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FComplete)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Complete");
            entity.Property(e => e.FConsignee).HasColumnName("F_Consignee");
            entity.Property(e => e.FCustRefNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CustRefNo");
            entity.Property(e => e.FCustomStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CustomStatus");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FDcodeCustom)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DCodeCustom");
            entity.Property(e => e.FDefaultRate).HasColumnName("F_DefaultRate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FDevanCbm).HasColumnName("F_DevanCBM");
            entity.Property(e => e.FDevanKgs).HasColumnName("F_DevanKGS");
            entity.Property(e => e.FDevanLbs).HasColumnName("F_DevanLBS");
            entity.Property(e => e.FDoorDlvEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DoorDlvETA");
            entity.Property(e => e.FDoorDlvLocation)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DoorDlvLocation");
            entity.Property(e => e.FDoorMove)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DoorMove");
            entity.Property(e => e.FEhblno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EHBLNO");
            entity.Property(e => e.FExpRls)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ExpRLS");
            entity.Property(e => e.FFcode).HasColumnName("F_FCode");
            entity.Property(e => e.FFcodeCustom)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FCodeCustom");
            entity.Property(e => e.FFdahold)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FDAHold");
            entity.Property(e => e.FFdarlsDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_FDARlsDate");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_FETA");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FFinalDest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FinalDest");
            entity.Property(e => e.FForeignDest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ForeignDest");
            entity.Property(e => e.FForeignEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ForeignETA");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_GODate");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HBLNo");
            entity.Property(e => e.FHtsno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HTSNO");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IMemo");
            entity.Property(e => e.FIncoTerms)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IncoTerms");
            entity.Property(e => e.FInvoiceTransmit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoiceTransmit");
            entity.Property(e => e.FInvoiceYn)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_InvoiceYN");
            entity.Property(e => e.FInvoiceto).HasColumnName("F_INVOICETO");
            entity.Property(e => e.FIsflinkId).HasColumnName("F_ISFLinkID");
            entity.Property(e => e.FIsfno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ISFNO");
            entity.Property(e => e.FItcarrier).HasColumnName("F_ITCarrier");
            entity.Property(e => e.FItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITClass");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ITDate");
            entity.Property(e => e.FItdestination)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITDestination");
            entity.Property(e => e.FItno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITNo");
            entity.Property(e => e.FItplace)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITPlace");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLastFreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LastFreeday");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mark");
            entity.Property(e => e.FMarkGross)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkGross");
            entity.Property(e => e.FMarkMeasure)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkMeasure");
            entity.Property(e => e.FMarkPkg)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkPkg");
            entity.Property(e => e.FMoveType)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MoveType");
            entity.Property(e => e.FMultiNameId).HasColumnName("F_MultiNameID");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NName");
            entity.Property(e => e.FNomi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Nomi");
            entity.Property(e => e.FNoticedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_NOTICEDATE");
            entity.Property(e => e.FNotify).HasColumnName("F_Notify");
            entity.Property(e => e.FOblcol)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OBLCol");
            entity.Property(e => e.FObldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_OBLDate");
            entity.Property(e => e.FOimblid).HasColumnName("F_OIMBLID");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FOtherDescript)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OtherDescript");
            entity.Property(e => e.FPickupDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PickupDate");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPimspoid).HasColumnName("F_PIMSPOID");
            entity.Property(e => e.FPkgs).HasColumnName("F_PKGS");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PMemo");
            entity.Property(e => e.FPodrcvd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PODRcvd");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FPrevItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrevITClass");
            entity.Property(e => e.FPrevItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PrevITDate");
            entity.Property(e => e.FPrevItno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrevITno");
            entity.Property(e => e.FPrevItport)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PrevITPort");
            entity.Property(e => e.FProjectNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ProjectNo");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Punit");
            entity.Property(e => e.FReceiptPlace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ReceiptPlace");
            entity.Property(e => e.FReleaseBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ReleaseBy");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_RLSDate");
            entity.Property(e => e.FRor)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ROR");
            entity.Property(e => e.FSelectContainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SelectContainer");
            entity.Property(e => e.FShipmentid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SHIPMENTID");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManID");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SName");
            entity.Property(e => e.FSono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SONo");
            entity.Property(e => e.FSubMblSurFix)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SubMblSurFix");
            entity.Property(e => e.FTruckLoadno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TruckLoadno");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
            entity.Property(e => e.XPaid).HasColumnName("X_PAID");
            entity.Property(e => e.XPaiddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("X_PAIDDATE");
            entity.Property(e => e.XPchkno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("X_PCHKNO");
        });

        modelBuilder.Entity<TOihpono>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OIHPON__2C6EC7C361873D06");

            entity.ToTable("T_OIHPONO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_42CC6DCC95EB463FA14A484C97FE11F4");
                    tb.HasTrigger("MSmerge_ins_42CC6DCC95EB463FA14A484C97FE11F4");
                    tb.HasTrigger("MSmerge_upd_42CC6DCC95EB463FA14A484C97FE11F4");
                });

            entity.HasIndex(e => e.FOihblid, "I_OIHPONOF_OIHBLID");

            entity.HasIndex(e => e.FPimsLinkId, "I_OIHPONOF_PimsLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1604252820")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCft).HasColumnName("F_CFT");
            entity.Property(e => e.FCntrlinkId).HasColumnName("F_CNTRLinkID");
            entity.Property(e => e.FCoo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_COO");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_description");
            entity.Property(e => e.FHtscode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HTSCODE");
            entity.Property(e => e.FItemno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMNO");
            entity.Property(e => e.FKgs).HasColumnName("F_kgs");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FOihblid).HasColumnName("F_OIHBLID");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPimsPodetlinkId).HasColumnName("F_PimsPODETLinkID");
            entity.Property(e => e.FPimsPohdlinkId).HasColumnName("F_PimsPOHDLinkID");
            entity.Property(e => e.FPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PONO");
            entity.Property(e => e.FRemark)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FShipQty).HasColumnName("F_ShipQty");
            entity.Property(e => e.FShipUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShipUnit");
            entity.Property(e => e.FSkuno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SKUNO");
            entity.Property(e => e.FStyleno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STYLENO");
            entity.Property(e => e.FUprice).HasColumnName("F_UPRICE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOimacct>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OIMACC__2C6EC7C3789FAC88");

            entity.ToTable("T_OIMACCT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_99B61A9602BA401EB84FB339CFE7B0C2");
                    tb.HasTrigger("MSmerge_ins_99B61A9602BA401EB84FB339CFE7B0C2");
                    tb.HasTrigger("MSmerge_upd_99B61A9602BA401EB84FB339CFE7B0C2");
                });

            entity.HasIndex(e => e.FOimblid, "I_OIMACCTF_OIMBLID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1991730198")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FCarrierAp)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierAP");
            entity.Property(e => e.FChgCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgCode");
            entity.Property(e => e.FCollect).HasColumnName("F_Collect");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FOimblid).HasColumnName("F_OIMBLID");
            entity.Property(e => e.FPrepaid).HasColumnName("F_Prepaid");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOimcontainer>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OIMCON__2C6EC7C36E221E15");

            entity.ToTable("T_OIMCONTAINER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_C450862A548744689A1646F52B8FBEFE");
                    tb.HasTrigger("MSmerge_ins_C450862A548744689A1646F52B8FBEFE");
                    tb.HasTrigger("MSmerge_upd_C450862A548744689A1646F52B8FBEFE");
                });

            entity.HasIndex(e => e.FAmslinkId, "I_OIMCONTAINERF_AMSLinkID");

            entity.HasIndex(e => e.FConType, "I_OIMCONTAINERF_ConType");

            entity.HasIndex(e => e.FContainerNo, "I_OIMCONTAINERF_ContainerNo");

            entity.HasIndex(e => e.FIsflinkId, "I_OIMCONTAINERF_ISFLinkID");

            entity.HasIndex(e => e.FOimblid, "I_OIMCONTAINERF_OIMBLID");

            entity.HasIndex(e => e.FPimsLinkId, "I_OIMCONTAINERF_PimsLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1815729571")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FAta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ATA");
            entity.Property(e => e.FAtaLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATA_Loc");
            entity.Property(e => e.FAtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ATD");
            entity.Property(e => e.FAtdLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATD_Loc");
            entity.Property(e => e.FBookingDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BookingDate");
            entity.Property(e => e.FBookingLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Booking_Loc");
            entity.Property(e => e.FCarrierRls)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CarrierRLS");
            entity.Property(e => e.FCarrierRlsLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierRLS_Loc");
            entity.Property(e => e.FCfsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CFSDATE");
            entity.Property(e => e.FCfsdateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CFSDATE_Loc");
            entity.Property(e => e.FConType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ConType");
            entity.Property(e => e.FContainerNo)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContainerNo");
            entity.Property(e => e.FCustomRls)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CustomRLS");
            entity.Property(e => e.FCustomRlsLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CustomRLS_Loc");
            entity.Property(e => e.FDcdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DCDate");
            entity.Property(e => e.FDcdateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DCDate_Loc");
            entity.Property(e => e.FEmptyReturn)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_EmptyReturn");
            entity.Property(e => e.FEmptyReturnLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EmptyReturn_Loc");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_GODate");
            entity.Property(e => e.FIndate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_Indate");
            entity.Property(e => e.FIndateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Indate_Loc");
            entity.Property(e => e.FIsflinkId).HasColumnName("F_ISFLinkID");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLastFreeDay)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LastFreeDay");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FLoadDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LoadDate");
            entity.Property(e => e.FLoadDateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadDate_Loc");
            entity.Property(e => e.FOimblid).HasColumnName("F_OIMBLID");
            entity.Property(e => e.FOrd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ORD");
            entity.Property(e => e.FOrdLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ORD_Loc");
            entity.Property(e => e.FOutDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_OutDate");
            entity.Property(e => e.FOutDateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OutDate_Loc");
            entity.Property(e => e.FPickupNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PickupNo");
            entity.Property(e => e.FPickuplOc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PickuplOC");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPkgs).HasColumnName("F_PKGS");
            entity.Property(e => e.FPudate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PUDATE");
            entity.Property(e => e.FPudateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUDATE_Loc");
            entity.Property(e => e.FRata)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_RATA");
            entity.Property(e => e.FRataLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RATA_Loc");
            entity.Property(e => e.FRatd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_RATD");
            entity.Property(e => e.FRatdLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RATD_Loc");
            entity.Property(e => e.FSealNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SealNo");
            entity.Property(e => e.FUnloadDatELoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UnloadDatE_Loc");
            entity.Property(e => e.FUnloadDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_UnloadDate");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOimmain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OIMMAI__2C6EC7C3414F779E");

            entity.ToTable("T_OIMMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_622A6DC8FE844C19A3A8DFF8EF84D49F");
                    tb.HasTrigger("MSmerge_ins_622A6DC8FE844C19A3A8DFF8EF84D49F");
                    tb.HasTrigger("MSmerge_upd_622A6DC8FE844C19A3A8DFF8EF84D49F");
                });

            entity.HasIndex(e => e.FAmslinkId, "I_OIMMAINF_AMSLinkID");

            entity.HasIndex(e => e.FEta, "I_OIMMAINF_ETA");

            entity.HasIndex(e => e.FFeta, "I_OIMMAINF_FETA");

            entity.HasIndex(e => e.FIsflinkId, "I_OIMMAINF_ISFLinkID");

            entity.HasIndex(e => e.FLotNo, "I_OIMMAINF_LotNo");

            entity.HasIndex(e => e.FMblno, "I_OIMMAINF_MBLNo");

            entity.HasIndex(e => e.FPimsLinkId, "I_OIMMAINF_PimsLinkID");

            entity.HasIndex(e => e.FPostDate, "I_OIMMAINF_PostDate");

            entity.HasIndex(e => e.FRefNo, "I_OIMMAINF_RefNo");

            entity.HasIndex(e => e.FU1date, "I_OIMMAINF_U1DATE");

            entity.HasIndex(e => e.FVoyage, "I_OIMMAINF_VOYAGE");

            entity.HasIndex(e => e.FVessel, "I_OIMMAINf_VESSEL");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1063726892")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FAgentRefNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentRefNo");
            entity.Property(e => e.FAmslinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AMSLinkDate");
            entity.Property(e => e.FAmslinkId).HasColumnName("F_AMSLinkID");
            entity.Property(e => e.FAmslinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMSLinkUserID");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCarrier).HasColumnName("F_Carrier");
            entity.Property(e => e.FCfslocation).HasColumnName("F_CFSLocation");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCountry)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Country");
            entity.Property(e => e.FCtf)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CTF");
            entity.Property(e => e.FCylocation).HasColumnName("F_CYLocation");
            entity.Property(e => e.FDcode).HasColumnName("F_DCode");
            entity.Property(e => e.FDevanRemark)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DevanRemark");
            entity.Property(e => e.FDisCharge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DisCharge");
            entity.Property(e => e.FEbl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EBL");
            entity.Property(e => e.FEmptyRtn).HasColumnName("F_EmptyRtn");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FExpRls)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ExpRLS");
            entity.Property(e => e.FFcode).HasColumnName("F_FCode");
            entity.Property(e => e.FFeederVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FeederVessel");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_FETA");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FFinalDest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FinalDest");
            entity.Property(e => e.FIsflinkId).HasColumnName("F_ISFLinkID");
            entity.Property(e => e.FItcarrier).HasColumnName("F_ITCarrier");
            entity.Property(e => e.FItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITClass");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ITDate");
            entity.Property(e => e.FItno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITNo");
            entity.Property(e => e.FItplace)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITPlace");
            entity.Property(e => e.FLclfcl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LCLFCL");
            entity.Property(e => e.FLcode).HasColumnName("F_LCode");
            entity.Property(e => e.FLoadingPort)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadingPort");
            entity.Property(e => e.FLotNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LotNo");
            entity.Property(e => e.FMCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_mCommodity");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MBLNo");
            entity.Property(e => e.FMoveType)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MoveType");
            entity.Property(e => e.FObldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_OBLDate");
            entity.Property(e => e.FOfrtCfrm)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OfrtCfrm");
            entity.Property(e => e.FOfrtHold)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OfrtHold");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FPierPass)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PierPass");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPnldate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PNLDate");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FProfitShare).HasColumnName("F_ProfitShare");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_RLSDate");
            entity.Property(e => e.FShowAgent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowAgent");
            entity.Property(e => e.FSmblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SMBLNo");
            entity.Property(e => e.FSteamShip).HasColumnName("F_SteamShip");
            entity.Property(e => e.FSvccno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SVCCNo");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Vessel");
            entity.Property(e => e.FVesselFlag)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VesselFlag");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Voyage");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOohacct>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOHACC__2C6EC7C318034948");

            entity.ToTable("T_OOHACCT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_99840BFAD32340F986D02B2FFDDBC76E");
                    tb.HasTrigger("MSmerge_ins_99840BFAD32340F986D02B2FFDDBC76E");
                    tb.HasTrigger("MSmerge_upd_99840BFAD32340F986D02B2FFDDBC76E");
                });

            entity.HasIndex(e => e.FOohblid, "I_OOHACCTF_OOHBLID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_370868438")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgentShow)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AgentShow");
            entity.Property(e => e.FChgCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgCode");
            entity.Property(e => e.FColCost).HasColumnName("F_ColCost");
            entity.Property(e => e.FColRevenue).HasColumnName("F_ColRevenue");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FOohblid).HasColumnName("F_OOHBLID");
            entity.Property(e => e.FPreCost).HasColumnName("F_PreCost");
            entity.Property(e => e.FPreRevenue).HasColumnName("F_PreRevenue");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOohcontainer>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOHCON__2C6EC7C311564BB9");

            entity.ToTable("T_OOHCONTAINER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_ED3AE891D3B042D3AD76C88C24A113FC");
                    tb.HasTrigger("MSmerge_ins_ED3AE891D3B042D3AD76C88C24A113FC");
                    tb.HasTrigger("MSmerge_upd_ED3AE891D3B042D3AD76C88C24A113FC");
                });

            entity.HasIndex(e => e.FOohblid, "I_OOHCONTAINERF_OOHBLID");

            entity.HasIndex(e => e.FOomcntid, "I_OOHCONTAINERF_OOMCNTID");

            entity.HasIndex(e => e.FPimsLinkId, "I_OOHCONTAINERF_PimsLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_258868039")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FOohblid).HasColumnName("F_OOHBLID");
            entity.Property(e => e.FOomcntid).HasColumnName("F_OOMCNTID");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOohmain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOHMAI__2C6EC7C313739E55");

            entity.ToTable("T_OOHMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_4C96032D75294E599ED569977A319F6A");
                    tb.HasTrigger("MSmerge_ins_4C96032D75294E599ED569977A319F6A");
                    tb.HasTrigger("MSmerge_upd_4C96032D75294E599ED569977A319F6A");
                });

            entity.HasIndex(e => e.FCustomer, "I_OOHMAINF_Customer");

            entity.HasIndex(e => e.FEhblno, "I_OOHMAINF_EHBLNO");

            entity.HasIndex(e => e.FHblno, "I_OOHMAINF_HBLNo");

            entity.HasIndex(e => e.FHbookingNo, "I_OOHMAINF_HBookingNo");

            entity.HasIndex(e => e.FOomblid, "I_OOHMAINF_OOMBLID");

            entity.HasIndex(e => e.FPimsLinkId, "I_OOHMAINF_PimsLinkID");

            entity.HasIndex(e => e.FU1date, "I_OOHMAINF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_294344163")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAamount).HasColumnName("F_AAmount");
            entity.Property(e => e.FAcurr)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ACurr");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FArate).HasColumnName("F_ARate");
            entity.Property(e => e.FBookDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BookDate");
            entity.Property(e => e.FBookEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BookETA");
            entity.Property(e => e.FBookEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BookETD");
            entity.Property(e => e.FBookRemark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BookRemark");
            entity.Property(e => e.FBookedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BookedBy");
            entity.Property(e => e.FCamount).HasColumnName("F_CAmount");
            entity.Property(e => e.FCarrier).HasColumnName("F_Carrier");
            entity.Property(e => e.FCarrierName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierName");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCbookedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CBookedBy");
            entity.Property(e => e.FCbookingNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CbookingNo");
            entity.Property(e => e.FCcurr)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CCurr");
            entity.Property(e => e.FCheckIn).HasColumnName("F_CheckIn");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CName");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FConsignee).HasColumnName("F_Consignee");
            entity.Property(e => e.FCrate).HasColumnName("F_CRate");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FDccode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DCCode");
            entity.Property(e => e.FDcode).HasColumnName("F_DCode");
            entity.Property(e => e.FDefaultRate).HasColumnName("F_DefaultRate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FDestCountry)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DestCountry");
            entity.Property(e => e.FDisCharge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DisCharge");
            entity.Property(e => e.FDocReceiptNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Doc_receiptNo");
            entity.Property(e => e.FEhblno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EHBLNO");
            entity.Property(e => e.FEquipment)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EQUIPMENT");
            entity.Property(e => e.FExPref)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ExPref");
            entity.Property(e => e.FExpBl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ExpBL");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FFinalDest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FinalDest");
            entity.Property(e => e.FForwardAgent).HasColumnName("F_ForwardAgent");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HBLNo");
            entity.Property(e => e.FHbookingNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HBookingNo");
            entity.Property(e => e.FInvoiceto).HasColumnName("F_INVOICETO");
            entity.Property(e => e.FIssueDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_IssueDate");
            entity.Property(e => e.FIssuePlace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IssuePlace");
            entity.Property(e => e.FIssuedBy)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IssuedBy");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FLclfcl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LCLFCL");
            entity.Property(e => e.FLcode).HasColumnName("F_LCode");
            entity.Property(e => e.FLoaded).HasColumnName("F_Loaded");
            entity.Property(e => e.FLoadingPort)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadingPort");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mark");
            entity.Property(e => e.FMarkGross)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkGross");
            entity.Property(e => e.FMarkMeasure)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkMeasure");
            entity.Property(e => e.FMarkOnboard)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkOnboard");
            entity.Property(e => e.FMarkPkg)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkPkg");
            entity.Property(e => e.FMoveType)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MoveType");
            entity.Property(e => e.FMultiNameId).HasColumnName("F_MultiNameID");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NName");
            entity.Property(e => e.FNobl)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Nobl");
            entity.Property(e => e.FNomi)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Nomi");
            entity.Property(e => e.FNoticedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_NOTICEDATE");
            entity.Property(e => e.FNotify).HasColumnName("F_Notify");
            entity.Property(e => e.FOnboardDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_OnboardDate");
            entity.Property(e => e.FOnwardRoute)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OnwardRoute");
            entity.Property(e => e.FOomblid).HasColumnName("F_OOMBLID");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FOriginState)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OriginState");
            entity.Property(e => e.FOscode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OSCode");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPimspoid).HasColumnName("F_PIMSPOID");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFDEL");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFREC");
            entity.Property(e => e.FPortCutOff)
                .HasColumnType("datetime")
                .HasColumnName("F_PortCutOff");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FProfitShare).HasColumnName("F_ProfitShare");
            entity.Property(e => e.FProjectNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ProjectNo");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUnit");
            entity.Property(e => e.FQuoteId).HasColumnName("F_QuoteID");
            entity.Property(e => e.FRailCutOff)
                .HasColumnType("datetime")
                .HasColumnName("F_RailCutOff");
            entity.Property(e => e.FRcveWhse).HasColumnName("F_RcveWhse");
            entity.Property(e => e.FRider)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Rider");
            entity.Property(e => e.FShipmentid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SHIPMENTID");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FShowCharge)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowCharge");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManID");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SName");
            entity.Property(e => e.FSono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SONo");
            entity.Property(e => e.FSubAgentBl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SubAgentBL");
            entity.Property(e => e.FTranShipment)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TranShipment");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVessel)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Voyage");
            entity.Property(e => e.FWhseCutOff)
                .HasColumnType("datetime")
                .HasColumnName("F_WhseCutOff");
            entity.Property(e => e.FXtnno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_XTNNo");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOohpono>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOHPON__2C6EC7C31CF2E6EE");

            entity.ToTable("T_OOHPONO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_6F94C4FED71C448599B195CE94ACA2ED");
                    tb.HasTrigger("MSmerge_ins_6F94C4FED71C448599B195CE94ACA2ED");
                    tb.HasTrigger("MSmerge_upd_6F94C4FED71C448599B195CE94ACA2ED");
                });

            entity.HasIndex(e => e.FOohblid, "I_OOHPONOF_OOHBLID");

            entity.HasIndex(e => e.FPimsLinkId, "I_OOHPONOF_PimsLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_453680764")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCft).HasColumnName("F_CFT");
            entity.Property(e => e.FCntrlinkId).HasColumnName("F_CNTRLinkID");
            entity.Property(e => e.FCoo)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_COO");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_description");
            entity.Property(e => e.FHtscode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HTSCODE");
            entity.Property(e => e.FItemno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMNO");
            entity.Property(e => e.FKgs).HasColumnName("F_kgs");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FOohblid).HasColumnName("F_OOHBLID");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPimsPodetlinkId).HasColumnName("F_PimsPODETLinkID");
            entity.Property(e => e.FPimsPohdlinkId).HasColumnName("F_PimsPOHDLinkID");
            entity.Property(e => e.FPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PONO");
            entity.Property(e => e.FShipQty).HasColumnName("F_ShipQty");
            entity.Property(e => e.FShipUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShipUnit");
            entity.Property(e => e.FSkuno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SKUNO");
            entity.Property(e => e.FStyleno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STYLENO");
            entity.Property(e => e.FUprice).HasColumnName("F_UPRICE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOohquodetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOHQUO__2C6EC7C303082C62");

            entity.ToTable("T_OOHQUODETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_2E2DEDF5A84E49428D0AFC3B536A8997");
                    tb.HasTrigger("MSmerge_ins_2E2DEDF5A84E49428D0AFC3B536A8997");
                    tb.HasTrigger("MSmerge_upd_2E2DEDF5A84E49428D0AFC3B536A8997");
                });

            entity.HasIndex(e => e.FQuoteHdid, "I_OOHQUODETAILF_QuoteHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_18867184")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBuying).HasColumnName("F_Buying");
            entity.Property(e => e.FCarQuote)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarQuote");
            entity.Property(e => e.FCarrier)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Carrier");
            entity.Property(e => e.FChargeDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChargeDesc");
            entity.Property(e => e.FMode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mode");
            entity.Property(e => e.FQty).HasColumnName("F_Qty");
            entity.Property(e => e.FQuoteHdid).HasColumnName("F_QuoteHDID");
            entity.Property(e => e.FSelling).HasColumnName("F_Selling");
            entity.Property(e => e.FSeq).HasColumnName("F_Seq");
            entity.Property(e => e.FTt)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TT");
            entity.Property(e => e.FUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Unit");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOohquotation>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOHQUO__2C6EC7C3629B5CD0");

            entity.ToTable("T_OOHQUOTATION", tb =>
                {
                    tb.HasTrigger("MSmerge_del_52F76E06500F41FAA37075830D53C219");
                    tb.HasTrigger("MSmerge_ins_52F76E06500F41FAA37075830D53C219");
                    tb.HasTrigger("MSmerge_upd_52F76E06500F41FAA37075830D53C219");
                });

            entity.HasIndex(e => e.FAgent, "I_OOHQUOTATIONF_Agent");

            entity.HasIndex(e => e.FCustomer, "I_OOHQUOTATIONF_Customer");

            entity.HasIndex(e => e.FQuoteNo, "I_OOHQUOTATIONF_QuoteNo");

            entity.HasIndex(e => e.FU1date, "I_OOHQUOTATIONF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1622348894")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FDcode).HasColumnName("F_DCode");
            entity.Property(e => e.FDisCharge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DisCharge");
            entity.Property(e => e.FFinalDest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FinalDest");
            entity.Property(e => e.FFreeFormChk)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FreeFormChk");
            entity.Property(e => e.FFreeFormText)
                .HasMaxLength(4100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FreeFormText");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FLcode).HasColumnName("F_LCode");
            entity.Property(e => e.FLoadingPort)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadingPort");
            entity.Property(e => e.FOchargeAmt1).HasColumnName("F_OChargeAmt1");
            entity.Property(e => e.FOchargeAmt2).HasColumnName("F_OChargeAmt2");
            entity.Property(e => e.FOchargeAmt3).HasColumnName("F_OChargeAmt3");
            entity.Property(e => e.FOchargeDesc1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc1");
            entity.Property(e => e.FOchargeDesc2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc2");
            entity.Property(e => e.FOchargeDesc3)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OChargeDesc3");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFDEL");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFREC");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUnit");
            entity.Property(e => e.FQuoteDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_QuoteDate");
            entity.Property(e => e.FQuoteNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_QuoteNO");
            entity.Property(e => e.FRemark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FServiceType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ServiceType");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SManID");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FValidityDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ValidityDate");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOomacct>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOMACC__2C6EC7C309EA341B");

            entity.ToTable("T_OOMACCT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_D6FD569779364FC4B2D38EDA31E0A759");
                    tb.HasTrigger("MSmerge_ins_D6FD569779364FC4B2D38EDA31E0A759");
                    tb.HasTrigger("MSmerge_upd_D6FD569779364FC4B2D38EDA31E0A759");
                });

            entity.HasIndex(e => e.FOomblid, "I_OOMACCTF_OOMBLID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_134343593")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCarrierAp)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierAP");
            entity.Property(e => e.FChgCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChgCode");
            entity.Property(e => e.FCollect).HasColumnName("F_Collect");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FOomblid).HasColumnName("F_OOMBLID");
            entity.Property(e => e.FPrepaid).HasColumnName("F_Prepaid");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOomcontainer>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOMCON__2C6EC7C30154EE1A");

            entity.ToTable("T_OOMCONTAINER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_5451963565E242E68DF22E213DEE52CA");
                    tb.HasTrigger("MSmerge_ins_5451963565E242E68DF22E213DEE52CA");
                    tb.HasTrigger("MSmerge_upd_5451963565E242E68DF22E213DEE52CA");
                });

            entity.HasIndex(e => e.FContainerNo, "I_OOMCONTAINERF_ContainerNo");

            entity.HasIndex(e => e.FPimsLinkId, "I_OOMCONTAINERF_PimsLinkID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2137826728")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ATA");
            entity.Property(e => e.FAtaLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATA_Loc");
            entity.Property(e => e.FAtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ATD");
            entity.Property(e => e.FAtdLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATD_Loc");
            entity.Property(e => e.FBookingDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_BookingDate");
            entity.Property(e => e.FBookingLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Booking_Loc");
            entity.Property(e => e.FCarrierRls)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CarrierRLS");
            entity.Property(e => e.FCarrierRlsLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierRLS_Loc");
            entity.Property(e => e.FCfsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CFSDATE");
            entity.Property(e => e.FCfsdateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CFSDATE_Loc");
            entity.Property(e => e.FConType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ConType");
            entity.Property(e => e.FContainerNo)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ContainerNo");
            entity.Property(e => e.FCustomRls)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CustomRLS");
            entity.Property(e => e.FCustomRlsLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CustomRLS_Loc");
            entity.Property(e => e.FDcdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DCDate");
            entity.Property(e => e.FDcdateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DCDate_Loc");
            entity.Property(e => e.FEmptyReturn)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_EmptyReturn");
            entity.Property(e => e.FEmptyReturnLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EmptyReturn_Loc");
            entity.Property(e => e.FIndate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_Indate");
            entity.Property(e => e.FIndateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Indate_Loc");
            entity.Property(e => e.FLoadDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LoadDate");
            entity.Property(e => e.FLoadDateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadDate_Loc");
            entity.Property(e => e.FOomblid).HasColumnName("F_OOMBLID");
            entity.Property(e => e.FOrd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ORD");
            entity.Property(e => e.FOrdLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ORD_Loc");
            entity.Property(e => e.FOutDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_OutDate");
            entity.Property(e => e.FOutDateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OutDate_Loc");
            entity.Property(e => e.FPickupNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PickupNo");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPkgs).HasColumnName("F_Pkgs");
            entity.Property(e => e.FPudate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PUDATE");
            entity.Property(e => e.FPudateLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUDATE_Loc");
            entity.Property(e => e.FRata)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_RATA");
            entity.Property(e => e.FRataLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RATA_Loc");
            entity.Property(e => e.FRatd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_RATD");
            entity.Property(e => e.FRatdLoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RATD_Loc");
            entity.Property(e => e.FSealNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SealNo");
            entity.Property(e => e.FUnloadDatELoc)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UnloadDatE_Loc");
            entity.Property(e => e.FUnloadDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_UnloadDate");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOommain>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OOMMAI__2C6EC7C351A5DAF8");

            entity.ToTable("T_OOMMAIN", tb =>
                {
                    tb.HasTrigger("MSmerge_del_8137F713A0B747AB83D2C58692D6EC09");
                    tb.HasTrigger("MSmerge_ins_8137F713A0B747AB83D2C58692D6EC09");
                    tb.HasTrigger("MSmerge_upd_8137F713A0B747AB83D2C58692D6EC09");
                });

            entity.HasIndex(e => e.FLotNo, "I_OOMMAINF_LotNo");

            entity.HasIndex(e => e.FMblno, "I_OOMMAINF_MBLNo");

            entity.HasIndex(e => e.FPimsLinkId, "I_OOMMAINF_PimsLinkID");

            entity.HasIndex(e => e.FPostDate, "I_OOMMAINF_PostDate");

            entity.HasIndex(e => e.FRefNo, "I_OOMMAINF_RefNo");

            entity.HasIndex(e => e.FU1date, "I_OOMMAINF_U1DATE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1337823878")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAgent).HasColumnName("F_Agent");
            entity.Property(e => e.FBltype)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BLType");
            entity.Property(e => e.FBookingNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BookingNo");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FBrokerAge).HasColumnName("F_BrokerAge");
            entity.Property(e => e.FCarrier).HasColumnName("F_Carrier");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CName");
            entity.Property(e => e.FCoLoad)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CoLoad");
            entity.Property(e => e.FConsignee).HasColumnName("F_Consignee");
            entity.Property(e => e.FCutOffDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CutOffDate");
            entity.Property(e => e.FDcode).HasColumnName("F_DCode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FDirectBl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DirectBL");
            entity.Property(e => e.FDisCharge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DisCharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FFname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FName");
            entity.Property(e => e.FForwardAgent).HasColumnName("F_ForwardAgent");
            entity.Property(e => e.FLclfcl)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LCLFCL");
            entity.Property(e => e.FLcode).HasColumnName("F_LCode");
            entity.Property(e => e.FLoadingPort)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadingPort");
            entity.Property(e => e.FLotNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LotNo");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Mark");
            entity.Property(e => e.FMarkGross)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkGross");
            entity.Property(e => e.FMarkMeasure)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkMeasure");
            entity.Property(e => e.FMarkOnboard)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkOnboard");
            entity.Property(e => e.FMarkPkg)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MarkPkg");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MBLNo");
            entity.Property(e => e.FMoveType)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MoveType");
            entity.Property(e => e.FMxtnno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MXTNNo");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NName");
            entity.Property(e => e.FNotify).HasColumnName("F_Notify");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Operator");
            entity.Property(e => e.FPimsLinkDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PimsLinkDate");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPimsLinkUserId)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PimsLinkUserID");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFDEL");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFREC");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PPCC");
            entity.Property(e => e.FProfitShare).HasColumnName("F_ProfitShare");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FRstation).HasColumnName("F_Rstation");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FShowAgent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ShowAgent");
            entity.Property(e => e.FSmblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SMBLNo");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SName");
            entity.Property(e => e.FSteamShip).HasColumnName("F_SteamShip");
            entity.Property(e => e.FSvccno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SVCCNo");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Voyage");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TOtherinfo>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_OTHERI__2C6EC7C324341603");

            entity.ToTable("T_OTHERINFO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_EF08D83355CA479EBE36F3F305C20E49");
                    tb.HasTrigger("MSmerge_ins_EF08D83355CA479EBE36F3F305C20E49");
                    tb.HasTrigger("MSmerge_upd_EF08D83355CA479EBE36F3F305C20E49");
                });

            entity.HasIndex(e => e.FId, "I_OTHERINFOF_ID");

            entity.HasIndex(e => e.FTbid, "I_OTHERINFOF_TBID");

            entity.HasIndex(e => e.FTbname, "I_OTHERINFOF_TBNAME");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_575393169")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmount)
                .HasMaxLength(900)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AMOUNT");
            entity.Property(e => e.FBuyer)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BUYER");
            entity.Property(e => e.FConsignee)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CONSIGNEE");
            entity.Property(e => e.FDepartdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DEPARTDATE");
            entity.Property(e => e.FDescription)
                .HasMaxLength(1500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DESCRIPTION");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DISCHARGE");
            entity.Property(e => e.FExpref)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EXPREF");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HBLNO");
            entity.Property(e => e.FInvoicedate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_INVOICEDATE");
            entity.Property(e => e.FIssuedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ISSUEDATE");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LOADINGPORT");
            entity.Property(e => e.FMark)
                .HasMaxLength(900)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MARK");
            entity.Property(e => e.FMarkgross)
                .HasMaxLength(900)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MARKGROSS");
            entity.Property(e => e.FMarkmeasure)
                .HasMaxLength(900)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MARKMEASURE");
            entity.Property(e => e.FMarkpkg)
                .HasMaxLength(900)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MARKPKG");
            entity.Property(e => e.FOriginstate)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ORIGINSTATE");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PLOFREC");
            entity.Property(e => e.FSeller)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SELLER");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FTerms)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TERMS");
            entity.Property(e => e.FUnitprice)
                .HasMaxLength(900)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UNITPRICE");
            entity.Property(e => e.FVessel)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VESSEL");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TPickupinfo>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_PICKUP__2C6EC7C33CFFC3CD");

            entity.ToTable("T_PICKUPINFO", tb =>
                {
                    tb.HasTrigger("MSmerge_del_63A5C4AFB2BE48D1BC99783C42FF714F");
                    tb.HasTrigger("MSmerge_ins_63A5C4AFB2BE48D1BC99783C42FF714F");
                    tb.HasTrigger("MSmerge_upd_63A5C4AFB2BE48D1BC99783C42FF714F");
                });

            entity.HasIndex(e => e.FId, "I_PICKUPINFOF_ID");

            entity.HasIndex(e => e.FTbid, "I_PICKUPINFOF_TBID");

            entity.HasIndex(e => e.FTbname, "I_PICKUPINFOF_TBNAME");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_991394651")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAppointment)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_APPOINTMENT");
            entity.Property(e => e.FAppointmentdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_APPOINTMENTDATE");
            entity.Property(e => e.FBilladdr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BILLADDR");
            entity.Property(e => e.FBillto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BILLTO");
            entity.Property(e => e.FDeliveryaddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELIVERYADDR");
            entity.Property(e => e.FDeliverydate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELIVERYDATE");
            entity.Property(e => e.FDeliveryref)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELIVERYREF");
            entity.Property(e => e.FDeliveryto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DELIVERYTO");
            entity.Property(e => e.FPickupaddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PICKUPADDR");
            entity.Property(e => e.FPickupat)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PICKUPAT");
            entity.Property(e => e.FPickupdate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PICKUPDATE");
            entity.Property(e => e.FPickupref)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PICKUPREF");
            entity.Property(e => e.FRemark)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FTruckingaddr)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TRUCKINGADDR");
            entity.Property(e => e.FTruckingco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TRUCKINGCO");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TPodetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_PODETA__2C6EC7C3196C6ECD");

            entity.ToTable("T_PODETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_B53DBE26DB1A4E718FC84595D8A7F335");
                    tb.HasTrigger("MSmerge_ins_B53DBE26DB1A4E718FC84595D8A7F335");
                    tb.HasTrigger("MSmerge_upd_B53DBE26DB1A4E718FC84595D8A7F335");
                });

            entity.HasIndex(e => e.FBumodelNo, "I_PODETAILF_BUMODEL_NO").HasFillFactor(80);

            entity.HasIndex(e => e.FFgcode, "I_PODETAILF_FGCODE").HasFillFactor(80);

            entity.HasIndex(e => e.FPcmodelNo, "I_PODETAILF_PCMODEL_NO").HasFillFactor(80);

            entity.HasIndex(e => e.FPohdid, "I_PODETAILF_POHDID").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_394536539")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBumodelNo)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BUMODEL_NO");
            entity.Property(e => e.FDamage).HasColumnName("F_DAMAGE");
            entity.Property(e => e.FFgcode)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FGCODE");
            entity.Property(e => e.FPallet).HasColumnName("F_PALLET");
            entity.Property(e => e.FPalletout).HasColumnName("F_PALLETOUT");
            entity.Property(e => e.FPcmodelNo)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PCMODEL_NO");
            entity.Property(e => e.FPohdid).HasColumnName("F_POHDID");
            entity.Property(e => e.FQty).HasColumnName("F_QTY");
            entity.Property(e => e.FQtyin).HasColumnName("F_QTYIN");
            entity.Property(e => e.FQtyout).HasColumnName("F_QTYOUT");
            entity.Property(e => e.FRemark)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FWeight).HasColumnName("F_WEIGHT");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TPohd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_POHD__2C6EC7C37AE7E7AD");

            entity.ToTable("T_POHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_7D768FA039C44DEE91603C2628F40B5B");
                    tb.HasTrigger("MSmerge_ins_7D768FA039C44DEE91603C2628F40B5B");
                    tb.HasTrigger("MSmerge_upd_7D768FA039C44DEE91603C2628F40B5B");
                });

            entity.HasIndex(e => e.FBranch, "I_POHDF_BRANCH").HasFillFactor(80);

            entity.HasIndex(e => e.FBupoNo, "I_POHDF_BUPO_NO").HasFillFactor(80);

            entity.HasIndex(e => e.FBuyer, "I_POHDF_BUYER").HasFillFactor(80);

            entity.HasIndex(e => e.FCustomer, "I_POHDF_CUSTOMER").HasFillFactor(80);

            entity.HasIndex(e => e.FHblNo, "I_POHDF_HBL_NO").HasFillFactor(80);

            entity.HasIndex(e => e.FMblNo, "I_POHDF_MBL_NO").HasFillFactor(80);

            entity.HasIndex(e => e.FPcinvNo, "I_POHDF_PCINV_NO").HasFillFactor(80);

            entity.HasIndex(e => e.FPcpoNo, "I_POHDF_PCPO_NO").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2030018363")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FBupoNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BUPO_NO");
            entity.Property(e => e.FBuyer).HasColumnName("F_BUYER");
            entity.Property(e => e.FCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CARRIER");
            entity.Property(e => e.FCicurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CICurrency");
            entity.Property(e => e.FCivalue).HasColumnName("F_CIVALUE");
            entity.Property(e => e.FCivterms)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CIVTERMS");
            entity.Property(e => e.FClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CLOSED");
            entity.Property(e => e.FCustomer).HasColumnName("F_CUSTOMER");
            entity.Property(e => e.FCustomsclear)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_CUSTOMSCLEAR");
            entity.Property(e => e.FDestination)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DESTINATION");
            entity.Property(e => e.FDocdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DOCDATE");
            entity.Property(e => e.FEntryno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ENTRYNO");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtaIcn)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA_ICN");
            entity.Property(e => e.FEtaWh)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA_WH");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FHblNo)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HBL_NO");
            entity.Property(e => e.FInactive)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_INACTIVE");
            entity.Property(e => e.FInvfile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_INVFILE");
            entity.Property(e => e.FLoading)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LOADING");
            entity.Property(e => e.FMblNo)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MBL_NO");
            entity.Property(e => e.FMode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MODE");
            entity.Property(e => e.FPcinvNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PCINV_NO");
            entity.Property(e => e.FPcpoNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PCPO_NO");
            entity.Property(e => e.FRate).HasColumnName("F_RATE");
            entity.Property(e => e.FRemark)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FRouting)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ROUTING");
            entity.Property(e => e.FSalestype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SALESTYPE");
            entity.Property(e => e.FStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STATUS");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FWarehouse).HasColumnName("F_WAREHOUSE");
            entity.Property(e => e.FWttype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_WTTYPE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TPoshipdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_POSHIP__2C6EC7C33608AD7B");

            entity.ToTable("T_POSHIPDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_FE657A549FC044ECA23D228DD9CACBE7");
                    tb.HasTrigger("MSmerge_ins_FE657A549FC044ECA23D228DD9CACBE7");
                    tb.HasTrigger("MSmerge_upd_FE657A549FC044ECA23D228DD9CACBE7");
                });

            entity.HasIndex(e => e.FPodetailid, "I_POSHIPDETAILF_PODETAILID").HasFillFactor(80);

            entity.HasIndex(e => e.FPoshiphdid, "I_POSHIPDETAILF_POSHIPHDID").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_874538249")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FPallet).HasColumnName("F_PALLET");
            entity.Property(e => e.FPodetailid).HasColumnName("F_PODETAILID");
            entity.Property(e => e.FPoshiphdid).HasColumnName("F_POSHIPHDID");
            entity.Property(e => e.FQty).HasColumnName("F_QTY");
            entity.Property(e => e.FRemark)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TPoshiphd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_POSHIP__2C6EC7C328AEB25D");

            entity.ToTable("T_POSHIPHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_8CA913853D3F4A798294D30CE3031902");
                    tb.HasTrigger("MSmerge_ins_8CA913853D3F4A798294D30CE3031902");
                    tb.HasTrigger("MSmerge_upd_8CA913853D3F4A798294D30CE3031902");
                });

            entity.HasIndex(e => e.FDoNo, "I_POSHIPHDF_DO_NO").HasFillFactor(80);

            entity.HasIndex(e => e.FPohdid, "I_POSHIPHDF_POHDID").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_650537451")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FDelivery).HasColumnName("F_DELIVERY");
            entity.Property(e => e.FDlvEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DLV_ETA");
            entity.Property(e => e.FDoNo)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DO_NO");
            entity.Property(e => e.FPoddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PODDATE");
            entity.Property(e => e.FPodpic)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PODPIC");
            entity.Property(e => e.FPohdid).HasColumnName("F_POHDID");
            entity.Property(e => e.FRemark)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FTruckchg).HasColumnName("F_TRUCKCHG");
            entity.Property(e => e.FTruckingco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TRUCKINGCO");
            entity.Property(e => e.FTruckrefno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TRUCKREFNO");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FWhEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_WH_ETD");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TRateBuy>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_RateBu__2C6EC7C32EA6B77E");

            entity.ToTable("T_RateBuy", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1B731ABF0863438C85D482B9970A1945");
                    tb.HasTrigger("MSmerge_ins_1B731ABF0863438C85D482B9970A1945");
                    tb.HasTrigger("MSmerge_upd_1B731ABF0863438C85D482B9970A1945");
                });

            entity.HasIndex(e => e.FCarrierCode, "I_RateBuyF_CarrierCode");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_750677772")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAirOcean)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AirOcean");
            entity.Property(e => e.FBrate0).HasColumnName("F_BRate0");
            entity.Property(e => e.FBrate1).HasColumnName("F_BRate1");
            entity.Property(e => e.FBrate2).HasColumnName("F_BRate2");
            entity.Property(e => e.FBrate3).HasColumnName("F_BRate3");
            entity.Property(e => e.FBrate4).HasColumnName("F_BRate4");
            entity.Property(e => e.FBrate5).HasColumnName("F_BRate5");
            entity.Property(e => e.FBrate6).HasColumnName("F_BRate6");
            entity.Property(e => e.FBrate7).HasColumnName("F_BRate7");
            entity.Property(e => e.FBrate8).HasColumnName("F_BRate8");
            entity.Property(e => e.FCarrierCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierCode");
            entity.Property(e => e.FCarrierId).HasColumnName("F_CarrierID");
            entity.Property(e => e.FCarrierName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CarrierName");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_Date");
            entity.Property(e => e.FDestCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DestCode");
            entity.Property(e => e.FEffective)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_Effective");
            entity.Property(e => e.FExpire)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_Expire");
            entity.Property(e => e.FGroupCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GroupCode");
            entity.Property(e => e.FNote)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Note");
            entity.Property(e => e.FOriginCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_OriginCode");
            entity.Property(e => e.FRouting)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Routing");
            entity.Property(e => e.FSize0)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size0");
            entity.Property(e => e.FSize1)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size1");
            entity.Property(e => e.FSize2)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size2");
            entity.Property(e => e.FSize3)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size3");
            entity.Property(e => e.FSize4)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size4");
            entity.Property(e => e.FSize5)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size5");
            entity.Property(e => e.FSize6)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size6");
            entity.Property(e => e.FSize7)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size7");
            entity.Property(e => e.FSize8)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Size8");
            entity.Property(e => e.FSizeUnit)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SizeUnit");
            entity.Property(e => e.FSpotNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SpotNo");
            entity.Property(e => e.FSpotRate)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SpotRate");
            entity.Property(e => e.FTransCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TransCode");
            entity.Property(e => e.FTransit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Transit");
            entity.Property(e => e.FUser)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_User");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TRateOther>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_RateOt__2C6EC7C36BAFC5BE");

            entity.ToTable("T_RateOther", tb =>
                {
                    tb.HasTrigger("MSmerge_del_E17B23291F374E6A8C327BD0C56A9729");
                    tb.HasTrigger("MSmerge_ins_E17B23291F374E6A8C327BD0C56A9729");
                    tb.HasTrigger("MSmerge_upd_E17B23291F374E6A8C327BD0C56A9729");
                });

            entity.HasIndex(e => e.FCustomerId, "I_RateOtherF_CustomerID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1774681420")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAirOcean)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AirOcean");
            entity.Property(e => e.FChargeCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChargeCode");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FCustomerId).HasColumnName("F_CustomerID");
            entity.Property(e => e.FDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_Date");
            entity.Property(e => e.FDescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FMinimum).HasColumnName("F_Minimum");
            entity.Property(e => e.FPreCollect)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PreCollect");
            entity.Property(e => e.FRate).HasColumnName("F_Rate");
            entity.Property(e => e.FRemark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FUnit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Unit");
            entity.Property(e => e.FUser)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_User");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TRateSell>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_RateSe__2C6EC7C352E417F4");

            entity.ToTable("T_RateSell", tb =>
                {
                    tb.HasTrigger("MSmerge_del_8C4FD0EAE4714FF58AA9302944839C2C");
                    tb.HasTrigger("MSmerge_ins_8C4FD0EAE4714FF58AA9302944839C2C");
                    tb.HasTrigger("MSmerge_upd_8C4FD0EAE4714FF58AA9302944839C2C");
                });

            entity.HasIndex(e => e.FCustomerId, "I_RateSellF_CustomerID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1358679938")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FArate0).HasColumnName("F_ARate0");
            entity.Property(e => e.FArate1).HasColumnName("F_ARate1");
            entity.Property(e => e.FArate2).HasColumnName("F_ARate2");
            entity.Property(e => e.FArate3).HasColumnName("F_ARate3");
            entity.Property(e => e.FArate4).HasColumnName("F_ARate4");
            entity.Property(e => e.FArate5).HasColumnName("F_ARate5");
            entity.Property(e => e.FArate6).HasColumnName("F_ARate6");
            entity.Property(e => e.FArate7).HasColumnName("F_ARate7");
            entity.Property(e => e.FArate8).HasColumnName("F_ARate8");
            entity.Property(e => e.FBuyRateId).HasColumnName("F_BuyRateID");
            entity.Property(e => e.FCrate0).HasColumnName("F_CRate0");
            entity.Property(e => e.FCrate1).HasColumnName("F_CRate1");
            entity.Property(e => e.FCrate2).HasColumnName("F_CRate2");
            entity.Property(e => e.FCrate3).HasColumnName("F_CRate3");
            entity.Property(e => e.FCrate4).HasColumnName("F_CRate4");
            entity.Property(e => e.FCrate5).HasColumnName("F_CRate5");
            entity.Property(e => e.FCrate6).HasColumnName("F_CRate6");
            entity.Property(e => e.FCrate7).HasColumnName("F_CRate7");
            entity.Property(e => e.FCrate8).HasColumnName("F_CRate8");
            entity.Property(e => e.FCustomerId).HasColumnName("F_CustomerID");
            entity.Property(e => e.FDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_Date");
            entity.Property(e => e.FRemark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FUser)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_User");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSecuritycontrol>(entity =>
        {
            entity.HasKey(e => e.FIden).HasName("PK__T_SECURI__AF041BEF19176912");

            entity.ToTable("T_SECURITYCONTROL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_F8048C88FE934C60A1CB1727082E9DBE");
                    tb.HasTrigger("MSmerge_ins_F8048C88FE934C60A1CB1727082E9DBE");
                    tb.HasTrigger("MSmerge_upd_F8048C88FE934C60A1CB1727082E9DBE");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_388964512")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIden).HasColumnName("F_Iden");
            entity.Property(e => e.FDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Desc");
            entity.Property(e => e.FFlag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Flag");
            entity.Property(e => e.FName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Name");
            entity.Property(e => e.FTaskId).HasColumnName("F_TaskID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSecuritygrant>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_SECURI__2C6EC7C321ACAF13");

            entity.ToTable("T_SECURITYGRANT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_5B1D520978684A6CA1362C99332CA816");
                    tb.HasTrigger("MSmerge_ins_5B1D520978684A6CA1362C99332CA816");
                    tb.HasTrigger("MSmerge_upd_5B1D520978684A6CA1362C99332CA816");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_532965025")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAttrAdd)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AttrAdd");
            entity.Property(e => e.FAttrDel)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AttrDel");
            entity.Property(e => e.FAttrEdit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AttrEdit");
            entity.Property(e => e.FAttrRead)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AttrRead");
            entity.Property(e => e.FGroupId).HasColumnName("F_GroupID");
            entity.Property(e => e.FTaskId).HasColumnName("F_TaskID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSecuritygroup>(entity =>
        {
            entity.HasKey(e => e.FIden).HasName("PK__T_SECURI__AF041BEF2B36194D");

            entity.ToTable("T_SECURITYGROUP", tb =>
                {
                    tb.HasTrigger("MSmerge_del_021625F2167D499BAF36A60049AE6D27");
                    tb.HasTrigger("MSmerge_ins_021625F2167D499BAF36A60049AE6D27");
                    tb.HasTrigger("MSmerge_upd_021625F2167D499BAF36A60049AE6D27");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_692965595")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FIden).HasColumnName("F_Iden");
            entity.Property(e => e.FDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Desc");
            entity.Property(e => e.FFlag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Flag");
            entity.Property(e => e.FName)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Name");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSecuritystate>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_SECURI__2C6EC7C33A785CDD");

            entity.ToTable("T_SECURITYSTATE", tb =>
                {
                    tb.HasTrigger("MSmerge_del_77F618AD1F0540EB99E08B2697DA7B1E");
                    tb.HasTrigger("MSmerge_ins_77F618AD1F0540EB99E08B2697DA7B1E");
                    tb.HasTrigger("MSmerge_upd_77F618AD1F0540EB99E08B2697DA7B1E");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_948966507")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FControlId).HasColumnName("F_ControlID");
            entity.Property(e => e.FCtrlFlag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CtrlFlag");
            entity.Property(e => e.FGroupId).HasColumnName("F_GroupID");
            entity.Property(e => e.FTaskId).HasColumnName("F_TaskID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSecuritytask>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_SECURI__2C6EC7C332D73B15");

            entity.ToTable("T_SECURITYTASK", tb =>
                {
                    tb.HasTrigger("MSmerge_del_A17B14023AF94C2AB2E05497CCE85676");
                    tb.HasTrigger("MSmerge_ins_A17B14023AF94C2AB2E05497CCE85676");
                    tb.HasTrigger("MSmerge_upd_A17B14023AF94C2AB2E05497CCE85676");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_820966051")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FDesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Desc");
            entity.Property(e => e.FDetailForm)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DetailForm");
            entity.Property(e => e.FGridForm).HasColumnName("F_GridForm");
            entity.Property(e => e.FMenuName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MenuName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSetting>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_SETTIN__2C6EC7C369927322");

            entity.ToTable("T_SETTINGS", tb =>
                {
                    tb.HasTrigger("MSmerge_del_175D1711F32844D99754B206330AEF1E");
                    tb.HasTrigger("MSmerge_ins_175D1711F32844D99754B206330AEF1E");
                    tb.HasTrigger("MSmerge_upd_175D1711F32844D99754B206330AEF1E");
                });

            entity.HasIndex(e => e.FName, "I_SETTINGSF_NAME");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1739205296")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NAME");
            entity.Property(e => e.FRelid).HasColumnName("F_RELID");
            entity.Property(e => e.FRelname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RELNAME");
            entity.Property(e => e.FValue)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VALUE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSitelog>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_SITELO__2C6EC7C372C078BA");

            entity.ToTable("T_SITELOG");

            entity.HasIndex(e => e.FId, "I_SITELOGF_ID");

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FPostDate)
                .HasColumnType("datetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSiteType).HasColumnName("F_SiteType");
            entity.Property(e => e.FTitle)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Title");
            entity.Property(e => e.FUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UserID");
        });

        modelBuilder.Entity<TSlipdetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_SLIPDE__2C6EC7C346741F6E");

            entity.ToTable("T_SLIPDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_B16C1759D47447129E2BAE1040722E38");
                    tb.HasTrigger("MSmerge_ins_B16C1759D47447129E2BAE1040722E38");
                    tb.HasTrigger("MSmerge_upd_B16C1759D47447129E2BAE1040722E38");
                });

            entity.HasIndex(e => e.FComId, "I_SLIPDETAILF_ComID").HasFillFactor(80);

            entity.HasIndex(e => e.FComType, "I_SLIPDETAILF_ComType").HasFillFactor(80);

            entity.HasIndex(e => e.FGlno, "I_SLIPDETAILF_GLNo").HasFillFactor(80);

            entity.HasIndex(e => e.FHdid, "I_SLIPDETAILF_HDID").HasFillFactor(80);

            entity.HasIndex(e => e.FStbid, "I_SLIPDETAILF_STBID").HasFillFactor(80);

            entity.HasIndex(e => e.FStbname, "I_SLIPDETAILF_STBName").HasFillFactor(80);

            entity.HasIndex(e => e.FSubCode, "I_SLIPDETAILF_SubCode").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1150015228")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FComId).HasColumnName("F_ComID");
            entity.Property(e => e.FComName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ComName");
            entity.Property(e => e.FComType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ComType");
            entity.Property(e => e.FCredit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Credit");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Currency");
            entity.Property(e => e.FDebit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Debit");
            entity.Property(e => e.FExRate)
                .HasColumnType("decimal(8, 6)")
                .HasColumnName("F_ExRate");
            entity.Property(e => e.FFcredit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_FCredit");
            entity.Property(e => e.FFdebit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_FDebit");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FHdid).HasColumnName("F_HDID");
            entity.Property(e => e.FMdesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MDesc");
            entity.Property(e => e.FSeq).HasColumnName("F_Seq");
            entity.Property(e => e.FStbid).HasColumnName("F_STBID");
            entity.Property(e => e.FStbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STBName");
            entity.Property(e => e.FSubCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SubCode");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSliphd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_SLIPHD__2C6EC7C338260017");

            entity.ToTable("T_SLIPHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_CBB6CEDDB5BD482E94D2581CFE7E20F0");
                    tb.HasTrigger("MSmerge_ins_CBB6CEDDB5BD482E94D2581CFE7E20F0");
                    tb.HasTrigger("MSmerge_upd_CBB6CEDDB5BD482E94D2581CFE7E20F0");
                });

            entity.HasIndex(e => e.FBranch, "I_SLIPHDF_Branch").HasFillFactor(80);

            entity.HasIndex(e => e.FPostDate, "I_SLIPHDF_PostDate").HasFillFactor(80);

            entity.HasIndex(e => e.FTbid, "I_SLIPHDF_TBID").HasFillFactor(80);

            entity.HasIndex(e => e.FTbname, "I_SLIPHDF_TBName").HasFillFactor(80);

            entity.HasIndex(e => e.FTbtype, "I_SLIPHDF_TBType").HasFillFactor(80);

            entity.HasIndex(e => e.FType, "I_SLIPHDF_Type").HasFillFactor(80);

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_910014373")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Branch");
            entity.Property(e => e.FGcredit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_GCredit");
            entity.Property(e => e.FGdebit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_GDebit");
            entity.Property(e => e.FMdesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MDesc");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSeqNo).HasColumnName("F_SeqNo");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBName");
            entity.Property(e => e.FTbtype).HasColumnName("F_TBType");
            entity.Property(e => e.FType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Type");
            entity.Property(e => e.FU1date)
                .HasColumnType("datetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("datetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TSqlerrorlog>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_SQLERR__2C6EC7C376384129");

            entity.ToTable("T_SQLERRORLOG", tb =>
                {
                    tb.HasTrigger("MSmerge_del_4DF51C2AB8A54843976EF59027D78365");
                    tb.HasTrigger("MSmerge_ins_4DF51C2AB8A54843976EF59027D78365");
                    tb.HasTrigger("MSmerge_upd_4DF51C2AB8A54843976EF59027D78365");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1951398071")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FDescription)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UserID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TTloaddetail>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_TLOADD__2C6EC7C307B7D2E6");

            entity.ToTable("T_TLOADDETAIL", tb =>
                {
                    tb.HasTrigger("MSmerge_del_0052181CD8EC4BD7821C51F19980060A");
                    tb.HasTrigger("MSmerge_ins_0052181CD8EC4BD7821C51F19980060A");
                    tb.HasTrigger("MSmerge_upd_0052181CD8EC4BD7821C51F19980060A");
                });

            entity.HasIndex(e => e.FTloadHdid, "I_TLOADDETAILF_TLoadHDID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_97487476")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FLbs).HasColumnName("F_LBS");
            entity.Property(e => e.FOihblid).HasColumnName("F_OIHBLID");
            entity.Property(e => e.FPkgs).HasColumnName("F_PKGS");
            entity.Property(e => e.FStop).HasColumnName("F_Stop");
            entity.Property(e => e.FTloadHdid).HasColumnName("F_TLoadHDID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TTloadhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_TLOADH__2C6EC7C37D3A4473");

            entity.ToTable("T_TLOADHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_B453BAA6AE1B4C7E93D61B59A02F0487");
                    tb.HasTrigger("MSmerge_ins_B453BAA6AE1B4C7E93D61B59A02F0487");
                    tb.HasTrigger("MSmerge_upd_B453BAA6AE1B4C7E93D61B59A02F0487");
                });

            entity.HasIndex(e => e.FLoadNo, "I_TLOADHDF_LoadNo");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2068970497")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FLoadNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadNo");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRemark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FTruckingCo).HasColumnName("F_TruckingCo");
            entity.Property(e => e.FTruckingEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_TruckingETD");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FWarehouse).HasColumnName("F_Warehouse");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TTrukdetail1>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_TRUKDE__2C6EC7C33B4C8585");

            entity.ToTable("T_TRUKDETAIL1", tb =>
                {
                    tb.HasTrigger("MSmerge_del_F900CE135DD3497DBFB618158A94C7A2");
                    tb.HasTrigger("MSmerge_ins_F900CE135DD3497DBFB618158A94C7A2");
                    tb.HasTrigger("MSmerge_upd_F900CE135DD3497DBFB618158A94C7A2");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_962870547")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FClass)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Class");
            entity.Property(e => e.FDescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Description");
            entity.Property(e => e.FHm)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HM");
            entity.Property(e => e.FInvendtid).HasColumnName("F_INVENDTID");
            entity.Property(e => e.FInvenhdid).HasColumnName("F_INVENHDID");
            entity.Property(e => e.FNmfcno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NMFCNo");
            entity.Property(e => e.FPcs).HasColumnName("F_Pcs");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PUnit");
            entity.Property(e => e.FTrukhdid).HasColumnName("F_TRUKHDID");
            entity.Property(e => e.FWeight).HasColumnName("F_Weight");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TTrukdetail2>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_TRUKDE__2C6EC7C348A680A3");

            entity.ToTable("T_TRUKDETAIL2", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1E81503B49544BA1AD4021CC6ACD0FD1");
                    tb.HasTrigger("MSmerge_ins_1E81503B49544BA1AD4021CC6ACD0FD1");
                    tb.HasTrigger("MSmerge_upd_1E81503B49544BA1AD4021CC6ACD0FD1");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1186871345")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAshipper)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_AShipper");
            entity.Property(e => e.FInvenhdid).HasColumnName("F_INVENHDID");
            entity.Property(e => e.FPallet)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Pallet");
            entity.Property(e => e.FPcs).HasColumnName("F_Pcs");
            entity.Property(e => e.FPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PONO");
            entity.Property(e => e.FTrukhdid).HasColumnName("F_TRUKHDID");
            entity.Property(e => e.FWeight).HasColumnName("F_Weight");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TTrukhd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_TRUKHD__2C6EC7C32374FBF4");

            entity.ToTable("T_TRUKHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_FD408EB03EA44971B07B371AC623DBA6");
                    tb.HasTrigger("MSmerge_ins_FD408EB03EA44971B07B371AC623DBA6");
                    tb.HasTrigger("MSmerge_upd_FD408EB03EA44971B07B371AC623DBA6");
                });

            entity.HasIndex(e => e.FBookId, "I_TRUKHDF_BOOKID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_562869122")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBookId).HasColumnName("F_BookID");
            entity.Property(e => e.FBookno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BOOKNO");
            entity.Property(e => e.FCarrier).HasColumnName("F_Carrier");
            entity.Property(e => e.FChargeType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ChargeType");
            entity.Property(e => e.FCodAmt).HasColumnName("F_CodAmt");
            entity.Property(e => e.FCustomer).HasColumnName("F_Customer");
            entity.Property(e => e.FLoadNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoadNo");
            entity.Property(e => e.FMasterFlag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MasterFlag");
            entity.Property(e => e.FNotify).HasColumnName("F_Notify");
            entity.Property(e => e.FPcs).HasColumnName("F_Pcs");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FProNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ProNo");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FRemark)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FScacno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SCACNo");
            entity.Property(e => e.FSealNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SealNo");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FTrailerNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TrailerNo");
            entity.Property(e => e.FTruckBl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TruckBL");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FWeight).HasColumnName("F_Weight");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TUser>(entity =>
        {
            entity.HasKey(e => e.FUserId).HasName("PK__T_USER__60520E093D93F553");

            entity.ToTable("T_USER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_8EEA5326A4A141D7A43BEA247052ED61");
                    tb.HasTrigger("MSmerge_ins_8EEA5326A4A141D7A43BEA247052ED61");
                    tb.HasTrigger("MSmerge_upd_8EEA5326A4A141D7A43BEA247052ED61");
                });

            entity.HasIndex(e => e.FUserId, "I_USERF_UserID");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1001106657")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FUserId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UserID");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EMail");
            entity.Property(e => e.FEncSubscriptionId)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_EncSubscriptionID");
            entity.Property(e => e.FFax)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FAX");
            entity.Property(e => e.FGroupId).HasColumnName("F_GroupID");
            entity.Property(e => e.FIsfUserId)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IsfUserID");
            entity.Property(e => e.FIsfUserPw)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_IsfUserPW");
            entity.Property(e => e.FLoginFlag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LoginFlag");
            entity.Property(e => e.FPassword)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_Password");
            entity.Property(e => e.FPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PHONE");
            entity.Property(e => e.FSubscriptionId)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SubscriptionID");
            entity.Property(e => e.FUserName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UserName");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TWebCenter>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_WEB_CE__2C6EC7C33E9DF37C");

            entity.ToTable("T_WEB_CENTER", tb =>
                {
                    tb.HasTrigger("MSmerge_del_1FD49376EF804AAE8E34FC78A58AD289");
                    tb.HasTrigger("MSmerge_ins_1FD49376EF804AAE8E34FC78A58AD289");
                    tb.HasTrigger("MSmerge_upd_1FD49376EF804AAE8E34FC78A58AD289");
                });

            entity.HasIndex(e => e.FCenterNo, "I_WEB_CENTERF_CENTER_NO");

            entity.HasIndex(e => e.FCustomer, "I_WEB_CENTERF_CUSTOMER");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1018538762")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FAddress)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ADDRESS");
            entity.Property(e => e.FAttention)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ATTENTION");
            entity.Property(e => e.FBoxcharge).HasColumnName("F_BOXCHARGE");
            entity.Property(e => e.FCenterNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CENTER_NO");
            entity.Property(e => e.FCenterType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CENTER_TYPE");
            entity.Property(e => e.FCity)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CITY");
            entity.Property(e => e.FCustomer).HasColumnName("F_CUSTOMER");
            entity.Property(e => e.FDoccharge).HasColumnName("F_DOCCHARGE");
            entity.Property(e => e.FFax)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FAX");
            entity.Property(e => e.FLabelcharge).HasColumnName("F_LABELCHARGE");
            entity.Property(e => e.FName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_NAME");
            entity.Property(e => e.FPassword)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PASSWORD");
            entity.Property(e => e.FPhone)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PHONE");
            entity.Property(e => e.FPickcharge).HasColumnName("F_PICKCHARGE");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FRemark)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FState)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STATE");
            entity.Property(e => e.FZip)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ZIP");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TWebShipment>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_WEB_SH__2C6EC7C36F763501");

            entity.ToTable("T_WEB_SHIPMENT", tb =>
                {
                    tb.HasTrigger("MSmerge_del_6CEFFC0870D34B0095629A010C22C6A9");
                    tb.HasTrigger("MSmerge_ins_6CEFFC0870D34B0095629A010C22C6A9");
                    tb.HasTrigger("MSmerge_upd_6CEFFC0870D34B0095629A010C22C6A9");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1838017679")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FCenterId).HasColumnName("F_CENTER_ID");
            entity.Property(e => e.FEtaMega)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA_MEGA");
            entity.Property(e => e.FEtaSams)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETA_SAMS");
            entity.Property(e => e.FEtdMega)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ETD_MEGA");
            entity.Property(e => e.FHblNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_HBL_NO");
            entity.Property(e => e.FModelNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_MODEL_NO");
            entity.Property(e => e.FPoNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PO_NO");
            entity.Property(e => e.FQty).HasColumnName("F_QTY");
            entity.Property(e => e.FRemark)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STATUS");
            entity.Property(e => e.FTblNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TBL_NO");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TWitem>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_WITEM__2C6EC7C352A4EC29");

            entity.ToTable("T_WITEM", tb =>
                {
                    tb.HasTrigger("MSmerge_del_9A68F7A03F1C4EA78881CD08D4890815");
                    tb.HasTrigger("MSmerge_ins_9A68F7A03F1C4EA78881CD08D4890815");
                    tb.HasTrigger("MSmerge_upd_9A68F7A03F1C4EA78881CD08D4890815");
                });

            entity.HasIndex(e => e.FCenterNo, "I_WITEMF_CENTER_NO");

            entity.HasIndex(e => e.FItemno, "I_WITEMF_ITEMNO");

            entity.HasIndex(e => e.FUpccode, "I_WITEMF_UPCCODE");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1354539959")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBoxunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BOXUNIT");
            entity.Property(e => e.FCenterNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CENTER_NO");
            entity.Property(e => e.FCftperbox).HasColumnName("F_CFTPERBOX");
            entity.Property(e => e.FDlocation)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_DLOCATION");
            entity.Property(e => e.FHeight).HasColumnName("F_HEIGHT");
            entity.Property(e => e.FInvenBalance).HasColumnName("F_InvenBalance");
            entity.Property(e => e.FItemdescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMDESCRIPTION");
            entity.Property(e => e.FItemno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMNO");
            entity.Property(e => e.FLength).HasColumnName("F_LENGTH");
            entity.Property(e => e.FPcsperbox).HasColumnName("F_PCSPERBOX");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FUpccode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_UPCCODE");
            entity.Property(e => e.FWidth).HasColumnName("F_WIDTH");
            entity.Property(e => e.FWtperbox).HasColumnName("F_WTPERBOX");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TWlocation>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_WLOCAT__2C6EC7C31FE46232");

            entity.ToTable("T_WLOCATION", tb =>
                {
                    tb.HasTrigger("MSmerge_del_ABFBCC96210D472FB27413F536B7ADBC");
                    tb.HasTrigger("MSmerge_ins_ABFBCC96210D472FB27413F536B7ADBC");
                    tb.HasTrigger("MSmerge_upd_ABFBCC96210D472FB27413F536B7ADBC");
                });

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_503060928")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FLevel)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LEVEL");
            entity.Property(e => e.FLocation)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LOCATION");
            entity.Property(e => e.FRow)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ROW");
            entity.Property(e => e.FStorage)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STORAGE");
            entity.Property(e => e.FZone)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ZONE");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TWreceivehd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_WRECEI__2C6EC7C362DB53F2");

            entity.ToTable("T_WRECEIVEHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_0DA7299E36074CFCBD1CBBA337A4F491");
                    tb.HasTrigger("MSmerge_ins_0DA7299E36074CFCBD1CBBA337A4F491");
                    tb.HasTrigger("MSmerge_upd_0DA7299E36074CFCBD1CBBA337A4F491");
                });

            entity.HasIndex(e => e.FCenterNo, "I_WRECEIVEHDF_CENTER_NO");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1626540928")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCenterNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CENTER_NO");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FExpdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_EXPDATE");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FOrderDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_OrderDate");
            entity.Property(e => e.FPalletremark)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PALLETREMARK");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PONO");
            entity.Property(e => e.FReceivedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_RECEIVEDATE");
            entity.Property(e => e.FReceiveno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_RECEIVENO");
            entity.Property(e => e.FRemark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FStatus).HasColumnName("F_Status");
            entity.Property(e => e.FTrucker)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TRUCKER");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVendor)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_VENDOR");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TWreceiveitem>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_WRECEI__2C6EC7C3721D9782");

            entity.ToTable("T_WRECEIVEITEM", tb =>
                {
                    tb.HasTrigger("MSmerge_del_ABB711042C45476A93F8C6760253F743");
                    tb.HasTrigger("MSmerge_ins_ABB711042C45476A93F8C6760253F743");
                    tb.HasTrigger("MSmerge_upd_ABB711042C45476A93F8C6760253F743");
                });

            entity.HasIndex(e => e.FItemno, "I_WRECEIVEITEMF_ITEMNO");

            entity.HasIndex(e => e.FWreceivehd, "I_WRECEIVEITEMF_WRECEIVEHD");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_1882541840")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBox).HasColumnName("F_BOX");
            entity.Property(e => e.FBoxunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BOXUNIT");
            entity.Property(e => e.FItemno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMNO");
            entity.Property(e => e.FItempono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMPONO");
            entity.Property(e => e.FItemremark)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMREMARK");
            entity.Property(e => e.FLocation)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LOCATION");
            entity.Property(e => e.FOrdqty).HasColumnName("F_ORDQTY");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FQty).HasColumnName("F_QTY");
            entity.Property(e => e.FWreceivehd).HasColumnName("F_WRECEIVEHD");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TWshiphd>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_WSHIPH__2C6EC7C37BA701BC");

            entity.ToTable("T_WSHIPHD", tb =>
                {
                    tb.HasTrigger("MSmerge_del_3CDB3F356D264E2CB71B53DB7CE8BB56");
                    tb.HasTrigger("MSmerge_ins_3CDB3F356D264E2CB71B53DB7CE8BB56");
                    tb.HasTrigger("MSmerge_upd_3CDB3F356D264E2CB71B53DB7CE8BB56");
                });

            entity.HasIndex(e => e.FCenterNo, "I_WSHIPHDF_CENTER_NO");

            entity.HasIndex(e => e.FShipno, "I_WSHIPHDF_SHIPNO");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_2042542410")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBoxcharge).HasColumnName("F_BOXCHARGE");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCenterNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_CENTER_NO");
            entity.Property(e => e.FClosedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ClosedBy");
            entity.Property(e => e.FDoccharge).HasColumnName("F_DOCCHARGE");
            entity.Property(e => e.FFileClosed)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_FileClosed");
            entity.Property(e => e.FInvono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_INVONO");
            entity.Property(e => e.FLabelcharge).HasColumnName("F_LABELCHARGE");
            entity.Property(e => e.FOrderdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_ORDERDATE");
            entity.Property(e => e.FPalletcharge).HasColumnName("F_PALLETCHARGE");
            entity.Property(e => e.FPalletremark)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PALLETREMARK");
            entity.Property(e => e.FPickcharge).HasColumnName("F_PICKCHARGE");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FPono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_PONO");
            entity.Property(e => e.FRemark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_REMARK");
            entity.Property(e => e.FShipdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_SHIPDATE");
            entity.Property(e => e.FShipno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SHIPNO");
            entity.Property(e => e.FShiptoNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SHIPTO_NO");
            entity.Property(e => e.FShiptpono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_SHIPTPONO");
            entity.Property(e => e.FStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_STATUS");
            entity.Property(e => e.FTotbox).HasColumnName("F_TOTBOX");
            entity.Property(e => e.FTotqty).HasColumnName("F_TOTQTY");
            entity.Property(e => e.FTrucker)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_TRUCKER");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U2Date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_U2ID");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<TWshipitem>(entity =>
        {
            entity.HasKey(e => e.FId).HasName("PK__T_WSHIPI__2C6EC7C31472AF86");

            entity.ToTable("T_WSHIPITEM", tb =>
                {
                    tb.HasTrigger("MSmerge_del_2F0E93FDCA3948A9AF5581F10336CBDC");
                    tb.HasTrigger("MSmerge_ins_2F0E93FDCA3948A9AF5581F10336CBDC");
                    tb.HasTrigger("MSmerge_upd_2F0E93FDCA3948A9AF5581F10336CBDC");
                });

            entity.HasIndex(e => e.FItemno, "I_WSHIPITEMF_ITEMNO");

            entity.HasIndex(e => e.FWshiphd, "I_WSHIPITEMF_WSHIPHD");

            entity.HasIndex(e => e.Rowguid, "MSmerge_index_311060244")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FBox).HasColumnName("F_BOX");
            entity.Property(e => e.FItemno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMNO");
            entity.Property(e => e.FItemremark)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_ITEMREMARK");
            entity.Property(e => e.FLocation)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("F_LOCATION");
            entity.Property(e => e.FPimsLinkId).HasColumnName("F_PimsLinkID");
            entity.Property(e => e.FQty).HasColumnName("F_QTY");
            entity.Property(e => e.FShipbox).HasColumnName("F_SHIPBOX");
            entity.Property(e => e.FShipqty).HasColumnName("F_SHIPQTY");
            entity.Property(e => e.FWshiphd).HasColumnName("F_WSHIPHD");
            entity.Property(e => e.Rowguid)
                .HasDefaultValueSql("(newsequentialid())")
                .HasColumnName("rowguid");
        });

        modelBuilder.Entity<VAcB>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AC_BS");

            entity.Property(e => e.Amount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Branch");
            entity.Property(e => e.FGldescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_GLDescription");
            entity.Property(e => e.FGlgroup)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLGroup");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FGlsubGroup)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("F_GLSubGroup");
            entity.Property(e => e.FGltype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLType");
            entity.Property(e => e.FLevel)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_Level");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
        });

        modelBuilder.Entity<VAcGl>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AC_GL");

            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FComName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_ComName");
            entity.Property(e => e.FComType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_ComType");
            entity.Property(e => e.FCredit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Credit");
            entity.Property(e => e.FDebit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Debit");
            entity.Property(e => e.FGlfull)
                .HasMaxLength(34)
                .IsUnicode(false)
                .HasColumnName("F_GLFull");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FMdesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_MDesc");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSeqNo).HasColumnName("F_SeqNo");
            entity.Property(e => e.FSubCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("F_SubCode");
            entity.Property(e => e.FType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_Type");
        });

        modelBuilder.Entity<VAcGlaging>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AC_GLAging");

            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Branch");
            entity.Property(e => e.FComId).HasColumnName("F_ComID");
            entity.Property(e => e.FComName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_ComName");
            entity.Property(e => e.FComType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_ComType");
            entity.Property(e => e.FCredit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Credit");
            entity.Property(e => e.FDebit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Debit");
            entity.Property(e => e.FGlname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_GLName");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FGltype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLType");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSubCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("F_SubCode");
            entity.Property(e => e.FType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_Type");
        });

        modelBuilder.Entity<VAcI>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AC_IS");

            entity.Property(e => e.Amount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Branch");
            entity.Property(e => e.FGldescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_GLDescription");
            entity.Property(e => e.FGlgroup)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("F_GLGroup");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FGltype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLType");
            entity.Property(e => e.FLevel)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_Level");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSort)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("F_Sort");
        });

        modelBuilder.Entity<VAcIsmonth>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AC_ISMonth");

            entity.Property(e => e.Amount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Branch");
            entity.Property(e => e.FGldescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_GLDescription");
            entity.Property(e => e.FGlgroup)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLGroup");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FGltype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLType");
            entity.Property(e => e.FLevel)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_Level");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSort)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("F_Sort");
        });

        modelBuilder.Entity<VAcPgldetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AC_PGLDetail");

            entity.Property(e => e.Cominfo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMINFO");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCredit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Credit");
            entity.Property(e => e.FDebit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Debit");
            entity.Property(e => e.FDescription)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_Description");
            entity.Property(e => e.FGldescription)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_GLDESCRIPTION");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FGlsubgroup)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("F_GLSUBGROUP");
            entity.Property(e => e.FGltype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLType");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSeqNo).HasColumnName("F_SeqNo");
            entity.Property(e => e.FSource)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("F_Source");
            entity.Property(e => e.FSubCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("F_SubCode");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_TBName");
            entity.Property(e => e.FTbtype).HasColumnName("F_TBType");
            entity.Property(e => e.FType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_Type");
        });

        modelBuilder.Entity<VAcPglsummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AC_PGLSummary");

            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Branch");
            entity.Property(e => e.FCredit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Credit");
            entity.Property(e => e.FDebit)
                .HasColumnType("decimal(16, 4)")
                .HasColumnName("F_Debit");
            entity.Property(e => e.FGlname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_GLName");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FGltype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLType");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FSubCode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("F_SubCode");
            entity.Property(e => e.FTbtype).HasColumnName("F_TBType");
            entity.Property(e => e.FType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_Type");
        });

        modelBuilder.Entity<VAcTb>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AC_TB");

            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Branch");
            entity.Property(e => e.FCreditR)
                .HasColumnType("decimal(38, 4)")
                .HasColumnName("F_CreditR");
            entity.Property(e => e.FDebitL)
                .HasColumnType("decimal(38, 4)")
                .HasColumnName("F_DebitL");
            entity.Property(e => e.FGlname)
                .HasMaxLength(42)
                .IsUnicode(false)
                .HasColumnName("F_GLName");
            entity.Property(e => e.FGlno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FGltype)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("F_GLType");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRemainL)
                .HasColumnType("decimal(38, 4)")
                .HasColumnName("F_RemainL");
            entity.Property(e => e.FRemainR)
                .HasColumnType("decimal(38, 4)")
                .HasColumnName("F_RemainR");
            entity.Property(e => e.FSort)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("F_Sort");
        });

        modelBuilder.Entity<VAcmetrack2Auth>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_auth");

            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("f_id");
            entity.Property(e => e.FPassword)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_password");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FUsertype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_usertype");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
        });

        modelBuilder.Entity<VAcmetrack2Container>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers");

            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOihblid).HasColumnName("fx_oihblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersA>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_a");

            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOihblid).HasColumnName("fx_oihblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersC>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_c");

            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOihblid).HasColumnName("fx_oihblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersO>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_oe_s");

            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOohblid).HasColumnName("fx_oohblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersOe>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_oe");

            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOohblid).HasColumnName("fx_oohblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersOeA>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_oe_a");

            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOohblid).HasColumnName("fx_oohblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersOeC>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_oe_c");

            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOohblid).HasColumnName("fx_oohblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersOeU>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_oe_u");

            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOohblid).HasColumnName("fx_oohblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersS>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_s");

            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOihblid).HasColumnName("fx_oihblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2ContainersU>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_containers_u");

            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FContainerno)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_containerno");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxItem)
                .HasMaxLength(11)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_item");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOihblid).HasColumnName("fx_oihblid");
            entity.Property(e => e.FxValues)
                .HasMaxLength(35)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_values");
        });

        modelBuilder.Entity<VAcmetrack2Tracklist>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeedervessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_feedervessel");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_godate");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_lastfreeday");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxClearport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_clearport");
            entity.Property(e => e.FxCname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cname");
            entity.Property(e => e.FxCylocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation");
            entity.Property(e => e.FxCylocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_contact");
            entity.Property(e => e.FxCylocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_phone");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_lastfreeday");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(7)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOblcol)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_oblcol");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
            entity.Property(e => e.FxSname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_sname");
        });

        modelBuilder.Entity<VAcmetrack2Tracklist1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_s");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeedervessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_feedervessel");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_godate");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_lastfreeday");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.Fx3461Received)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_3461_received");
            entity.Property(e => e.Fx7501Received)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_7501_received");
            entity.Property(e => e.FxActualDeliveryDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_actual_delivery_date");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxClearport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_clearport");
            entity.Property(e => e.FxCname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cname");
            entity.Property(e => e.FxCommercialDocsReceived)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_commercial_docs_received");
            entity.Property(e => e.FxCylocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation");
            entity.Property(e => e.FxCylocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_contact");
            entity.Property(e => e.FxCylocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_phone");
            entity.Property(e => e.FxD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_d4");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDeliveryScheduledFor)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_delivery_scheduled_for");
            entity.Property(e => e.FxDoConfirmedReceivedByTrucker)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_do_confirmed_received_by_trucker");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxEntryDocsSentToBroker)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_entry_docs_sent_to_broker");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItemno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itemno");
            entity.Property(e => e.FxLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_lastfreeday");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(9)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOblcol)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_oblcol");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPodReceived)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_pod_received");
            entity.Property(e => e.FxPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
            entity.Property(e => e.FxSname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_sname");
            entity.Property(e => e.FxWho3461Received)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_3461_received");
            entity.Property(e => e.FxWho7501Received)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_7501_received");
            entity.Property(e => e.FxWhoActualDeliveryDate)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_actual_delivery_date");
            entity.Property(e => e.FxWhoCommercialDocsReceived)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_commercial_docs_received");
            entity.Property(e => e.FxWhoDeliveryScheduledFor)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_delivery_scheduled_for");
            entity.Property(e => e.FxWhoDoConfirmedReceivedByTrucker)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_do_confirmed_received_by_trucker");
            entity.Property(e => e.FxWhoEntryDocsSentToBroker)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_entry_docs_sent_to_broker");
            entity.Property(e => e.FxWhoPodReceived)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_pod_received");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAe>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ae");

            entity.Property(e => e.FAccountinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountinfo");
            entity.Property(e => e.FAccountno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountno");
            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAomblid).HasColumnName("f_aomblid");
            entity.Property(e => e.FCarrierspotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_carrierspotno");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExprefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_exprefno");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHandinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_handinfo");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FIatacode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_iatacode");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOtherinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_otherinfo");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRider)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_rider");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPono)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAe1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ae_s");

            entity.Property(e => e.FAccountinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountinfo");
            entity.Property(e => e.FAccountno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountno");
            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAomblid).HasColumnName("f_aomblid");
            entity.Property(e => e.FCarrierspotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_carrierspotno");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExprefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_exprefno");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHandinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_handinfo");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FIatacode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_iatacode");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOtherinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_otherinfo");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRider)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_rider");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPono)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAeA>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ae_a");

            entity.Property(e => e.FAccountinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountinfo");
            entity.Property(e => e.FAccountno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountno");
            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAomblid).HasColumnName("f_aomblid");
            entity.Property(e => e.FCarrierspotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_carrierspotno");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExprefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_exprefno");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHandinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_handinfo");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FIatacode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_iatacode");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOtherinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_otherinfo");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRider)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_rider");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPono)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAeC>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ae_c");

            entity.Property(e => e.FAccountinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountinfo");
            entity.Property(e => e.FAccountno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountno");
            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAomblid).HasColumnName("f_aomblid");
            entity.Property(e => e.FCarrierspotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_carrierspotno");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExprefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_exprefno");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHandinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_handinfo");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FIatacode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_iatacode");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOtherinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_otherinfo");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRider)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_rider");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPono)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAeU>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ae_u");

            entity.Property(e => e.FAccountinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountinfo");
            entity.Property(e => e.FAccountno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_accountno");
            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAomblid).HasColumnName("f_aomblid");
            entity.Property(e => e.FCarrierspotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_carrierspotno");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExprefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_exprefno");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHandinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_handinfo");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FIatacode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_iatacode");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOtherinfo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_otherinfo");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRider)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_rider");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPono)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ai");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAgentrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_agentrefno");
            entity.Property(e => e.FAimblid).HasColumnName("f_aimblid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FDocpickupby)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_docpickupby");
            entity.Property(e => e.FDocpickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_docpickupdate");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("datetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(24)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FInvoiceto).HasColumnName("f_invoiceto");
            entity.Property(e => e.FItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itclass");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FManifestno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_manifestno");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_pickupdate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FReleasedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_released_by");
            entity.Property(e => e.FSmawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smawbno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FWhArrival)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_wh_arrival");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxFlocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_flocation");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItcarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itcarrier");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxStoragedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_storagedate");
            entity.Property(e => e.XPaid).HasColumnName("x_paid");
            entity.Property(e => e.XPaiddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("x_paiddate");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAi1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ai_s");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAgentrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_agentrefno");
            entity.Property(e => e.FAimblid).HasColumnName("f_aimblid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FDocpickupby)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_docpickupby");
            entity.Property(e => e.FDocpickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_docpickupdate");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("datetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(24)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FInvoiceto).HasColumnName("f_invoiceto");
            entity.Property(e => e.FItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itclass");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FManifestno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_manifestno");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_pickupdate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FReleasedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_released_by");
            entity.Property(e => e.FSmawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smawbno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FWhArrival)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_wh_arrival");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_d4");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxFlocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_flocation");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItcarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itcarrier");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxStoragedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_storagedate");
            entity.Property(e => e.XPaid).HasColumnName("x_paid");
            entity.Property(e => e.XPaiddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("x_paiddate");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAiC>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ai_c");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAgentrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_agentrefno");
            entity.Property(e => e.FAimblid).HasColumnName("f_aimblid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FDocpickupby)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_docpickupby");
            entity.Property(e => e.FDocpickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_docpickupdate");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("datetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(24)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FInvoiceto).HasColumnName("f_invoiceto");
            entity.Property(e => e.FItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itclass");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FManifestno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_manifestno");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_pickupdate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FReleasedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_released_by");
            entity.Property(e => e.FSmawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smawbno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FWhArrival)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_wh_arrival");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_d4");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxFlocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_flocation");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItcarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itcarrier");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxStoragedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_storagedate");
            entity.Property(e => e.XPaid).HasColumnName("x_paid");
            entity.Property(e => e.XPaiddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("x_paiddate");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAiU>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ai_u");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAgentrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_agentrefno");
            entity.Property(e => e.FAimblid).HasColumnName("f_aimblid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FDocpickupby)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_docpickupby");
            entity.Property(e => e.FDocpickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_docpickupdate");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("datetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(24)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FInvoiceto).HasColumnName("f_invoiceto");
            entity.Property(e => e.FItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itclass");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FManifestno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_manifestno");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_pickupdate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FReleasedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_released_by");
            entity.Property(e => e.FSmawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smawbno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FWhArrival)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_wh_arrival");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_d4");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxFlocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_flocation");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItcarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itcarrier");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxStoragedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_storagedate");
            entity.Property(e => e.XPaid).HasColumnName("x_paid");
            entity.Property(e => e.XPaiddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("x_paiddate");
        });

        modelBuilder.Entity<VAcmetrack2TracklistAium>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_ai_a");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAgentrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_agentrefno");
            entity.Property(e => e.FAimblid).HasColumnName("f_aimblid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FChgweight).HasColumnName("f_chgweight");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_dcode");
            entity.Property(e => e.FDefaultrate).HasColumnName("f_defaultrate");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FDocpickupby)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_docpickupby");
            entity.Property(e => e.FDocpickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_docpickupdate");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("datetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(24)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FFltno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_fltno");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGrossweight).HasColumnName("f_grossweight");
            entity.Property(e => e.FHawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hawbno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FInvoiceto).HasColumnName("f_invoiceto");
            entity.Property(e => e.FItclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itclass");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FLchgweight).HasColumnName("f_lchgweight");
            entity.Property(e => e.FLcode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_lcode");
            entity.Property(e => e.FLgrossweight).HasColumnName("f_lgrossweight");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FManifestno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_manifestno");
            entity.Property(e => e.FMark)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mark");
            entity.Property(e => e.FMawbno)
                .HasMaxLength(12)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mawbno");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPickupdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_pickupdate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPpcc)
                .HasMaxLength(2)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_ppcc");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FReleasedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_released_by");
            entity.Property(e => e.FSmawbno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smawbno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FWhArrival)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_wh_arrival");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(65)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_d4");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxFlocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_flocation");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItcarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itcarrier");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxStoragedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_storagedate");
            entity.Property(e => e.XPaid).HasColumnName("x_paid");
            entity.Property(e => e.XPaiddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("x_paiddate");
        });

        modelBuilder.Entity<VAcmetrack2TracklistC>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_c");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeedervessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_feedervessel");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_godate");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_lastfreeday");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.Fx3461Received)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_3461_received");
            entity.Property(e => e.Fx7501Received)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_7501_received");
            entity.Property(e => e.FxActualDeliveryDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_actual_delivery_date");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxClearport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_clearport");
            entity.Property(e => e.FxCname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cname");
            entity.Property(e => e.FxCommercialDocsReceived)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_commercial_docs_received");
            entity.Property(e => e.FxCylocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation");
            entity.Property(e => e.FxCylocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_contact");
            entity.Property(e => e.FxCylocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_phone");
            entity.Property(e => e.FxD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_d4");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDeliveryScheduledFor)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_delivery_scheduled_for");
            entity.Property(e => e.FxDoConfirmedReceivedByTrucker)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_do_confirmed_received_by_trucker");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxEntryDocsSentToBroker)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_entry_docs_sent_to_broker");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItemno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itemno");
            entity.Property(e => e.FxLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_lastfreeday");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(9)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOblcol)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_oblcol");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPodReceived)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_pod_received");
            entity.Property(e => e.FxPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
            entity.Property(e => e.FxSname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_sname");
            entity.Property(e => e.FxWho3461Received)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_3461_received");
            entity.Property(e => e.FxWho7501Received)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_7501_received");
            entity.Property(e => e.FxWhoActualDeliveryDate)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_actual_delivery_date");
            entity.Property(e => e.FxWhoCommercialDocsReceived)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_commercial_docs_received");
            entity.Property(e => e.FxWhoDeliveryScheduledFor)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_delivery_scheduled_for");
            entity.Property(e => e.FxWhoDoConfirmedReceivedByTrucker)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_do_confirmed_received_by_trucker");
            entity.Property(e => e.FxWhoEntryDocsSentToBroker)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_entry_docs_sent_to_broker");
            entity.Property(e => e.FxWhoPodReceived)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_pod_received");
        });

        modelBuilder.Entity<VAcmetrack2TracklistO>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_oe_s");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FBltype)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bltype");
            entity.Property(e => e.FBookingno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bookingno");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDestcountry)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_destcountry");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExpref)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_expref");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FOriginstate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_originstate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(40)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofdel");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofrec");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_refno");
            entity.Property(e => e.FSmblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smblno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FTranshipment)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_transhipment");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(9)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
        });

        modelBuilder.Entity<VAcmetrack2TracklistOe>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_oe");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FBltype)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bltype");
            entity.Property(e => e.FBookingno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bookingno");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDestcountry)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_destcountry");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FOriginstate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_originstate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(40)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofdel");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofrec");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_refno");
            entity.Property(e => e.FSmblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smblno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FTranshipment)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_transhipment");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(7)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
        });

        modelBuilder.Entity<VAcmetrack2TracklistOeA>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_oe_a");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FBltype)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bltype");
            entity.Property(e => e.FBookingno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bookingno");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDestcountry)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_destcountry");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExpref)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_expref");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FOriginstate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_originstate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(40)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofdel");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofrec");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_refno");
            entity.Property(e => e.FSmblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smblno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FTranshipment)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_transhipment");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(9)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
        });

        modelBuilder.Entity<VAcmetrack2TracklistOeC>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_oe_c");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FBltype)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bltype");
            entity.Property(e => e.FBookingno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bookingno");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDestcountry)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_destcountry");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExpref)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_expref");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FOriginstate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_originstate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(40)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofdel");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofrec");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_refno");
            entity.Property(e => e.FSmblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smblno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FTranshipment)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_transhipment");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(9)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
        });

        modelBuilder.Entity<VAcmetrack2TracklistOeU>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_oe_u");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FBltype)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bltype");
            entity.Property(e => e.FBookingno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bookingno");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDestcountry)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_destcountry");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FExpref)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_expref");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOomblid).HasColumnName("f_oomblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FOriginstate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_originstate");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPlofdel)
                .HasMaxLength(40)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofdel");
            entity.Property(e => e.FPlofrec)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_plofrec");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_refno");
            entity.Property(e => e.FSmblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_smblno");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FTranshipment)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_transhipment");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(9)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
        });

        modelBuilder.Entity<VAcmetrack2TracklistU>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_u");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeedervessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_feedervessel");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_godate");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_lastfreeday");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.Fx3461Received)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_3461_received");
            entity.Property(e => e.Fx7501Received)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_7501_received");
            entity.Property(e => e.FxActualDeliveryDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_actual_delivery_date");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxClearport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_clearport");
            entity.Property(e => e.FxCname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cname");
            entity.Property(e => e.FxCommercialDocsReceived)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_commercial_docs_received");
            entity.Property(e => e.FxCylocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation");
            entity.Property(e => e.FxCylocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_contact");
            entity.Property(e => e.FxCylocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_phone");
            entity.Property(e => e.FxD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_d4");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDeliveryScheduledFor)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_delivery_scheduled_for");
            entity.Property(e => e.FxDoConfirmedReceivedByTrucker)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_do_confirmed_received_by_trucker");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxEntryDocsSentToBroker)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_entry_docs_sent_to_broker");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItemno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itemno");
            entity.Property(e => e.FxLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_lastfreeday");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(9)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOblcol)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_oblcol");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPodReceived)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_pod_received");
            entity.Property(e => e.FxPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
            entity.Property(e => e.FxSname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_sname");
            entity.Property(e => e.FxWho3461Received)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_3461_received");
            entity.Property(e => e.FxWho7501Received)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_7501_received");
            entity.Property(e => e.FxWhoActualDeliveryDate)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_actual_delivery_date");
            entity.Property(e => e.FxWhoCommercialDocsReceived)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_commercial_docs_received");
            entity.Property(e => e.FxWhoDeliveryScheduledFor)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_delivery_scheduled_for");
            entity.Property(e => e.FxWhoDoConfirmedReceivedByTrucker)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_do_confirmed_received_by_trucker");
            entity.Property(e => e.FxWhoEntryDocsSentToBroker)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_entry_docs_sent_to_broker");
            entity.Property(e => e.FxWhoPodReceived)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_pod_received");
        });

        modelBuilder.Entity<VAcmetrack2TracklistWhr>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_whr_s");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FBookno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_BOOKNO");
            entity.Property(e => e.FCheckNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_CheckNo");
            entity.Property(e => e.FCneeName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_CneeName");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FConsignee).HasColumnName("F_Consignee");
            entity.Property(e => e.FDcarrier)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_DCarrier");
            entity.Property(e => e.FDeliveredBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_DeliveredBy");
            entity.Property(e => e.FHazGoods)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_HazGoods");
            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FIe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_IE");
            entity.Property(e => e.FIpiwrno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_IPIWRNO");
            entity.Property(e => e.FLc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_LC");
            entity.Property(e => e.FLocation)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Location");
            entity.Property(e => e.FMaker)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Maker");
            entity.Property(e => e.FMarking)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_MARKING");
            entity.Property(e => e.FPod)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_POD");
            entity.Property(e => e.FPol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_POL");
            entity.Property(e => e.FPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_PONo");
            entity.Property(e => e.FProno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_PRONO");
            entity.Property(e => e.FReceivedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_ReceivedBy");
            entity.Property(e => e.FReceivedDate)
                .HasColumnType("datetime")
                .HasColumnName("F_ReceivedDate");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FRemark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FReturnCargo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_ReturnCargo");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FShipperName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_ShipperName");
            entity.Property(e => e.FSignDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_SignDate");
            entity.Property(e => e.FTruckBlno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_TruckBLNo");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxProgress)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_progress");
            entity.Property(e => e.FxTrackType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_trackType");
        });

        modelBuilder.Entity<VAcmetrack2TracklistWhrC>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_whr_c");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAmount).HasColumnName("F_Amount");
            entity.Property(e => e.FBookno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_BOOKNO");
            entity.Property(e => e.FCheckNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_CheckNo");
            entity.Property(e => e.FCneeName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_CneeName");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Commodity");
            entity.Property(e => e.FConsignee).HasColumnName("F_Consignee");
            entity.Property(e => e.FDcarrier)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_DCarrier");
            entity.Property(e => e.FDeliveredBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_DeliveredBy");
            entity.Property(e => e.FHazGoods)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_HazGoods");
            entity.Property(e => e.FId).HasColumnName("F_ID");
            entity.Property(e => e.FIe)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_IE");
            entity.Property(e => e.FIpiwrno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_IPIWRNO");
            entity.Property(e => e.FLc)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_LC");
            entity.Property(e => e.FLocation)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Location");
            entity.Property(e => e.FMaker)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Maker");
            entity.Property(e => e.FMarking)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_MARKING");
            entity.Property(e => e.FPod)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_POD");
            entity.Property(e => e.FPol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_POL");
            entity.Property(e => e.FPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_PONo");
            entity.Property(e => e.FProno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_PRONO");
            entity.Property(e => e.FReceivedBy)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_ReceivedBy");
            entity.Property(e => e.FReceivedDate)
                .HasColumnType("datetime")
                .HasColumnName("F_ReceivedDate");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FRemark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_Remark");
            entity.Property(e => e.FReturnCargo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_ReturnCargo");
            entity.Property(e => e.FShipper).HasColumnName("F_Shipper");
            entity.Property(e => e.FShipperName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_ShipperName");
            entity.Property(e => e.FSignDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_SignDate");
            entity.Property(e => e.FTruckBlno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("F_TruckBLNo");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1Date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxProgress)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_progress");
            entity.Property(e => e.FxTrackType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_trackType");
        });

        modelBuilder.Entity<VAcmetrack2Tracklistum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_acmetrack2_tracklist_a");

            entity.Property(e => e.FAcmeid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_acmeid");
            entity.Property(e => e.FAmslinkid).HasColumnName("f_amslinkid");
            entity.Property(e => e.FBname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_bname");
            entity.Property(e => e.FCbm).HasColumnName("f_cbm");
            entity.Property(e => e.FCleardate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_cleardate");
            entity.Property(e => e.FCname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_cname");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_commodity");
            entity.Property(e => e.FCustomer).HasColumnName("f_customer");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_custrefno");
            entity.Property(e => e.FDcode).HasColumnName("f_dcode");
            entity.Property(e => e.FDescription)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_description");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeedervessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_feedervessel");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FForeigndest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_foreigndest");
            entity.Property(e => e.FGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_godate");
            entity.Property(e => e.FHblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_hblno");
            entity.Property(e => e.FId).HasColumnName("f_id");
            entity.Property(e => e.FImemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_imemo");
            entity.Property(e => e.FItdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_itdate");
            entity.Property(e => e.FItno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itno");
            entity.Property(e => e.FItplace)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_itplace");
            entity.Property(e => e.FIuserhdid).HasColumnName("f_iuserhdid");
            entity.Property(e => e.FKgs).HasColumnName("f_kgs");
            entity.Property(e => e.FLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_lastfreeday");
            entity.Property(e => e.FLbs).HasColumnName("f_lbs");
            entity.Property(e => e.FLcode).HasColumnName("f_lcode");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_mblno");
            entity.Property(e => e.FMovetype)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_movetype");
            entity.Property(e => e.FNname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_nname");
            entity.Property(e => e.FOimblid).HasColumnName("f_oimblid");
            entity.Property(e => e.FOperator)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_operator");
            entity.Property(e => e.FPkgs).HasColumnName("f_pkgs");
            entity.Property(e => e.FPmemo)
                .HasMaxLength(800)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_pmemo");
            entity.Property(e => e.FPunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_punit");
            entity.Property(e => e.FRlsdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_rlsdate");
            entity.Property(e => e.FSelectcontainer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_selectcontainer");
            entity.Property(e => e.FSname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_sname");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FUsername)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_username");
            entity.Property(e => e.FVessel)
                .HasMaxLength(25)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_vessel");
            entity.Property(e => e.FVoyage)
                .HasMaxLength(15)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("f_voyage");
            entity.Property(e => e.Fx3461Received)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_3461_received");
            entity.Property(e => e.Fx7501Received)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_7501_received");
            entity.Property(e => e.FxActualDeliveryDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_actual_delivery_date");
            entity.Property(e => e.FxAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent");
            entity.Property(e => e.FxAgentContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_contact");
            entity.Property(e => e.FxAgentPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_agent_phone");
            entity.Property(e => e.FxBranch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch");
            entity.Property(e => e.FxBranchContact)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_contact");
            entity.Property(e => e.FxBranchPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_branch_phone");
            entity.Property(e => e.FxC2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c2");
            entity.Property(e => e.FxC4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_c4");
            entity.Property(e => e.FxCarrier)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_carrier");
            entity.Property(e => e.FxCfslocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation");
            entity.Property(e => e.FxCfslocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_contact");
            entity.Property(e => e.FxCfslocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cfslocation_phone");
            entity.Property(e => e.FxClearport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_clearport");
            entity.Property(e => e.FxCname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cname");
            entity.Property(e => e.FxCommercialDocsReceived)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_commercial_docs_received");
            entity.Property(e => e.FxCylocation)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation");
            entity.Property(e => e.FxCylocationContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_contact");
            entity.Property(e => e.FxCylocationPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_cylocation_phone");
            entity.Property(e => e.FxD4)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_d4");
            entity.Property(e => e.FxDatabase)
                .HasMaxLength(4)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_database");
            entity.Property(e => e.FxDcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_dcode");
            entity.Property(e => e.FxDeliveryScheduledFor)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_delivery_scheduled_for");
            entity.Property(e => e.FxDoConfirmedReceivedByTrucker)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_do_confirmed_received_by_trucker");
            entity.Property(e => e.FxDoorDelivEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_door_deliv_eta");
            entity.Property(e => e.FxDoorDelivLoc)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_door_deliv_loc");
            entity.Property(e => e.FxEntryDocsSentToBroker)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_entry_docs_sent_to_broker");
            entity.Property(e => e.FxFetchid).HasColumnName("fx_fetchid");
            entity.Property(e => e.FxGodate)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_godate");
            entity.Property(e => e.FxInvoiceamt).HasColumnName("fx_invoiceamt");
            entity.Property(e => e.FxItemno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_itemno");
            entity.Property(e => e.FxLastfreeday)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_lastfreeday");
            entity.Property(e => e.FxLclfcl)
                .HasMaxLength(9)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lclfcl");
            entity.Property(e => e.FxLcode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_lcode");
            entity.Property(e => e.FxOblcol)
                .HasMaxLength(3)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_oblcol");
            entity.Property(e => e.FxPaidamt).HasColumnName("fx_paidamt");
            entity.Property(e => e.FxPodReceived)
                .HasColumnType("smalldatetime")
                .HasColumnName("fx_pod_received");
            entity.Property(e => e.FxPono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_pono");
            entity.Property(e => e.FxSname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_sname");
            entity.Property(e => e.FxWho3461Received)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_3461_received");
            entity.Property(e => e.FxWho7501Received)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_7501_received");
            entity.Property(e => e.FxWhoActualDeliveryDate)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_actual_delivery_date");
            entity.Property(e => e.FxWhoCommercialDocsReceived)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_commercial_docs_received");
            entity.Property(e => e.FxWhoDeliveryScheduledFor)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_delivery_scheduled_for");
            entity.Property(e => e.FxWhoDoConfirmedReceivedByTrucker)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_do_confirmed_received_by_trucker");
            entity.Property(e => e.FxWhoEntryDocsSentToBroker)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_entry_docs_sent_to_broker");
            entity.Property(e => e.FxWhoPodReceived)
                .HasMaxLength(250)
                .IsUnicode(false)
                .UseCollation("Korean_Wansung_CI_AS")
                .HasColumnName("fx_who_pod_received");
        });

        modelBuilder.Entity<VAp>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_AP");

            entity.Property(e => e.FBlno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_BLNo");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_CURRENCY");
            entity.Property(e => e.FDescript)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_Descript");
            entity.Property(e => e.FDueDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_DueDate");
            entity.Property(e => e.FEhblno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("F_EHBLNo");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("F_ID");
            entity.Property(e => e.FInvoiceAmt).HasColumnName("F_InvoiceAmt");
            entity.Property(e => e.FInvoiceNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("F_InvoiceNo");
            entity.Property(e => e.FPaidAmt).HasColumnName("F_PaidAmt");
            entity.Property(e => e.FPayTo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_PayTo");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FSrefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_SREFNO");
            entity.Property(e => e.FType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Type");
        });

        modelBuilder.Entity<VArcollect>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_ARCOLLECT");

            entity.Property(e => e.Curdueinvcnt).HasColumnName("CURDUEINVCNT");
            entity.Property(e => e.F15).HasColumnName("F_15");
            entity.Property(e => e.F30).HasColumnName("F_30");
            entity.Property(e => e.F45).HasColumnName("F_45");
            entity.Property(e => e.F60).HasColumnName("F_60");
            entity.Property(e => e.F90).HasColumnName("F_90");
            entity.Property(e => e.FAge).HasColumnName("F_AGE");
            entity.Property(e => e.FBalance).HasColumnName("F_BALANCE");
            entity.Property(e => e.FCheckno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_CHECKNO");
            entity.Property(e => e.FContact)
                .HasMaxLength(50)
                .HasColumnName("F_CONTACT");
            entity.Property(e => e.FCurr).HasColumnName("F_CURR");
            entity.Property(e => e.FFollowup)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_FOLLOWUP");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("F_ID");
            entity.Property(e => e.FLastpaidamt).HasColumnName("F_LASTPAIDAMT");
            entity.Property(e => e.FLastpaiddate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LASTPAIDDATE");
            entity.Property(e => e.FOver90).HasColumnName("F_OVER90");
            entity.Property(e => e.FPastdue).HasColumnName("F_PASTDUE");
            entity.Property(e => e.FPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_PHONE");
            entity.Property(e => e.FSmanid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_SMANID");
            entity.Property(e => e.FSname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_SNAME");
            entity.Property(e => e.FTerms).HasColumnName("F_TERMS");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_TITLE");
            entity.Property(e => e.Pastdueinvcnt).HasColumnName("PASTDUEINVCNT");
        });

        modelBuilder.Entity<VBlrelation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_BLRelation");

            entity.Property(e => e.FMblid).HasColumnName("F_MBLID");
            entity.Property(e => e.FMtbname)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("F_MTBName");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("F_TBName");
        });

        modelBuilder.Entity<VBlsumm>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_BLSUMM");

            entity.Property(e => e.FAgentRefNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_AgentRefNo");
            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("F_BLNO");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Branch");
            entity.Property(e => e.FCustomer).HasColumnName("F_CUSTOMER");
            entity.Property(e => e.FEhblno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("F_EHBLNO");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FMblid).HasColumnName("F_MBLID");
            entity.Property(e => e.FMblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_MBLNo");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FSmanId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_SManID");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_TBName");
        });

        modelBuilder.Entity<VCMemo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_C_Memo");

            entity.Property(e => e.Cid).HasColumnName("cid");
            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("f_blno");
            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasColumnName("f_contents");
            entity.Property(e => e.FMemoid).HasColumnName("f_memoid");
            entity.Property(e => e.FTbid).HasColumnName("f_tbid");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("f_tbname");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_title");
            entity.Property(e => e.FType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("f_type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u1id");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u2date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u2id");
        });

        modelBuilder.Entity<VCrdb>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_CRDB");

            entity.Property(e => e.FAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_Agent");
            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("F_BLNo");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCrdbno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_CRDBNO");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_CURRENCY");
            entity.Property(e => e.FEhblno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("F_EHBLNo");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("F_ID");
            entity.Property(e => e.FPaidAmt).HasColumnName("F_PaidAmt");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FSettled)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_Settled");
            entity.Property(e => e.FSrefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_SREFNO");
            entity.Property(e => e.FTotal).HasColumnName("F_Total");
            entity.Property(e => e.FType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Type");
            entity.Property(e => e.FYourref)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("F_YOURREF");
        });

        modelBuilder.Entity<VCustomerBalance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_CustomerBalance");

            entity.Property(e => e.FAihlastActDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AIHLastActDate");
            entity.Property(e => e.FAohlastActDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_AOHLastActDate");
            entity.Property(e => e.FAp).HasColumnName("F_AP");
            entity.Property(e => e.FAr).HasColumnName("F_AR");
            entity.Property(e => e.FBalance).HasColumnName("F_Balance");
            entity.Property(e => e.FCrDr).HasColumnName("F_CrDr");
            entity.Property(e => e.FCreditlimit).HasColumnName("f_creditlimit");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Currency");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("f_id");
            entity.Property(e => e.FLastDepositAmount).HasColumnName("F_LastDepositAmount");
            entity.Property(e => e.FLastDepositDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LastDepositDate");
            entity.Property(e => e.FLastDepositId).HasColumnName("F_LastDepositID");
            entity.Property(e => e.FLastPayAmount).HasColumnName("F_LastPayAmount");
            entity.Property(e => e.FLastPayDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LastPayDate");
            entity.Property(e => e.FLastPayId)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_LastPayID");
            entity.Property(e => e.FOihlastActDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_OIHLastActDate");
            entity.Property(e => e.FOohlastActDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_OOHLastActDate");
            entity.Property(e => e.FSmanid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_smanid");
            entity.Property(e => e.FSname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_sname");
        });

        modelBuilder.Entity<VDepositj>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_DEPOSITJ");

            entity.Property(e => e.FBillto).HasColumnName("F_Billto");
            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("F_BLNo");
            entity.Property(e => e.FDescription)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_Description");
            entity.Property(e => e.FGlno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_GLNo");
            entity.Property(e => e.FInvAmt).HasColumnName("F_InvAmt");
            entity.Property(e => e.FInvDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_InvDate");
            entity.Property(e => e.FInvNo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("F_InvNo");
            entity.Property(e => e.FPaidAmt).HasColumnName("F_PaidAmt");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_REFNO");
            entity.Property(e => e.FStbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_STBName");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("F_TBName");
        });

        modelBuilder.Entity<VHMemo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_H_Memo");

            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("f_blno");
            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasColumnName("f_contents");
            entity.Property(e => e.FMemoid).HasColumnName("f_memoid");
            entity.Property(e => e.FTbid).HasColumnName("f_tbid");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("f_tbname");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_title");
            entity.Property(e => e.FType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("f_type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u1id");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u2date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u2id");
            entity.Property(e => e.Hid).HasColumnName("hid");
        });

        modelBuilder.Entity<VInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_inventory");

            entity.Property(e => e.Allpcs).HasColumnName("allpcs");
            entity.Property(e => e.Allqty).HasColumnName("allqty");
            entity.Property(e => e.AvailQty).HasColumnName("AvailQTY");
            entity.Property(e => e.FBoxunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_boxunit");
            entity.Property(e => e.FCenterNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_center_no");
            entity.Property(e => e.FCftperbox).HasColumnName("f_cftperbox");
            entity.Property(e => e.FDlocation)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_Dlocation");
            entity.Property(e => e.FHeight).HasColumnName("f_height");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("f_id");
            entity.Property(e => e.FItemdescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_itemdescription");
            entity.Property(e => e.FItemno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("f_itemno");
            entity.Property(e => e.FLength).HasColumnName("f_length");
            entity.Property(e => e.FPcsperbox).HasColumnName("f_pcsperbox");
            entity.Property(e => e.FPimslinkid).HasColumnName("f_pimslinkid");
            entity.Property(e => e.FUpccode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("f_upccode");
            entity.Property(e => e.FWidth).HasColumnName("f_width");
            entity.Property(e => e.FWtperbox).HasColumnName("f_wtperbox");
        });

        modelBuilder.Entity<VInventoryByLoc>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_inventoryByLoc");

            entity.Property(e => e.Allpcs).HasColumnName("allpcs");
            entity.Property(e => e.Allqty).HasColumnName("allqty");
            entity.Property(e => e.AvailQty).HasColumnName("AvailQTY");
            entity.Property(e => e.FBoxunit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_boxunit");
            entity.Property(e => e.FCenterNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_center_no");
            entity.Property(e => e.FCftperbox).HasColumnName("f_cftperbox");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("f_id");
            entity.Property(e => e.FItemdescription)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_itemdescription");
            entity.Property(e => e.FItemno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("f_itemno");
            entity.Property(e => e.FLocation)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_location");
            entity.Property(e => e.FPcsperbox).HasColumnName("f_pcsperbox");
            entity.Property(e => e.FUpccode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("f_upccode");
            entity.Property(e => e.FWtperbox).HasColumnName("f_wtperbox");
        });

        modelBuilder.Entity<VInvo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_INVO");

            entity.Property(e => e.FBlno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_BLNo");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_CURRENCY");
            entity.Property(e => e.FEhblno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("F_EHBLNo");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("F_ID");
            entity.Property(e => e.FInvoiceAmt).HasColumnName("F_InvoiceAmt");
            entity.Property(e => e.FInvoiceNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_InvoiceNo");
            entity.Property(e => e.FPaidAmt).HasColumnName("F_PaidAmt");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FSname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_SName");
            entity.Property(e => e.FSrefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_SREFNO");
            entity.Property(e => e.FType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Type");
            entity.Property(e => e.FYourref)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_YOURREF");
            entity.Property(e => e.Sman)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SMAN");
        });

        modelBuilder.Entity<VMAimemo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_M_AIMemo");

            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("f_blno");
            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasColumnName("f_contents");
            entity.Property(e => e.FMemoid).HasColumnName("f_memoid");
            entity.Property(e => e.FTbid).HasColumnName("f_tbid");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("f_tbname");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_title");
            entity.Property(e => e.FType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("f_type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u1id");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u2date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u2id");
            entity.Property(e => e.Mid).HasColumnName("mid");
        });

        modelBuilder.Entity<VMAomemo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_M_AOMemo");

            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("f_blno");
            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasColumnName("f_contents");
            entity.Property(e => e.FMemoid).HasColumnName("f_memoid");
            entity.Property(e => e.FTbid).HasColumnName("f_tbid");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("f_tbname");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_title");
            entity.Property(e => e.FType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("f_type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u1id");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u2date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u2id");
            entity.Property(e => e.Mid).HasColumnName("mid");
        });

        modelBuilder.Entity<VMMemo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_M_Memo");

            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("f_blno");
            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasColumnName("f_contents");
            entity.Property(e => e.FMemoid).HasColumnName("f_memoid");
            entity.Property(e => e.FTbid).HasColumnName("f_tbid");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("f_tbname");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_title");
            entity.Property(e => e.FType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("f_type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u1id");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u2date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u2id");
            entity.Property(e => e.Mid).HasColumnName("mid");
        });

        modelBuilder.Entity<VMOimemo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_M_OIMemo");

            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("f_blno");
            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasColumnName("f_contents");
            entity.Property(e => e.FMemoid).HasColumnName("f_memoid");
            entity.Property(e => e.FTbid).HasColumnName("f_tbid");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("f_tbname");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_title");
            entity.Property(e => e.FType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("f_type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u1id");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u2date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u2id");
            entity.Property(e => e.Mid).HasColumnName("mid");
        });

        modelBuilder.Entity<VMOomemo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_M_OOMemo");

            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("f_blno");
            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasColumnName("f_contents");
            entity.Property(e => e.FMemoid).HasColumnName("f_memoid");
            entity.Property(e => e.FTbid).HasColumnName("f_tbid");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("f_tbname");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_title");
            entity.Property(e => e.FType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("f_type");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u1date");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u1id");
            entity.Property(e => e.FU2date)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_u2date");
            entity.Property(e => e.FU2id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("f_u2id");
            entity.Property(e => e.Mid).HasColumnName("mid");
        });

        modelBuilder.Entity<VMemoAll>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_MemoAll");

            entity.Property(e => e.FContents)
                .HasMaxLength(3500)
                .HasColumnName("F_CONTENTS");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("F_ID");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_TBNAME");
            entity.Property(e => e.FTitle)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_TITLE");
            entity.Property(e => e.FU1date)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_U1DATE");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_U1ID");
            entity.Property(e => e.Refno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REFNO");
        });

        modelBuilder.Entity<VNewcrdb>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_NEWCRDB");

            entity.Property(e => e.FAgent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_Agent");
            entity.Property(e => e.FBlno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("F_BLNo");
            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCrdbno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_CRDBNO");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_CURRENCY");
            entity.Property(e => e.FEhblno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("F_EHBLNo");
            entity.Property(e => e.FEta)
                .HasColumnType("datetime")
                .HasColumnName("F_ETA");
            entity.Property(e => e.FEtd)
                .HasColumnType("datetime")
                .HasColumnName("F_ETD");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("F_ID");
            entity.Property(e => e.FInvoicedate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_INVOICEDATE");
            entity.Property(e => e.FPaidAmt).HasColumnName("F_PaidAmt");
            entity.Property(e => e.FPostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_PostDate");
            entity.Property(e => e.FRefNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_RefNo");
            entity.Property(e => e.FSettled)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_Settled");
            entity.Property(e => e.FSrefno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("F_SREFNO");
            entity.Property(e => e.FTotal).HasColumnName("F_Total");
            entity.Property(e => e.FType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Type");
            entity.Property(e => e.FU1id)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FYourref)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("F_YOURREF");
        });

        modelBuilder.Entity<VOimTeu>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_OIM_TEU");

            entity.Property(e => e.Doordelivery)
                .HasMaxLength(3500)
                .IsUnicode(false)
                .HasColumnName("doordelivery");
            entity.Property(e => e.F20).HasColumnName("F_20");
            entity.Property(e => e.F40).HasColumnName("F_40");
            entity.Property(e => e.F40h).HasColumnName("F_40H");
            entity.Property(e => e.F45).HasColumnName("F_45");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_discharge");
            entity.Property(e => e.FEta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_eta");
            entity.Property(e => e.FEtd)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_etd");
            entity.Property(e => e.FFeta)
                .HasColumnType("smalldatetime")
                .HasColumnName("f_feta");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("f_finaldest");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_loadingport");
            entity.Property(e => e.FMcommodity)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("f_mcommodity");
            entity.Property(e => e.FSname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("f_sname");
            entity.Property(e => e.FSvccno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("f_svccno");
            entity.Property(e => e.FTeu)
                .HasColumnType("numeric(38, 3)")
                .HasColumnName("F_TEU");
            entity.Property(e => e.Hcnt).HasColumnName("HCNT");
        });

        modelBuilder.Entity<VProfitH>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_PROFIT_H");

            entity.Property(e => e.FAp).HasColumnName("F_AP");
            entity.Property(e => e.FAr).HasColumnName("F_AR");
            entity.Property(e => e.FArpaid).HasColumnName("F_ARPaid");
            entity.Property(e => e.FCrDr).HasColumnName("F_CrDr");
            entity.Property(e => e.FCrDrP).HasColumnName("F_CrDrP");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Currency");
            entity.Property(e => e.FHouseTotal).HasColumnName("F_HouseTotal");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_TBName");
        });

        modelBuilder.Entity<VProfitHouse>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_PROFIT_House");

            entity.Property(e => e.FAp).HasColumnName("F_AP");
            entity.Property(e => e.FAr).HasColumnName("F_AR");
            entity.Property(e => e.FArpaid).HasColumnName("F_ARPaid");
            entity.Property(e => e.FCrDr).HasColumnName("F_CrDr");
            entity.Property(e => e.FCrDrP).HasColumnName("F_CrDrP");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Currency");
            entity.Property(e => e.FHouseTotal).HasColumnName("F_HouseTotal");
            entity.Property(e => e.FMhshare).HasColumnName("F_MHShare");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_TBName");
        });

        modelBuilder.Entity<VProfitHwt>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Profit_Hwt");

            entity.Property(e => e.FHcbm).HasColumnName("F_HCBM");
            entity.Property(e => e.FHcbmp).HasColumnName("F_HCBMP");
            entity.Property(e => e.FMblid).HasColumnName("F_MBLID");
            entity.Property(e => e.FMtbname)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("F_MTBName");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("F_TBName");
        });

        modelBuilder.Entity<VProfitM>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Profit_M");

            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Currency");
            entity.Property(e => e.FMap).HasColumnName("F_MAP");
            entity.Property(e => e.FMar).HasColumnName("F_MAR");
            entity.Property(e => e.FMasterTotal).HasColumnName("F_MasterTotal");
            entity.Property(e => e.FMmCrDr).HasColumnName("F_MmCrDr");
            entity.Property(e => e.FMmCrDrP).HasColumnName("F_MmCrDrP");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_TBNAME");
        });

        modelBuilder.Entity<VProfitMaster>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_PROFIT_Master");

            entity.Property(e => e.FAp).HasColumnName("F_AP");
            entity.Property(e => e.FAr).HasColumnName("F_AR");
            entity.Property(e => e.FArpaid).HasColumnName("F_ARPaid");
            entity.Property(e => e.FCrDr).HasColumnName("F_CrDr");
            entity.Property(e => e.FCurrency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_Currency");
            entity.Property(e => e.FMasterTotal).HasColumnName("F_MasterTotal");
            entity.Property(e => e.FTbid).HasColumnName("F_TBID");
            entity.Property(e => e.FTbname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_TBNAME");
        });

        modelBuilder.Entity<VProfitMwt>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Profit_Mwt");

            entity.Property(e => e.FMcbm).HasColumnName("F_MCBM");
            entity.Property(e => e.FMcbmp).HasColumnName("F_MCBMP");
            entity.Property(e => e.FTbid).HasColumnName("F_TBid");
            entity.Property(e => e.FTbname)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("F_TBName");
        });

        modelBuilder.Entity<VSlipComName>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SlipComName");

            entity.Property(e => e.FComName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("F_ComName");
            entity.Property(e => e.FSlipId).HasColumnName("F_SlipID");
        });

        modelBuilder.Entity<VSlipComNameEx>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SlipComNameEx");

            entity.Property(e => e.FComName)
                .HasMaxLength(47)
                .IsUnicode(false)
                .HasColumnName("F_ComName");
            entity.Property(e => e.FSlipId).HasColumnName("F_SlipID");
        });

        modelBuilder.Entity<VWrmmain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_WRMMAIN");

            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FClosedby)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_CLOSEDBY");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_COMMODITY");
            entity.Property(e => e.FCustomer).HasColumnName("F_CUSTOMER");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_CUSTREFNO");
            entity.Property(e => e.FDcode).HasColumnName("F_DCODE");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_DISCHARGE");
            entity.Property(e => e.FEta).HasColumnName("F_ETA");
            entity.Property(e => e.FEtd).HasColumnName("F_ETD");
            entity.Property(e => e.FFcode).HasColumnName("F_FCODE");
            entity.Property(e => e.FFeta).HasColumnName("F_FETA");
            entity.Property(e => e.FFileclosed).HasColumnName("F_FILECLOSED");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_FINALDEST");
            entity.Property(e => e.FHblno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_HBLNO");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("F_ID");
            entity.Property(e => e.FImemo)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("F_IMEMO");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLcode).HasColumnName("F_LCODE");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_LOADINGPORT");
            entity.Property(e => e.FMblno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_MBLNO");
            entity.Property(e => e.FPkgs).HasColumnName("F_PKGS");
            entity.Property(e => e.FPostdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_POSTDATE");
            entity.Property(e => e.FPunit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_PUNIT");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_REFNO");
            entity.Property(e => e.FSmanid)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_SMANID");
            entity.Property(e => e.FType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_TYPE");
            entity.Property(e => e.FU1date).HasColumnName("F_U1DATE");
            entity.Property(e => e.FU1id)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date).HasColumnName("F_U2DATE");
            entity.Property(e => e.FU2id)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVessel)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_VESSEL");
        });

        modelBuilder.Entity<VWsmmain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_WSMMAIN");

            entity.Property(e => e.FBranch)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_BRANCH");
            entity.Property(e => e.FCbm).HasColumnName("F_CBM");
            entity.Property(e => e.FClosedby)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_CLOSEDBY");
            entity.Property(e => e.FCommodity)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_COMMODITY");
            entity.Property(e => e.FCustomer).HasColumnName("F_CUSTOMER");
            entity.Property(e => e.FCustrefno)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("F_CUSTREFNO");
            entity.Property(e => e.FDcode).HasColumnName("F_DCODE");
            entity.Property(e => e.FDischarge)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_DISCHARGE");
            entity.Property(e => e.FEta).HasColumnName("F_ETA");
            entity.Property(e => e.FEtd).HasColumnName("F_ETD");
            entity.Property(e => e.FFcode).HasColumnName("F_FCODE");
            entity.Property(e => e.FFeta).HasColumnName("F_FETA");
            entity.Property(e => e.FFileclosed).HasColumnName("F_FILECLOSED");
            entity.Property(e => e.FFinaldest)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_FINALDEST");
            entity.Property(e => e.FHblno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_HBLNO");
            entity.Property(e => e.FId)
                .ValueGeneratedOnAdd()
                .HasColumnName("F_ID");
            entity.Property(e => e.FImemo)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("F_IMEMO");
            entity.Property(e => e.FKgs).HasColumnName("F_KGS");
            entity.Property(e => e.FLcode).HasColumnName("F_LCODE");
            entity.Property(e => e.FLoadingport)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_LOADINGPORT");
            entity.Property(e => e.FMblno)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_MBLNO");
            entity.Property(e => e.FPkgs).HasColumnName("F_PKGS");
            entity.Property(e => e.FPostdate)
                .HasColumnType("smalldatetime")
                .HasColumnName("F_POSTDATE");
            entity.Property(e => e.FPunit)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_PUNIT");
            entity.Property(e => e.FRefno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("F_REFNO");
            entity.Property(e => e.FSmanid)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("F_SMANID");
            entity.Property(e => e.FType)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("F_TYPE");
            entity.Property(e => e.FU1date).HasColumnName("F_U1DATE");
            entity.Property(e => e.FU1id)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_U1ID");
            entity.Property(e => e.FU2date).HasColumnName("F_U2DATE");
            entity.Property(e => e.FU2id)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_U2ID");
            entity.Property(e => e.FVessel)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("F_VESSEL");
        });

        modelBuilder.Entity<VwaccountsReceivable>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VWAccountsReceivable");

            entity.Property(e => e.CompanyName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.InvoicePostDate).HasColumnType("smalldatetime");
            entity.Property(e => e.Mblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MBLNo");
            entity.Property(e => e.MblpostDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("MBLPostDate");
            entity.Property(e => e.MoveType)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.PostDate).HasColumnType("smalldatetime");
            entity.Property(e => e.RefNo)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Vwfreight>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VWFreight");

            entity.Property(e => e.FreightType)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Hblno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("HBLNo");
            entity.Property(e => e.Mblno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MBLNo");
            entity.Property(e => e.RefNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Route)
                .HasMaxLength(104)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
