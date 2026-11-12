# Relic066 layout · reference iPhone X1125×2436
All coordinates below are relative to panel TOP center; x positive right, y positive down.
Panel centered inside safe area; uniform scale=min(1,(safeWidth−30)/970,(safeHeight−40)/panelHeight).
statHeight=min(480,max(160,statCount×160)); panelHeight=1050+statHeight (1210 /1370 /1530). Long stat lists scroll inside the fixed stat viewport.

| Layer | x | y | width | height |
|---|---:|---:|---:|---:|
| Panel frame |0|0|970|panelHeight|
| Rarity ribbon |0|−20|720|120|
| Close |402|28|100|100|
| Portrait |0|105|260|260|
| Pedestal glow |0|245|600|200|
| Pedestal |0|335|420|60|
| Prev / next |−390 /390|220|100|110|
| Name |0|400|820|85|
| Current / next level |−125 /125|490|400 /230|65|
| Level arrow |0|500|40|40|
| Shards frame |0|580|840|80|
| Stat viewport |0|690|860|statHeight|
| Stat row |0|row×160|840|150|
| Contained stat icon |−350|38|75|75|
| Scope / stat caption |−175|25|230|100|
| Current value |65|35|200|80|
| Arrow / next value |190 /300|59 /35|32 /190|32 /80|
| Flavor |0|690+statHeight+18|840|90|
| Upgrade price /MAX |0|690+statHeight+140|720|150|

Layer borders L/B/R/T in artsrc/ui/relic-066/manifest.json and imported meta. Crown/gem are separate overlays (not stretched with9-slice frame). Group ribbon is tinted neutral texture; text remains live. Collection viewport y250,height1970, ends at2220footer; gallery scrolls inside it.

UI states:
- Ready: green price button, actual enough gold AND shards.
- Poor: gray button. Red price only when actual gold insufficient; missing shards remain visible in material bar.
- Max: gold disabled MAX button; no price or next level.
- Unowned: NOT OWNED disabled button, Lv.1 stats preview.
No economic/stat values changed. Native mock panels use example3.9→4.2 numbers for layout only; runtime uses TreasureItem.ValueAt.
