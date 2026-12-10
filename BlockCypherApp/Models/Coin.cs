namespace BlockCypherApp.Models
{
    // Chain được chọn trong menu
    public class Coin
    {
        public string Name { get; set; }
        public string Path { get; set; }     // vd: btc/main
        public string Symbol { get; set; }
        public int Decimals { get; set; }    // BTC = 8, ETH = 18

        public Coin(string name, string path, string symbol, int decimals)
        {
            Name = name;
            Path = path;
            Symbol = symbol;
            Decimals = decimals;
        }

        public bool IsEth()
        {
            return Path.StartsWith("eth") || Path.StartsWith("beth");
        }
    }

    // Lỗi API trả về, vd: {"error": "..."}
    public class ApiError
    {
        public string error { get; set; }
    }
}
