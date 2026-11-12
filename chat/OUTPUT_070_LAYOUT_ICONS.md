# Lô 070 · Layout, Relic, VFX và icon

- **L1:** Tập trung phân loại Tall / Short / Tablet vào LayoutClass; SafeAreaRoot đặt hệ số canvas 0 / 0,5 / 1 và giới hạn cột tablet 1400 đơn vị thiết kế. Bỏ 8 điểm đặt hệ số ngoài SafeAreaRoot, bỏ logic ghi nhớ hệ số cũ. Home, Battle, Mythic, Shop, Relic, Upgrade, Chapter và Result đã chuyển các khối chính sang anchor/vùng dùng chung. Một số kích thước và khoảng cách bên trong vẫn dùng đơn vị thiết kế cố định; chưa có số đo chứng minh toàn bộ nút đạt §4–5.
- **L2:** Giữ bộ khung Relic bốn bậc đã có, thêm bệ phát sáng theo bậc vào chi tiết. Shards đọc theo thứ tự đang có / cần. V1–V4 và V6 đã có đường gọi runtime từ lô trước; bổ sung V5 (nền cho số hồi máu) vào DamagePopup, tuân theo Effects. Không sửa các file bảo vệ hay scene.
- **L3/L4:** [119 nhóm nút](check/070-icon-inventory.md), gồm cả nhóm sinh từ catalog. [Ba icon mới](check/070-icons-actions.png): sort-level, battle-speed, claim-reward. [iPhone 18 Pro](check/070-mock-iphone18pro.png), [iPhone SE 3](check/070-mock-iphonese3.png), [iPad Pro 11](check/070-mock-ipadpro11.png) là ảnh ghép minh họa Home/Battle. Các icon mới chưa gắn vào game. Khi triển khai speed cần giữ chỉ báo x1/x2/x3; ảnh ghép chỉ minh họa biểu tượng.
- **L5:** C# sạch (191 nguồn), 14/14 bộ test shell qua; Unity iOS Development và Xcode Simulator build thành công. Chụp 21 ảnh. ADB không có thiết bị kết nối; chưa QA Android hay máy thật. Ảnh Relic là màn danh sách; không dùng để xác nhận chi tiết bệ. Chưa kiểm tra chuyển động VFX bằng video.

## Kiểm ảnh

[Bảng ảnh 21 màn](check/070-simulator-review.jpg). Mỗi ô là **vùng §3 / viền trống ngoài thiết kế / thành phần đè nhau**. Dấu * là điểm cần kiểm thêm, ghi dưới bảng.

| Màn | iPhone 18 Pro | iPhone SE 3 | iPad Pro 11 |
|---|---|---|---|
| Home | Đúng / Không / Không | Đúng / Không / Không | Đúng / Không / Không |
| Battle | Đúng / Không / Không | Đúng* / Không / Không* | Đúng / Không / Không |
| Mythic | Đúng / Không / Không | Đúng / Không / Không | Đúng / Không / Không |
| Shop | Đúng / Không / Không | Đúng / Không / Không | Đúng / Không / Không |
| Relic | Đúng / Không / Không | Đúng / Không / Không | Đúng / Không / Không |
| Chapter | Đúng / Không / Không | Đúng / Không / Không | Đúng / Không / Không |
| Result | Đúng / Không / Không | Đúng / Không / Không | Đúng / Không / Không |

* Trên SE 3, cụm chữ Wave/Allies sát cạnh dưới của nền header. FPS dev nằm ở góc trên trái, gần mép trên của header. Chữ đọc được; nên rà lại lề dọc khi chuẩn hóa nốt các điểm còn dùng offset cố định.
* Các ảnh dùng bản phát triển và thiết bị giả lập. Thanh an toàn hệ thống và cột nội dung tablet là phần bố cục chủ đích.
