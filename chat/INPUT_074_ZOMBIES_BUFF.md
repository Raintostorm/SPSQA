# LÔ 074 · Zombie Chapter 2 + icon buff Hurry or Stronger + icon tiền trận · BẮT BUỘC LÀM HẾT MỚI BÁO

**Chỉ vẽ demo để user duyệt. CHƯA gắn vào game.** Claude sẽ gắn sau khi user chốt.

**Bối cảnh:** SpinSquad là game auto-battler chibi 2D, màn hình dọc.
- Chapter 1 dùng 6 slime làm **địch**, art nằm ở `Assets/_Project/Resources/ChapterOneSlimes/`.
- Chapter 2 dùng **zombie làm địch, cùng số lượng và cùng cấu trúc** với bộ slime.

## Z · 6 zombie địch (đối chiếu 1-1 với slime)
| Slot | Slime tương ứng | Zombie gợi ý | Kiểu |
|---|---|---|---|
| common 1 | Amber Slime | **Walker**: áo rách, đi lết | cận chiến |
| common 2 | Green Slime | **Spitter**: bụng phình, nhổ dịch xanh | tầm xa |
| common 3 | Stone Slime | **Brute**: to béo, nắm đấm lớn | cận chiến, trâu |
| common 4 | Violet Slime | **Bone Archer**: zombie cầm cung xương | tầm xa |
| elite | Bramble Slime | **Gravedigger**: cầm xẻng, đội mũ | cận chiến |
| boss | Slime Overlord | **Zombie King**: đội vương miện gỉ, áo choàng rách, cỡ to | cận chiến |

**Định dạng: giống hệt slime để dùng lại code.**
- Mỗi zombie có 1 sheet **4×4 = 16 khung** (1254×1254), cùng thứ tự hàng với `amber.png`.
- Mỗi zombie có thêm 1 sheet đòn đánh **6 khung**, cùng bố cục với `amber_bite.png` (1536×1024).
- Mở 2 file slime đó để copy đúng lưới và vị trí chân. Chân của mọi khung đặt trên **cùng một đường đáy**.
- Nhìn từ bên trái sang phải, quay mặt về phía quân ta, giống slime.

**Phong cách:**
- Chibi tròn, viền đen dày, màu tươi sáng (da xanh lá nhạt, má tím). Dễ thương hơi hài, **không ghê rợn và không máu me**, để hợp với game.
- Đọc rõ ở cỡ nhỏ trên sân. Các zombie phải phân biệt được bằng **dáng người** chứ không chỉ bằng màu.

**Nộp:**
- `chat/check/074-zombie-<tên>.png` và `074-zombie-<tên>-attack.png` cho từng con.
- `chat/check/074-zombie-lineup.png`: 6 con đứng cạnh 1 slime và 1 quân ta để so tỉ lệ.

## B · Icon buff "Hurry or Stronger" (Legendary)
**Ý nghĩa:** thắng wave nhanh thì được coin; nếu chậm thì quân mạnh lên.

**Gợi ý hình:** đồng hồ cát vàng chia đôi, nửa trái có đồng xu, nửa phải có nắm đấm hoặc mũi tên đi lên.
- Cùng bộ với các icon buff Legendary hiện có, khung vàng.
- PNG nền trong suốt, 400×400. Lưu `chat/check/074-buff-hurry.png`.

## C · Icon tiền trong trận (gộp từ 073, nếu chưa vẽ)
Xem `chat/CHATGPT_073_BATTLE_COIN.md`. Vẽ 3 phương án vào `chat/check/073-battle-coin.png`.

## Tự kiểm trước khi báo
- 6 zombie đủ 2 sheet mỗi con, đúng lưới slime, chân thẳng một đường.
- Nền trong suốt, không lẫn chữ hay hình mờ (watermark).

**Báo cáo:** ghi một mục `## LÔ-074` trong `doc/MESSAGES.md`.
