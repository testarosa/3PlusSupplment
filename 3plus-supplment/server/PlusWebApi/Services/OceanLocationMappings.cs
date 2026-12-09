using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;

namespace PlusWebApi.Services;

public sealed record OceanLocationMapping(int Id,string LocationType,string SourceName,int PlusPortId,int Version);
public sealed class OceanLocationMappingConflictException : Exception;
public sealed class OceanLocationMappings(string plusConnection)
{
    public static string Normalize(string value)=>string.Concat(value.Normalize(NormalizationForm.FormD).Where(char.IsLetterOrDigit)).ToUpperInvariant();
    public static bool ValidType(string? type)=>type is "loading" or "discharge" or "destination";
    public static void Validate(string? type,string? name) {
        if(!ValidType(type)||string.IsNullOrWhiteSpace(name)||name.Length>250||Normalize(name).Length is <2 or >250)
            throw new InboundValidationException("Choose a location type and a source location name of 2 to 250 characters.");
    }
    public static string Connection(string plusConnection){var builder=new SqlConnectionStringBuilder(plusConnection);if(!string.Equals(builder.InitialCatalog,"PlusSupplment",StringComparison.OrdinalIgnoreCase))throw new InboundValidationException("Location mappings must use PlusSupplment.");return builder.ConnectionString;}
    private SqlConnection Open()=>new(Connection(plusConnection));
    public async Task<OceanLocationMapping?> Find(string type,string source,CancellationToken token) {
        Validate(type,source);await using var connection=Open();await connection.OpenAsync(token);
        return await Find(connection,null,type,Normalize(source),false,token);
    }
    private static async Task<OceanLocationMapping?> Find(SqlConnection connection,SqlTransaction? transaction,string type,string key,bool locked,CancellationToken token) {
        await using var command=new SqlCommand("SELECT Id,LocationType,SourceName,PlusPortId,Version FROM dbo.OceanLocationMapping "+(locked?"WITH(UPDLOCK,HOLDLOCK) ":"")+"WHERE LocationType=@type AND SourceKey=@key",connection,transaction);
        command.Parameters.Add("@type",SqlDbType.VarChar,20).Value=type;command.Parameters.Add("@key",SqlDbType.NVarChar,250).Value=key;
        await using var reader=await command.ExecuteReaderAsync(token);
        return await reader.ReadAsync(token)?new(reader.GetInt32(0),reader.GetString(1),reader.GetString(2),reader.GetInt32(3),reader.GetInt32(4)):null;
    }
    public async Task<OceanLocationMapping> Save(string type,string source,int portId,string portCode,string portName,int? expectedVersion,string actor,CancellationToken token) {
        await using var connection=Open();await connection.OpenAsync(token);await using var transaction=(SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable,token);
        var result=await Save(connection,transaction,type,source,portId,portCode,portName,expectedVersion,actor,token);
        await transaction.CommitAsync(token);return result;
    }
    // An existing transaction permits isolated rollback integration checks without retaining test mappings.
    public static async Task<OceanLocationMapping> Save(SqlConnection connection,SqlTransaction transaction,string type,string source,int portId,string portCode,string portName,int? expectedVersion,string actor,CancellationToken token) {
        Validate(type,source);if(portId<=0||string.IsNullOrWhiteSpace(actor)||actor.Length>10||actor.Any(char.IsControl))throw new InboundValidationException("Select a valid PLUS location and signed-in operator.");
        var key=Normalize(source);var previous=await Find(connection,transaction,type,key,true,token);
        if(previous?.PlusPortId==portId)return previous;
        if(previous is not null&&expectedVersion!=previous.Version)throw new OceanLocationMappingConflictException();
        if(previous is null&&expectedVersion.HasValue)throw new OceanLocationMappingConflictException();
        await using var command=new SqlCommand(previous is null?
            "INSERT dbo.OceanLocationMapping(LocationType,SourceName,SourceKey,PlusPortId,PlusPortCode,PlusPortName,Version,UpdatedBy,UpdatedAt) VALUES(@type,@source,@key,@port,@code,@name,1,@actor,GETUTCDATE());":
            "UPDATE dbo.OceanLocationMapping SET SourceName=@source,PlusPortId=@port,PlusPortCode=@code,PlusPortName=@name,Version=Version+1,UpdatedBy=@actor,UpdatedAt=GETUTCDATE() WHERE LocationType=@type AND SourceKey=@key;",connection,transaction);
        command.Parameters.Add("@type",SqlDbType.VarChar,20).Value=type;command.Parameters.Add("@source",SqlDbType.NVarChar,250).Value=source.Trim();command.Parameters.Add("@key",SqlDbType.NVarChar,250).Value=key;
        command.Parameters.Add("@port",SqlDbType.Int).Value=portId;command.Parameters.Add("@code",SqlDbType.NVarChar,100).Value=portCode;command.Parameters.Add("@name",SqlDbType.NVarChar,250).Value=portName;
        command.Parameters.Add("@actor",SqlDbType.VarChar,10).Value=actor;await command.ExecuteNonQueryAsync(token);
        return (await Find(connection,transaction,type,key,false,token))!;
    }
}
