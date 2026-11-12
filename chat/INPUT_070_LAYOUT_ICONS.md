# LÔ 070 · Bố cục 3 nền tảng + nút ưu tiên icon + gắn art relic/VFX đã duyệt · BẮT BUỘC LÀM HẾT MỚI BÁO

**Nền:** `main` @ `cb2b5c13` (đã chứa lô 068+069).
```
git worktree add ../SpinsquadAgain-codex-070 -b codex/070 cb2b5c13
```
**Đọc trước:** `doc/LAYOUT.md` (luật mới, user chốt), `doc/COORDINATION.md` mục Bàn chung, `doc/BOARD.md`.

**Luật:**
- Mở Unity thì giữ khoá `doc/.claims/UNITY.lock`.
- Cấm sửa `.unity`, `BuffProcVisual.cs`, `SlowFrostVisual.cs`, `SpriteFlash.shader`.
- Không merge vào main; Claude sẽ merge.

**User đã chốt:**
- Hỗ trợ **iOS + Android + iPad/máy tính bảng**.
- Art relic theo độ hiếm (`069-relic-panel.png`) và VFX cartoon (`068-vfx-sheet.png`) đã **DUYỆT**, được gắn vào game.
- Nút ưu tiên **icon**, hạn chế chữ.

## L1 · Bố cục (Codex, code)
1. Tạo `UI/LayoutClass.cs`:
   - Trả về `Tall`, `Short` hoặc `Tablet` theo tỉ lệ safe area, đúng bảng §1 trong LAYOUT.md.
   - `SafeAreaRoot` dùng lớp này để đặt `match` và giới hạn cột 1400 px cho nhóm Bảng.
   - Xoá mọi chỗ khác tự tính aspect hoặc tự đặt `matchWidthOrHeight`. Ví dụ: `LegendStarterPicker.cs` đang đặt `match=0` cứng.
2. Áp dụng chia vùng dọc §3 và khoảng cách §5 cho các màn: Home, Battle HUD, Mythic, Shop, Relic, Upgrade, Chapter, Result.
3. Các màn **không** được tự đặt số pixel tuyệt đối cho vị trí khối. Chỉ dùng anchor theo vùng.

## L2 · Gắn art đã duyệt (Codex)
- Gắn khung relic theo độ hiếm và panel nâng cấp mới. Catalog hiện có 4 bậc: Common, Rare, Epic, Legendary. Khung xanh lá **không dùng**.
- Gắn VFX V1–V6 (chém, va chạm, chí mạng, khiên, hồi máu, nền số hồi máu) vào trận, thay bộ sao trắng của 065.
  - Không đụng `BuffProcVisual`, `SlowFrostVisual`.
  - Nếu cần móc vào hai file đó thì ghi vào báo cáo để Claude làm.
- Sửa dữ liệu mẫu "Shards 53/5": số hiện có / số cần phải đúng chiều.

## L3 · Kiểm kê nút → danh sách icon cần vẽ (Codex, chỉ lập bảng)
Lập `chat/check/070-icon-inventory.md`. Mỗi nút trong game ghi một dòng gồm:
- màn hình;
- nút;
- hiện đang là chữ, icon, hay cả hai;
- đề xuất: chỉ icon / icon + nhãn nhỏ / giữ chữ (kèm lý do);
- tên icon cần có;
- icon đó đã có sẵn chưa (đường dẫn).

Gom các icon **chưa có** thành danh sách cuối bảng. Mỗi chức năng chỉ một icon.

## L4 · Vẽ icon (ChatGPT, demo chờ user duyệt, CHƯA gắn)
- Vẽ đủ danh sách icon còn thiếu từ L3. Mỗi tấm sheet tối đa 12 icon trên lưới 3×4, nền trong suốt.
- Phong cách: giống bộ icon dock hiện có (shop, orb, mercenaries, relics); viền đen dày, màu bão hoà, đổ bóng nhẹ; ở cỡ 48 pt phải đọc ra được. **Không** làm phong cách một màu tối giản (user đã chê ở 038/039).
- Kèm một ảnh ghép thử: Home và Battle khi đã thay chữ bằng icon, trên cả 3 máy.
- Nộp `chat/check/070-icons-*.png` và `070-mock-*.png`.

## L5 · Tự kiểm
- Chụp Home, Battle, Mythic, Shop, Relic, Chapter, Result trên iPhone 18 Pro, iPhone SE3 và iPad Pro 11 (thêm một máy Android emulator nếu được). Lưu `chat/check/070-<máy>-<màn>.png`.
- Mỗi ảnh tự trả lời 3 câu: đúng vùng §3 không, có viền trống không, có gì đè nhau không.
- `tools/csharp_check.sh` sạch, 14/14 test qua.

## Báo cáo
Ghi **một** mục trong `doc/MESSAGES.md`:
```
## LÔ-070 · <ngày> · Codex
- L1 LayoutClass · đã gỡ N chỗ tự tính · ảnh 070-*
- L2 relic + VFX đã gắn
- L3 inventory: X nút, Y icon cần vẽ
- L4 icon sheet chờ duyệt
- codex/070 @ <hash> · csharp_check + test · chưa QA máy thật
```
