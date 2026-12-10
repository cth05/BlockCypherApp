namespace BlockCypherApp.Models
{
    // GET /v1/{coin}/{chain}/txs/{hash}
    public class Transaction
    {
        public string hash { get; set; }
        public string block_hash { get; set; }
        public long block_height { get; set; } = -1;   // -1: chưa vào khối
        public decimal total { get; set; }
        public decimal fees { get; set; }
        public long size { get; set; }
        public long confirmations { get; set; }
        public DateTime? confirmed { get; set; }
        public DateTime? received { get; set; }
        public bool double_spend { get; set; }
        public string execution_error { get; set; }    // ETH: có giá trị khi giao dịch thất bại
        public int vin_sz { get; set; }                // Số input
        public int vout_sz { get; set; }               // Số output
        public List<TxInput> inputs { get; set; } = new List<TxInput>();
        public List<TxOutput> outputs { get; set; } = new List<TxOutput>();
    }
    public class TxInput
    {
        public string prev_hash { get; set; }
        public decimal output_value { get; set; }
        public string script_type { get; set; }
        public List<string> addresses { get; set; } = new List<string>();
    }
    public class TxOutput
    {
        public decimal value { get; set; }
        public string script_type { get; set; }
        public string spent_by { get; set; }
        public List<string> addresses { get; set; } = new List<string>();
    }
}
