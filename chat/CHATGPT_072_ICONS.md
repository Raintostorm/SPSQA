# YÊU CẦU VẼ 072 · Bộ icon bổ sung (chỉ vẽ, chờ user duyệt)

Game: SpinSquad, game mobile 2D chibi đánh tự động, màn hình dọc. Luật nút: **ưu tiên icon, hạn chế chữ**.

**Phong cách bắt buộc:** đồng bộ với bộ icon đã duyệt `chat/check/070-icons-actions.png` (biểu đồ cột xanh lá, tua nhanh, rương có dấu tick).
- Viền đen dày, màu bão hoà, đổ bóng nhẹ và có điểm sáng bóng.
- Nhìn rõ ở cỡ 48 pt (khoảng 144 px).
- **Không** dùng phong cách một màu tối giản; user đã chê ở 038/039.

**Định dạng:**
- Một sheet PNG nền **trong suốt**, lưới 3 cột × 3 hàng, mỗi ô 400×400.
- Mỗi icon nằm giữa ô và cách mép ít nhất 30 px.
- Không có chữ trong icon, trừ số ở icon 5.

| # | Tên file | Nội dung |
|---|---|---|
| 1 | `skip` | Hai tam giác chạm vạch đứng (bỏ qua), trắng viền đen, ánh xanh nhạt. **Phải khác** icon tua nhanh đã có. |
| 2 | `minus` | Dấu trừ đỏ dày, cùng bộ với `Glyphs/plus` hiện có. |
| 3 | `damage-dealt` | Thanh kiếm chém kèm tia đỏ cam (sát thương gây ra). |
| 4 | `damage-taken` | Khiên bị nứt kèm tia đỏ (sát thương nhận vào). |
| 5 | `daily` | Lịch có số **1** và mặt trời nhỏ (nhiệm vụ ngày). |
| 6 | `weekly` | Lịch có số **7** và ngôi sao (nhiệm vụ tuần). |
| 7 | `merge` | Hai mũi tên chụm vào một ngôi sao (ghép quân). Đổi chỗ cho icon nâng cấp đang dùng tạm. |
| 8 | `sell` | Túi vàng kèm mũi tên đi ra (bán quân). |
| 9 | `stay` | Lá cờ cắm hoặc nút tick xanh (ở lại, đóng hộp xác nhận). |

**Nộp:**
- `chat/check/072-icons-sheet.png`.
- Một ảnh `072-icons-preview.png`: đặt 9 icon thu nhỏ còn 144 px lên nền navy `#1B2440` và lên nền cỏ xanh để kiểm độ rõ.

**Chưa gắn vào game.** User duyệt xong thì Claude cắt và gắn.
