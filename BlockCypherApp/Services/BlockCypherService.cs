using System.Net.Security;
using BlockCypherApp.Models;
using Leaf.xNet;
using Newtonsoft.Json;

namespace BlockCypherApp.Services
{
    // Gọi BlockCypher API - tài liệu: https://www.blockcypher.com/dev/
    public class BlockCypherService
    {
        private const string BaseUrl = "https://api.blockcypher.com/v1/";
        private string token = "";

        public BlockCypherService()
        {
            // Token không bắt buộc, đọc từ token.txt nếu có
            string file = Path.Combine(AppContext.BaseDirectory, "token.txt");
            try
            {
                if (File.Exists(file))
                    token = File.ReadAllText(file).Trim();
            }
            catch
            {
                token = "";
            }
        }

        public bool HasToken()
        {
            return token != "";
        }
        public ChainInfo GetChain(string chain)
        {
            return Get<ChainInfo>(chain);
        }
        public Block GetBlock(string chain, string id, int limit)
        {
            return Get<Block>($"{chain}/blocks/{Clean(id)}?limit={limit}");
        }
        public Transaction GetTx(string chain, string hash)
        {
            return Get<Transaction>($"{chain}/txs/{Clean(hash)}");
        }
        public AddressInfo GetAddress(string chain, string addr, int limit)
        {
            return Get<AddressInfo>($"{chain}/addrs/{Clean(addr)}?limit={limit}");
        }
        public List<Transaction> GetUnconfirmedTxs(string chain, int limit)
        {
            return Get<List<Transaction>>($"{chain}/txs?limit={limit}");
        }

        // Gửi GET và chuyển JSON thành object kiểu T
        private T Get<T>(string path)
        {
            string url = BaseUrl + path;
            if (HasToken())
                url += (url.Contains("?") ? "&" : "?") + "token=" + token;

            using (var req = new HttpRequest())
            {
                HttpResponse res = req.Get(url);
                string json = res.ToString();
                int code = (int)res.StatusCode;

                if (code != 200)
                {
                    string msg = $"HTTP {code}";
                    try
                    {
                        var err = JsonConvert.DeserializeObject<ApiError>(json);
                        if (err != null && err.error != null)
                            msg += " - " + err.error;
                    }
                    catch { }

                    if (code == 429)
                        msg += " (Đã vượt giới hạn số request của API, hãy thử lại sau)";
                    throw new Exception(msg);
                }
                return JsonConvert.DeserializeObject<T>(json);
            }
        }
        // Bỏ tiền tố 0x (ETH), chỉ cho phép chữ và số để không làm sai URL
        private string Clean(string s)
        {
            s = s.Trim();
            if (s.StartsWith("0x") || s.StartsWith("0X"))
                s = s.Substring(2);
            foreach (char ch in s)
            {
                if (!char.IsAsciiLetterOrDigit(ch))
                    throw new Exception("Giá trị nhập không hợp lệ, chỉ được nhập chữ và số!");
            }
            return s;
        }
    }
}
