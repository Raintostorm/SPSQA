# Combat VFX066
Created with built-in image_gen (five transparent source sheets retained here), followed by scripted crops, shared registration, alpha cleanup and deterministic fade endpoints. No APK artwork used.

Prompt common: production2Dchibi fantasy mobile VFX, flat saturated cartoon colors, thick crisp outlines,two-tone shading,readable100px; one horizontal row of equally spaced square cells,identical center/baseline,transparent background,no characters/text/checkerboard/noise.
- melee:5frames256. Curved white/gold slash with orange edge and3–4triangular chips,anticipation→sweep→fragments.
- impact:4frames256. Jagged yellow disc with ivory core,outline,expanding broken ring,fade,no letters.
- crit:6frames320. Red/orange pointed rays,yellow/ivory center,orange shock ring and6chunky shards.
- heal:6frames256. Rounded lime plus,dark green outline,3smaller rising signs,mint oval ground ring.
- shield:4frames256. Blue shield→cyan-white surfaceflash→three cracked pieces→fade.

Generated fades were noisy and rejected. Script uses only clean source cells; final fades inherit clean shape/color and change alpha. Tiny previous-cell ray tip in critframe4was removed. Heal rebuilt from deterministic rounded vector plus layers, with stationary groundring and3rising small signs,matching generated palette. Nothing from white065kit is loaded.

Rebuild/import:python3 tools/build_combat066.py. Retains all existing GUIDs. Manifest records shared source crop/scale and discarded endpoints. Resources/CombatVfx066 has25PNGframes. Optional heal-number-bg.png remains source-only (not enabled over combat numbers).

Runtime: CombatAccent066 bounded48instance pool,5cached clips,phase/pause/Effects guards. GenericSlash + projectileShield intercepted in RangedImpact; private colored ranged families unchanged. UnitHeals play heal, actual melee damage plays impact, actualcritmetadata plays crit. No damage callbacks in VFX.
Crit flag travels from the existing single RNG decision in UnitBrain through Projectile into Unit.TakeDamage. No reroll or damage-formula change. Dead target still exits before feedback/damage. Shield contact uses projectile snapshot; no duplicate generic impact when the hit is completely absorbed.
GIF:each frame83ms (~12fps), transparent PNG source preserved; previews composited on navy,stone,grass.
