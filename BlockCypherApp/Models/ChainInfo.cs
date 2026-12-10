namespace BlockCypherApp.Models
{
    // GET /v1/{coin}/{chain}
    public class ChainInfo
    {
        public string name { get; set; }
        public long height { get; set; }
        public string hash { get; set; }
        public DateTime time { get; set; }
        public string previous_hash { get; set; }
        public int peer_count { get; set; }
        public int unconfirmed_count { get; set; }
        public long last_fork_height { get; set; }

        // Phí đề xuất trên 1 KB (BTC, LTC, DOGE, DASH)
        public long high_fee_per_kb { get; set; }
        public long medium_fee_per_kb { get; set; }
        public long low_fee_per_kb { get; set; }

        // Giá gas đề xuất, đơn vị wei (ETH)
        public long high_gas_price { get; set; }
        public long medium_gas_price { get; set; }
        public long low_gas_price { get; set; }
    }
}
