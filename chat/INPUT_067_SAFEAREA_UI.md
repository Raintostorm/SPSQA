# LÔ 067 · Safe area thống nhất + độ mượt + soát nút/UI mobile · BẮT BUỘC LÀM HẾT MỚI BÁO

**Bối cảnh:** bạn là Codex trong repo `~/SpinsquadAgain`.
- Đọc `CLAUDE.md` và `doc/COORDINATION.md` trước khi làm.
- Claim việc ở `doc/.claims/067-*/owner.md`.

**Cấm:**
- Không commit toàn repo, không reset/restore.
- Không sửa `.unity`, `BuffProcVisual.cs`, `SlowFrostVisual.cs`, `SpriteFlash.shader`.

**Bằng chứng:** user đã chạy bản iOS trên Simulator iPhone 18 Pro (402×874 pt, có Dynamic Island). Ảnh chụp lưu ở `chat/check/067-ios-*.png`; Claude sẽ chép vào.

**Cách build lại để kiểm:**
1. Unity → **Tools → Build iOS Simulator**.
2. Dịch bằng Xcode:
   ```
   xcodebuild -project Builds/iOSSim/Unity-iPhone.xcodeproj -scheme Unity-iPhone -destination 'generic/platform=iOS Simulator' -derivedDataPath Builds/iOSSim/build CODE_SIGNING_ALLOWED=NO build
   ```
3. Cài lên simulator:
   ```
   xcrun simctl install <udid> .../SpinsquadAgain.app
   ```

---

## S1 · Safe area: gom về một chỗ (ưu tiên số 1)

**Hiện trạng:** 10 file tự xử lý safe area mỗi file một kiểu:
`ChapterSelectScreen, EventPreviewScreen, SummonResultsView, EffectBuffChoiceView, EffectBuffHud, DailyShopScreen, ResultPanel, TreasureReviewUi, HomeChrome, GemEconomyScreen`.
Vì vậy trong cùng một màn hình, có phần né tai thỏ và thanh home, có phần không.

**Lỗi thấy trên iOS:**
- **Home:**
  - Dock bị đẩy lên, đè nửa nút BATTLE và che nền tròn của nút Chapters.
  - Bên dưới dock thừa một dải cỏ.
  - Hàng ví (gold/keys/gems) dính sát khung "Chapter 1-x".
- **Battle:**
  - "Allies 6", "Wave 1" và nút boss nằm sát Dynamic Island.
  - Nút ☰ đè lên nút Summon! ở mép phải.
- **Panel Mythic trong trận:** đè lên khối Gold/dice phía dưới (khe hở gần như bằng 0).

**Cách làm:**
1. Tạo `UI/SafeAreaRoot.cs`. Đây là component **duy nhất** đặt lên một RectTransform con của Canvas; anchor của nó = `Screen.safeArea` quy về tỉ lệ 0..1.
   - Cập nhật lại khi safeArea hoặc độ phân giải thay đổi.
   - Có thêm tùy chọn `extendBottomBackground`: nền như dock hoặc thanh trận vẫn kéo dài xuống tận mép màn hình, còn **nội dung** thì nằm trong safe area.
2. Mỗi màn hình đặt toàn bộ UI tương tác vào SafeAreaRoot. Nền full-bleed (trời, cỏ, vault) để ở ngoài.
3. Xoá phần code safe area riêng lẻ trong 10 file trên.
   - Ghi danh sách dòng đã xoá vào báo cáo.
   - Không đổi vị trí thiết kế 1125×2436: vị trí phải giữ y hệt trong Editor khi safeArea = toàn màn hình.
4. Kiểm trên 3 máy simulator: **iPhone 18 Pro** (có Island), **iPhone SE 3rd gen** (không tai thỏ, 16:9) và **iPad**.
   - Với iPad: UI không được kéo giãn; dùng CanvasScaler match=1 (theo chiều cao) hoặc letterbox.
   - Mỗi màn chụp: Home, Battle, Mythic panel, Shop, Relic, Result.
   - Nộp ảnh `chat/check/067-safe-<máy>-<màn>.png`.

**Tiêu chí ĐẠT:**
- Không có chữ hay nút nào nằm dưới Dynamic Island hoặc thanh home.
- Không có hai khối tương tác nào đè lên nhau.
- Khoảng cách giữa các khối giữ đúng như trong Editor.

## S2 · Độ mượt

- Claude đã sửa `SharedSettings.cs`: đặt `targetFrameRate = 60` cho cả iOS (trước đây chỉ Android, nên iOS chạy 30 fps).
- **Codex làm tiếp:**
  1. Kiểm `QualitySettings.vSyncCount` (đặt 0 trên mobile để targetFrameRate có hiệu lực).
  2. Bật **ProMotion 120 Hz** nếu máy hỗ trợ: dùng `Screen.currentResolution.refreshRateRatio` để đặt targetFrameRate cho phù hợp.
  3. Tìm animation UI nào đang dùng `Time.deltaTime` (bị nút x3 tốc độ làm nhanh lên) thay vì `unscaledDeltaTime`.
  4. Tìm chỗ nào gọi `Find`, `Resources.Load` hay `new` mỗi frame trong `Update`/`LateUpdate`. Ví dụ: `GemEconomyScreen.LateUpdate` dựng chuỗi mỗi frame, nên chỉ dựng khi số liệu thay đổi.
  5. Nộp số fps đo bằng một overlay đếm fps. Overlay chỉ hiện trong development build, không để lại trong bản thật.
- **Lưu ý:** Simulator dựng hình bằng CPU nên luôn chậm hơn máy thật. Không kết luận máy thật bị giật chỉ dựa trên Simulator.

## S3 · Soát nút và UI theo chuẩn game mobile

Lập bảng `chat/check/067-button-audit.md`, mỗi nút một dòng gồm: màn hình, tên nút, kích thước thật (pt), vùng chạm, trạng thái pressed/disabled, và ĐẠT hay CHƯA. Đối chiếu theo các chuẩn sau:

| Chuẩn | Ngưỡng |
|---|---|
| Vùng chạm tối thiểu | **44×44 pt**, tức khoảng 132 px ở canvas 1125. Ảnh nhỏ hơn thì nới vùng chạm bằng một Image trong suốt có raycast. |
| Khoảng cách giữa hai nút | ≥ 8 pt |
| Nút chính (BATTLE, Summon, Upgrade) | Nằm ở 1/3 dưới màn hình (vùng ngón cái dễ với tới), to nhất màn hình, màu cam/vàng |
| Phản hồi khi bấm | Mọi nút có trạng thái pressed: scale 0.95 + tối đi trong 0.08 s, rồi bật lại kiểu OutBack. Dùng chung một component `ButtonPress`, không viết riêng từng nút. |
| Trạng thái disabled | Xám, kèm lý do ngắn ngay trên nút (ví dụ giá chữ đỏ). Không đặt dòng chữ trôi lơ lửng. |
| Âm thanh/rung | Bấm nút → tiếng click ngắn + haptic nhẹ (nếu bật vibration) |
| Chữ trên nút | ≥ 28 px ở canvas 1125, có viền hoặc bóng; không bị tràn chữ |

**Lỗi cụ thể user đã thấy, phải sửa:**
1. Nút ☰ trong trận đè lên nút Summon!. Gợi ý: dời ☰ lên hàng trên cùng cạnh nút boss, hoặc dời Summon! xuống.
2. Nút tròn "x3" chỉ có chữ, nhìn như một nhãn. Cần icon tua nhanh ⏩ kèm chữ, và trạng thái x1/x2/x3 phải nhìn ra được.
3. Hai ô "Allies 6" và nút boss trông như nút bị mờ (kiểu kính) nhưng không bấm được. Nếu chỉ để hiển thị thì đổi sang kiểu nhãn, không làm giống nút.
4. Nút Chapters trên Home: giữ nền tròn navy, không để dock che. Kiểm lại vùng bấm.
5. Thanh dock Home: icon đang được chọn chưa có chỉ báo. Thêm nền sáng hoặc gạch dưới cho tab hiện tại.
6. Nút Summon trong panel Mythic khi bị disabled: chữ xám trên nền xám gần như không đọc được.
7. Panel Mythic: dải icon ngang bị cắt ở mép phải mà không có gợi ý cuộn. Thêm hiệu ứng mờ dần ở mép, hoặc để mũi tên › luôn hiện.

**Không thay art mới trong lô này.** Chỉ dùng art có sẵn (`SmallButtons`, `Glyphs`, `ButtonIcons`). Cần art mới thì ghi vào mục "đề xuất art" trong báo cáo để Claude giao ChatGPT.

## S4 · Tự kiểm
- So ảnh trước và sau của từng màn trên 3 máy. Mỗi ảnh tự trả lời: có còn đè không, có còn sát Island không.
- `tools/csharp_check.sh` phải sạch, và 14/14 test phải qua.

## Báo cáo (MỘT mục trong `doc/MESSAGES.md`)
```
## LÔ-067 · <ngày> · Codex
- S1 SafeAreaRoot: ĐẠT/CHƯA · đã gỡ code safe area trong N file · ảnh 067-safe-*
- S2 fps: vSync=?, target=?, đo được ? fps (máy/sim) · liệt kê chỗ Update tốn
- S3 audit: X/Y nút đạt · sửa 7 lỗi user · 067-button-audit.md
- Đề xuất art: ...
- csharp_check + test. Chưa QA máy thật.
```
