# LÔ 068 · Relic theo độ hiếm + panel nâng cấp + VFX cartoon + phần còn thiếu của 067 · BẮT BUỘC LÀM HẾT MỚI BÁO

**Commit nền:** `f65aa8e0`. Commit này đã có đủ 066 và 067. Tạo worktree từ commit đó:
```
git worktree add ../SpinsquadAgain-codex -b codex/068 f65aa8e0
```
Trước khi làm, đọc `CLAUDE.md`, `doc/COORDINATION.md` (mục Bàn chung) và `doc/BOARD.md`. Ghi tiến độ vào mục Codex của BOARD.

**Cấm:**
- Không sửa `.unity`, `BuffProcVisual.cs`, `SlowFrostVisual.cs`, `SpriteFlash.shader`.
- Không commit lên `main`. Chỉ commit trên nhánh `codex/068`.

**Unity:** trước khi mở, tạo khoá `doc/.claims/UNITY.lock` trong repo chính. Xong việc thì xoá khoá.

---

## A · Art (ChatGPT vẽ; chỉ là demo để user duyệt, CHƯA gắn vào game)
Yêu cầu chi tiết xem `chat/INPUT_066_RELIC_VFX.md` T1–T3:
- **A1:** khung thẻ relic theo 5 độ hiếm (xám / xanh lá / xanh dương / tím / vàng cam), cùng một dáng, chỉ khác màu và độ trang trí.
- **A2:** panel nâng cấp relic vẽ lại: bệ phát sáng, dòng Lv.4→Lv.5, ô chỉ số hai cột, nút Upgrade có 3 trạng thái (đủ tiền / thiếu tiền / max). Không để nửa panel trống.
- **A3:** VFX cartoon có màu V1–V6, thay cho bộ sao trắng của 065 (user đã chê xấu).

Nộp ảnh vào `chat/check/068-*.png`. **Chưa gắn gì vào game** cho tới khi user duyệt.

## B · Phần còn thiếu của 067 (Codex làm bằng code, dùng art có sẵn)
1. **iPad:** nền dock Home và nền thanh dice trong trận phải kéo hết bề ngang màn hình (không để hở dải cỏ ở hai bên). Chỉ phần **nội dung** giới hạn bề ngang.
2. **Overlay FPS:**
   - Chỉ hiện trong Development Build.
   - Dời lên góc trên bên trái, nằm trong safe area, chữ nhỏ (khoảng 22px).
   - Không được đè chữ trong panel Mythic.
3. **Audit nút:** sửa các dòng còn CHƯA trong `chat/check/067-button-audit.md`:
   - Vùng chạm phải ≥ 44pt; nới bằng một Image trong suốt có raycast.
   - Khe giữa hai nút phải ≥ 8pt.
   - Chữ trên nút phải ≥ 28px.
   - Mục tiêu ≥ 200/222. Dòng nào không sửa được thì ghi rõ lý do.

## C · Tự kiểm
- `tools/csharp_check.sh` phải sạch, và 14/14 test phải qua.
- Chụp ảnh `chat/check/068-safe-{iphone18pro,iphonese3,ipadpro11}-{home,battle,mythic}.png`.

## Báo cáo
Ghi **một** mục trong `doc/MESSAGES.md`:
```
## LÔ-068 · <ngày> · Codex
- A art: ảnh 068-* (chờ user duyệt)
- B1 iPad / B2 FPS / B3 audit X/222
- Nhánh codex/068 @ <hash> · csharp_check + test · chưa QA máy thật
```
Khi báo cáo, **không** merge vào main. Claude sẽ kiểm rồi merge.
