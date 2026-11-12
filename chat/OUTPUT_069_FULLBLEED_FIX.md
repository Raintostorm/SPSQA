# Lô 069 · Nền toàn màn hình và kiểm tra Simulator

## F1 · Rà các màn theo vùng an toàn

| Màn | Lớp phủ toàn màn hình | Phần nằm trong safe area |
|---|---|---|
| Chapter | Nền màu đã phủ toàn màn, nay hoa văn cùng lớp nền. Lớp tối hộp hướng dẫn được tách riêng. | Banner Chapter, stage, phần thưởng, nút và hộp hướng dẫn. |
| Shop | Nền màu của trang và lớp tối Confirm/Receipt đã tách. | Header minh họa của cửa hàng, ví, danh sách hàng và nội dung popup. |
| Mercenaries / Upgrade | Nền trang nay neo trực tiếp vào khung toàn màn. Lớp tối Stat Details cũng được tách. | Sân minh họa nhân vật, chỉ số và nội dung popup. |
| Chọn buff | Nền đã phủ toàn màn. Hoa văn và lớp tối danh sách Mythic đã tách. | Thẻ chọn buff và nội dung popup. |
| Event | Nền art đã phủ toàn màn. Lớp tối Guide và các hộp xem thưởng đã tách. | Header, danh sách, nút và nội dung hộp thoại. |
| Mythic Recipe | Lớp tối tách khỏi vùng an toàn của HUD. | Panel công thức, số nguyên liệu và nút Summon. |
| Settings | Lớp tối menu, Settings và Battle Settings đã tách. | Menu và nội dung hộp thoại. |
| Relic | Nền vault và lớp tối chi tiết đã phủ toàn màn. Hoa văn kết quả mở relic nay nằm ngoài safe area. | Gallery cuộn, nút, thông tin relic và phần thưởng. |
| Home, Battle HUD, Summon, Summon Results, Result | Đã có nền/dock hoặc nền của cảnh nằm ngoài safe area. Battle được sửa phần cảnh rộng ở F2. | Điều khiển và nội dung. |
| Buff HUD, Battle Unit Info, Merge Reveal | Buff HUD và Merge Reveal chỉ là lớp nội dung nổi. Lớp tối của Battle Unit Info đã phủ toàn màn. | Chỉ số, thẻ nổi và thông tin quân. |

## F2–F4

- iPad hiển thị tiếp ảnh cảnh ở hai bên. Camera giữ chiều cao khung nhìn, còn vùng đặt quân và giới hạn chiến đấu dùng bề ngang cũ. Hai phần cảnh rìa lấy từ chính sprite nền và lật gương.
- Nút Summon dời xuống 55 đơn vị bố cục. Khoảng cách thiết kế 36 đơn vị đến cả hàng nguyên liệu lẫn dòng Mythic bên dưới, tương ứng khoảng 10 pt trở lên ở ba tỉ lệ đã thử.
- Demo bệ relic `chat/check/069-relic-panel.png` có viền phát sáng xám bạc, xanh, tím và vàng. Art chờ duyệt.

## F5 · Kiểm từng ảnh

Mỗi ô ghi **viền đen hoặc dải trống ngoài thiết kế / nội dung đè nhau**. Vùng camera giả lập ở iPhone 18 Pro được tính là phần cứng. Các mép navy/tím ở Chapter, Shop và Result là nền của màn.

| Màn | iPhone 18 Pro | iPhone SE 3 | iPad Pro 11 |
|---|---|---|---|
| Home | Không / Không | Không / Không | Không / Không |
| Chapter | Không / Không | Không / Không | Không / Không |
| Shop | Không / Không | Không / Không | Không / Không |
| Battle | Không / Không | Không / Không | Không / Không |
| Mythic | Không / Không | Không / Không | Không / Không |
| Result | Không / Không | Không / Không | Không / Không |

18 ảnh theo mẫu `chat/check/069-<máy>-<màn>.png`. Bản kiểm tra là Development Build. Chưa kiểm trên máy thật. Tỉ lệ hẹp hơn ngưỡng ảnh battle hiện tại vẫn dùng cơ chế cắt dọc cũ.

C# biên dịch sạch và 14/14 bộ test shell đạt.
