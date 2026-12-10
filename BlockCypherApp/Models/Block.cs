namespace BlockCypherApp.Models
{
    // GET /v1/{coin}/{chain}/blocks/{hash hoặc height}
    public class Block
    {
        public string hash { get; set; }
        public long height { get; set; }
        public string chain { get; set; }
        public decimal total { get; set; }
        public decimal fees { get; set; }
        public long size { get; set; }
        public int n_tx { get; set; }            // Số giao dịch
        public DateTime time { get; set; }
        public string prev_block { get; set; }
        public string mrkl_root { get; set; }
        public ulong nonce { get; set; }        // ulong vì nonce ETH có thể vượt long
        public long bits { get; set; }
        public long depth { get; set; }         // Số khối phía sau
        public List<string> txids { get; set; } = new List<string>();
    }
}
