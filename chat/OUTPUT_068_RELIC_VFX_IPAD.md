# Lô 068 · Kết quả và bằng chứng

- A1 · `chat/check/068-relic-frames.png`. Bốn bậc thực tế lấy từ catalog: Common, Rare, Epic, Legendary. Khung xanh lá là biến thể duyệt màu, chưa đặt tên độ hiếm hay thêm vào catalog.
- A2 · `chat/check/068-relic-panel.png`. Tái sử dụng mẫu 066 với bệ sáng, cấp hiện tại → cấp tiếp theo và ba trạng thái giá. Số liệu minh họa.
- A3 · `chat/check/068-vfx-sheet.png` và năm GIF `068-{melee,impact,crit,heal,shield}.gif`. Tái sử dụng bộ màu 066. V5 là nền số hồi máu tĩnh tùy chọn, có trong sheet. Lô này chưa import art mới vào Resources.
- B1 · Nền dock Home và dock chứa nút dice kéo tới hai mép. Các nút vẫn nằm trong chiều rộng bố cục safe area.
- B2 · FPS chữ 22px ở góc trên trái safe area, chỉ được biên dịch trong Development Build.
- B3 · Đã chỉnh khe ở danh sách Event, thẻ Mythic, bảng kết quả, lưới Relic, bộ lọc và lưới Mercenaries. Nhãn thẻ Relic tăng lên 28, nút Open All cao hơn, Back Relic hạ khỏi mép trên. Nút bị cắt trong lúc cuộn vẫn phải tuân theo mask của danh sách.
- C · `tools/csharp_check.sh` sạch trên 190 nguồn, 14/14 bộ test shell đạt. Unity và Xcode build bản Development iOS Simulator thành công. Đã chụp đủ 9 ảnh Home, Battle và Mythic trên iPhone 18 Pro, iPhone SE 3 và iPad Pro 11 M5.
- Audit nút · 210/210 lượt đo đạt, vượt ngưỡng 200 của mẫu 222 cũ. 12 lượt cũ nằm ngoài viewport lúc đầu của hai danh sách cuộn sau chỉnh sửa. Xem `chat/check/068-button-audit.md`.
- Ảnh runtime xác nhận dock Home/Battle chạm hai mép trên iPad, các nút vẫn tập trung giữa, FPS ở trên trái và không đè panel Mythic. Chưa QA máy thật.
