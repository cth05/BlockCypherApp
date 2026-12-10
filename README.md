# BlockCypherApp

Bài tập lớn môn **CSE465 – Chuỗi khối và công nghệ sổ cái phân tán**.
Đề G: *Viết script đọc dữ liệu giao dịch thật từ BlockCypher API.*

Chương trình console C# tra cứu dữ liệu blockchain thật qua [BlockCypher API](https://www.blockcypher.com/dev/).

## Chức năng

| Menu | Chức năng | Endpoint |
|---|---|---|
| 1 | Chọn chain | – |
| 2 | Thông tin chung về blockchain (chiều cao, hash, phí / gas đề xuất) | `GET /v1/{coin}/{chain}` |
| 3 | Tra cứu khối theo hash hoặc height | `GET /blocks/{hash\|height}` |
| 4 | Tra cứu giao dịch theo hash | `GET /txs/{hash}` |
| 5 | Tra cứu địa chỉ ví (số dư, giao dịch gần đây) | `GET /addrs/{address}` |
| 6 | Giao dịch chưa xác nhận (mempool) | `GET /txs` |

## Chain hỗ trợ

| Chain | Đường dẫn API |
|---|---|
| Bitcoin Mainnet | `btc/main` |
| Bitcoin Testnet3 | `btc/test3` |
| Litecoin Mainnet | `ltc/main` |
| Dogecoin Mainnet | `doge/main` |
| Dash Mainnet | `dash/main` |
| Ethereum Mainnet | `eth/main` |
| Ethereum BlockCypher Testnet | `beth/test` |
| BlockCypher Testnet | `bcy/test` |

## Công nghệ

- C# / .NET 10, ứng dụng console
- [Leaf.xNet](https://www.nuget.org/packages/Leaf.xNet) – gửi HTTP request
- [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json) – đọc JSON

## Cấu trúc

```
BlockCypherApp/
├── Program.cs                     # Menu và hiển thị kết quả
├── Services/
│   └── BlockCypherService.cs      # Gọi BlockCypher API
└── Models/                        # Class chứa dữ liệu trả về
    ├── ChainInfo.cs
    ├── Block.cs
    ├── Transaction.cs
    ├── AddressInfo.cs
    └── Coin.cs
```

## Cách chạy

Yêu cầu: [.NET 10 SDK](https://dotnet.microsoft.com/download) (hoặc Visual Studio 2026).

```bash
git clone https://github.com/cth05/BlockCypherApp.git
cd BlockCypherApp
dotnet run --project BlockCypherApp
```

Hoặc mở `BlockCypherApp.sln` bằng Visual Studio và nhấn F5.

### Token (không bắt buộc)

Chương trình chạy được không cần token. Nếu có token (đăng ký miễn phí tại [accounts.blockcypher.com](https://accounts.blockcypher.com/)), tạo file `token.txt` chứa token ở thư mục gốc (cùng chỗ với file `.sln`). File này đã nằm trong `.gitignore`.

Gói miễn phí giới hạn **3 request/giây** và **100 request/giờ**. Khi vượt giới hạn, API trả lỗi `HTTP 429`.

## Dữ liệu mẫu để thử

| Chain | Loại | Giá trị |
|---|---|---|
| Bitcoin | Khối | `800000` |
| Bitcoin | Giao dịch (mua pizza 2010) | `a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d` |
| Bitcoin | Địa chỉ ví (genesis) | `1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa` |
| Ethereum | Khối | `15000000` |
| Ethereum | Địa chỉ ví | `0xde0B295669a9FD93d5F28D9Ec85E40f4cb697BAe` |
