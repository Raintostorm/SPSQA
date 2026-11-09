# UI-086 · Nút và rương riêng cho sự kiện

Mở [index.html](index.html) trong trình duyệt rồi bấm lần lượt ba nút. Demo chỉ thử hình ảnh và nhịp chuyển động; không ghi tiến độ game. Font và nền cảnh lấy từ demo trước để dễ so sánh.

| Sự kiện | Sheet mới | Nhịp demo |
|---|---|---|
| Quest | [Nút navy viền vàng, rương sao](quest-sheet.png) | Rung → bật nắp → sao vàng bung |
| Lucky Reward | [Nút lá xanh, hộp lá sen](lucky-sheet.png) | Nảy → gợn nước → hiện thưởng |
| Spin | [Nút tím viền đồng, rương khóa xương](spin-sheet.png) | Vòng quay giảm tốc, kim nảy → chớp sao → hiện rương |

Ba PNG nguồn tạo bằng công cụ ImageGen tích hợp, RGBA 1536×1024, có alpha trong suốt. `preview.js` ghi vùng lấy ảnh cho demo. Nắp đóng/mở hiện là hai pose concept; khi tích hợp cần căn đáy và thân trước khi xuất sprite. Chữ, giá và trạng thái nút do UI vẽ riêng.

Prompt chung: sheet sprite nền alpha, fantasy 2D chibi, nét viền đậm, màu phẳng, ba trạng thái nút normal/active/disabled có giữa trống, cặp rương đóng/mở và các mảnh hiệu ứng riêng. Quest dùng men navy, đồng thau, khóa sao và tia vàng; Lucky dùng lá ngọc lục, hộp lá có hạt sương, gợn nước và giọt; Spin dùng men tím, đồng cổ, khóa xương, kim đồng và tia tím. Không chữ, số hay watermark trong asset.
