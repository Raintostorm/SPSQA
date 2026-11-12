# LÔ 071 · Sửa HUD + gắn 3 icon đã duyệt + đo vùng chạm · BẮT BUỘC LÀM HẾT MỚI BÁO

**Nền:** `main` @ `f1d568e7` (đã có lô 070).
```
git worktree add ../SpinsquadAgain-codex-071 -b codex/071 f1d568e7
```
- Theo `doc/LAYOUT.md`, `doc/COORDINATION.md` mục Bàn chung, khoá `doc/.claims/UNITY.lock`.
- Cấm sửa `.unity`, `BuffProcVisual.cs`, `SlowFrostVisual.cs`, `SpriteFlash.shader`.
- Không merge vào main.

**User đã DUYỆT 3 icon trong `070-icons-actions.png`:** xếp theo cấp, tua nhanh, rương nhận thưởng.

## H1 · Thanh trên trong trận
"Allies 6" và "Wave 1" đang tụt xuống dưới khung kính (thấy rõ trên iPhone 18 Pro và SE3).
- Căn cả hai chữ vào **giữa theo chiều dọc** của khung, bằng anchor (không dùng số pixel cứng).
- Kiểm trên cả 3 nhóm máy.
- Vì đây chỉ là nhãn hiển thị, giữ kiểu nhãn, không làm trông như nút.

## H2 · Nút tốc độ
- Dùng icon tua nhanh mới **kèm số x1 / x2 / x3** luôn hiện.
- Mỗi tốc độ có màu nền khác nhau: x1 xanh dương, x2 cam, x3 đỏ.

## H3 · Home
- Nút Chapters tròn phải cách nút BATTLE ≥ 8 pt.
- BATTLE chỉ dùng icon kiếm (theo luật ưu tiên icon). Vùng chạm phải giữ nguyên kích thước.

## H4 · Gắn 3 icon
- Cắt nền trong suốt cho 3 icon, đặt vào `Resources/Glyphs/` (hoặc thư mục đúng loại).
- Gắn vào mọi chỗ có trong `chat/check/070-icon-inventory.md`: xếp theo cấp (sort), tốc độ trận, nhận thưởng (claim).
- Mỗi chức năng chỉ dùng **một** icon ở mọi nơi.

## H5 · Đo vùng chạm
- Đo nốt các nút chưa đo trong lô 070, gồm cả 12 lượt nằm ngoài vùng nhìn thấy (cuộn tới rồi đo).
- Mọi vùng chạm phải ≥ 44 pt. Ghi kết quả vào `chat/check/071-button-audit.md`.

## H6 · Tự kiểm
- Chụp Home, Battle, Mythic, Shop, Relic và các màn có nút claim trên iPhone 18 Pro, iPhone SE3 và iPad Pro 11. Thêm Android emulator nếu chạy được.
- Lưu ảnh vào `chat/check/071-<máy>-<màn>.png`.
- `tools/csharp_check.sh` sạch, 14/14 test qua.

## Báo cáo
Ghi **một** mục trong `doc/MESSAGES.md`:
```
## LÔ-071 · <ngày> · Codex
- H1–H4 · ảnh 071-*
- H5 audit X/Y
- codex/071 @ <hash> · csharp_check + test · chưa QA máy thật
```
