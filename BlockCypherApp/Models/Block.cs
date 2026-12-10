using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace BlockCypherApp.Models
{
    // GET /v1/{coin}/{chain}/blocks/{hash hoặc height}
    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Block
    {
        public string Hash { get; set; }
        public long Height { get; set; }
        public string Chain { get; set; }
        public decimal Total { get; set; }
        public decimal Fees { get; set; }
        public long Size { get; set; }
        public int NTx { get; set; }            // Số giao dịch
        public DateTime Time { get; set; }
        public string PrevBlock { get; set; }
        public string MrklRoot { get; set; }
        public ulong Nonce { get; set; }        // ulong vì nonce ETH có thể vượt long
        public long Bits { get; set; }
        public long Depth { get; set; }         // Số khối phía sau
        public List<string> Txids { get; set; } = new List<string>();
    }
}
