# LÔ 069 · Nền phủ toàn màn + sửa lỗi còn lại của 068 · BẮT BUỘC LÀM HẾT MỚI BÁO

**Nền:** làm tiếp trên nhánh `codex/068` (đang ở `c82f5fec`), cùng worktree cũ. Trong lô này **không** merge vào main.

**Luật:**
- Làm theo `doc/COORDINATION.md` mục "Bàn chung" và `doc/BOARD.md`. Mở Unity thì giữ khoá `doc/.claims/UNITY.lock`.
- Cấm sửa: `.unity`, `BuffProcVisual.cs`, `SlowFrostVisual.cs`, `SpriteFlash.shader`.

## F1 · Nền đen ở màn Chapter trên máy thật (ưu tiên số 1)
**Nguyên nhân:**
- `ChapterSelectScreen.cs:32` đặt cả ảnh nền vào trong `SafeArea`.
- Trên máy có tai thỏ, SafeArea co lại. Ảnh nền co theo, phần trên và dưới không còn gì phủ nên lộ màu đen của camera.
- Unity Editor không có safe area nên không thấy lỗi này.

**Cách sửa:**
- Rà **mọi** màn có gọi `SafeAreaRoot.Attach`: ChapterSelect, DailyShop, GemEconomy, EffectBuffChoice, EffectBuffHud, EventPreview, BattleUnitInfo, AllyUpgradeView, Result, SummonResults, TreasureReview…
- Ảnh nền, lớp tối (dim) và hoạ tiết trang trí đặt **ngoài** SafeArea, neo kín toàn màn hình (stretch 0..1).
- Chỉ nút, chữ và nội dung tương tác nằm **trong** SafeArea.
- Ghi vào báo cáo bảng: màn nào đã chuyển phần nào.

## F2 · Nền trận trên iPad / máy rộng
Cảnh trận (núi, cỏ) hiện còn hở 2 dải xanh đậm ở hai bên. Kéo nền trận cho phủ hết bề ngang, giống dock. Đơn vị và vùng đặt quân giữ nguyên.

## F3 · Panel Mythic
- Nút Summon đang đè dòng "1/1" của 3 thẻ ghép.
- Đẩy nút xuống phần trống phía dưới, trước dòng "Mythic 0/2".
- Khe giữa các khối phải ≥ 8pt. Không để khoảng trống lớn.

## F4 · Bệ relic (chỉ demo, chưa gắn)
Trong `068-relic-panel.png`, bệ dưới món đồ là một thanh xám trơn, trông như ô trống. Làm lại thành bệ có viền và phát sáng theo màu độ hiếm. Nộp `chat/check/069-relic-panel.png`.

## F5 · Tự kiểm
- Chụp các màn **Home, Chapter, Shop, Battle, Mythic, Result** trên iPhone 18 Pro, iPhone SE3 và iPad Pro 11. Lưu thành `chat/check/069-<máy>-<màn>.png`.
- Mỗi ảnh tự trả lời 2 câu: có viền đen hay dải trống không? Có gì đè lên nhau không?
- `tools/csharp_check.sh` sạch, 14/14 test qua.

## Báo cáo
Ghi **một** mục trong `doc/MESSAGES.md`:
```
## LÔ-069 · <ngày> · Codex
- F1 full-bleed: N màn đã tách nền · bảng
- F2 / F3 / F4 · ảnh 069-*
- codex/068 @ <hash> · csharp_check + test · chưa QA máy thật
```
