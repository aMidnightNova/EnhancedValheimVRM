using System;
using System.Collections.Generic;
using System.IO;
using EnhancedValheimVRM;

internal static class SettingsChecks
{
    public static void Run(Action<bool, string> check)
    {
        var directory = Path.Combine(Path.GetTempPath(), "evrm-settings-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        Constants.Vrm.Dir = directory;
        var path = Path.Combine(directory, "settings_Test.txt");
        try
        {
            File.WriteAllText(path,
                "ModelScale=2\nSpringBoneStiffness=1.5\nHelmetVisible=True\nRightHandBackItemPos=(0,0.13,0)\n");
            var first = new VrmSettings("Test");
            check(first.ModelScale == 2 && first.SpringBoneStiffness == 1.5f && first.HelmetVisible,
                "Initial settings load");
            check(Math.Abs(first.RightHandBackItemPos.y - 0.13f) < 0.000001f, "Position setting parse");
            File.WriteAllText(path, "ModelScale=1\n");
            var replacement = new VrmSettings("Test");
            check(replacement.SpringBoneStiffness == 1 && !replacement.HelmetVisible,
                "Fresh reload candidate must restore omitted settings to defaults");
            check(first.ModelScale == 2 && first.HelmetVisible,
                "Candidate reload mutated previous settings before successful swap");
            check(replacement.SittingOnChairOffset.x == 0 && replacement.SittingOnChairOffset.y == 0 &&
                replacement.SittingOnChairOffset.z == 0,
                "Omitted chair offset must default to zero");
            var seated = new VrmSettings("Test", "SittingOnChairOffset=(0.02,0.05,0.10)\n");
            var seatedShared = new VrmSettings("Test", seated.Serialize());
            check(seatedShared.SittingOnChairOffset.x == 0.02f && seatedShared.SittingOnChairOffset.y == 0.05f &&
                seatedShared.SittingOnChairOffset.z == 0.10f,
                "Legacy chair offset must parse and survive sharing");
            // Per-class and per-weapon lines: class applies to every member, a named line replaces it,
            // and the lines survive the shared-settings round trip.
            File.WriteAllText(path,
                "WeaponScale=1.1\nWeaponScale=BowDraugrFang,1.2\nBowPos=<0,0.02,0>\nBowPos=Draugrfang,<0,0.03,0>\nBowRot=(0,0,15)\nKnifeHandRot=<0,10,0>\nMacePos=<0,0,-0.01>\nRightHandItemPos=<1,0,0>\nToolHandPos=aniattach_forge_hammer,<0,0.01,0>\nToolHandRot=aniattach_forge_hammer,<0,0,20>\n");
            var weapons = new VrmSettings("Test");
            check(Math.Abs(weapons.GetWeaponScale("BowFineWood") - 1.1f) < 0.000001f,
                "Global weapon scale did not apply");
            check(Math.Abs(weapons.GetWeaponScale("bowdraugrfang") - 1.2f) < 0.000001f,
                "Named weapon scale did not replace the global value case-insensitively");
            check(weapons.TryGetItemAdjustment("Bow", "Bow", false, out var p1, out var r1) && p1.y == 0.02f &&
                r1.z == 15,
                "Class line did not apply to a plain bow");
            check(weapons.TryGetItemAdjustment("Draugrfang", "Bow", false, out var p2, out var r2) && p2.y == 0.03f &&
                r2.z == 15,
                "Named line did not replace the class position or lost the class rotation");
            check(!weapons.TryGetItemAdjustment("Bow", "Bow", true, out _, out _), "Back line applied in hand");
            check(weapons.TryGetItemAdjustment("KnifeCopper", "Knife", true, out _, out var r3) && r3.y == 10,
                "Hand line did not apply");
            check(weapons.TryGetItemAdjustment("MaceBronze", "Club", false, out var p4, out _) && p4.z == -0.01f,
                "Mace alias did not map to Club");
            // the forge hammer isnt a player item so it has no class. only a line with its name should move it,
            // and that line shouldnt move any other tool
            check(weapons.TryGetItemAdjustment("aniattach_forge_hammer", null, true, out var p6, out var r6) &&
                p6.y == 0.01f && r6.z == 20,
                "Named line did not apply to a prop with no item class");
            check(!weapons.TryGetItemAdjustment("Hoe", "Tool", true, out _, out _),
                "Forge hammer line leaked to the Tool class");
            check(!weapons.TryGetItemAdjustment("SwordIron", "Sword", false, out _, out _),
                "Adjustment leaked to an unrelated class");
            check(weapons.RightHandItemPos.x == 1, "Slot setting parsed alongside weapon lines");
            var shared = new VrmSettings("Test", weapons.Serialize());
            check(shared.TryGetItemAdjustment("Draugrfang", "Bow", false, out var p5, out _) && p5.y == 0.03f &&
                shared.TryGetItemAdjustment("KnifeCopper", "Knife", true, out _, out var r5) && r5.y == 10,
                "Weapon lines lost in shared settings");
            check(Math.Abs(shared.GetWeaponScale("BowFineWood") - 1.1f) < 0.000001f &&
                Math.Abs(shared.GetWeaponScale("BowDraugrFang") - 1.2f) < 0.000001f,
                "Weapon scale lines lost in shared settings");
            // spring immobile: one amount for the avatar, a named line for one spring group, matched on
            // the groups comment or a root bone, and it comes through in shared settings
            File.WriteAllText(path,
                "SpringBoneImmobile=0.25\nSpringBoneImmobile=Neckfloof,1\nSpringBoneImmobile=Tail.001,0.5\nSpringBoneImmobileType=allmotion\n");
            var springs = new VrmSettings("Test");
            var sharedSprings = new VrmSettings("Test", springs.Serialize());
            foreach (var immobile in new[] { springs, sharedSprings })
            {
                check(immobile.SpringBoneImmobileAllMotion, "SpringBoneImmobileType did not read");
                check(immobile.GetSpringBoneImmobile("Physbones/Ears", new[] { "Ear.01.L" }) == 0.25f,
                    "Avatar wide immobile did not apply");
                check(immobile.GetSpringBoneImmobile("[Copied from PhysBone] Physbones/neckfloof",
                        new[] { "ChestRoot" }) == 1f,
                    "Named immobile did not match the group comment");
                check(immobile.GetSpringBoneImmobile(null, new[] { "tail.001" }) == 0.5f,
                    "Named immobile did not match a root bone");
            }

            check(!new VrmSettings("Test", "").SpringBoneImmobileAllMotion, "Immobile type does not default to World");
            // max angle works the same way: one limit for the avatar, named lines for single groups
            File.WriteAllText(path,
                "SpringBoneMaxAngle=45\nSpringBoneMaxAngle=Ears,18\nspringbonemaxangle=Tail.001,0\n");
            var angles = new VrmSettings("Test");
            foreach (var limit in new[] { angles, new VrmSettings("Test", angles.Serialize()) })
            {
                check(limit.GetSpringBoneMaxAngle("Physbones/Long Hair", new[] { "LongHair1.001" }) == 45f,
                    "Avatar wide max angle did not apply");
                check(limit.GetSpringBoneMaxAngle("[Copied from PhysBone] Physbones/Ears", new[] { "Ear.01.L" }) == 18f,
                    "Named max angle did not match the group comment");
                check(limit.GetSpringBoneMaxAngle("Physbones/Tail", new[] { "Tail.001" }) == 0f,
                    "Named max angle did not turn the limit off for one group");
            }

            check(new VrmSettings("Test", "").SpringBoneMaxAngle == 0f, "Max angle does not default to no limit");
            // rigged weapons get a line for each hand and forearm piece. make sure those read right, dont mess
            // with the normal weapon lines, and still come through in shared settings
            File.WriteAllText(path,
                "KnifeSkollAndHatiLeftHandPos=<0,0.01,0>\nknifeskollandhatiRightHandRot=<0,0,20>\nFistGoldLeftForeArmRot=(5,0,0)\nKnifeHandRot=<0,10,0>\nRightHandItemPos=<1,0,0>\n");
            var rigged = new VrmSettings("Test");
            check(rigged.TryGetRigOffset("KnifeSkollAndHati", "LeftHand", out var rp1, out var rr1) && rp1.y == 0.01f &&
                rr1.x == 0 && rr1.y == 0 && rr1.z == 0,
                "Left hand piece line not parsed");
            check(rigged.TryGetRigOffset("KnifeSkollAndHati", "RightHand", out _, out var rr2) && rr2.z == 20,
                "Right hand piece line not parsed case insensitively");
            check(!rigged.TryGetRigOffset("KnifeSkollAndHati", "LeftForeArm", out _, out _) &&
                rigged.TryGetRigOffset("FistGold", "LeftForeArm", out _, out var rr3) && rr3.x == 5,
                "Forearm piece line not parsed on its own");
            check(rigged.TryGetItemAdjustment("KnifeCopper", "Knife", true, out _, out var rr4) && rr4.y == 10 &&
                rigged.RightHandItemPos.x == 1,
                "Piece lines broke class or slot lines");
            var riggedShared = new VrmSettings("Test", rigged.Serialize());
            check(riggedShared.TryGetRigOffset("KnifeSkollAndHati", "LeftHand", out var rp5, out _) && rp5.y == 0.01f &&
                riggedShared.TryGetRigOffset("KnifeSkollAndHati", "RightHand", out _, out var rr5) && rr5.z == 20 &&
                riggedShared.TryGetRigOffset("FistGold", "LeftForeArm", out _, out var rr6) && rr6.x == 5,
                "Piece lines lost in shared settings");
            File.WriteAllText(path, "BowPos=Draugrfang\n");
            var badWeapon = false;
            try
            {
                new VrmSettings("Test");
            }
            catch (InvalidDataException)
            {
                badWeapon = true;
            }

            check(badWeapon, "Weapon line without a vector accepted");
            foreach (var bad in new[]
                     {
                         "ModelScale=0", "ModelScale=banana", "ModelScale=NaN", "WeaponScale=0",
                         "WeaponScale=BowDraugrFang,NaN", "WeaponScale=,1.2", "SpringBoneStiffness=-1",
                         "SpringBoneImmobile=1.5", "SpringBoneImmobile=Tail,-0.1", "SpringBoneImmobile=Tail,NaN",
                         "SpringBoneImmobile=,1", "SpringBoneImmobileType=Sideways", "SpringBoneMaxAngle=181",
                         "SpringBoneMaxAngle=-5", "SpringBoneMaxAngle=Ears,200", "SpringBoneMaxAngle=Ears,NaN",
                         "SpringBoneMaxAngle=,18", "InteractionDistanceScale=Infinity",
                         "RightHandBackItemPos=(0,NaN,0)", "SittingOnChairOffset=(0,Infinity,0)"
                     })
            {
                File.WriteAllText(path, bad);
                var rejected = false;
                try
                {
                    new VrmSettings("Test");
                }
                catch (InvalidDataException)
                {
                    rejected = true;
                }

                check(rejected, "Invalid avatar settings accepted: " + bad);
            }
        }
        finally
        {
            Directory.Delete(directory, true);
        }

        foreach (var pair in new[]
                 {
                     ("LeftUpperLeg", "LeftUpLeg"), ("LeftLowerLeg", "LeftLeg"), ("RightUpperArm", "RightArm"),
                     ("RightLowerArm", "RightForeArm"), ("RightHand", "J_Bip_R_Hand"), ("Head", "J_Bip_C_Head"),
                     ("LeftFoot", "mixamorig:LeftFoot"), ("LeftUpperLeg", "mixamorig:LeftUpLeg"),
                     ("LeftHand", "Hand.L"), ("LeftLittleDistal", "LeftHandPinky3"),
                     ("LeftMiddleProximal", "LeftHandMiddle1"), ("Chest", "Spine1"), ("Hips", "Pelvis")
                 })
            check(BoneNames.Matches(pair.Item1, pair.Item2), "Common rig bone not recognized: " + pair);
        check(!BoneNames.Matches("LeftHand", "LeftHand_Attach"), "Socket mistaken for hand bone");
        check(!BoneNames.Matches("RightHand", "LeftHand"), "Opposite hand matched");
    }
}

// Replace logging and the filesystem root only; exercise the production settings parser.
namespace EnhancedValheimVRM
{
    public static class Constants
    {
        public static class Vrm
        {
            public static string Dir;

            public static string Find(string fileName)
            {
                var exact = Path.Combine(Dir, fileName);
                if (File.Exists(exact) || !Directory.Exists(Dir)) return exact;
                var files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var path in Directory.EnumerateFiles(Dir)) files[Path.GetFileName(path)] = path;
                return files.TryGetValue(fileName, out var found) ? found : exact;
            }
        }
    }

    public static class Logger
    {
        public static void Log(string value) { }
        public static void LogWarning(string value) { }
    }
}
