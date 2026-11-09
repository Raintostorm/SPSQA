# Relic chrome066
Layered native UI art built with tools/build_relic066.py; exact stretch-safe geometry,no baked text. Matching existing thick-outline/two-tone HomeChrome/SmallButtons language. No APK art. Four actual catalog tiers:Common(gray),Rare(blue),Epic(purple/gem),Legendary(gold/crown). No Mythic relic exists in current catalog; no fake tier added.

Per tier:frame300×340,inner-bg264×194,name-plate268×58,shard-bg264×36,shard-fill256×28,level-tag86×38,ornament96×52. Ornament separate from9-slice frame. Upgrade arrow reuses Badges/upgrade at48px. Group ribbon neutral grayscale tinted by tier,live text.
Shared panel970×1260source used as9-slice in dynamic1210–1530layout;stats row840×156,material frame840×80,three720×150price states,pedestal and analytic white+alpha ellipse. Border metadata in manifest.json and .meta files. Text and actual values are code-driven.
All resources imported to Resources/RelicChrome066,newnamespace. Existing assets/GUIDs untouched. tools/preview_relic066.py renders offline mock proofs using real icons/fonts,NOT Unity screenshots. Native mock1125×2436and3-columnpanelboard retained; samplevalues notbalancechanges.
