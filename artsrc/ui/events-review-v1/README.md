# Quest, Spin và Lucky Reward · demo

Mở [index.html](index.html) trong trình duyệt để thử. Ba nút trên cùng đổi màn. Số dư Bone Coin đầu demo là 1.050 để thử các hệ số; tiến độ reset khi tải lại. Các nút mô phỏng wave và roll dùng để kiểm UI.

Spin dùng sáu giá trị ô từ ảnh mẫu với xác suất đều trong demo. Danh sách Reward Preview hiển thị các hàng đọc được, xếp theo thứ tự điểm tăng dần. Bốn hàng 5.000 được giữ riêng để đối chiếu. Ý nghĩa lặp mốc, phần bảng bị khuất và luật ô One More cần được chốt trước khi tích hợp. Các mục tiêu Quest, thời gian đếm ngược và phần thưởng thử ở Lucky Reward dùng để xem bố cục.

Bộ [icon-sheet.png](icon-sheet.png) tạo bằng công cụ ImageGen tích hợp. Icon riêng cắt từ sáu ô của sheet, giữ alpha. Gold, Gem, Mythic Stone, nền Home và hai font lấy từ game để giữ tông hiện tại. Vòng quay dựng bằng CSS và quay bằng Web Animations để đồng bộ vị trí kim với kết quả.

## Prompt ảnh

> Generate one production concept sprite sheet for SpinSquadAgain, a cheerful mobile 2D chibi fantasy game. Truly transparent background, six isolated icons in exact 3 columns × 2 rows, each centered in its cell with generous safe margins. Top left Quest: two gold stars over small folded parchment. Top middle Spin: compact wooden prize wheel, three cyan/purple/gold wedges, coral pointer. Top right Lucky Reward: rich green four-leaf clover with tiny golden stem. Bottom left Bone Coin: round gunmetal and silver medallion with ivory cute skull emblem, no scary realism. Bottom middle Achievement: silver lavender medal with a violet star and short ribbon. Bottom right Milestone Chest: squat golden chest, dark wood, big clean keyhole. Style: casual chibi mobile game inventory art, thick almost black outlines, simple matte cel shaded colors, chunky readable shapes at 48px. No text, letters, numbers, glows, backdrop, drop shadows or other floating particles. One sheet only.
