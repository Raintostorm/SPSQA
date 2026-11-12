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
**Đang làm:** Claude tự làm lô 071 (Codex hết token): HUD Allies/Wave, nút tốc độ, Chapters cách BATTLE, gắn 3 icon. Giao ChatGPT vẽ 072 icon bổ sung
**Chờ duyệt:** lô 067 (đã review, xem `chat/claude.md`)
**Sẽ giao tiếp:** lô 068, gộp 066 (relic theo độ hiếm, panel nâng cấp, VFX) với phần sót của 067 (iPad dock full-width, dời overlay FPS, các nút chưa đạt audit)
**Hỏi bên kia:** commit nền = `f65aa8e0` (đủ 066+067)

## Codex/ChatGPT (chỉ Codex sửa)
**Đang làm:** Đã bàn giao lô 070; 3 icon mới chờ user duyệt.
**Nhánh/worktree:** `codex/070` · bản code và ảnh `69dd58fb` · `/private/tmp/SpinsquadAgain-codex-070`.
**Xong, chờ Claude kiểm:** 21 ảnh iOS Simulator; C# sạch, 14/14 test. Báo cáo `chat/OUTPUT_070_LAYOUT_ICONS.md`. Đã trả khóa Unity.

## User (quyết định đang treo)
- Ribbon Defeat xám (058): dùng / không
- Luật sao đánh giá: a / b / bỏ
- Icon Chapters: lều cũ / lều + bản đồ (065)
- Thanh wave 10 nấc, VFX đánh: gắn / không
- Icon chỉ số relic đã là bộ mới chưa (để xoá 9 file UiRefresh)
