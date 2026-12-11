using System.Buffers.Binary;
using System.Text;

static class LegacyWorkbookChecks
{
    public static void Run(Action<bool,string> check)
    {
        using var book = CreateWorkbook();
        check(OceanMblExtraction.LegacySignature(book.ToArray()), "OLE XLS signature accepted.");
        var text = OceanMblExtraction.Workbook(book, true);
        check(text.Contains("MBL TEST") && text.Contains("42") && text.Contains("2025-12-09") && text.Contains("WORKSHEET"), "Binary XLS text, numeric cells, dates and sheet boundaries survive extraction.");
        check(!OceanMblExtraction.LegacySignature("%PDF-"u8), "Renamed non-workbook content is not XLS.");
        using var broken = new MemoryStream(Convert.FromHexString("D0CF11E0A1B11AE1"));
        try { OceanMblExtraction.Workbook(broken, true); throw new Exception("Truncated XLS accepted."); }
        catch (InvalidDataException) { }
        check(true, "Malformed XLS is reported as a workbook validation error.");
    }

    // Small BIFF8 workbook in a real OLE compound file; no Excel process or
    // workbook-writing dependency is needed for the parser integration check.
    public static MemoryStream CreateWorkbook()
    {
        byte[] Record(ushort id, Action<BinaryWriter> write) {
            using var payload = new MemoryStream(); using (var writer = new BinaryWriter(payload, Encoding.Unicode, true)) write(writer);
            using var stream = new MemoryStream(); using var output = new BinaryWriter(stream);
            output.Write(id); output.Write((ushort)payload.Length); output.Write(payload.ToArray()); return stream.ToArray();
        }
        byte[] Bof(ushort kind) => Record(0x0809, w => { w.Write((ushort)0x0600); w.Write(kind); w.Write((ushort)0x0DBB); w.Write((ushort)1997); w.Write(0u); w.Write(6u); });
        var eof = Record(0x000A, _ => {});
        var sheetName = Encoding.ASCII.GetBytes("Sheet1");
        byte[] Xf(ushort format) => Record(0x00E0, w => { w.Write((ushort)0); w.Write(format); w.Write(new byte[16]); });
        var globals = Bof(5).Concat(Xf(0)).Concat(Xf(14)).ToArray();
        var sheetStart = globals.Length + 4 + 8 + sheetName.Length + eof.Length;
        var boundsheet = Record(0x0085, w => { w.Write(sheetStart); w.Write((byte)0); w.Write((byte)0); w.Write((byte)sheetName.Length); w.Write((byte)0); w.Write(sheetName); });
        var label = Record(0x0204, w => { w.Write((ushort)0); w.Write((ushort)0); w.Write((ushort)0); w.Write((ushort)8); w.Write((byte)0); w.Write(Encoding.ASCII.GetBytes("MBL TEST")); });
        var number = Record(0x0203, w => { w.Write((ushort)0); w.Write((ushort)1); w.Write((ushort)0); w.Write(42d); });
        var date = Record(0x0203, w => { w.Write((ushort)0); w.Write((ushort)2); w.Write((ushort)1); w.Write(46000d); });
        var workbook = globals.Concat(boundsheet).Concat(eof).Concat(Bof(0x10)).Concat(label).Concat(number).Concat(date).Concat(eof).ToArray();
        var bytes = new byte[11 * 512];
        void U16(int offset, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(offset), value);
        void I32(int offset, int value) => BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(offset), value);
        Convert.FromHexString("D0CF11E0A1B11AE1").CopyTo(bytes, 0);
        U16(24, 0x003E); U16(26, 3); U16(28, 0xFFFE); U16(30, 9); U16(32, 6);
        I32(44, 1); I32(48, 1); I32(56, 4096); I32(60, -2); I32(68, -2);
        for (var i = 0; i < 109; i++) I32(76 + i * 4, i == 0 ? 0 : -1);
        for (var i = 0; i < 128; i++) I32(512 + i * 4, i == 0 ? -3 : i == 1 || i == 9 ? -2 : i is >= 2 and < 9 ? i + 1 : -1);
        void Entry(int offset, string name, byte type, int child, int sector, long size) {
            var encoded = Encoding.Unicode.GetBytes(name + '\0'); encoded.CopyTo(bytes, offset);
            U16(offset + 64, (ushort)encoded.Length); bytes[offset + 66] = type; bytes[offset + 67] = 1;
            I32(offset + 68, -1); I32(offset + 72, -1); I32(offset + 76, child); I32(offset + 116, sector);
            BinaryPrimitives.WriteInt64LittleEndian(bytes.AsSpan(offset + 120), size);
        }
        Entry(1024, "Root Entry", 5, 1, -2, 0); Entry(1152, "Workbook", 2, -1, 2, 4096);
        workbook.CopyTo(bytes, 1536);
        return new MemoryStream(bytes);
    }
}
