# Kế hoạch sửa và kiểm tra trước Daily Quest và Event

2026-11-07 · PLAN-071

Play Mode ở 1125×2436 đã xác nhận nút Chapters, luồng 1-2 qua đủ 10 wave với sát thương thử, và khiên Bodyguard ở ×1/×3. Chưa xác nhận thưởng cuối trận, Next Level hay toàn bộ luồng trên máy thật. Xem [QA-070](MESSAGES.md#qa-070--2026-11-07--codex--review).

## 1. Sửa Shop và giao dịch lưu

- Tách loại sản phẩm khỏi cờ mua theo ngày trong hộp xác nhận Shop. Gói Keys hiện đúng hình chìa khóa, số lượng, giá gems và nhãn trao đổi; gói Gold và hai loại shard hiện đúng nội dung tương ứng.
- Đưa thao tác trừ tiền, cấp vật phẩm và cập nhật trạng thái vào cùng `SaveSystem.Transact`. Rà các đường Shop đổi Gold/Keys, mua shard và nhận gems test, Summon ×1/×10, nâng cấp Ally/Mythic. Với Summon, giữ kết quả dự kiến riêng và chỉ chuyển sang màn reveal khi lưu thành công; gems, shards/stones và pity phải cùng được lưu hoặc cùng hoàn tác.
- Nghiệm thu giao dịch đủ tiền, thiếu tiền, bấm lặp, lỗi ghi save và mở lại game. Món Daily Shop chỉ đánh dấu sold khi mua thành công; hộp mở qua mốc reset không mua nhầm hàng của ngày mới. Lỗi lưu có thông báo để thử lại; ví, kho và UI không báo thành công sai. Giữ giá, phần thưởng, số mảnh và cấu hình test hiện hành.
- Chạy `tools/test_save_transactions.sh`, `tools/test_daily_shop.sh`, `tools/test_summon.sh` và kiểm tra luồng thật trong Unity. Bổ sung kiểm tra lỗi lưu ở đường sản phẩm nếu bộ hiện tại chỉ kiểm lớp dữ liệu.

## 2. Kiểm thưởng cuối trận và sửa UI có lỗi tái hiện

- Dùng hồ sơ QA riêng để chạy từ Chapter 1-2 qua wave 10 đến màn Result. Kiểm thưởng đúng luật (250 gems mỗi lần thắng 1-2), số dư sau khi mở lại game, Next Level vào 1-3, và Back/Retry không phát lại thưởng của trận cũ. Thử cả trường hợp lưu lỗi để xác nhận UI không dẫn người chơi tiếp như thể đã ghi nhận qua màn. Sửa đúng đường phát sinh nếu phát hiện lỗi.
- **UI-002** · Mở/đóng danh sách Mythic từ +N trên thẻ buff; kiểm danh sách cuộn, không vô tình chọn buff và có thể tiếp tục thao tác sau khi đóng.
- **UI-003** · Shop đủ/thiếu gems, Summon ×10 cuộn tới kết quả cuối và đóng được, Relic Details trước/sau/đóng trả về đúng vị trí danh sách, Mercenaries → Upgrade → Back giữ vị trí cuộn.
- **UI-004** · Kiểm iPhone X và một tỷ lệ màn hình khác. Kiểm safe area, chữ số dài, nút dễ bấm, popup chặn đúng lớp và mở Recipe/Item không che vùng kéo thả. Ghi rõ ảnh từ Game View hay máy thật và tách kết quả mô phỏng khỏi kiểm cảm ứng trên thiết bị.

## 3. Làm UI phản hồi tốt hơn và đo battle

- Chỉ cập nhật chữ đếm ngược Shop khi số giây hiển thị đổi. Kiểm phản hồi nhấn/đang xử lý của nút giao dịch và dùng lại chuyển động mở/đóng sẵn có khi QA cho thấy thao tác bị khựng. Kiểm cả khi đổi tốc độ trận và khi tắt Effects ở luồng liên quan.
- **PERF-001** · Đo cùng màn, đội hình và lượng VFX ở ×1 và ×3. Ghi thiết bị, bản build, p95 frame time, khung chậm và GC; tách số đo Editor khỏi máy thật. Chỉ tối ưu đường đo được là điểm nghẽn, rồi đo lại với cùng kịch bản.
- Nghiệm thu khi thao tác cuộn, bấm và đóng popup không bị gián đoạn bởi các thay đổi, và có số đo trước/sau cho mọi tối ưu battle được gắn vào game.

## Điều kiện để chuyển sang tính năng mới

Xác nhận giao dịch lưu an toàn và thưởng cuối trận chính xác, xử lý các lỗi UI tái hiện ảnh hưởng mua/nhận thưởng/điều hướng, hoàn thành lượt kiểm bố cục và ghi kết quả đo battle. Nếu thiếu thiết bị, ghi mục kiểm còn mở và mức xác minh thực tế. Sau đợt sửa này mới lập lô Daily Quest; Event vào lô tiếp theo để dùng chung hệ tiến độ và nhận thưởng.
