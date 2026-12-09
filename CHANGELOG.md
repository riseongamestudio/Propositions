# Lịch sử thay đổi

Mọi thay đổi đáng kể của `com.riseon.propositions` được ghi ở đây. Định dạng theo
[Keep a Changelog](https://keepachangelog.com/vi/1.1.0/), đánh số theo
[Semantic Versioning](https://semver.org/lang/vi/).

## [Unreleased]

## [2.1.2] - 2026-12-09

- Dev cài Serializables tối thiểu 3.0.1; heading lịch sử xác nhận bản đã phát hành.

## [2.1.1] - 2026-12-07

### 2.1.1

- Dev cài dependency tối thiểu đã kiểm cùng pack: `com.riseon.serializables` 3.0.0.
- Người bảo trì giữ `.meta` của tooling ngoài Git theo PackageTemplate; metadata của asset trong package vẫn được theo dõi.

## [2.1.0] - 2026-12-04

### Thêm

- Dev dịch cây sang code dùng accessors chỉ đọc Connective/Operands, Proposition,
  Source và Count; collection không có setter. Thay đổi additive dự kiến minor
  2.1.0 cùng bộ lọc type đang ở Unreleased; Evaluate giữ nguyên.

- Dev dùng `AllowedPropositionTypes` tại field gốc để giới hạn concrete type hoặc
  marker cho cây mệnh đề; bộ chọn kế thừa policy qua Formula/Not, giữ phép nối tự do.
- Người dựng cây nhận lỗi tại field có policy cho node cũ sai và nội dung External
  trong PropositionSO/PropositionComp, kèm đường node/holder; kiểm graph dùng chung
  và cycle không gọi Evaluate hoặc sửa dữ liệu.

### Nâng cấp

- Người nâng package cài Serializables tối thiểu **2.1.0** trước Propositions;
  dependency này kéo Utils tối thiểu **4.0.2**. Dev chỉ thêm attribute vào field cần
  giới hạn, khai rõ Formula/Not/True/False/External nếu muốn dùng, rồi sửa node cũ
  theo thông báo Inspector. Caller Evaluate, tên key serialize và GUID giữ nguyên.


## [2.0.2] - 2026-12-03

### Sửa

- Người bảo trì dùng cùng revision tooling cho launcher, lint và release; validator kiểm meta/GUID ở gốc plugin `.androidlib`.

### Đồng bộ chung

- Người bảo trì dùng launcher, checklist và workflow lint/release cùng revision UPM có kiểm SHA/digest. Dev chạy `python tools/riseon.py check` theo CONTRIBUTING; repo nguồn giữ tooling ngoài archive package.

- Người dùng tra repository nguồn từ metadata package và cài đúng version của manifest trong ví dụ README. Người bảo trì kiểm bytes C# trong worktree, Git blob và archive trước khi phát hành; version giữ nguyên tới bước phát hành.

### Sửa

- Người dựng cây dùng trường `count` của At Least và At Most với `MinValue(0)` của
  Odin; giữ tên field, giá trị đã lưu, API `Evaluate()` và ngữ nghĩa phép nối.
- Người đọc README con tập trung vào cách tích hợp, kiểm nhánh và chia sẻ cây;
  bỏ bảng liệt kê lại API. Ví dụ khởi đầu tự có đủ lớp và namespace để biên dịch.
- Người bảo trì có metadata repository, quy ước bytes C# và lint chung được pin
  cùng revision để kiểm worktree, Git blob và archive.

### Đổi

- Người nâng package cài Serializables tối thiểu **2.0.0**, kéo Utils tối thiểu
  **3.0.0** theo dependency của Serializables. Đọc CHANGELOG của hai dependency để
  chuyển API bị bỏ; code chỉ dùng Propositions không cần đổi lời gọi `Evaluate()`
  hay dữ liệu cây. Người dùng trực tiếp `[FlattenSingleKey]` bỏ attribute này;
  người viết Editor tool không tham chiếu hai Odin resolver đã chuyển internal.

## [2.0.1] - 2026-11-20

### Đổi

- Cần Unity 6000.3, bản đang dùng để phát triển: `package.json` ghi `unity`, nên Package
  Manager không cài pack vào project Unity cũ hơn.
- Phụ thuộc RiseOn lên bản phát hành cùng đợt: `com.riseon.serializables` 1.0.5.

## [2.0.0] - 2026-11-20

### Đổi

- `PropositionNot.proposition` lưu bằng `[SerializeReference]` trực tiếp thay vì `SerRef<IProposition>`,
  như mọi field giữ một mệnh đề. Dữ liệu `Not` đã lưu không đọc được nữa: trong scene, prefab và asset,
  bỏ một tầng `value:` dưới `proposition:` (`proposition:` → `value:` → `rid:` thành `proposition:` → `rid:`),
  hoặc chọn lại mệnh đề trong Inspector.
- `PropositionComp` và `PropositionSO` thôi là lớp nền trừu tượng: mỗi cái giữ một mệnh đề bất kỳ
  (`[SerializeReference]`), để dùng chung qua `External` mà không phải bọc trong `Formula`.

### Bỏ

- `PropositionFormulaComp`, `PropositionFormulaSO`: thay bằng `PropositionComp`, `PropositionSO`. Component và
  asset cũ mất script; tạo `PropositionComp` hay `PropositionSO` mới rồi dựng lại cây (Formula cũ đặt ở gốc).
- Component hay asset kế thừa `PropositionComp`, `PropositionSO` để tự làm mệnh đề: cài thẳng `IProposition`.

## [1.0.3] - 2026-09-25

### Sửa

- Pack tự dùng Odin nên có assembly `RiseOn.Propositions.Requirements` của riêng nó: thiếu Odin Inspector,
  hoặc thiếu define `ODIN_INSPECTOR` ở nền tảng đang chọn, thì báo một lỗi nói rõ pack này cần Odin.

## [1.0.2] - 2026-09-25

### Sửa

- Các assembly dùng Odin có thêm `defineConstraints: ODIN_INSPECTOR`: thiếu Odin thì chúng
  được bỏ qua, và lỗi giải thích nằm ở `RiseOn.Utils.Requirements`.
- Phụ thuộc tối thiểu `com.riseon.serializables` 1.0.1.

## [1.0.1] - 2026-09-25

### Sửa

- `PropositionFormulaSO`, `PropositionFormulaComp`: Formula hiện thẳng trong Inspector, không còn nhãn bọc ngoài.
- `PropositionFormulaComp` ẩn ô Script.

## [1.0.0] - 2026-09-23

### Thêm

- `IProposition` và ba dạng lưu `Proposition`, `PropositionComp`, `PropositionSO`.
- Mệnh đề có sẵn: `Formula` (And, Or, AtLeast, AtMost), `Not`, `True`, `False`, `External`.
- `PropositionFormulaComp`, `PropositionFormulaSO` để dùng chung một Formula.