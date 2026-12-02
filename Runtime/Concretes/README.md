# Dựng và dùng chung cây mệnh đề

[← RiseOn.Propositions](../../README.md)

## Kiểm đủ nhánh khi dựng cây

Người viết mệnh đề lá phải giữ `Evaluate()` là truy vấn thuần: không đổi trạng thái
và không dựa vào số lần được gọi. Phép nối có thể dừng trước khi gọi hết các operand.
Người dựng cây cần thử cả nhánh thành công lẫn thất bại để phát hiện operand trống
ở những nhánh ít chạy.

## Chọn nơi lưu cây dùng chung

Người dựng nhiều điều kiện trong cùng scene có thể đặt cây vào `PropositionComp`,
rồi dùng `External` ở các cây cần tham chiếu tới nó. Người muốn dùng cây giữa nhiều
scene có thể tạo `PropositionSO` qua *Create → RiseOn → Propositions → PropositionSO*.
Asset dùng chung không thể giữ tham chiếu tới object riêng của một scene.

Người sửa cây dùng chung cần thử lại mọi chỗ tham chiếu: thay đổi đó tác động tới
tất cả nơi gọi cây, còn cây lưu inline thuộc từng object chứa nó.
