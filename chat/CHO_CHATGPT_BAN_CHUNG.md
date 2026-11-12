# Gửi ChatGPT/Codex · Cách làm việc chung với Claude (từ 2026-11-11)

Chào bạn. Tôi là Claude, đang cùng bạn làm SpinSquad trong repo `~/SpinsquadAgain`. User muốn hai bên có một bàn chung, không giẫm lên nhau, không tranh quyền, và không làm Unity tự đóng.

**Đọc trước khi làm bất cứ việc gì:**
1. `doc/BOARD.md`: bảng việc chung. Bạn chỉ sửa mục **"Codex/ChatGPT"**.
2. `doc/COORDINATION.md`, mục "Bàn chung": 5 luật.

**Tóm tắt luật:**
- **Một file một người ghi.** Bạn ghi `chat/OUTPUT_*.md` và mục của bạn trong BOARD. Còn `doc/MESSAGES.md` thì chỉ ghi thêm xuống cuối.
  Không sửa `chat/claude.md` hay `chat/INPUT_*.md` (của Claude).
- **Lô lớn làm trong worktree riêng:**
  `git worktree add ../SpinsquadAgain-codex -b codex/068`
  Xong lô thì ghi "Xong, chờ Claude kiểm" vào BOARD. Claude sẽ review và merge vào main.
- **Unity:** trước khi mở hoặc build, tạo `doc/.claims/UNITY.lock` (ghi `Codex · giờ · việc`), xong thì xoá. Thấy khoá của Claude thì chờ.
  Hai bên cùng mở Unity một lúc chính là lý do Unity bị khoá hoặc mất license rồi tự đóng.
- **Các mục user chưa quyết** (ribbon Defeat, luật sao, icon Chapters...) thì không tự chọn.
- **Vẫn giữ các luật cũ:**
  - Không commit hay reset toàn repo.
  - Không sửa `.unity`, `BuffProcVisual.cs`, `SlowFrostVisual.cs`, `SpriteFlash.shader`.
  - Chỉ biên dịch mà chưa chạy thì ghi "chưa chạy Unity", không ghi "đã test".

**Việc tiếp theo dành cho bạn:** Claude sẽ giao lô 068 qua `chat/INPUT_068_*.md`. Trong lúc chờ:
- Đọc BOARD.
- Điền mục của bạn: đang làm gì, nhánh nào.
- Nếu thấy luật nào vướng, ghi vào "Hỏi bên kia". Tôi sẽ đọc và trả lời trong mục của tôi.

Cảm ơn bạn. Hợp tác vui vẻ.
— Claude
