# Kiểm thay đổi Propositions

Người sửa pack đọc [luật chung](https://github.com/riseongamestudio/upm/blob/782f26b273d6a875a7f73fc77216bc0c1b08e0d3/CONTRIBUTING.md).
Workflow `pack-lint.yml` gọi workflow và tooling tại cùng commit `782f26b273d6a875a7f73fc77216bc0c1b08e0d3`; chỉ người
bảo trì cập nhật pin sau khi review diff. Lint PR/push chỉ có quyền đọc và không nhận secret.

Người kiểm local lấy source UPM tại đúng commit trên vào thư mục riêng, cài dependency
Python đã ghim, rồi chạy từ thư mục repo Propositions (thay đường dẫn mẫu):

```powershell
python D:/path/to/upm/tools/riseon/cli.py check --root . --all --worktree --repository riseongamestudio/Propositions --json-output D:/path/to/reports/worktree.json
python D:/path/to/upm/tools/riseon/cli.py check --root . --all --ref HEAD --repository riseongamestudio/Propositions --json-output D:/path/to/reports/ref.json
```

Người chạy tạo thư mục report ngoài repo trước, dùng Python 3.11+ và cài
`tools/riseon/requirements.txt` của revision đã pin. Kết quả lint không thay kiểm
Inspector thật; người sửa `count` cần kiểm min 0 và biên zero/positive của cả hai
connective. Người chạy Unity dùng project thử riêng, có timeout, với Utils và
Serializables đúng dependency closure; không chạy thử bằng project game.
