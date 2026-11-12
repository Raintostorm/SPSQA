# OUTPUT 067 · Safe area, FPS và UI mobile

## S1 · Safe area

`SafeAreaRoot` xử lý inset theo kích thước và safe area thực của thiết bị. Home dùng chung inset cho ví, BATTLE, Chapters và dock. Nền dock kéo xuống hết mép dưới. Battle dùng chung inset cho HUD và panel Mythic. iPad dùng CanvasScaler theo chiều cao và giới hạn bề ngang của HUD, dock và Settings.

Đã xem ảnh của sáu màn yêu cầu trên ba simulator. Bản cuối không thấy nút/chữ đè lên Dynamic Island hay thanh home. Trên iPhone 18 Pro, ảnh trước và sau cho thấy BATTLE và Chapters thoát khỏi dock, ví tách khỏi Chapter, ☰ tách khỏi Summon và panel Mythic có khe với Gold/dice. SE 3 và iPad có ảnh kiểm bản cuối. Ảnh trước khi sửa chỉ có ba màn trên iPhone 18 Pro, nên không có đối chiếu trước–sau tương đương cho các màn còn lại.

### Vị trí cũ đã bỏ phép tính safe area

Số dòng tính theo working tree trước lô này. Các phép fit nội dung theo kích thước thiết kế vẫn được dùng.

| File | Dòng cũ |
|---|---:|
| ChapterSelectScreen.cs | 43 |
| EventPreviewScreen.cs | 200–202 |
| SummonResultsView.cs | 25 |
| EffectBuffChoiceView.cs | 150 |
| EffectBuffHud.cs | 113–114 |
| DailyShopScreen.cs | 43–45 |
| ResultPanel.cs | 104 |
| TreasureReviewUi.cs | 168–169, 224–225 |
| HomeChrome.cs | 39–40 |
| GemEconomyScreen.cs | 38, 49 |
| SharedSettings.cs | 67–70 |
| BattleUnitInfo.cs | 51–52 |
| AllyUpgradeView.cs | 490–493 |
| MergeReveal.cs | 239–242 |

Battle HUD và Relic Collection cũng được đặt dưới SafeAreaRoot. Trong runtime, chỉ SafeAreaRoot còn đọc `Screen.safeArea`.

## S2 · Độ mượt

Mobile dùng vSync = 0. Target lấy từ tần số màn hình, giới hạn 60–120 fps. Bật ProMotion trong Player Settings. Overlay FPS chỉ biên dịch vào Development Build.

| Simulator | Kích thước (pt) | FPS quan sát | Target | vSync |
|---|---:|---:|---:|---:|
| iPhone 18 Pro | 402×874 | 60,0 | 60 | 0 |
| iPhone SE 3 | 375×667 | 60,0 | 60 | 0 |
| iPad Pro 11 M5 | 834×1210 | 60,0 | 60 | 0 |

Mỗi số đo lấy trong cửa sổ hai giây sau khi màn ổn định. Battle được đo ở Prep. Chưa xác minh 120 Hz, hiệu năng giao tranh hoặc rung trên máy thật.

- RollPanel, RollRewardArt và JackpotPresentation dùng thời gian unscaled. Bộ đếm thời lượng trận trong ResultPanel giữ thời gian game.
- GemEconomyScreen chỉ định dạng lại Mythic Stones và pity khi giá trị đổi. BattleHud không đặt lại vị trí nút tốc độ mỗi frame. MythicFusionPanel bỏ mảng tạm khi tính chữ ký đội hình.
- Các chi phí còn lại gồm quét chữ/nút định kỳ của UiFonts, dựng danh sách buff mỗi 0,15 giây và quét đội hình Mythic mỗi 0,25 giây. Đây là quan sát từ mã nguồn, chưa có số Profiler.

## S3 · Nút và UI

Đã xử lý bảy mục trong INPUT 067. ☰ lên hàng đầu, tốc độ có hai dấu tua và chỉ số ×1/×2/×3, Allies chuyển sang dạng nhãn, nút xem địch vẫn có chức năng. Chapters có nền tròn navy và khoảng cách với dock. Dock có gạch sáng cho tab được chọn khi dock còn hiển thị. Summon bị khóa giữ chữ sáng, hiện lý do trong nút. Dải Mythic có mũi tên riêng ngoài viewport, giữ chỗ ở cuối danh sách. ButtonPress dùng chung scale 0,95, tối trong 0,08 giây, nhả OutBack và gọi click/haptic theo cài đặt.

[Audit từng nút](check/067-button-audit.md) ghi **127/222 lượt đo đạt**. Phần còn lại gồm chữ thẻ Relic cỡ 26, một số khe dưới 8 pt, vùng chạm nhỏ và thẻ cuộn chỉ hiện một phần. Trạng thái Summon thiếu nguyên liệu đã kiểm theo mã, ảnh Mythic trong lô chụp trạng thái đủ nguyên liệu. Kết quả đo raycast không xác nhận âm thanh hay rung trên máy thật.

Đề xuất art · Không có asset mới cần cho bảy sửa lỗi. Dùng SmallButtons và Glyphs sẵn có.

## S4 · Kiểm tra và ảnh

- `tools/csharp_check.sh` sạch, 190 nguồn C#.
- **14/14** test shell qua. Unity export và Xcode Simulator build thành công.
- Bản QA dùng bundle riêng. Result mở trạng thái Defeat từ trình kiểm thử.
- 24 ảnh `067-safe-*`, gồm sáu màn bắt buộc và thêm Summon, Upgrade trên mỗi máy.

| Simulator | Home | Battle | Mythic | Shop | Relic | Result |
|---|---|---|---|---|---|---|
| iPhone 18 Pro | [Ảnh](check/067-safe-iphone18pro-home.png) | [Ảnh](check/067-safe-iphone18pro-battle.png) | [Ảnh](check/067-safe-iphone18pro-mythic.png) | [Ảnh](check/067-safe-iphone18pro-shop.png) | [Ảnh](check/067-safe-iphone18pro-relic.png) | [Ảnh](check/067-safe-iphone18pro-result.png) |
| iPhone SE 3 | [Ảnh](check/067-safe-iphonese3-home.png) | [Ảnh](check/067-safe-iphonese3-battle.png) | [Ảnh](check/067-safe-iphonese3-mythic.png) | [Ảnh](check/067-safe-iphonese3-shop.png) | [Ảnh](check/067-safe-iphonese3-relic.png) | [Ảnh](check/067-safe-iphonese3-result.png) |
| iPad Pro 11 | [Ảnh](check/067-safe-ipadpro11-home.png) | [Ảnh](check/067-safe-ipadpro11-battle.png) | [Ảnh](check/067-safe-ipadpro11-mythic.png) | [Ảnh](check/067-safe-ipadpro11-shop.png) | [Ảnh](check/067-safe-ipadpro11-relic.png) | [Ảnh](check/067-safe-ipadpro11-result.png) |
