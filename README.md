# RiseOn.Propositions

Mệnh đề logic dựng trong Inspector: `IProposition` chỉ có `Evaluate()`, các mệnh đề
lồng nhau thành cây (`Formula`, `Not`, ...) mà không phải viết code. Pack không
biết gì về game; game tự viết các mệnh đề lá đọc trạng thái của mình.

Package `com.riseon.propositions`, namespace `RiseOn.Propositions`.

## Mục lục

- [Yêu cầu](#yêu-cầu)
- [Cài đặt](#cài-đặt)
- [Tổng quan](#tổng-quan)
- [Hướng dẫn nhanh](#hướng-dẫn-nhanh)
- [Thành phần](#thành-phần)
- [Lịch sử thay đổi](#lịch-sử-thay-đổi)
- [Giấy phép](#giấy-phép)

## Yêu cầu

| Phụ thuộc | Cách có | Dùng cho |
|---|---|---|
| Unity 6000.3 | Cài qua Unity Hub | Bản đang dùng để phát triển |
| [Odin Inspector](https://odininspector.com) | Cài tay từ Asset Store | Ô chọn type cho `[SerializeReference]`, `[TypeRegistryItem]`, `[Required]` |
| [`com.riseon.serializables`](https://github.com/riseongamestudio/Serializables#readme) 2.1.0 | Tự cài theo `package.json` | `SerRef`, `ListSerRef`, `SerObject` |
| [`com.riseon.utils`](https://github.com/riseongamestudio/Utils#readme) 4.0.2 | Tự cài qua Serializables | Tiện ích và Editor drawer của Serializables |

"Tự cài" là Package Manager tự lấy theo version từ Unity Registry và các registry khai
trong manifest, cả khi cài pack bằng git URL. Odin không có trên UPM nên phải cài vào
project trước. Thiếu Odin thì project báo một lỗi từ `RiseOn.Propositions.Requirements`.

## Cài đặt

**Registry RiseOn** (khuyên dùng): thêm registry RiseOn với scope `com.riseon` vào
`Packages/manifest.json`, rồi thêm package:

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    {
      "name": "RiseOn",
      "url": "https://upm.riseongamestudio.com",
      "scopes": ["com.riseon"]
    }
  ],
  "dependencies": {
    "com.riseon.propositions": "2.1.0"
  }
}
```

<!-- /riseon:self-install -->

**Git URL**: phụ thuộc vẫn lấy theo version từ registry: `com.riseon.utils` và
`com.riseon.serializables` lấy từ registry RiseOn như ví dụ trên, hoặc cài bằng git URL
trước theo thứ tự này. Rồi *Package Manager → + → Add package from git URL*:

```
https://github.com/riseongamestudio/Propositions.git
```

**Thư mục local**: `"com.riseon.propositions": "file:D:/path/to/Propositions"`.

## Tổng quan

Mệnh đề là lớp `[Serializable]` cài `IProposition`, nằm inline trong field
`[SerializeReference]` của chủ. Muốn dùng chung thì đặt cây vào một chỗ giữ, rồi trỏ tới
nó bằng `External`:

| Chỗ giữ | Dùng khi |
|---|---|
| `PropositionComp` | Nhiều chỗ trong scene dùng chung một mệnh đề |
| `PropositionSO` | Dùng chung giữa các scene. Asset không trỏ được vào object trong scene |

Mệnh đề có sẵn: `Formula` (một phép nối `And`, `Or`, `AtLeast`, `AtMost` trên danh
sách mệnh đề), `Not`, `True`, `False`, và `External`.

## Hướng dẫn nhanh

1. Tạo file `HasCoins.cs` để viết mệnh đề lá đọc trạng thái game:

   ```csharp
   using System;
   using RiseOn.Propositions;
   using Sirenix.OdinInspector;

   [Serializable, TypeRegistryItem("Has Coins")]
   public class HasCoins : Proposition {
       public int coins;
       public int requiredCoins = 1;

       public override bool Evaluate() {
           return coins >= requiredCoins;
       }
   }
   ```

2. Tạo file `UnlockManager.cs`, gắn component vào object và chọn `Formula` hoặc
   `Has Coins` cho field trong Inspector:

   ```csharp
   using RiseOn.Propositions;
   using UnityEngine;

   public class UnlockManager : MonoBehaviour {
       [SerializeReference] private IProposition unlockCondition;

       public bool CanUnlock() {
           return unlockCondition.Evaluate();
       }
   }
   ```

3. Người cần cây dùng chung tạo `PropositionComp` trong scene hoặc `PropositionSO`
   qua *Create → RiseOn → Propositions → PropositionSO*, dựng cây trong đó, rồi trỏ
   tới nó bằng `External` trong cây khác.

Lớp mệnh đề nào cũng phải tự gắn `[Serializable]`, và đổi tên lớp là mất dữ liệu đã
lưu: xem [luật khi mở rộng](Runtime/README.md).

### Giới hạn loại cho một cây

Dev gắn `[AllowedPropositionTypes(...)]` tại field `[SerializeReference] IProposition`,
`SerRef<IProposition>` hoặc `ListSerRef<IProposition>` cần giới hạn. Dev truyền concrete
type hoặc marker interface; policy dùng assignability và áp xuyên mọi Formula/Not.
Dev khai rõ cả các node cấu trúc muốn dùng, ví dụ:

```csharp
[SerializeReference, AllowedPropositionTypes(typeof(HasCoins),
    typeof(PropositionFormula), typeof(PropositionNot),
    typeof(PropositionTrue), typeof(PropositionFalse), typeof(PropositionExternal))]
private IProposition condition;
```

Người dựng cây chọn phép nối `And`/`Or`/`AtLeast`/`AtMost`; policy chỉ giới hạn
`IProposition`. Inspector báo node cũ sai ngay tại field có policy,
kèm đường operand/Not, tên và đường asset hoặc ID component khi đi qua External.
Inspector kiểm cả nội dung External dù chính External không được cho phép;
việc kiểm không gọi `Evaluate()`, sửa node hay ghi asset dùng chung. Inspector báo
cycle và dừng duyệt graph; node dùng chung được kiểm một lần trong mỗi root.
Dev mở holder được chỉ ra để sửa dữ liệu sai theo nhu cầu của từng field sử dụng.
Field không gắn policy giữ bộ chọn hiện tại; asset dùng chung không nhận policy toàn cục.
Dev viết node lá tùy chỉnh tự chịu trách nhiệm về dữ liệu bên trong lá; bộ kiểm cây
đi theo các cạnh Formula, Not, External và hai holder có sẵn của package.

## Thành phần

| Thành phần | Việc | Chi tiết |
|---|---|---|
| Lớp nền | `IProposition`, `Proposition`; cách viết mệnh đề và luật lưu | [Runtime](Runtime/README.md) |
| Mệnh đề có sẵn | `Formula` và các phép nối, `Not`, `True`, `False`, `External`, chỗ giữ `PropositionComp`, `PropositionSO` | [Runtime/Concretes](Runtime/Concretes/README.md) |

## Lịch sử thay đổi

Xem [CHANGELOG.md](CHANGELOG.md).

## Giấy phép

MIT, xem [LICENSE.md](LICENSE.md).
