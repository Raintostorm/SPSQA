# Lô 067 · Audit nút iOS

Đo vùng chạm bằng hình chữ nhật quy đổi từ pixel sang pt theo tỉ lệ 3× trên iPhone 18 Pro và 2× trên SE 3/iPad. Raycast thử tâm và bốn điểm cách mép 10%. Khoảng cách tính giữa các vùng chạm trong cùng ảnh. Các nút bị che hoàn toàn hoặc chưa cuộn đến không xuất hiện trong mẫu.
Kết quả từng thiết bị: iPhone 18 Pro 41/74, iPhone SE 3 39/74, iPad Pro 11 M5 47/74.


ĐẠT yêu cầu ≥44×44 pt, khe ≥8 pt, 5/5 điểm raycast, ButtonPress và cỡ font danh định ≥28 nếu có chữ. Cột disabled ghi trạng thái quan sát được và cấu hình sprite, chưa xác minh từng nhánh lỗi. Nút biểu tượng không có cỡ chữ.

## iPhone 18 Pro

| Màn | Nút | Kích thước mặt (pt) | Vùng chạm (pt) · raycast | Khe gần nhất | Pressed / Disabled | Kết quả |
|---|---|---:|---|---:|---|---|
| Home | Lucky Reward | 65.7×53.6 | 65.7×53.6 · 5/5 | 5.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Spin! | 65.7×53.6 | 65.7×53.6 · 5/5 | 5.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Toggle events | 65.7×31.4 | 65.7×47.2 · 5/5 | 5.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Quest | 65.7×53.6 | 65.7×53.6 · 5/5 | 32.2 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Home | SelectChapter · Chapters | 60.7×60.7 | 60.7×60.7 · 5/5 | 12.2 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | PlayButton · BATTLE | 243.0×60.7 | 243.0×60.7 · 5/5 | 12.2 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Home | Shop | 67.9×64.3 | 67.9×64.3 · 5/5 | 10.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Summon tab | 67.9×64.3 | 67.9×64.3 · 5/5 | 10.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Mercenaries | 67.9×64.3 | 67.9×64.3 · 5/5 | 10.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Relics | 67.9×64.3 | 67.9×64.3 · 5/5 | 10.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Menu dock | 67.9×64.3 | 67.9×64.3 · 5/5 | 10.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | EnemyToggle | 49.3×47.2 | 49.3×47.2 · 5/5 | 10.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Menu | 50.0×50.0 | 50.0×50.0 · 5/5 | 10.4 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | SpeedButton · x1 | 84.0×47.2 | 84.0×47.2 · 5/5 | 202.7 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Summon controls | 59.0×55.4 | 59.0×55.4 · 5/5 | 155.2 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | Mythic | 78.6×64.3 | 78.6×64.3 · 5/5 | 10.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | RollButton | 185.8×64.3 | 185.8×64.3 · 5/5 | 10.7 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Item | 78.6×64.3 | 78.6×64.3 · 5/5 | 10.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Menu | 50.0×50.0 | 50.0×50.0 · 5/5 | 136.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Mythic Allies | 142.9×47.2 | 142.9×47.2 · 5/5 | 16.1 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Item | 142.9×47.2 | 142.9×47.2 · 5/5 | 10.4 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Recipe sheet | 47.2×47.2 | 47.2×47.2 · 5/5 | 10.4 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Summon | 335.9×49.3 | 335.9×49.3 · 5/5 | 57.5 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Mythic | › | 49.3×49.3 | 49.3×49.3 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Mythic | Portraits | 55.0×64.3 | 55.0×64.3 · 5/5 | 9.3 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 55.0×64.3 | 55.0×64.3 · 5/5 | 9.3 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 55.0×64.3 | 55.0×64.3 · 5/5 | 9.3 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 55.0×64.3 | 55.0×64.3 · 5/5 | 9.3 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 55.0×64.3 | 55.0×64.3 · 3/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |
| Shop | Round-back | ≈35.1×35.1 | 52.4×52.4 · 5/5 | 320.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Shop | BuyShards · 10 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 75 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 10 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 30 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 150 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 25 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 150 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 75 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 10 | 95.8×26.8 | 95.8×53.0 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Relic | Round-back | ≈35.1×35.1 | 52.4×52.4 · 5/5 | 185.6 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Relic | item_c1 · Chipped Wooden Cup | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c2 · Dented Tin Mug | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c3 · Oak Staff | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c4 · Burlap Cloak | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c5 · Terracotta Seal | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c6 · Woven Grass Charm | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c7 · Bronze Badge | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c8 · Iron Ring | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c9 · Small Bronze Bell | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c10 · Worn Leather Book | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c11 · Leather Cap | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c12 · Bone Necklace | 95.8×106.7 | 95.8×106.7 · 5/5 | 8.3 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | OpenAll · OPEN ALL <size=44>35</size> | 322.6×46.3 | 322.6×46.3 · 5/5 | 34.5 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Result | RETRY | 340.9×59.7 | 340.9×59.7 · 5/5 | 7.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Result | HOME | 340.9×46.0 | 340.9×55.9 · 5/5 | 7.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Summon | Round-back | ≈35.1×35.1 | 52.4×52.4 · 5/5 | 535.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Summon | SummonLayout · Summon ×1 | 156.5×60.7 | 156.5×60.7 · 5/5 | 9.6 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Summon | SummonLayout · Summon ×10 | 156.5×60.7 | 156.5×60.7 · 5/5 | 9.6 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Upgrade | Round-back | ≈38.5×38.5 | 57.5×57.5 · 5/5 | 257.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | Menu | 50.0×50.0 | 50.0×50.0 · 5/5 | 119.1 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | SortRarity · Rarity | 164.7×33.3 | 164.7×57.5 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | SortLevel · Level | 164.7×33.3 | 164.7×57.5 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally elf_common · Lv.1 | 105.1×117.1 | 105.1×117.1 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally dead_common · Lv.1 | 105.1×117.1 | 105.1×117.1 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally human_common · Lv.1 | 110.4×122.9 | 110.4×122.9 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally monster_common · Lv.1 | 105.1×117.1 | 105.1×117.1 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally machine_common · Lv.1 | 105.1×117.1 | 105.1×117.1 · 5/5 | 5.6 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally human_rare · Lv.1 | 105.1×117.1 | 105.1×117.1 · 5/5 | 5.6 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally elf_rare · Lv.1 | 105.1×117.1 | 105.1×117.1 · 5/5 | 5.6 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally dead_rare · Lv.1 | 105.1×117.1 | 105.1×117.1 · 5/5 | 5.6 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally monster_rare · Lv.1 | 105.1×117.1 | 105.1×117.1 · 5/5 | 5.6 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally machine_rare · Lv.1 | 105.1×117.1 | 105.1×117.1 · 2/5 | 5.6 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |
| Upgrade | Ally human_epic · Lv.1 | 105.1×117.1 | 105.1×117.1 · 2/5 | 5.6 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |
| Upgrade | Ally elf_epic · Lv.1 | 105.1×117.1 | 105.1×117.1 · 2/5 | 5.6 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |

## iPhone SE 3

| Màn | Nút | Kích thước mặt (pt) | Vùng chạm (pt) · raycast | Khe gần nhất | Pressed / Disabled | Kết quả |
|---|---|---:|---|---:|---|---|
| Home | Lucky Reward | 61.4×50.0 | 61.4×50.0 · 5/5 | 4.7 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Spin! | 61.4×50.0 | 61.4×50.0 · 5/5 | 4.6 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Toggle events | 61.4×29.3 | 61.4×44.0 · 5/5 | 4.6 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Quest | 61.4×50.0 | 61.4×50.0 · 5/5 | 30.0 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Home | SelectChapter · Chapters | 56.6×56.6 | 56.6×56.6 · 5/5 | 11.4 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | PlayButton · BATTLE | 226.7×56.6 | 226.7×56.6 · 5/5 | 11.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Home | Shop | 63.4×60.0 | 63.4×60.0 · 5/5 | 10.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Summon tab | 63.4×60.0 | 63.4×60.0 · 5/5 | 10.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Mercenaries | 63.4×60.0 | 63.4×60.0 · 5/5 | 10.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Relics | 63.4×60.0 | 63.4×60.0 · 5/5 | 10.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Menu dock | 63.4×60.0 | 63.4×60.0 · 5/5 | 10.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | EnemyToggle | 46.0×44.0 | 46.0×44.0 · 5/5 | 9.7 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Menu | 46.6×46.6 | 46.6×46.6 · 5/5 | 9.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | SpeedButton · x1 | 78.3×44.0 | 78.3×44.0 · 5/5 | 189.1 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Summon controls | 55.0×51.6 | 55.0×51.6 · 5/5 | 144.8 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | Mythic | 73.3×60.0 | 73.3×60.0 · 5/5 | 10.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | RollButton | 173.3×60.0 | 173.3×60.0 · 5/5 | 9.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Item | 73.3×60.0 | 73.3×60.0 · 5/5 | 9.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Menu | 46.6×46.6 | 46.6×46.6 · 5/5 | 69.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Mythic Allies | 133.3×44.0 | 133.3×44.0 · 5/5 | 15.0 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Item | 133.3×44.0 | 133.3×44.0 · 5/5 | 9.6 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Recipe sheet | 44.0×44.0 | 44.0×44.0 · 5/5 | 9.6 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Summon | 313.4×46.0 | 313.4×46.0 · 5/5 | 53.7 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Mythic | › | 46.0×46.0 | 46.0×46.0 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Mythic | Portraits | 51.4×60.0 | 51.4×60.0 · 5/5 | 8.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 51.4×60.0 | 51.4×60.0 · 5/5 | 8.6 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 51.4×60.0 | 51.4×60.0 · 5/5 | 8.6 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 51.4×60.0 | 51.4×60.0 · 5/5 | 8.6 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 51.4×60.0 | 51.4×60.0 · 3/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |
| Shop | Round-back | ≈30.1×30.1 | 44.9×44.9 · 5/5 | 274.3 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Shop | BuyShards · 25 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 10 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 10 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 15 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 150 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 150 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 75 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 60 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 30 | 82.2×23.0 | 82.2×45.5 · 5/5 | 12.3 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Relic | Round-back | ≈30.1×30.1 | 44.9×44.9 · 3/5 | 159.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · raycast không đủ |
| Relic | item_c1 · Chipped Wooden Cup | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c2 · Dented Tin Mug | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c3 · Oak Staff | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c4 · Burlap Cloak | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c5 · Terracotta Seal | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c6 · Woven Grass Charm | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c7 · Bronze Badge | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c8 · Iron Ring | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c9 · Small Bronze Bell | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c10 · Worn Leather Book | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c11 · Leather Cap | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | item_c12 · Bone Necklace | 82.2×91.5 | 82.2×91.5 · 5/5 | 7.1 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, font 26 |
| Relic | OpenAll · OPEN ALL <size=44>35</size> | 276.6×39.7 | 276.6×39.7 · 5/5 | 29.5 pt | scale/tối · bật / sprite tắt | CHƯA · dưới 44 pt |
| Result | RETRY | 291.6×51.0 | 291.6×51.0 · 5/5 | 6.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Result | HOME | 291.6×39.4 | 291.6×47.9 · 5/5 | 6.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Summon | Round-back | ≈30.1×30.1 | 44.9×44.9 · 5/5 | 459.5 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Summon | SummonLayout · Summon ×1 | 134.2×52.0 | 134.2×52.0 · 5/5 | 8.2 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Summon | SummonLayout · Summon ×10 | 134.2×52.0 | 134.2×52.0 · 5/5 | 8.2 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Upgrade | Round-back | ≈33.0×33.0 | 49.2×49.2 · 5/5 | 220.4 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | Menu | 46.6×46.6 | 46.6×46.6 · 5/5 | 87.6 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | SortRarity · Rarity | 141.2×28.5 | 141.2×49.2 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | SortLevel · Level | 141.2×28.5 | 141.2×49.2 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally elf_common · Lv.1 | 90.2×100.3 | 90.2×100.3 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally dead_common · Lv.1 | 90.2×100.3 | 90.2×100.3 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally human_common · Lv.1 | 94.7×105.3 | 94.7×105.3 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally monster_common · Lv.1 | 90.2×100.3 | 90.2×100.3 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally machine_common · Lv.1 | 90.2×100.3 | 90.2×100.3 · 5/5 | 4.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally human_rare · Lv.1 | 90.2×100.3 | 90.2×100.3 · 5/5 | 4.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally elf_rare · Lv.1 | 90.2×100.3 | 90.2×100.3 · 5/5 | 4.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally dead_rare · Lv.1 | 90.2×100.3 | 90.2×100.3 · 5/5 | 4.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally monster_rare · Lv.1 | 90.2×100.3 | 90.2×100.3 · 5/5 | 4.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally machine_rare · Lv.1 | 90.2×100.3 | 90.2×100.3 · 2/5 | 4.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |
| Upgrade | Ally human_epic · Lv.1 | 90.2×100.3 | 90.2×100.3 · 2/5 | 4.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |
| Upgrade | Ally elf_epic · Lv.1 | 90.2×100.3 | 90.2×100.3 · 2/5 | 4.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |

## iPad Pro 11 M5

| Màn | Nút | Kích thước mặt (pt) | Vùng chạm (pt) · raycast | Khe gần nhất | Pressed / Disabled | Kết quả |
|---|---|---:|---|---:|---|---|
| Home | Lucky Reward | 91.4×74.5 | 91.4×74.5 · 5/5 | 7.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Spin! | 91.4×74.5 | 91.4×74.5 · 5/5 | 7.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Toggle events | 91.4×43.7 | 91.4×65.5 · 5/5 | 7.0 pt | scale/tối · bật / sprite tắt | CHƯA · khe dưới 8 pt |
| Home | Quest | 91.4×74.5 | 91.4×74.5 · 5/5 | 44.7 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Home | SelectChapter · Chapters | 84.5×84.5 | 84.5×84.5 · 5/5 | 16.8 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | PlayButton · BATTLE | 337.8×84.5 | 337.8×84.5 · 5/5 | 16.8 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Home | Shop | 94.4×89.4 | 94.4×89.4 · 5/5 | 14.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Summon tab | 94.4×89.4 | 94.4×89.4 · 5/5 | 14.8 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Mercenaries | 94.4×89.4 | 94.4×89.4 · 5/5 | 14.8 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Relics | 94.4×89.4 | 94.4×89.4 · 5/5 | 14.8 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Home | Menu dock | 94.4×89.4 | 94.4×89.4 · 5/5 | 14.8 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | EnemyToggle | 68.5×65.5 | 68.5×65.5 · 5/5 | 14.4 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Menu | 69.5×69.5 | 69.5×69.5 · 5/5 | 14.4 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | SpeedButton · x1 | 116.8×65.5 | 116.8×65.5 · 5/5 | 281.8 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Summon controls | 82.0×77.0 | 82.0×77.0 · 5/5 | 215.8 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | Mythic | 109.3×89.4 | 109.3×89.4 · 5/5 | 14.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Battle | RollButton | 258.3×89.4 | 258.3×89.4 · 5/5 | 14.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Battle | Item | 109.3×89.4 | 109.3×89.4 · 5/5 | 14.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Menu | 69.5×69.5 | 69.5×69.5 · 5/5 | 298.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Mythic Allies | 198.7×65.5 | 198.7×65.5 · 5/5 | 22.3 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Item | 198.7×65.5 | 198.7×65.5 · 5/5 | 14.4 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Recipe sheet | 65.5×65.5 | 65.5×65.5 · 5/5 | 14.4 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Summon | 466.9×68.5 | 466.9×68.5 · 5/5 | 79.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Mythic | › | 68.5×68.5 | 68.5×68.5 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Mythic | Portraits | 76.5×89.4 | 76.5×89.4 · 5/5 | 12.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 76.5×89.4 | 76.5×89.4 · 5/5 | 12.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 76.5×89.4 | 76.5×89.4 · 5/5 | 12.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 76.5×89.4 | 76.5×89.4 · 5/5 | 12.9 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Mythic | Portraits | 76.5×89.4 | 76.5×89.4 · 3/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt, raycast không đủ |
| Shop | Round-back | ≈53.7×53.7 | 80.1×80.1 · 5/5 | 489.5 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Shop | BuyShards · 30 | 146.6×41.0 | 146.6×81.1 · 5/5 | 21.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 30 | 146.6×41.0 | 146.6×81.1 · 5/5 | 21.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 15 | 146.6×41.0 | 146.6×81.1 · 5/5 | 22.0 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 30 | 146.6×41.0 | 146.6×81.1 · 5/5 | 21.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 25 | 146.6×41.0 | 146.6×81.1 · 5/5 | 21.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 10 | 146.6×41.0 | 146.6×81.1 · 5/5 | 22.0 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 150 | 146.6×41.0 | 146.6×81.1 · 5/5 | 21.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 120 | 146.6×41.0 | 146.6×81.1 · 5/5 | 21.9 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Shop | BuyShards · 10 | 146.6×41.0 | 146.6×81.1 · 5/5 | 22.0 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Relic | Round-back | ≈53.7×53.7 | 80.1×80.1 · 3/5 | 283.9 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · raycast không đủ |
| Relic | item_c1 · Chipped Wooden Cup | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c2 · Dented Tin Mug | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c3 · Oak Staff | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c4 · Burlap Cloak | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c5 · Terracotta Seal | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c6 · Woven Grass Charm | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c7 · Bronze Badge | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c8 · Iron Ring | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c9 · Small Bronze Bell | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.7 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c10 · Worn Leather Book | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c11 · Leather Cap | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | item_c12 · Bone Necklace | 146.6×163.2 | 146.6×163.2 · 5/5 | 12.8 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · font 26 |
| Relic | OpenAll · OPEN ALL <size=44>35</size> | 493.4×70.8 | 493.4×70.8 · 5/5 | 52.7 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Result | RETRY | 496.7×87.0 | 496.7×87.0 · 5/5 | 10.1 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Result | HOME | 496.7×67.0 | 496.7×81.5 · 5/5 | 10.1 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Summon | Round-back | ≈53.7×53.7 | 80.1×80.1 · 5/5 | 819.7 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Summon | SummonLayout · Summon ×1 | 239.3×92.8 | 239.3×92.8 · 5/5 | 14.7 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Summon | SummonLayout · Summon ×10 | 239.3×92.8 | 239.3×92.8 · 5/5 | 14.7 pt | scale/tối · bật / sprite tắt | ĐẠT |
| Upgrade | Round-back | ≈59.0×59.0 | 87.9×87.9 · 5/5 | 393.2 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | Menu | 69.5×69.5 | 69.5×69.5 · 5/5 | 209.1 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | SortRarity · Rarity | 251.9×50.9 | 251.9×87.9 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | SortLevel · Level | 251.9×50.9 | 251.9×87.9 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally elf_common · Lv.1 | 160.8×179.1 | 160.8×179.1 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally dead_common · Lv.1 | 160.8×179.1 | 160.8×179.1 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally human_common · Lv.1 | 168.8×188.0 | 168.8×188.0 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally monster_common · Lv.1 | 160.8×179.1 | 160.8×179.1 · 5/5 | 0.0 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · khe dưới 8 pt |
| Upgrade | Ally machine_common · Lv.1 | 160.8×179.1 | 160.8×179.1 · 5/5 | 8.5 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | Ally human_rare · Lv.1 | 160.8×179.1 | 160.8×179.1 · 5/5 | 8.5 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | Ally elf_rare · Lv.1 | 160.8×179.1 | 160.8×179.1 · 5/5 | 8.5 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | Ally dead_rare · Lv.1 | 160.8×179.1 | 160.8×179.1 · 5/5 | 8.5 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | Ally monster_rare · Lv.1 | 160.8×179.1 | 160.8×179.1 · 5/5 | 8.5 pt | scale/tối · bật / không sprite tắt riêng | ĐẠT |
| Upgrade | Ally machine_rare · Lv.1 | 160.8×179.1 | 160.8×179.1 · 2/5 | 8.5 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · raycast không đủ |
| Upgrade | Ally human_epic · Lv.1 | 160.8×179.1 | 160.8×179.1 · 2/5 | 8.5 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · raycast không đủ |
| Upgrade | Ally elf_epic · Lv.1 | 160.8×179.1 | 160.8×179.1 · 2/5 | 8.5 pt | scale/tối · bật / không sprite tắt riêng | CHƯA · raycast không đủ |
