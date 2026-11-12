# Lô 068 · Kết quả và bằng chứng

- A1 · `chat/check/068-relic-frames.png`. Bốn bậc thực tế lấy từ catalog: Common, Rare, Epic, Legendary. Khung xanh lá là biến thể duyệt màu, chưa đặt tên độ hiếm hay thêm vào catalog.
- A2 · `chat/check/068-relic-panel.png`. Tái sử dụng mẫu 066 với bệ sáng, cấp hiện tại → cấp tiếp theo và ba trạng thái giá. Số liệu minh họa.
- A3 · `chat/check/068-vfx-sheet.png` và năm GIF `068-{melee,impact,crit,heal,shield}.gif`. Tái sử dụng bộ màu 066. V5 là nền số hồi máu tĩnh tùy chọn, có trong sheet. Lô này chưa import art mới vào Resources.
- B1 · Nền dock Home và dock chứa nút dice kéo tới hai mép. Các nút vẫn nằm trong chiều rộng bố cục safe area.
- B2 · FPS chữ 22px ở góc trên trái safe area, chỉ được biên dịch trong Development Build.
- B3 · Đã chỉnh khe ở danh sách Event, thẻ Mythic, bảng kết quả, lưới Relic, bộ lọc và lưới Mercenaries. Nhãn thẻ Relic tăng lên 28, nút Open All cao hơn, Back Relic hạ khỏi mép trên. Nút bị cắt trong lúc cuộn vẫn phải tuân theo mask của danh sách.
- C · `tools/csharp_check.sh` sạch trên 190 nguồn với DLL package Unity có sẵn. 14/14 bộ test shell đạt. Chưa đo lại mục tiêu 200/222 và chưa chụp 9 ảnh Simulator của bản 068. Unity repo chính đang mở tại lần kiểm tra. Chưa QA máy thật.
