# LAYOUT · Tỉ lệ căn chung cho iPhone · Android · iPad (user chốt 2026-11-12)

Game hỗ trợ **cả 3 nền tảng**, chỉ chạy màn hình dọc (portrait). Canvas thiết kế là **1125×2436**, và **1 pt = 3 px canvas**.

## 1. Ba nhóm máy (chia theo tỉ lệ cao/rộng của safe area)
| Nhóm | Tỉ lệ cao/rộng | Ví dụ | CanvasScaler `match` | Cột nội dung |
|---|---|---|---|---|
| **Dài** | ≥ 2.0 | iPhone X trở lên, phần lớn máy Android | 0 (theo bề ngang) | full 1125 |
| **Ngắn** | 1.7 – 2.0 | iPhone SE, Android 16:9 | 0.5 | full; các khối giữa co theo chiều dọc |
| **Bảng** | < 1.7 | iPad 4:3, máy tính bảng Android 16:10 | 1 (theo chiều cao) | rộng tối đa **1400 px**, căn giữa |

Code dùng **một hàm duy nhất**, `LayoutClass.Current`. Không file nào được tự tính tỉ lệ màn hình.

## 2. Hai lớp
- **Nền:** trời, cỏ, cảnh trận, hoa văn, lớp tối, cùng *nền* của dock và thanh trận. Lớp này nằm **ngoài** SafeArea và phủ kín màn hình.
- **Nội dung:** nút, chữ, thẻ. Lớp này nằm **trong** SafeArea. Ở nhóm Bảng, nội dung còn nằm trong một cột rộng 1400 px.

## 3. Chia vùng dọc (tính trong safe area, từ trên xuống)
| Vùng | Chiều cao | Chứa |
|---|---|---|
| Thanh trên | 7% | ví tiền, nút back, ⚙, ☰, thông tin wave |
| Nội dung | phần còn lại, co giãn | cảnh, danh sách, panel |
| Vùng hành động | 1/3 dưới | nút chính (BATTLE, Roll, Summon, Upgrade) |
| Dock / thanh trận | 9% (Bảng: 7%) | tab chính hoặc dice |

Nút chính **luôn nằm trong 1/3 dưới**, vì đây là vùng ngón cái dễ chạm.

## 4. Kích thước nút (icon là chính, chữ là phụ)
| Loại | Kích thước | Chữ |
|---|---|---|
| Nút chính | cao ≥ 64 pt (192 px); rộng 50–60% cột | 1 từ ≤ 8 ký tự, cỡ ≥ 40 px |
| Tab dock | 56×56 pt; icon chiếm 70% | **không chữ**; tab đang chọn có nền sáng |
| Nút tròn (☰ ⚙ back ✕ x2 ›) | 48×48 pt; vùng chạm ≥ 44 pt | không chữ |
| Ô chức năng (Quest, Spin, Lucky…) | 64×64 pt | icon + nhãn nhỏ 22–26 px, được phép bỏ |
| Nút có giá | icon tiền + số; thiếu tiền thì số đỏ | không ghi "Buy" |

## 5. Khoảng cách
- Giữa hai nút: ≥ 8 pt. Giữa hai khối: 16 pt.
- Lề trái và phải của cột: 16 pt (Bảng: 24 pt).
- Tất cả khoảng cách là bội số của 4 pt.

## 6. Luật icon
- Mỗi chức năng chỉ có **một** icon, dùng ở mọi nơi trong game (dock, popup, shop đều dùng cùng một icon).
- Chỉ ghi chữ khi icon không tự nói lên được nghĩa, ví dụ tên màn hoặc số lượng.
- Icon có viền đen dày, đổ bóng nhẹ và cùng bộ màu với icon dock hiện có. Ở cỡ 48 pt vẫn phải đọc ra được.
