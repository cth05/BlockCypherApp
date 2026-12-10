using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace BlockCypherApp.Models
{
    // GET /v1/{coin}/{chain}/txs/{hash}
    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Transaction
    {
        public string Hash { get; set; }
        public string BlockHash { get; set; }
        public long BlockHeight { get; set; } = -1;   // -1: chưa vào khối
        public decimal Total { get; set; }
        public decimal Fees { get; set; }
        public long Size { get; set; }
        public long Confirmations { get; set; }
        public DateTime? Confirmed { get; set; }
        public DateTime? Received { get; set; }
        public bool DoubleSpend { get; set; }
        public string ExecutionError { get; set; }    // ETH: có giá trị khi giao dịch thất bại
        public int VinSz { get; set; }                // Số input
        public int VoutSz { get; set; }               // Số output
        public List<TxInput> Inputs { get; set; } = new List<TxInput>();
        public List<TxOutput> Outputs { get; set; } = new List<TxOutput>();
    }

    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class TxInput
    {
        public string PrevHash { get; set; }
        public decimal OutputValue { get; set; }
        public string ScriptType { get; set; }
        public List<string> Addresses { get; set; } = new List<string>();
    }

    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class TxOutput
    {
        public decimal Value { get; set; }
        public string ScriptType { get; set; }
        public string SpentBy { get; set; }
        public List<string> Addresses { get; set; } = new List<string>();
    }
}
