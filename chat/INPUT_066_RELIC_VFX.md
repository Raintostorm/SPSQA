# LÔ 066 · Relic theo độ hiếm + panel nâng cấp relic + VFX đánh/hồi máu · BẮT BUỘC LÀM HẾT MỚI BÁO

**Bối cảnh:**
- Bạn là ChatGPT/Codex trong dự án SpinSquad, repo `~/SpinsquadAgain`. Đọc `CLAUDE.md` và `doc/COORDINATION.md` trước khi làm.
- Trước khi sửa, claim từng task trong `doc/.claims/066-*/owner.md`.

**Không được làm:**
- Không commit toàn repo, không reset/restore.
- Không sửa `.unity`, `BuffProcVisual.cs`, `SlowFrostVisual.cs`, `SpriteFlash.shader`.
- Chưa gắn gì vào game: tất cả chỉ là **demo** chờ user duyệt.
- Không lấy art từ APK tham khảo; APK chỉ dùng để đo kích thước.

**Phong cách chung:**
- Chibi cartoon, viền đen dày, bóng 2 tông, cùng bộ với `HomeChrome/shop` và `SmallButtons/navy`.
- Không dùng chữ tiếng Việt trong art; mọi chữ trên UI để code tự vẽ.

**Ảnh chứng minh và báo cáo:**
- Mỗi task có ảnh so sánh **cũ và mới**, đặt trên cả nền navy `#1B2440` và nền đá xám của vault. Lưu ở `chat/check/066-*.png`.
- Thứ có chuyển động thì nộp thêm GIF.

User nhận xét bản hiện tại: "xấu quá". Ảnh chụp đang ở `chat/check/` do user gửi:
- Lưới relic: thẻ nâu giống hệt nhau cho mọi độ hiếm.
- Panel chi tiết: một hộp xanh phẳng, nửa dưới trống, icon kiếm lơ lửng lệch trái, nút xám.
- Hit spark/heal: ngôi sao 4 cánh trắng trơn, trông như placeholder.

---

## T1 · Khung thẻ relic theo độ hiếm (lưới vault)

Vẽ khung thẻ theo **5 độ hiếm**. Trước khi vẽ, soát `RelicRarity`/catalog để lấy đúng danh sách độ hiếm và tên của chúng.

| Độ hiếm | Màu chủ đạo | Viền | Chi tiết |
|---|---|---|---|
| Common | xám đá / nâu nhạt | trơn | không trang trí |
| Rare | xanh dương `#3A8EF0` | 1 gờ sáng | đinh tán góc |
| Epic | tím `#9A4DFF` | gờ đôi | đá quý nhỏ ở đỉnh |
| Legendary | vàng `#FFC233` | gờ đôi có hoa văn | vương miện nhỏ ở đỉnh, có lớp ánh sáng nhẹ |
| Mythic (nếu game có) | đỏ-cam `#FF4A3D` | gờ đôi có lửa | ngọn lửa nhỏ ở đỉnh |

Mỗi khung là **các lớp rời**:
- `frame` (9-slice, ghi rõ border).
- `inner-bg`: nền ô chứa icon, gradient tối theo màu độ hiếm.
- `name-plate`: bảng tên.
- `shard-bar-bg` và `shard-bar-fill`, có màu theo độ hiếm.
- `level-tag`.
- `upgrade-arrow`: nhỏ, khoảng 48px, không được to như bản cũ.

Kích thước 300×340. Text như tên, Lv, 53/5 để code vẽ, không vẽ vào art.

Thêm **tiêu đề nhóm** ("COMMON", "RARE"...) dạng ruy băng có màu theo độ hiếm, thay cho ô navy viền vàng giống nhau hiện nay.

## T2 · Panel chi tiết / nâng cấp relic (vẽ lại toàn bộ)

Dựng mock **kích thước thật 1125×2436**, panel khoảng 960×1500, gồm:
1. **Đầu panel** là ruy băng màu độ hiếm, có chỗ cho tên độ hiếm. Nút X dùng `Glyphs/close` sẵn có.
2. **Bệ trưng bày icon**: vòng sáng màu độ hiếm phía sau, icon to khoảng 260px.
3. Hai mũi tên ‹ › dùng bộ sẵn có.
4. Tên relic, rồi `Lv.4 → Lv.5`. Mũi tên dùng `Glyphs/next`.
5. **Thanh shard** đầy đủ: khung, phần fill màu độ hiếm, icon mảnh shard ở đầu. Nếu shard dư (53/5) thì có trạng thái "đủ để nâng": fill sáng và nhấp nháy.
6. **Hộp chỉ số** có nền tối bo góc, chia **2 cột**:
   - Cột trái: icon chỉ số (dùng `StatIcons/*` sẵn có, nằm **trong** hộp, không lơ lửng) và tên dòng ("All allies · Attack").
   - Cột phải: `+3.9%  →  +4.2%`, trong đó số mới màu xanh lá.
   - Relic nhiều dòng chỉ số thì mỗi dòng một hàng.
7. **Khoảng trống phía dưới phải được dùng hết**: thêm ô mô tả ngắn (flavor) 2 dòng, hoặc thu chiều cao panel cho vừa nội dung. Không được để nửa panel trống như bản hiện tại.
8. **Nút nâng cấp** có 3 trạng thái, kích thước 720×150, 9-slice:
   - **Đủ tiền:** xanh lá, có icon coin và giá.
   - **Thiếu tiền:** xám, giá màu đỏ. Bỏ dòng chữ "Not enough gold" trôi lơ lửng.
   - **Max level:** chữ MAX, màu vàng.

Nộp các file sau:
- Ảnh mock tổng: `066-relic-panel-mock.png`, gồm 3 bản Common, Epic, Legendary đặt cạnh nhau.
- Từng lớp rời để code ghép: `panel-frame` 9-slice, `ribbon` (trắng, code tự tô màu), `pedestal-glow` (trắng + alpha), `stat-box` 9-slice, `shard-bar` (frame + fill), `btn-upgrade` 3 trạng thái.
- Một bảng ghi tọa độ và kích thước từng phần: `066-relic-panel-layout.md`.

## T3 · VFX đánh và hồi máu (bỏ hẳn bản 065)

Bản 065 chỉ là ngôi sao trắng phẳng, nên **vẽ lại theo kiểu cartoon có màu và có viền**, giống hiệu ứng trong game mobile chibi. Mỗi hiệu ứng là **dãy khung rời** cùng kích thước, cùng tâm. Lớp nào cần tô màu bằng code thì ghi rõ trong báo cáo.

| ID | Hiệu ứng | Khung | Cỡ | Mô tả |
|---|---|---|---|---|
| V1 | hit-melee | 5 | 256 | Vệt chém cong trắng-vàng có viền cam, kèm 3–4 mảnh văng hình tam giác |
| V2 | hit-impact | 4 | 256 | Vòng nổ "POW" cartoon (không chữ): đĩa vàng răng cưa, lõi trắng, viền đen mảnh |
| V3 | crit | 6 | 320 | To hơn V2: tia đỏ-cam, vòng sóng, 6 mảnh văng |
| V4 | heal | 6 | 256 | Dấu cộng xanh lá bo tròn có viền xanh đậm, 3 dấu nhỏ bay lên mờ dần, vòng sáng xanh dưới chân |
| V5 | heal-number-bg | 1 | 128×64 | Nền bo tròn xanh nhạt cho số hồi máu (tuỳ chọn) |
| V6 | shield/block | 4 | 256 | Mảnh khiên xanh dương loé lên rồi vỡ |

Yêu cầu chung cho VFX:
- Nền trong suốt sạch, không có viền halo trắng quanh mép.
- Đường đi của hiệu ứng phải đọc được ở cỡ 100px, tức cỡ thật trên điện thoại.
- Nộp `066-vfx-sheet.png` (đặt trên nền cỏ của trận) và mỗi hiệu ứng một GIF ở 12 fps.
- Không ghi đè `RangedImpacts` riêng của từng quân.

## T4 · Tự kiểm (Stage C)

Ghi kết quả vào `chat/check/066-selfaudit.md`. Với **mỗi** ảnh, trả lời 4 câu:
1. Có hạt nhiễu không?
2. Có dư nền hoặc halo không?
3. Tâm và kích thước các khung có khớp nhau không?
4. Nhìn 5 độ hiếm cạnh nhau có phân biệt ngay được không?

Câu nào có lỗi thì tự sửa xong mới báo.

## Báo cáo (MỘT mục trong `doc/MESSAGES.md`)
```
## LÔ-066 · <ngày> · Codex
- T1 khung 5 độ hiếm: ĐẠT/CHƯA · chat/check/066-relic-frames.png
- T2 panel: ĐẠT/CHƯA · 066-relic-panel-mock.png + layout.md
- T3 VFX V1–V6: ĐẠT/CHƯA · 066-vfx-sheet.png + gif
- Self-audit: 066-selfaudit.md
- Không gắn runtime, không commit. csharp_check: N nguồn sạch.
```
