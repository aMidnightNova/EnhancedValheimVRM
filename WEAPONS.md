# Weapons you can move

These are the item names the game uses. Put one in front of the number in a weapon line in your settings file, or use the class word to move the whole group. See the README for how the lines work.

```
BowPos=BowDraugrFang,<0, 0.03, 0>
```

The class word is the heading. Anything not listed here (modded weapons) still works, the mod sorts it into a class from the games own item data.

### Sword
FW_SwordBlackmetal, SP_SwordBlackmetal, SwordBlackmetal, SwordBronze, SwordDyrnwyn, SwordGold, SwordGold_BloodLightning, SwordGold_FrostFire, SwordIron, SwordIronFire, SwordMistwalker, SwordNiedhogg, SwordNiedhoggBlood, SwordNiedhoggLightning, SwordNiedhoggNature, SwordSilver, SwordWood, Tankard, Tankard_dvergr, TankardAnniversary, TankardOdin, THSwordGold, THSwordGold_BloodLightning, THSwordGold_FrostFire, THSwordKrom, THSwordSlayer, THSwordSlayerBlood, THSwordSlayerLightning, THSwordSlayerNature, THSwordWood

### Axe
AxeBlackMetal, AxeBronze, AxeFlint, AxeGold, AxeGold_BloodLightning, AxeGold_FrostFire, AxeIron, AxeJotunBane, AxeStone, AxeWood, Battleaxe, BattleaxeBlackmetal, BattleaxeCrystal, BattleaxeGold, BattleaxeGold_BloodLightning, BattleaxeGold_FrostFire, BattleaxeSkullSplittur, BattleaxeWood, FW_AxeBronze, FW_BattleaxeCrystal, SP_AxeBronze, SP_BattleaxeCrystal

### Club
Club, MaceBronze, MaceEldner, MaceEldnerBlood, MaceEldnerLightning, MaceEldnerNature, MaceGold, MaceGold_BloodLightning, MaceGold_FrostFire, MaceIron, MaceNeedle, MaceSilver, MaceWood, SledgeDemolisher, SledgeGold, SledgeGold_BloodLightning, SledgeGold_FrostFire, SledgeIron, SledgeStagbreaker, SledgeWood

### Knife
FW_KnifeSilver, KnifeBlackMetal, KnifeButcher, KnifeChitin, KnifeCopper, KnifeFlint, KnifeGold, KnifeGold_BloodLightning, KnifeGold_FrostFire, KnifeSilver, KnifeVoid, KnifeWood, SP_KnifeSilver

### Spear
SpearBronze, SpearCarapace, SpearChitin, SpearElderbark, SpearFlint, SpearGold, SpearGold_BloodLightning, SpearGold_FrostFire, SpearSplitner, SpearSplitner_Blood, SpearSplitner_Lightning, SpearSplitner_Nature, SpearWolfFang, SpearWood

### Polearm
AtgeirBlackmetal, AtgeirBronze, AtgeirGold, AtgeirGold_BloodLightning, AtgeirGold_FrostFire, AtgeirHimminAfl, AtgeirIron, AtgeirWood

### Bow
Bow, BowAshlands, BowAshlandsBlood, BowAshlandsRoot, BowAshlandsStorm, BowDraugrFang, BowFineWood, BowGold, BowGold_BloodLightning, BowGold_FrostFire, BowHuntsman, BowSpineSnap, FW_BowDraugrFang, GrapplingHook, SP_BowDraugrFang

### Crossbow
CrossbowArbalest, CrossbowGold, CrossbowGold_BloodLightning, CrossbowGold_FrostFire, CrossbowRipper, CrossbowRipperBlood, CrossbowRipperLightning, CrossbowRipperNature, DvergerArbalest_shoot, DvergerArbalest_shootAshlands, DvergerArbalest_shootDeepNorth

### Staff
FW_StaffFireball, FW_StaffLightning, SP_StaffFireball, SP_StaffLightning, StaffClusterbomb, StaffFireball, StaffFrostOrbs, StaffGreenRoots, StaffIceShards, StaffLightning, StaffOrbofAhri, StaffRedTroll, StaffShield, StaffSkeleton, StaffSpiritCaller, StaffThunderBlood

### Shield
FW_ShieldBlackmetalTower, ShieldBanded, ShieldBlackmetal, ShieldBlackmetalTower, ShieldBoneTower, ShieldBronzeBuckler, ShieldCarapace, ShieldCarapaceBuckler, ShieldFlametal, ShieldFlametalTower, ShieldGold, ShieldGoldBuckler, ShieldGoldTower, ShieldIronBuckler, ShieldIronSquare, ShieldIronTower, ShieldKnight, ShieldRoots, ShieldSerpentscale, ShieldSilver, ShieldWood, ShieldWoodTower, SP_ShieldBlackmetalTower

### Pickaxe
PickaxeAntler, PickaxeBlackMetal, PickaxeBronze, PickaxeIron, PickaxeStone

### Tool
Cultivator, Feaster, Hammer, Hoe

The forge hammer is `aniattach_forge_hammer`. It isnt a player item, so only a line with its name will move it, e.g. `ToolHandPos=aniattach_forge_hammer,<0, 0, 0>`.

### Torch
Lantern, Lantern_DN, Sparkler, Torch, TorchMist

### Rigged
These come with their own hand rig, so the lines above do nothing for them. Each piece gets its own line instead, e.g. `KnifeSkollAndHatiLeftHandPos=<0, 0.01, 0>`, using LeftHand, RightHand, LeftForeArm or RightForeArm. Only the Knucklechains (FistGold ones) and the Bjorn claws (FistBjornClaw, FistBjornUndeadClaw) have forearm pieces.

AxeBerzerkr, AxeBerzerkrBlood, AxeBerzerkrLightning, AxeBerzerkrNature, AxeEarly, FW_KnifeSkollAndHati, FistBjornClaw, FistBjornUndeadClaw, FistFenrirClaw, FistGold, FistGold_BloodLightning, FistGold_FrostFire, KnifeSkollAndHati, SP_KnifeSkollAndHati
