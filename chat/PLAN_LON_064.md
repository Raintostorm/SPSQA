# PLAN LỚN 064+ · SpinSquad · 2026-11-06

Ba bên cùng làm:
- **User** chạy Unity, chụp ảnh và quyết định.
- **ChatGPT/Codex** vẽ art, cắt art, viết công cụ và test.
- **Claude** chỉ được gọi để kiểm tra theo lô, rồi gắn vào code.

Mỗi lô ChatGPT phải làm **HẾT** rồi mới báo. Báo cáo ghi vào `doc/MESSAGES.md`, kèm ảnh chứng minh trong `chat/check/`.

---

## 0. Tình trạng hiện tại

| Mục | Trạng thái |
|---|---|
| Animation: Summon, Chest, LevelUp, Relic, Victory, ví đổi màu | Đã có code; user đã xem, "tạm ổn" |
| Commit | ĐÃ push lên main (0b1f20af) |
| Chapter 1-2 | Cấu hình 10 wave; chưa chơi đủ 1 lượt để kiểm |
| Nút Chapters mới (tròn, cạnh BATTLE) | Đã viết code, **chưa thấy chạy** (Codex báo bấm không đổi màn; có thể là bản trước khi sửa) |
| Ribbon Defeat xám (058) | Chờ user gật |
| Sao đánh giá | Chờ user chọn luật hoặc bỏ |
| QA trên máy thật | Chưa làm |

---

## A. USER: việc cần làm trước, khoảng 15 phút

2. **Nút Chapters:** bấm Play, bấm nút tròn cạnh BATTLE.
   - Nếu mở được màn chọn chapter thì báo "ok".
   - Nếu không mở được, chụp ảnh và gửi lại.
3. **Defeat xám:** chọn "dùng" hoặc "không" (ảnh ở `chat/check/058*`).
4. **Sao đánh giá:** chọn 1 trong 3.
   - (a) 3 sao = thắng mà không mất quân, 2 sao = mất dưới một nửa, 1 sao = thắng.
   - (b) Chấm sao theo số máu còn lại.
   - (c) Bỏ hẳn.
5. **Icon chỉ số relic:** mở chi tiết một relic và xem icon ATK/HP có phải bộ mới không.
   - Nếu đúng thì Codex xoá 9 file UiRefresh cũ.

Gửi Claude **một tin duy nhất** gồm đủ 4 câu trả lời.

---

## B. LÔ CHATGPT 065 · BẮT BUỘC LÀM HẾT MỚI BÁO

Dán nguyên phần này cho ChatGPT.

> Bạn là Codex/ChatGPT trong dự án SpinSquad, repo `~/SpinsquadAgain`.
> - Đọc `CLAUDE.md`, `doc/COORDINATION.md` và `chat/PLAN_LON_064.md` mục B.
> - Claim từng task trong `doc/.claims/<ID>/owner.md`.
> - KHÔNG commit toàn repo, KHÔNG reset/restore.
> - KHÔNG sửa `.unity`, `BuffProcVisual.cs`, `SlowFrostVisual.cs`, `SpriteFlash.shader`.
> - Art mới chỉ là **demo** để user duyệt, chưa được gắn vào game.
> - Cuối lô: viết **MỘT** mục báo cáo trong `doc/MESSAGES.md` theo mẫu ở mục E. Mỗi ý ghi rõ ĐẠT hoặc CHƯA ĐẠT, kèm đường dẫn ảnh.

### B1. Dọn dẹp, không cần art
- **D2:** liệt kê mọi `Resources.Load` hoặc `ApprovedUiArt.Get` trỏ tới file không tồn tại. Viết `tools/missing_resources.py` và in danh sách.
- **D3:** liệt kê file trong `Resources/` mà không chỗ nào trong code gọi tới. Chỉ báo cáo, **không xoá**.
- **D4:** nếu user đã gật mục A5, xoá 9 file UiRefresh (atk, defense, hp, mp, range, speed, coin, gold, battle) và kiểm lại bằng `tools/csharp_check.sh`.

### B2. Test (TEST-001)
- 13/13 đã qua (stub Mythic đã sửa). Chỉ bổ sung test mới:
- Thêm test cho các trường hợp sau:
  - `AnimatedCounter.Wallet`: tăng thì đổi màu xanh, giảm thì không.
  - `GameBalance.WavesForLevel`: chapter 1-1 đến 1-5.
  - Đồng hồ bảo hiểm Legendary: `LegendaryPity - SummonsSinceLegendary` không bao giờ âm.

### B3. Art demo (vẽ lớp rời; lớp sáng chỉ dùng màu TRẮNG, hình nằm ở kênh alpha)
Trước khi vẽ: soát asset hiện có, không vẽ trùng. Icon vibration GIỮ điện thoại rung (đã chốt), không vẽ lại.
Mỗi ảnh nộp kèm một **sheet so sánh** đặt trên nền navy `#1B2440` và trên nền cỏ.

| ID | Thứ cần vẽ | Kích thước | Yêu cầu |
|---|---|---|---|
| A-065-2 | Icon tab dock: `chapters` (cái lều/bản đồ) | 256 | Cùng độ phong phú với `HomeChrome/shop`; KHÔNG được một màu |
| A-065-3 | Khung ô "wave" cho HUD trận (thanh tiến trình 10 nấc) | 900×80, 9-slice | Nền navy, nấc vàng |
| A-065-4 | Badge "NEW" và chấm đỏ thông báo | 96 | Dùng cho Shop và Relic |
| A-065-5 | Lớp `hit-spark` (4 khung) và `crit-burst` (1 khung) | 256 | Chỉ trắng + alpha, mép mềm, không hạt nhiễu |
| A-065-6 | Lớp `heal-plus` (dấu cộng bay lên) | 128 | Chỉ trắng + alpha |

Lớp sáng có dạng tròn hoặc mờ thì **dựng bằng gradient toán học** (PIL, script đặt trong `tools/`), không dùng máy tạo ảnh.

### B4. Tự kiểm trước khi báo (Stage C)
- Mở lại từng ảnh và tự trả lời ba câu: có hạt nhiễu không? Có dư nền không? Tâm có lệch không?
- Ghi kết quả vào `chat/check/065-selfaudit.md`.

---

## C. CLAUDE: việc sẽ làm khi lô 065 về

User chỉ cần gửi: "lô 065 xong".

1. Đọc mục báo cáo trong MESSAGES và xem ảnh ở `chat/check/065*`, chấm điểm vào `chat/claude.md`.
2. Gắn những thứ ĐẠT:
   - Thanh wave → HUD trận.
   - Badge NEW → Shop.
   - `hit-spark`/`crit-burst`/`heal-plus` → hiệu ứng đánh, chỉ khi user đã gật.
3. Sửa nút Chapters nếu user báo lỗi.
4. Nếu user chọn luật sao: viết `StarRating` vào ResultPanel (`star-big`/`star-empty` đã có sẵn).
5. Biên dịch, rồi ghi "chưa chạy Unity".

---

## D. Chặng cuối: QA máy thật (UI-003/004)

User build ra điện thoại và đi theo checklist, mỗi bước chụp 1 ảnh:
1. Home → Shop → mua 1 món: gold đổi xanh rồi trở về.
2. Summon x10: cầu tụ sáng, thẻ lật, chưa lật thì chưa lộ màu.
3. Mở rương: nắp bật, có ánh sáng sau rương.
4. Nâng quân: cột sáng, sao bay, có mũi tên nhỏ.
5. Nâng relic: vệt quét sáng, level nhảy, chỉ số đếm lên.
6. Đánh 1-2 đủ 10 wave: thắng thì có confetti và ribbon.
7. Thua 1 trận: ribbon rơi xuống.
8. Bấm nút x3 tốc độ trong lúc có animation UI: animation không bị nhanh lên.
9. Kiểm tai thỏ/notch: không có nút nào bị che.

Lỗi nào thì gom lại gửi một lần.

---

## E. Mẫu báo cáo cho ChatGPT/Codex

```
## LÔ-065 · <ngày> · Codex
- D2: ĐẠT/CHƯA · <số lượng> · tools/missing_resources.py
- D3: ...
- TEST-001: x/13 qua + n test mới
- A-065-1..6: ĐẠT/CHƯA · chat/check/065-*.png
- Self-audit: chat/check/065-selfaudit.md
- csharp_check: N nguồn sạch. Chưa chạy Unity.
```

## Luật tiết kiệm token
- Claude chỉ xem **ảnh check và mục báo cáo**, không đọc lại toàn bộ log.
- Mỗi lần gửi Claude thì gom đủ cả lô. Không gửi từng ảnh một.
