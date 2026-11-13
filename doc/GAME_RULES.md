# Luật hiện hành và cấu hình test
Cập nhật: 2026-11-03. Thay các bảng cân bằng/handoff cũ; xác nhận mã nguồn trước mỗi thay đổi gameplay.

## Art / UI
- Fantasy 2D chibi, mặt đơn giản, màu phẳng, outline đậm; không tăng chi tiết kiểu realistic.
- iPhone X 1125×2436 là mốc demo; phải kiểm tra safe area. Nhân vật trong upgrade dùng idle.
- Home dock ưu tiên icon trực quan. Collection allies/relics/shop: 3 cột; ally card dùng đầu/thân trên.
- Mercenaries là danh sách; Upgrade là screen con khi chọn ally. 8 stat, hiện tăng ở level tiếp; nguyên liệu ở thanh trên, nút chỉ giá gold.
- Leave confirmation không có X trên cùng. Roll/Start dùng chung vị trí giữa; hết coin roll thì chuyển Start.

## Economy / progression
- Ally summon: 10 gems/lần, 100/10 lần. Runtime hiện tại cấp 20 shards/lần; stone outcome cấp 20 Mythic Stones dùng chung. Có yêu cầu cũ từng nói 10 shards: không tự đổi runtime 20 nếu chưa có chỉ đạo mới.
- Mythic Stone hiếm hơn Legendary; rate do AllySummon.StoneChance tính; không đưa rates lại lên màn Summon chính.
- Allies/Mythics max level 30. Upgrade dùng gold + shard của ally, hoặc gold + shared stone cho Mythic.
- Relic: 1 shard/roll; Open All dùng toàn bộ keys; nâng thủ công bằng gold+shards, không auto-upgrade.
- Keys trước đây chỉ rơi từ phần thưởng màn chơi, hết keys là kẹt. Shop có thêm mục **Keys**:
  đổi gems lấy keys, mặc định **5 gems/key**, gói 10 / 50 / 100 (`ShopPrices.GemsPerKey`,
  `KeyExchangeCounts` trong `Resources/Shop/prices.json`). Tỉ giá này do Claude đề xuất
  2026-11-04 để test nhanh, **chưa cân bằng** — user chỉnh trong file prices, không sửa code.
- Chapter 1-1 thưởng 80 gems, 1-2 thưởng 250 gems mỗi lần thắng.
- Shop: 9 món/ngày, 3 cột, mỗi món mua một lần/ngày. Gold đổi từ gems; mua gems hiện là miễn phí để test vì chưa có thanh toán.

- Spin nhận 20 Bone Coin mỗi wave thắng. Một lần quay tốn 50 Bone Coin nhân hệ số ×1/×2/×5/×10/×20; điểm ô trúng nhân cùng hệ số.
- Lucky Reward nhận 3/9/36/180 Clover cho mỗi ally Common/Rare/Epic/Legendary từ roll battle. Ô chỉ ra coin hoặc buff không cấp Clover.
- Quest ngày reset 00:00 UTC+7; Quest tuần reset 00:00 thứ Hai UTC+7. Achievement tích luỹ. Mỗi nhiệm vụ hoàn thành xác nhận +20 Quest Points. Chỉ rương mốc trả Gold, Gems hoặc Mythic Stone.
- Spin và Lucky Reward làm mới lúc 00:00 UTC+7. Reset điểm Spin, Clover và trạng thái nhận mốc, giữ Bone Coin chưa dùng. Save cũ giữ tiến độ trong ngày đầu sau cập nhật. Tiến độ demo và trận cũ không cộng bù.
- Kết quả thắng và thua đều hiện Clover và Bone Coin đã nhận trong ván, không cấp thưởng lần hai.

## Mythic / item / combat
- Một Mythic ghép từ đúng 3 ally theo công thức riêng; ít nhất 1 Epic trở lên. Rẻ nhất Epic+2 Common, đắt nhất 3 Legendary; cấm cả 3 nguyên liệu cùng nhân vật.
- Mythic tối đa 1 con/cell; cap trong trận bắt đầu 2, relic Legendary tăng +1 cap mỗi 2 level. Mythic không buộc thuộc 5 tộc thường.
- Item chỉ Mythic mang; túi 10 ô. Kunai +10% ATK SPD; Mana Stone +20 starting MP.
- Khi Mythic đã mang một nguyên liệu, thả nguyên liệu tương thích lên cùng Mythic sẽ tự ghép. Món hoàn chỉnh nằm trên Mythic và thay thế nguyên liệu. Chỉ ghép trong túi ở màn tắt Mythic.
- Mana Heart: +50% mana nhận từ mọi nguồn. Runic Kunai: khi người trang bị kết liễu bằng đòn thường, phóng kiếm tím từ vị trí địch bị hạ tới địch khác gần nhất. Kiếm gây 20% ATK lúc chạm; skill và kiếm bay không kích hoạt thêm lần nữa. Kunai+kunai: thêm +50% ATK SPD theo runtime; khi không có speed bonus khác tương đương ×1.5. Có buff tốc khác thì đang cộng bonus, không phải nhân toàn bộ tốc hiện có lên 1.5.
- Guardian aura: mỗi giây gây 20% ATK quanh mình, hồi 50% damage gây ra; tiêu 15 MP/s, không hồi MP khi aura hoạt động; vẫn đi/atk sau cast.
- Undead Mythic: hồi sinh Common/Elite địch, không Boss; mỗi ally hồi sinh tối đa một lần/trận. Clock dừng địch trong vùng 5s. Mimic payout +5 coin/mỗi spell hợp lệ ở wave sau.
- Hoà (ally và enemy cùng sạch quân) = THUA, kể cả wave cuối: vào Defeated, không qua màn, không thưởng wave (user chốt 2026-11-03). HUD vẫn ghi "Draw" trong lúc Finished. Ngoại lệ: Second Wind đang chờ ở wave đó thì hoà tiêu buff và tính là THẮNG (thưởng wave, wave cuối qua màn); ally hồi đầy ở Prep như mọi wave.
- Target đã chết: không nhận damage lại. Attack đã commit vẫn kết thúc anim ở điểm đã khóa; projectile theo original target, target chết thì tới death position và biến mất không impact.
- Skill/effect damage hiện tím. Mọi đòn đều hiện số, kể cả basic hạ gục enemy (user chốt 2026-11-03, bỏ luật ẩn số đòn kết liễu cũ). HP bar hiện 1,25 giây khi lính ra sân. Sau đó chỉ hiện khi mất máu hoặc có giáp. Máu thực luôn cap ở max.

## Chapter 1-3
- Màn có 20 wave và 8 địch mỗi wave. Wave 5, 10, 15 và 20 có 7 địch thường và 1 boss.
- Địch thường dùng chỉ số gốc ở wave 1, sau đó thêm 50 HP và 10 ATK cho mỗi wave. Lúc ra trận, boss lấy 20 lần HP tối đa cao nhất và 20 lần ATK cao nhất trên bàn ally.
- Mỗi wave boss cấp một item khi vào Prep, luân phiên Kunai và Mana Stone. Túi cho phép ghép item. Luật trang bị item yêu cầu Mythic.
- Chapter 1-3 tắt buff roll, buff relic và Mythic. Roll cho Coin hoặc Ally. Cấp nâng cấp ally vẫn được nạp khi bắt đầu ván.

## Test đang bật — không được nhầm là luật release
- Chapter 1-2 có starter recipe/item fixture riêng; giữ nguyên trừ khi user yêu cầu bỏ.
- Gỡ/cô lập các test hook là task release riêng, không âm thầm bỏ trong lúc UI QA.

## Chapter 2 · Zombie (user chốt 2026-11-13)
- Màn toàn cục 1..6: 1-1..1-3 rồi 2-1..2-3. Chọn chương bằng mũi tên ở Select Chapter; qua 1-3 mở 2-1.
- Địch: 6 zombie thay 6 slime cùng vai trò (Walker, Spitter tầm xa, Brute, Bone Archer tầm xa, Gravedigger elite, Zombie King boss). Chỉ số gốc ×1.5.
- Số wave 2-1/2-2/2-3 = 5/10/20. Luật từng màn theo màn tương ứng Chapter 1 (2-2 như 1-2 nhân đôi địch; 2-3 như 1-3: 8 địch, boss mỗi 5 wave, tắt buff và ghép Mythic). Quà khởi đầu/kit Mythic của 1-2 KHÔNG lặp ở 2-2.
- Thưởng vàng/chìa/gem Chapter 2 = ×1.5 màn tương ứng Chapter 1.
