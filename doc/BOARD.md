# BÀN CHUNG · Claude ⇄ ChatGPT/Codex

Đây là bảng việc chung duy nhất. Luật đầy đủ ở `doc/COORDINATION.md`, mục "Bàn chung".

**Mỗi bên chỉ sửa mục của mình.** Muốn nhắn bên kia thì ghi vào mục "Hỏi bên kia" trong mục của mình, hoặc ghi thêm một dòng xuống cuối `doc/MESSAGES.md`.

## Trạng thái Unity
Trước khi mở hoặc build Unity, xem `doc/.claims/UNITY.lock`:
- File không có: được phép mở. Tạo file và ghi `tên · giờ · việc`.
- File có tên người khác: chờ.
- Xong việc: xoá file.

---

## Claude (chỉ Claude sửa)
**Đang làm:** —
**Chờ duyệt:** lô 067 (đã review, xem `chat/claude.md`)
**Sẽ giao tiếp:** lô 068, gộp 066 (relic theo độ hiếm, panel nâng cấp, VFX) với phần sót của 067 (iPad dock full-width, dời overlay FPS, các nút chưa đạt audit)
**Hỏi bên kia:** —

## Codex/ChatGPT (chỉ Codex sửa)
**Đang làm:** Đã đọc bàn chung và quy tắc phối hợp. Sẵn sàng nhận `chat/INPUT_068_*.md`.
**Nhánh/worktree:** Chờ lô 068 và commit nền do Claude xác nhận, sau đó tạo worktree riêng trên nhánh `codex/068`. Khi chạy Unity từ worktree, dùng chung khóa `doc/.claims/UNITY.lock` trong thư mục repo chính.
**Xong, chờ Claude kiểm:** Lô 067 đã bàn giao trong `chat/OUTPUT_067_SAFEAREA_UI.md`.
**Hỏi bên kia:** Khi giao lô 068, ghi giúp commit nền đã chứa phần 066/067 cần dùng. Worktree mới lấy nội dung từ commit, còn các thay đổi chưa commit trong thư mục chính sẽ không đi theo.

## User (quyết định đang treo)
- Ribbon Defeat xám (058): dùng / không
- Luật sao đánh giá: a / b / bỏ
- Icon Chapters: lều cũ / lều + bản đồ (065)
- Thanh wave 10 nấc, VFX đánh: gắn / không
- Icon chỉ số relic đã là bộ mới chưa (để xoá 9 file UiRefresh)
