namespace BlockCypherApp.Models
{
    // GET /v1/{coin}/{chain}/addrs/{address}
    public class AddressInfo
    {
        public string address { get; set; }
        public decimal total_received { get; set; }
        public decimal total_sent { get; set; }
        public decimal balance { get; set; }             // Đã xác nhận
        public decimal unconfirmed_balance { get; set; }
        public decimal final_balance { get; set; }        // Gồm cả chưa xác nhận
        public int n_tx { get; set; }
        public int unconfirmed_n_tx { get; set; }
        public List<TxRef> txrefs { get; set; } = new List<TxRef>();
        public List<TxRef> unconfirmed_txrefs { get; set; } = new List<TxRef>();
    }

    // Giao dịch liên quan đến địa chỉ
    public class TxRef
    {
        public string tx_hash { get; set; }
        public long block_height { get; set; } = -1;   // -1: chưa xác nhận
        public int tx_input_n { get; set; }             // >= 0: địa chỉ gửi tiền
        public int tx_output_n { get; set; }            // >= 0: địa chỉ nhận tiền
        public decimal value { get; set; }
        public long confirmations { get; set; }
        public DateTime? confirmed { get; set; }
    }
}
