# LÔ 075 · Vẽ lại background tươi sáng + background riêng Chapter 2 (zombie) · BẮT BUỘC LÀM HẾT MỚI BÁO

**Chỉ vẽ demo để user duyệt. CHƯA thay vào game.**

**Yêu cầu chung (sếp user chốt): màu tươi sáng hơn.**
- Bầu trời xanh trong, cỏ xanh lá tươi, độ bão hoà cao, ánh sáng ban ngày.
- Bỏ các mảng tối và xám đục.
- Giữ phong cách cartoon viền đen dày như hiện tại.

**Luật bố cục (màn hình dọc, xem `doc/LAYOUT.md`):**
- Kích thước **1125×2436**, không có chữ, không có nhân vật.
- **Mép trái và mép phải mỗi bên kéo dư 15%** chỉ vẽ cảnh nền (cỏ, cây). iPad sẽ hiện phần này, iPhone thì cắt bớt.
- **Phần trên 7%** để dành cho thanh HUD và **9% dưới cùng** để dành cho dock: cả hai phần chỉ vẽ trời hoặc đất đơn giản, không chi tiết rối.
- **Vùng sân đánh (khoảng 25% đến 80% chiều cao) phải phẳng và sáng màu**, để quân, số sát thương và hiệu ứng nổi rõ lên trên.

## B1 · Vẽ lại tươi sáng (giữ bố cục, chỉ làm sáng và đẹp hơn)
Bản gốc nằm trong `Assets/_Project/Art/Backgrounds/`:
| File gốc | Màn |
|---|---|
| `bg_home_portrait.png` | Home |
| `bg_battle_portrait.png` | Trận Chapter 1 |
| `bg_prep_portrait.png` | Trận, giai đoạn chuẩn bị |
| `bg_upgrade_portrait.png` | Nâng cấp quân |
| `bg_shop_portrait.png` | Shop |
| `bg_treasure_portrait.png` | Relic |

Nộp `chat/check/075-bg-<tên>.png`. Kèm một ảnh `075-bg-compare.png` đặt **trước/sau** cạnh nhau cho cả 6 màn.

## B2 · Background riêng Chapter 2 (đám zombie)
- Chủ đề **nghĩa địa ban ngày, dễ thương**: bia mộ tròn nghiêng, hàng rào gỗ, cây khô có lá xanh, bí ngô, vài đốm sương tím nhạt dưới đất.
- Vẫn **tươi sáng**, trời xanh, **không u ám, không đêm tối**. Phải rõ là chương khác với Chapter 1, nhưng cùng một thế giới.
- Cần 2 bản: `075-bg-ch2-battle.png` (trận) và `075-bg-ch2-prep.png` (chuẩn bị). Hai bản cùng cảnh, khác nhau giống như cặp battle/prep của Chapter 1.
- Thêm `075-bg-ch2-card.png` cỡ 1000×600: ảnh minh hoạ cho thẻ chương ở màn Select Chapter, có thể có zombie. Tham khảo ảnh minh hoạ Chapter 1 hiện có.
- Kèm `075-ch2-mock.png`: background Chapter 2 đặt thử 6 zombie (`chat/check/074-zombie-*.png`) cùng 3 quân ta, để kiểm độ nổi.

## Tự kiểm
- Đúng kích thước, không chữ, không watermark.
- Vùng sân sáng màu, quân nổi rõ. Hai bên có phần dư 15% cho iPad.

**Báo cáo:** một mục `## LÔ-075` trong `doc/MESSAGES.md`.
