# YÊU CẦU VẼ 073 · Icon tiền trong trận (chỉ vẽ, chờ user duyệt)

**Vấn đề:** trong trận, tiền dùng để Roll (hiện ghi "Gold 40", giá Roll 20) đang dùng **chung icon** với vàng ngoài sảnh (đồng xu vàng có vương miện, `HomeChrome/coin`). Người chơi dễ tưởng Roll tốn vàng thật của tài khoản.

**Cần:** **1 icon** riêng cho tiền trong trận, tên file `battle-coin`.
- Gợi ý: đồng xu **bạc-xanh lam** khắc hình **xúc xắc** hoặc **thanh kiếm**. Hướng khác cũng được, miễn là một dấu hiệu khác hẳn vương miện.
- Phải **khác rõ** đồng vàng vương miện khi nhìn lướt, cả về màu lẫn hình khắc.
- Phong cách giống bộ icon đã duyệt (`chat/check/072-icons-sheet.png`): viền đen dày, màu bão hoà, có điểm sáng bóng, nhìn rõ ở cỡ 32 pt.
- Gửi thêm **2 phương án khác** để user chọn.

**Nộp:**
- `chat/check/073-battle-coin.png`: 3 phương án trên nền **trong suốt**, mỗi ô 400×400, xếp một hàng ngang.
- Một ảnh ghép thử: nút Roll xanh (xúc xắc + icon + số "20") và ô "Gold 40" khi đã thay icon. Bên cạnh đặt đồng vàng vương miện để so sánh.

**Chưa gắn vào game.** User chọn xong, Claude cắt thành `Resources/Glyphs/battle-coin.png`. Code đã chờ sẵn file này và sẽ tự dùng khi file có mặt.
