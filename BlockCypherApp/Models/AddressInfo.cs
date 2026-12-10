using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace BlockCypherApp.Models
{
    // GET /v1/{coin}/{chain}/addrs/{address}
    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class AddressInfo
    {
        public string Address { get; set; }
        public decimal TotalReceived { get; set; }
        public decimal TotalSent { get; set; }
        public decimal Balance { get; set; }             // Đã xác nhận
        public decimal UnconfirmedBalance { get; set; }
        public decimal FinalBalance { get; set; }        // Gồm cả chưa xác nhận
        public int NTx { get; set; }
        public int UnconfirmedNTx { get; set; }
        public List<TxRef> Txrefs { get; set; } = new List<TxRef>();
        public List<TxRef> UnconfirmedTxrefs { get; set; } = new List<TxRef>();
    }

    // Giao dịch liên quan đến địa chỉ
    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class TxRef
    {
        public string TxHash { get; set; }
        public long BlockHeight { get; set; } = -1;   // -1: chưa xác nhận
        public int TxInputN { get; set; }             // >= 0: địa chỉ gửi tiền
        public int TxOutputN { get; set; }            // >= 0: địa chỉ nhận tiền
        public decimal Value { get; set; }
        public long Confirmations { get; set; }
        public DateTime? Confirmed { get; set; }
    }
}
