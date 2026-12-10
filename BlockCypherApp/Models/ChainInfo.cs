using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace BlockCypherApp.Models
{
    // GET /v1/{coin}/{chain}
    // SnakeCase: map tên JSON previous_hash -> PreviousHash
    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class ChainInfo
    {
        public string Name { get; set; }
        public long Height { get; set; }
        public string Hash { get; set; }
        public DateTime Time { get; set; }
        public string PreviousHash { get; set; }
        public int PeerCount { get; set; }
        public int UnconfirmedCount { get; set; }
        public long LastForkHeight { get; set; }

        // Phí đề xuất trên 1 KB (BTC, LTC, DOGE, DASH)
        public long HighFeePerKb { get; set; }
        public long MediumFeePerKb { get; set; }
        public long LowFeePerKb { get; set; }

        // Giá gas đề xuất, đơn vị wei (ETH)
        public long HighGasPrice { get; set; }
        public long MediumGasPrice { get; set; }
        public long LowGasPrice { get; set; }
    }
}
