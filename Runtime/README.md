# Tích hợp và mở rộng mệnh đề

[← RiseOn.Propositions](../README.md)

## Chọn cách lưu

Người viết component nhận một mệnh đề dùng `[SerializeReference] IProposition`.
Người nhận nhiều mệnh đề dùng `ListSerRef<IProposition>` để từng phần tử có ô chọn
type riêng; xem [lý do dùng ListSerRef](https://github.com/riseongamestudio/Serializables/blob/main/Runtime/SerRef/README.md#vì-sao-dùng-listserreft).
Người cần bọc một mệnh đề ở vị trí không gắn được attribute, như tham số kiểu của
container, dùng `SerRef<IProposition>`.

## Mở rộng

Người viết mệnh đề lá kế thừa `Proposition`; người viết phép nối cài `IConnective`.
Mỗi lớp cụ thể phải tự gắn `[Serializable]`, kể cả lớp rỗng đóng một generic, vì
attribute này không kế thừa. Người muốn nhãn gọn trong ô chọn type gắn thêm
`[TypeRegistryItem("Tên")]`.

Người muốn component hoặc asset riêng tham gia cây cài thẳng `IProposition` lên
`MonoBehaviour` hoặc `ScriptableObject`, rồi tham chiếu tới nó bằng `External`.

## Bảo toàn dữ liệu đã lưu

Người đổi tên lớp, namespace hoặc assembly phải chuyển type identity trong scene,
prefab và asset của project tiêu thụ, gồm cả prefab override, rồi kiểm save/load.
Đổi nhãn `[TypeRegistryItem]` không đổi type identity. Không thêm attribute migration
vào pack để giữ tên cũ.

Người nhân bản phần tử managed reference cần kiểm xem hai ô có đang dùng chung một
instance không. Muốn hai mệnh đề độc lập thì thêm phần tử mới và chọn type riêng;
xem [luật SerializeReference](https://github.com/riseongamestudio/Serializables/blob/main/Runtime/SerRef/README.md#luật-của-serializereference).

## Kiểm cấu hình trước khi chạy

Người dựng cây cần điền đủ connective, operand và nguồn của `Not`/`External`.
`[Required]` chỉ đánh dấu trong Inspector; cấu hình trống có thể ném
`NullReferenceException` khi nhánh đó được evaluate. Người viết mệnh đề giữ truy
vấn thuần và [kiểm đủ nhánh](Concretes/README.md#kiểm-đủ-nhánh-khi-dựng-cây).
