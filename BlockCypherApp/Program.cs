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
            Console.WriteLine($"--- THÔNG TIN {ch.name} ---");
            Console.WriteLine($"Chiều cao khối      : {ch.height:N0}");
            Console.WriteLine($"Hash khối mới nhất  : {ch.hash}");
            Console.WriteLine($"Thời gian           : {Time(ch.time)}");
            Console.WriteLine($"Hash khối trước     : {ch.previous_hash}");
            Console.WriteLine($"Số peer             : {ch.peer_count}");
            Console.WriteLine($"GD chưa xác nhận    : {ch.unconfirmed_count:N0}");
            Console.WriteLine($"Fork gần nhất tại   : {ch.last_fork_height:N0}");

            if (cur.IsEth())
            {
                Console.WriteLine($"Gas price cao       : {ch.high_gas_price / 1e9:0.##} Gwei");
                Console.WriteLine($"Gas price trung bình: {ch.medium_gas_price / 1e9:0.##} Gwei");
                Console.WriteLine($"Gas price thấp      : {ch.low_gas_price / 1e9:0.##} Gwei");
            }
            else
            {
                Console.WriteLine($"Phí cao /KB         : {Amount(ch.high_fee_per_kb)}");
                Console.WriteLine($"Phí trung bình /KB  : {Amount(ch.medium_fee_per_kb)}");
                Console.WriteLine($"Phí thấp /KB        : {Amount(ch.low_fee_per_kb)}");
            }
        }
        static void ShowBlock()
        {
            Console.Write("Nhập hash hoặc height của khối (Enter = khối mới nhất): ");
            string id = Console.ReadLine();
            if (id == null) return;
            id = id.Trim();
            if (id == "")
                id = api.GetChain(cur.Path).height.ToString();

            Block b = api.GetBlock(cur.Path, id, Limit);

            Console.WriteLine();
            Console.WriteLine($"--- KHỐI #{b.height:N0} ---");
            Console.WriteLine($"Hash            : {b.hash}");
            Console.WriteLine($"Khối trước      : {b.prev_block}");
            Console.WriteLine($"Merkle root     : {b.mrkl_root}");
            Console.WriteLine($"Thời gian       : {Time(b.time)}");
            Console.WriteLine($"Số giao dịch    : {b.n_tx:N0}");
            Console.WriteLine($"Tổng giá trị    : {Amount(b.total)}");
            Console.WriteLine($"Tổng phí        : {Amount(b.fees)}");
            Console.WriteLine($"Kích thước      : {b.size:N0} bytes");
            Console.WriteLine($"Nonce / Bits    : {b.nonce} / {b.bits}");
            Console.WriteLine($"Số xác nhận     : {b.depth + 1:N0}");

            if (b.txids == null || b.txids.Count == 0) return;

            Console.WriteLine($"{b.txids.Count} giao dịch đầu tiên trong khối:");
            for (int i = 0; i < b.txids.Count; i++)
                Console.WriteLine($"  {i + 1}. {b.txids[i]}");

            Console.Write("Nhập STT giao dịch để xem chi tiết (Enter = bỏ qua): ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= b.txids.Count)
                PrintTx(api.GetTx(cur.Path, b.txids[n - 1]));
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
            Console.WriteLine($"Hash            : {t.hash}");
            Console.WriteLine($"Trạng thái      : {(t.confirmations > 0 ? "Đã xác nhận" : "Chưa xác nhận")}");
            if (!string.IsNullOrEmpty(t.execution_error))
                Console.WriteLine($"CẢNH BÁO: giao dịch THẤT BẠI ({t.execution_error}) - không chuyển được tiền, chỉ mất phí gas!");
            Console.WriteLine($"Khối            : {(t.block_height >= 0 ? t.block_height.ToString("N0") : "(chưa vào khối)")}");
            Console.WriteLine($"Số xác nhận     : {t.confirmations:N0}");
            Console.WriteLine($"Nhận lúc        : {Time(t.received)}");
            Console.WriteLine($"Xác nhận lúc    : {Time(t.confirmed)}");
            Console.WriteLine($"Tổng giá trị    : {Amount(t.total)}");
            Console.WriteLine($"Phí             : {Amount(t.fees)}");
            Console.WriteLine($"Kích thước      : {t.size:N0} bytes");
            if (t.double_spend)
                Console.WriteLine("CẢNH BÁO: giao dịch double spend!");

            // Tránh lỗi khi API trả về null
            if (t.inputs == null) t.inputs = new List<TxInput>();
            if (t.outputs == null) t.outputs = new List<TxOutput>();

            Console.WriteLine($"Inputs ({t.vin_sz}):");
            foreach (var i in t.inputs)
            {
                string from = i.addresses != null && i.addresses.Count > 0 ? string.Join(", ", i.addresses) : "(coinbase / không xác định)";
                string val = i.output_value > 0 ? Amount(i.output_value) : "";
                Console.WriteLine($"  - {from}  {val}");
            }

            Console.WriteLine($"Outputs ({t.vout_sz}):");
            foreach (var o in t.outputs)
            {
                string to = o.addresses != null && o.addresses.Count > 0 ? string.Join(", ", o.addresses) : $"({o.script_type})";
                string spent = o.spent_by != null ? " [đã tiêu]" : "";
                Console.WriteLine($"  + {to}  {Amount(o.value)}{spent}");
            }

            if (t.inputs.Count < t.vin_sz || t.outputs.Count < t.vout_sz)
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
            Console.WriteLine($"Địa chỉ             : {a.address}");
            Console.WriteLine($"Số dư               : {Amount(a.balance)}");
            Console.WriteLine($"Số dư chưa xác nhận : {Amount(a.unconfirmed_balance)}");
            Console.WriteLine($"Số dư cuối cùng     : {Amount(a.final_balance)}");
            Console.WriteLine($"Tổng đã nhận        : {Amount(a.total_received)}");
            Console.WriteLine($"Tổng đã gửi         : {Amount(a.total_sent)}");
            Console.WriteLine($"Số giao dịch        : {a.n_tx:N0} (chưa xác nhận: {a.unconfirmed_n_tx})");

            var list = new List<TxRef>();
            if (a.unconfirmed_txrefs != null) list.AddRange(a.unconfirmed_txrefs);
            if (a.txrefs != null) list.AddRange(a.txrefs);
            if (list.Count == 0) return;

            Console.WriteLine("Giao dịch gần đây:");
            foreach (var r in list)
            {
                string type = r.tx_input_n >= 0 ? "GỬI " : "NHẬN";
                string block = r.block_height >= 0 ? "#" + r.block_height : "chưa xác nhận";
                Console.WriteLine($"  [{type}] {Amount(r.value),-25} {block,-15} {r.tx_hash}");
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
                Console.WriteLine($"{i + 1,2}. {t.hash}");
                Console.WriteLine($"    Giá trị: {Amount(t.total)} | Phí: {Amount(t.fees)} | Nhận lúc: {Time(t.received)}");
            }

            if (txs.Count == 0) return;

            Console.Write("Nhập STT giao dịch để xem chi tiết (Enter = bỏ qua): ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= txs.Count)
                PrintTx(api.GetTx(cur.Path, txs[n - 1].hash));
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
