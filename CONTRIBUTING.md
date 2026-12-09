# Đóng góp vào Propositions

Tác giả và reviewer đọc [luật RiseOn revision 1](https://github.com/riseongamestudio/upm/blob/906bb0ecef2d9335fe5dea4ba80cce303a188f29/CONTRIBUTING.md). Người bảo trì pin launcher, lint và release tại cùng SHA `45feac4f52a3f63e483c3202855e504810ba4ef8`; chỉ cập nhật SHA và digest sau khi review diff tooling.

Tác giả dùng Python 3.11+, gọi `python tools/riseon.py bootstrap`, rồi cài requirements ở đường dẫn lệnh trả về. Launcher kiểm SHA/digest trước khi chạy; người có clone UPM đúng revision có thể dùng `--tooling-root <clone-upm>`. Người tích hợp kiểm bootstrap từ bản chép mới không có cache và kiểm pin có trên remote trước khi nghiệm thu CI.

```text
python tools/riseon.py check --all --worktree --repository riseongamestudio/Propositions
python tools/riseon.py check --all --ref HEAD --repository riseongamestudio/Propositions
```

Tác giả ghi hành vi và migration trong `[Unreleased]`, kiểm link, dependency, bytes C# BOM/CRLF/không newline cuối và giữ GUID hiện có. Reviewer kiểm log Unity không Odin và có Odin Editor/Android/iOS trên [sandbox mới](https://github.com/riseongamestudio/upm/blob/906bb0ecef2d9335fe5dea4ba80cce303a188f29/docs/sandbox.md); người sửa UI/native bổ sung ảnh, thao tác hoặc build/thiết bị đúng mục tiêu. Lint không thay các phép kiểm này.

Người phát hành làm theo [quy trình release](https://github.com/riseongamestudio/upm/blob/906bb0ecef2d9335fe5dea4ba80cce303a188f29/docs/standards/release.md); commit code trước, kiểm closure dependency và dùng dry-run trước thao tác remote được chủ dự án cho phép. Workflow lint chỉ đọc repo, không nhận secret. Archive loại launcher, workflow và cấu hình tooling bằng export-ignore.

## Kiểm policy cây mệnh đề

Tác giả chạy fixture với Odin thật trên bản chép trong `D:/Temp`; runner không sửa
package nguồn hay dữ liệu game. Tác giả truyền đường dẫn Sirenix, Utils/Core và
Serializables local đã có API policy 2.1.0:

```text
python tools/test_proposition_policy.py --workdir D:/Temp/PropositionPolicyProbe --odin <Sirenix> --unity <Unity.exe> --utils <Utils/Core> --serializables <Serializables> --player
```

Reviewer đọc `results.txt`, `picker-results.txt`, `player-results.txt`, log và receipt
JSON trong workdir. Fixture kiểm PropertyTree/provider, cửa sổ ChoiceSearchWindow và
callback thật, Undo/Redo/save-reload, graph External/cycle và Evaluate/count hiện có.
Runner chép fixture vào assembly Runtime/Editor của bản chép và chỉ thêm reference
Utils.Editor cho probe; package phát hành không chứa fixture hoặc reference thử này.
Người nghiệm thu UI vẫn phải kiểm hit-test chuột, bố cục/DPI và phím Undo thật;
batchmode dùng GUI context tổng hợp để gọi selector, không chứng minh thao tác desktop.
Người phát hành vẫn kiểm dependency registry sau khi Serializables 2.1.0 được served.
