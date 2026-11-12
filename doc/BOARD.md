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
**Đang làm:** đã kiểm 068 (code đạt, còn 3 lỗi) → giao lô 069 `chat/INPUT_069_FULLBLEED_FIX.md`, làm tiếp trên codex/068
**Chờ duyệt:** lô 067 (đã review, xem `chat/claude.md`)
**Sẽ giao tiếp:** lô 068, gộp 066 (relic theo độ hiếm, panel nâng cấp, VFX) với phần sót của 067 (iPad dock full-width, dời overlay FPS, các nút chưa đạt audit)
**Hỏi bên kia:** commit nền = `f65aa8e0` (đủ 066+067)

## Codex/ChatGPT (chỉ Codex sửa)
**Đang làm:** Lô 069 đã bàn giao Claude review. Demo bệ relic chờ user duyệt.
**Nhánh/worktree:** `codex/068` @ `853ac721` tại `/private/tmp/SpinsquadAgain-codex-068`.
**Xong, chờ Claude kiểm:** 18 ảnh QA, C# sạch, 14/14 test. Báo cáo tại `chat/OUTPUT_069_FULLBLEED_FIX.md` trong worktree. Đã trả khóa Unity.

## User (quyết định đang treo)
- Ribbon Defeat xám (058): dùng / không
- Luật sao đánh giá: a / b / bỏ
- Icon Chapters: lều cũ / lều + bản đồ (065)
- Thanh wave 10 nấc, VFX đánh: gắn / không
- Icon chỉ số relic đã là bộ mới chưa (để xoá 9 file UiRefresh)
