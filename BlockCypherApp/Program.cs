using System.Text;
using BlockCypherApp.Models;
using BlockCypherApp.Services;

namespace BlockCypherApp
{
    class Program
    {
        static BlockCypherService api = new BlockCypherService();
        const int Limit = 25;   // Số giao dịch lấy về mỗi lần

        // Các chain BlockCypher hỗ trợ
        static List<Coin> coins = new List<Coin>
        {
            new Coin("Bitcoin Mainnet",        "btc/main",  "BTC",  8),
            new Coin("Bitcoin Testnet3",       "btc/test3", "tBTC", 8),
            new Coin("Litecoin Mainnet",       "ltc/main",  "LTC",  8),
            new Coin("Dogecoin Mainnet",       "doge/main", "DOGE", 8),
            new Coin("Dash Mainnet",           "dash/main", "DASH", 8),
            new Coin("Ethereum Mainnet",       "eth/main",  "ETH",  18),
            new Coin("Ethereum BlockCypher Testnet", "beth/test", "BETH", 18),
            new Coin("BlockCypher Testnet",    "bcy/test",  "BCY",  8)
        };
        static Coin cur = coins[0];
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== BLOCKCYPHER EXPLORER ==========");
                Console.WriteLine($"Chain hiện tại: {cur.Name} ({cur.Path})");
                Console.WriteLine($"Token: {(api.HasToken() ? "Có" : "Không (giới hạn 3 req/s)")}");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("1. Chọn chain");
                Console.WriteLine("2. Thông tin chung về blockchain");
                Console.WriteLine("3. Tra cứu khối (block)");
                Console.WriteLine("4. Tra cứu giao dịch (transaction)");
                Console.WriteLine("5. Tra cứu địa chỉ ví (address)");
                Console.WriteLine("6. Giao dịch chưa xác nhận (mempool)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string c = Console.ReadLine();
                if (c == null) break;
                c = c.Trim();
                if (c == "0") break;

                try
                {
                    switch (c)
                    {
                        case "1": ChooseChain(); break;
                        case "2": ShowChain(); break;
                        case "3": ShowBlock(); break;
                        case "4": ShowTx(); break;
                        case "5": ShowAddress(); break;
                        case "6": ShowUnconfirmed(); break;
                        default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                    }
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                    if (ex.InnerException != null)
                        msg += " (" + ex.InnerException.Message + ")";
                    Console.WriteLine("Lỗi: " + msg);
                }
            }
        }
        static void ChooseChain()
        {
            Console.WriteLine();
            for (int i = 0; i < coins.Count; i++)
                Console.WriteLine($"{i + 1}. {coins[i].Name} ({coins[i].Path})");
            Console.Write("Chọn chain: ");

            if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= coins.Count)
            {
                cur = coins[n - 1];
                Console.WriteLine("Đã chuyển sang " + cur.Name);
            }
            else
                Console.WriteLine("Lựa chọn không hợp lệ!");
        }
        static void ShowChain()
        {
            ChainInfo ch = api.GetChain(cur.Path);

            Console.WriteLine();
            Console.WriteLine($"--- THÔNG TIN {ch.Name} ---");
            Console.WriteLine($"Chiều cao khối      : {ch.Height:N0}");
            Console.WriteLine($"Hash khối mới nhất  : {ch.Hash}");
            Console.WriteLine($"Thời gian           : {Time(ch.Time)}");
            Console.WriteLine($"Hash khối trước     : {ch.PreviousHash}");
            Console.WriteLine($"Số peer             : {ch.PeerCount}");
            Console.WriteLine($"GD chưa xác nhận    : {ch.UnconfirmedCount:N0}");
            Console.WriteLine($"Fork gần nhất tại   : {ch.LastForkHeight:N0}");

            if (cur.IsEth())
            {
                Console.WriteLine($"Gas price cao       : {ch.HighGasPrice / 1e9:0.##} Gwei");
                Console.WriteLine($"Gas price trung bình: {ch.MediumGasPrice / 1e9:0.##} Gwei");
                Console.WriteLine($"Gas price thấp      : {ch.LowGasPrice / 1e9:0.##} Gwei");
            }
            else
            {
                Console.WriteLine($"Phí cao /KB         : {Amount(ch.HighFeePerKb)}");
                Console.WriteLine($"Phí trung bình /KB  : {Amount(ch.MediumFeePerKb)}");
                Console.WriteLine($"Phí thấp /KB        : {Amount(ch.LowFeePerKb)}");
            }
        }
        static void ShowBlock()
        {
            Console.Write("Nhập hash hoặc height của khối (Enter = khối mới nhất): ");
            string id = Console.ReadLine();
            if (id == null) return;
            id = id.Trim();
            if (id == "")
                id = api.GetChain(cur.Path).Height.ToString();

            Block b = api.GetBlock(cur.Path, id, Limit);

            Console.WriteLine();
            Console.WriteLine($"--- KHỐI #{b.Height:N0} ---");
            Console.WriteLine($"Hash            : {b.Hash}");
            Console.WriteLine($"Khối trước      : {b.PrevBlock}");
            Console.WriteLine($"Merkle root     : {b.MrklRoot}");
            Console.WriteLine($"Thời gian       : {Time(b.Time)}");
            Console.WriteLine($"Số giao dịch    : {b.NTx:N0}");
            Console.WriteLine($"Tổng giá trị    : {Amount(b.Total)}");
            Console.WriteLine($"Tổng phí        : {Amount(b.Fees)}");
            Console.WriteLine($"Kích thước      : {b.Size:N0} bytes");
            Console.WriteLine($"Nonce / Bits    : {b.Nonce} / {b.Bits}");
            Console.WriteLine($"Số xác nhận     : {b.Depth + 1:N0}");

            if (b.Txids == null || b.Txids.Count == 0) return;

            Console.WriteLine($"{b.Txids.Count} giao dịch đầu tiên trong khối:");
            for (int i = 0; i < b.Txids.Count; i++)
                Console.WriteLine($"  {i + 1}. {b.Txids[i]}");

            Console.Write("Nhập STT giao dịch để xem chi tiết (Enter = bỏ qua): ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= b.Txids.Count)
                PrintTx(api.GetTx(cur.Path, b.Txids[n - 1]));
        }
        static void ShowTx()
        {
            Console.Write("Nhập hash giao dịch: ");
            string hash = (Console.ReadLine() ?? "").Trim();
            if (hash == "") return;

            PrintTx(api.GetTx(cur.Path, hash));
        }
        static void PrintTx(Transaction t)
        {
            Console.WriteLine();
            Console.WriteLine("--- GIAO DỊCH ---");
            Console.WriteLine($"Hash            : {t.Hash}");
            Console.WriteLine($"Trạng thái      : {(t.Confirmations > 0 ? "Đã xác nhận" : "Chưa xác nhận")}");
            if (!string.IsNullOrEmpty(t.ExecutionError))
                Console.WriteLine($"CẢNH BÁO: giao dịch THẤT BẠI ({t.ExecutionError}) - không chuyển được tiền, chỉ mất phí gas!");
            Console.WriteLine($"Khối            : {(t.BlockHeight >= 0 ? t.BlockHeight.ToString("N0") : "(chưa vào khối)")}");
            Console.WriteLine($"Số xác nhận     : {t.Confirmations:N0}");
            Console.WriteLine($"Nhận lúc        : {Time(t.Received)}");
            Console.WriteLine($"Xác nhận lúc    : {Time(t.Confirmed)}");
            Console.WriteLine($"Tổng giá trị    : {Amount(t.Total)}");
            Console.WriteLine($"Phí             : {Amount(t.Fees)}");
            Console.WriteLine($"Kích thước      : {t.Size:N0} bytes");
            if (t.DoubleSpend)
                Console.WriteLine("CẢNH BÁO: giao dịch double spend!");

            // Tránh lỗi khi API trả về null
            if (t.Inputs == null) t.Inputs = new List<TxInput>();
            if (t.Outputs == null) t.Outputs = new List<TxOutput>();

            Console.WriteLine($"Inputs ({t.VinSz}):");
            foreach (var i in t.Inputs)
            {
                string from = i.Addresses != null && i.Addresses.Count > 0 ? string.Join(", ", i.Addresses) : "(coinbase / không xác định)";
                string val = i.OutputValue > 0 ? Amount(i.OutputValue) : "";
                Console.WriteLine($"  - {from}  {val}");
            }

            Console.WriteLine($"Outputs ({t.VoutSz}):");
            foreach (var o in t.Outputs)
            {
                string to = o.Addresses != null && o.Addresses.Count > 0 ? string.Join(", ", o.Addresses) : $"({o.ScriptType})";
                string spent = o.SpentBy != null ? " [đã tiêu]" : "";
                Console.WriteLine($"  + {to}  {Amount(o.Value)}{spent}");
            }

            if (t.Inputs.Count < t.VinSz || t.Outputs.Count < t.VoutSz)
                Console.WriteLine("(Chỉ hiển thị một phần input/output)");
        }
        static void ShowAddress()
        {
            Console.Write("Nhập địa chỉ ví: ");
            string addr = (Console.ReadLine() ?? "").Trim();
            if (addr == "") return;

            AddressInfo a = api.GetAddress(cur.Path, addr, Limit);

            Console.WriteLine();
            Console.WriteLine("--- ĐỊA CHỈ VÍ ---");
            Console.WriteLine($"Địa chỉ             : {a.Address}");
            Console.WriteLine($"Số dư               : {Amount(a.Balance)}");
            Console.WriteLine($"Số dư chưa xác nhận : {Amount(a.UnconfirmedBalance)}");
            Console.WriteLine($"Số dư cuối cùng     : {Amount(a.FinalBalance)}");
            Console.WriteLine($"Tổng đã nhận        : {Amount(a.TotalReceived)}");
            Console.WriteLine($"Tổng đã gửi         : {Amount(a.TotalSent)}");
            Console.WriteLine($"Số giao dịch        : {a.NTx:N0} (chưa xác nhận: {a.UnconfirmedNTx})");

            var list = new List<TxRef>();
            if (a.UnconfirmedTxrefs != null) list.AddRange(a.UnconfirmedTxrefs);
            if (a.Txrefs != null) list.AddRange(a.Txrefs);
            if (list.Count == 0) return;

            Console.WriteLine("Giao dịch gần đây:");
            foreach (var r in list)
            {
                string type = r.TxInputN >= 0 ? "GỬI " : "NHẬN";
                string block = r.BlockHeight >= 0 ? "#" + r.BlockHeight : "chưa xác nhận";
                Console.WriteLine($"  [{type}] {Amount(r.Value),-25} {block,-15} {r.TxHash}");
            }
        }
        static void ShowUnconfirmed()
        {
            List<Transaction> txs = api.GetUnconfirmedTxs(cur.Path, Limit);

            Console.WriteLine();
            Console.WriteLine($"--- {txs.Count} GIAO DỊCH CHƯA XÁC NHẬN MỚI NHẤT ---");
            for (int i = 0; i < txs.Count; i++)
            {
                var t = txs[i];
                Console.WriteLine($"{i + 1,2}. {t.Hash}");
                Console.WriteLine($"    Giá trị: {Amount(t.Total)} | Phí: {Amount(t.Fees)} | Nhận lúc: {Time(t.Received)}");
            }

            if (txs.Count == 0) return;

            Console.Write("Nhập STT giao dịch để xem chi tiết (Enter = bỏ qua): ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= txs.Count)
                PrintTx(api.GetTx(cur.Path, txs[n - 1].Hash));
        }
        // Đổi từ đơn vị nhỏ nhất (satoshi, wei) sang coin
        static string Amount(decimal v)
        {
            decimal coin = v;
            for (int i = 0; i < cur.Decimals; i++)
                coin /= 10;
            return coin.ToString("0.##################") + " " + cur.Symbol;
        }
        static string Time(DateTime? t)
        {
            if (t == null || t.Value.Year < 2000) return "-";
            return t.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
        }
    }
}
