/*
	MIT License

	Copyright (c) 2020 Steven Brelsford (Versepelles)

	Permission is hereby granted, free of charge, to any person obtaining a copy
	of this software and associated documentation files (the "Software"), to deal
	in the Software without restriction, including without limitation the rights
	to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
	copies of the Software, and to permit persons to whom the Software is
	furnished to do so, subject to the following conditions:

	The above copyright notice and this permission notice shall be included in all
	copies or substantial portions of the Software.

	THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
	IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
	FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
	AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
	LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
	OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
	SOFTWARE.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using HarmonyLib;
using Klei;
using ProcGen;
using STRINGS;
using static SharlesPlants.SharlesPlantsTuning;
using static STRINGS.CODEX;

namespace SharlesPlants
{
    class SharlesPlantsPatches
    {
        public static Dictionary<string, PlantTuning> PlantDictionary;
        public static Dictionary<string, SeedTuning> SeedDictionary;

        public static void InitCropDictionary()
        {
            Log("Loading plants", true);

            PlantDictionary = new Dictionary<string, PlantTuning>()
                {
                    { PricklyLotusConfig.Id, PricklyLotusTuning },
                    { FrostBlossomConfig.Id, FrostBlossomTuning },
                    { IcyShroomConfig.Id, IcyShroomTuning },
                    { MyrthRoseConfig.Id, MyrthRoseTuning },
                    { RustFernConfig.Id, RustFernTuning },
                    { SporeLampConfig.Id, SporeLampTuning },
                    { TropicalgaeConfig.Id, TropicalgaeTuning },
                    { ShlurpCoralConfig.Id, ShlurpCoralTuning },
                };
            SeedDictionary = new Dictionary<string, SeedTuning>()
                {
                    { PricklyLotusConfig.SeedId, PricklyLotusSeedTuning },
                    { FrostBlossomConfig.SeedId, FrostBlossomSeedTuning },
                    { IcyShroomConfig.SeedId, IcyShroomSeedTuning },
                    { MyrthRoseConfig.SeedId, MyrthRoseSeedTuning },
                    { RustFernConfig.SeedId, RustFernSeedTuning },
                    { SporeLampConfig.SeedId, SporeLampSeedTuning },
                    { TropicalgaeConfig.SeedId, TropicalgaeSeedTuning },
                    { ShlurpCoralConfig.SeedId, ShlurpCoralSeedTuning },
                };
        }

        // Reveal map on startup (Debug only)
        [HarmonyPatch(typeof(MinionSelectScreen), "OnProceed")]
        public static class MinionSelectScreen_OnProceed_Patch
        {
            private static void Postfix()
            {
                Log("MinionSelectScreen_OnProceed_Patch Postfix");
                if (DebugMode)
                {
                    int radius = (int)(Math.Max(Grid.WidthInCells, Grid.HeightInCells) * 1.5f);
                    GridVisibility.Reveal(0, 0, radius, radius - 1);
                }
            }
        }

        // Waterweed drowning fix
        //[HarmonyPatch(typeof(SeaLettuceConfig), "CreatePrefab")]
        //public static class SeaLettuceConfig_CreatePrefab_Patch
        //{
        //    private static void Postfix(GameObject __result)
        //    {
        //        Log("EntityTemplates_ExtendEntityToBasicPlant_Patch Postfix");
        //        var drowningMonitor = __result.GetComponent<DrowningMonitor>();
        //        if (drowningMonitor != null)
        //            drowningMonitor.enabled = false;
        //    }
        //}

        // Register plants and seeds to the game
        //[HarmonyPatch(typeof(EntityConfigManager), "LoadGeneratedEntities")]
        [HarmonyPatch(typeof(Db))]
        [HarmonyPatch("Initialize")]
        public static class EntityConfigManager_LoadGeneratedEntities_Patch
        {
            public static void Prefix()
            {
                Log("EntityConfigManager_LoadGeneratedEntities_Patch Prefix");

                //RegisterPlantCodex(PricklyLotusConfig.Id, STRINGS.PLANTS.PRICKLYLOTUS.NAME, STRINGS.CODEX.SUBTITLE);
                //RegisterPlantCodex(FrostBlossomConfig.Id, STRINGS.PLANTS.FROSTBLOSSOM.NAME, STRINGS.CODEX.SUBTITLE);
                //RegisterPlantCodex(IcyShroomConfig.Id, STRINGS.PLANTS.ICYSHROOM.NAME, STRINGS.CODEX.SUBTITLE);
                //RegisterPlantCodex(MyrthRoseConfig.Id, STRINGS.PLANTS.MYRTHROSE.NAME, STRINGS.CODEX.SUBTITLE);
                //RegisterPlantCodex(RustFernConfig.Id, STRINGS.PLANTS.RUSTFERN.NAME, STRINGS.CODEX.SUBTITLE);
                //RegisterPlantCodex(SporeLampConfig.Id, STRINGS.PLANTS.SPORELAMP.NAME, STRINGS.CODEX.SUBTITLE);
                //RegisterPlantCodex(TropicalgaeConfig.Id, STRINGS.PLANTS.TROPICALGAE.NAME, STRINGS.CODEX.SUBTITLE);
                //RegisterPlantCodex(ShlurpCoralConfig.Id, STRINGS.PLANTS.SHLURPCORAL.NAME, STRINGS.CODEX.SUBTITLE);

                RegisterPlant(PricklyLotusConfig.Id, STRINGS.PLANTS.PRICKLYLOTUS.NAME, STRINGS.PLANTS.PRICKLYLOTUS.DESC, STRINGS.PLANTS.PRICKLYLOTUS.DOMESTICATED_DESC);
                RegisterSeed(PricklyLotusConfig.SeedId, STRINGS.SEEDS.PRICKLYLOTUS.SEED_NAME, STRINGS.SEEDS.PRICKLYLOTUS.SEED_DESC);
                RegisterPlant(FrostBlossomConfig.Id, STRINGS.PLANTS.FROSTBLOSSOM.NAME, STRINGS.PLANTS.FROSTBLOSSOM.DESC, STRINGS.PLANTS.FROSTBLOSSOM.DOMESTICATED_DESC);
                RegisterSeed(FrostBlossomConfig.SeedId, STRINGS.SEEDS.FROSTBLOSSOM.SEED_NAME, STRINGS.SEEDS.FROSTBLOSSOM.SEED_DESC);
                RegisterPlant(IcyShroomConfig.Id, STRINGS.PLANTS.ICYSHROOM.NAME, STRINGS.PLANTS.ICYSHROOM.DESC, STRINGS.PLANTS.ICYSHROOM.DOMESTICATED_DESC);
                RegisterSeed(IcyShroomConfig.SeedId, STRINGS.SEEDS.ICYSHROOM.SEED_NAME, STRINGS.SEEDS.ICYSHROOM.SEED_DESC);
                RegisterPlant(MyrthRoseConfig.Id, STRINGS.PLANTS.MYRTHROSE.NAME, STRINGS.PLANTS.MYRTHROSE.DESC, STRINGS.PLANTS.MYRTHROSE.DOMESTICATED_DESC);
                RegisterSeed(MyrthRoseConfig.SeedId, STRINGS.SEEDS.MYRTHROSE.SEED_NAME, STRINGS.SEEDS.MYRTHROSE.SEED_DESC);
                RegisterPlant(RustFernConfig.Id, STRINGS.PLANTS.RUSTFERN.NAME, STRINGS.PLANTS.RUSTFERN.DESC, STRINGS.PLANTS.RUSTFERN.DOMESTICATED_DESC);
                RegisterSeed(RustFernConfig.SeedId, STRINGS.SEEDS.RUSTFERN.SEED_NAME, STRINGS.SEEDS.RUSTFERN.SEED_DESC);
                RegisterPlant(SporeLampConfig.Id, STRINGS.PLANTS.SPORELAMP.NAME, STRINGS.PLANTS.SPORELAMP.DESC, STRINGS.PLANTS.SPORELAMP.DOMESTICATED_DESC);
                RegisterSeed(SporeLampConfig.SeedId, STRINGS.SEEDS.SPORELAMP.SEED_NAME, STRINGS.SEEDS.SPORELAMP.SEED_DESC);
                RegisterPlant(TropicalgaeConfig.Id, STRINGS.PLANTS.TROPICALGAE.NAME, STRINGS.PLANTS.TROPICALGAE.DESC, STRINGS.PLANTS.TROPICALGAE.DOMESTICATED_DESC);
                RegisterSeed(TropicalgaeConfig.SeedId, STRINGS.SEEDS.TROPICALGAE.SEED_NAME, STRINGS.SEEDS.TROPICALGAE.SEED_DESC);
                RegisterPlant(ShlurpCoralConfig.Id, STRINGS.PLANTS.SHLURPCORAL.NAME, STRINGS.PLANTS.SHLURPCORAL.DESC, STRINGS.PLANTS.SHLURPCORAL.DOMESTICATED_DESC);
                RegisterSeed(ShlurpCoralConfig.SeedId, STRINGS.SEEDS.SHLURPCORAL.SEED_NAME, STRINGS.SEEDS.SHLURPCORAL.SEED_DESC);
            }
        }

        // Add plants to Mob Dictionary
        [HarmonyPatch(typeof(SettingsCache), "LoadFiles", new Type[] { typeof(string), typeof(string), typeof(List<YamlIO.Error>) })]
        public static class SettingsCache_LoadFiles_Patch
        {
            public static void Postfix()
            {
                Log("SettingsCache_LoadFiles_Patch Postfix");

                var mobs = SettingsCache.mobs.MobLookupTable;

                foreach (string plantName in PlantDictionary.Keys)
                {
                    if (mobs.ContainsKey(plantName))
                        continue;
                    var tuning = PlantDictionary[plantName];
                    Mob plant = new Mob(tuning.spawnLocation) { name = plantName };
                    var p = Traverse.Create(plant);
                    p.Property("width").SetValue(1);
                    p.Property("height").SetValue(1);
                    p.Property("density").SetValue(tuning.density);
                    p.Property("selectMethod", null).SetValue(1);
                    mobs.Add(plantName, plant);
                }
                if (Settings.Instance.BaseSettings.SeedsSpawn)
                    foreach (string seedName in SeedDictionary.Keys)
                    {
                        if (mobs.ContainsKey(seedName))
                            continue;
                        var tuning = SeedDictionary[seedName];
                        Mob plant = new Mob(Mob.Location.Solid) { name = seedName };

                        var p = Traverse.Create(plant);
                        p.Property("width").SetValue(1);
                        p.Property("height").SetValue(1);
                        p.Property("density").SetValue(tuning.density);
                        p.Property("selectMethod", null).SetValue(1);
                        mobs.Add(seedName, plant);
                    }
            }
        }

        // Add plants to Biome presets
        [HarmonyPatch(typeof(SettingsCache), "LoadSubworlds")]
        public static class SettingsCache_LoadSubworlds_Patch
        {
            public static void Postfix()
            {
                Log("SettingsCache_LoadSubworlds_Patch Postfix");

                foreach (var subworld in SettingsCache.subworlds.Values)
                    foreach (var biome in subworld.biomes)
                    {
                        if (biome.tags == null)
                            Traverse.Create(biome).Property("tags").SetValue(new List<string>());

                        foreach (string plantName in PlantDictionary.Keys)
                            if (PlantDictionary[plantName].ValidBiome(subworld, biome.name))
                                if (!biome.tags.Contains(plantName))
                                    biome.tags.Add(plantName);

                        if (Settings.Instance.BaseSettings.SeedsSpawn)
                            foreach (string seedName in SeedDictionary.Keys)
                                if (SeedDictionary[seedName].ValidBiome(biome.name))
                                    if (!biome.tags.Contains(seedName))
                                        biome.tags.Add(seedName);
                    }
            }
        }

        // Add care package drops
        [HarmonyPatch(typeof(Immigration), "ConfigureCarePackages")]
        public static class Immigration_ConfigureCarePackages_Patch
        {
            public static void Postfix(ref Immigration __instance)
            {
                Log("Immigration_ConfigureCarePackages_Patch Postfix");

                var field = Traverse.Create(__instance).Field("carePackages");
                List<CarePackageInfo> list = field.GetValue() as List<CarePackageInfo>;

                if (list.FindIndex(x => x.id.ToUpper() == "BulbPlantSeed".ToUpper()) == -1)
                    list.Add(new CarePackageInfo("BulbPlantSeed", 3f, null)); // add Buddy Bud seeds
                if (list.FindIndex(x => x.id.ToUpper() == "EvilFlowerSeed".ToUpper()) == -1)
                    list.Add(new CarePackageInfo("EvilFlowerSeed", 1f, () => GameClock.Instance.GetCycle() >= 24)); // add Sporechid seeds
                list.Add(new CarePackageInfo(PricklyLotusConfig.SeedId, 3f, null));
                list.Add(new CarePackageInfo(FrostBlossomConfig.SeedId, 3f, null));
                list.Add(new CarePackageInfo(IcyShroomConfig.SeedId, 3f, null));
                list.Add(new CarePackageInfo(MyrthRoseConfig.SeedId, 3f, null));
                list.Add(new CarePackageInfo(RustFernConfig.SeedId, 3f, null));
                list.Add(new CarePackageInfo(SporeLampConfig.SeedId, 3f, null));
                list.Add(new CarePackageInfo(TropicalgaeConfig.SeedId, 3f, null));
                list.Add(new CarePackageInfo(ShlurpCoralConfig.SeedId, 3f, null));
                field.SetValue(list);
            }
        }

        // Add Molecular Forge recipes
        [HarmonyPatch(typeof(SupermaterialRefineryConfig), "ConfigureBuildingTemplate")]
        public class SupermaterialRefineryConfig_ConfigureBuildingTemplate_Patch
        {
            public static void Postfix()
            {
                Log("SupermaterialRefineryConfig_ConfigureBuildingTemplate_Patch Postfix");

                RegisterSeedRecipe(PricklyLotusConfig.SeedId, "CactusPlantSeed", SimHashes.Sand, 470);
                RegisterSeedRecipe(FrostBlossomConfig.SeedId, new Tag[] { "ColdWheatSeed", FernFoodConfig.ID },
                    SimHashes.Tungsten, 471);
                RegisterSeedRecipe(IcyShroomConfig.SeedId, "MushroomSeed", SimHashes.Wolframite, 472);
                RegisterSeedRecipe(MyrthRoseConfig.SeedId, "LeafyPlantSeed", SimHashes.Fertilizer, 473);
                RegisterSeedRecipe(RustFernConfig.SeedId, "PrickleGrassSeed", SimHashes.Rust, 474);
                RegisterSeedRecipe(SporeLampConfig.SeedId, "MushroomSeed", SimHashes.Carbon, 475);
                RegisterSeedRecipe(TropicalgaeConfig.SeedId, "BasicFabricMaterialPlantSeed", SimHashes.Algae, 476);
                RegisterSeedRecipe(ShlurpCoralConfig.SeedId, "SeaLettuceSeed", SimHashes.Salt, 477);
            }
        }

        public static void RegisterPlant(string plantId, string name, string description, string domesticatedDescription)
        {
            Strings.Add($"STRINGS.CREATURES.SPECIES.{plantId.ToUpperInvariant()}.NAME", UI.FormatAsLink(name, plantId));
            Strings.Add($"STRINGS.CREATURES.SPECIES.{plantId.ToUpperInvariant()}.DESC", description);
            Strings.Add($"STRINGS.CREATURES.SPECIES.{plantId.ToUpperInvariant()}.DOMESTICATEDDESC", domesticatedDescription);
        }

        public static void RegisterSeed(string seedId, string seedName, string seedDescription)
        {
            Strings.Add($"STRINGS.CREATURES.SPECIES.SEEDS.{seedId.ToUpperInvariant()}.NAME", UI.FormatAsLink(seedName, seedId));
            Strings.Add($"STRINGS.CREATURES.SPECIES.SEEDS.{seedId.ToUpperInvariant()}.DESC", seedDescription);
        }

        public static void RegisterPlantCodex(string plantId, string name, string subtitle, string body = "")
        {
            Strings.Add($"STRINGS.CODEX.{plantId.ToUpperInvariant()}.TITLE", name);
            Strings.Add($"STRINGS.CODEX.{plantId.ToUpperInvariant()}.SUBTITLE", subtitle);
            if (body != "")
                Strings.Add($"STRINGS.CODEX.{plantId.ToUpperInvariant()}.BODY.CONTAINER1", body);
        }

        public static void RegisterSeedRecipe(string seedName, Tag seedIngredient, SimHashes materialIngredient, int sortOrder)
        {
            var ingredients = new ComplexRecipe.RecipeElement[]
            {
                new ComplexRecipe.RecipeElement(seedIngredient, 1f),
                new ComplexRecipe.RecipeElement(materialIngredient.CreateTag(), 1f),
            };
            RegisterSeedRecipe(seedName, sortOrder, ingredients);
        }

        public static void RegisterSeedRecipe(string seedName, Tag[] seedIngredient, SimHashes materialIngredient, int sortOrder)
        {
            var ingredients = new ComplexRecipe.RecipeElement[]
            {
                new ComplexRecipe.RecipeElement(seedIngredient, 1f),
                new ComplexRecipe.RecipeElement(materialIngredient.CreateTag(), 1f),
            };
            RegisterSeedRecipe(seedName, sortOrder, ingredients);
        }

        private static void RegisterSeedRecipe(string seedName, int sortOrder, ComplexRecipe.RecipeElement[] ingredients)
        {
            var results = new ComplexRecipe.RecipeElement[]
            {
                new ComplexRecipe.RecipeElement(seedName, 1f)
            };
            var recipeId = ComplexRecipeManager.MakeRecipeID(SupermaterialRefineryConfig.ID, ingredients, results);
            new ComplexRecipe(recipeId, ingredients, results)
            {
                time = 80f,
                description = Strings.Get($"STRINGS.CREATURES.SPECIES.SEEDS.{seedName.ToUpperInvariant()}.DESC"),
                nameDisplay = ComplexRecipe.RecipeNameDisplay.Result,
                fabricators = new List<Tag> { SupermaterialRefineryConfig.ID },
                sortOrder = sortOrder,
            };
        }

        public static void Log(string msg, bool force = false)
        {
            if (DebugMode || force)
                Console.WriteLine($"<<Sharles Plants>> {msg}");
        }

        [HarmonyPatch(typeof(CodexCache), "CollectEntries")]
        public class CodexCache_CollectEntries_Patch
        {
            public static void Postfix(string folder, List<CodexEntry> __result)
            {
                if (folder != string.Empty || !Settings.Instance.BaseSettings.ExtendedDesc)
                    return;

                string speciesNameTemplate = "STRINGS.CREATURES.SPECIES.{0}.NAME";
                string speciesDescTemplate = "STRINGS.CREATURES.SPECIES.{0}.DESC";

                CodexEntry temp;

                if ((temp = CreateCodex<ColdLovingPlant>(FrostBlossomConfig.Id, speciesNameTemplate, $"STRINGS.CODEX.MIRTHLEAF.SUBTITLE",
                    speciesDescTemplate, "PLANTS", true)) != null)
                    __result.Add(temp);
                if ((temp = CreateCodex<ColdLovingPlant>(IcyShroomConfig.Id, speciesNameTemplate, $"STRINGS.CODEX.MIRTHLEAF.SUBTITLE",
                    speciesDescTemplate, "PLANTS", true)) != null)
                    __result.Add(temp);
                if ((temp = CreateCodex<WarmLovingPlant>(MyrthRoseConfig.Id, speciesNameTemplate, $"STRINGS.CODEX.MIRTHLEAF.SUBTITLE",
                    speciesDescTemplate, "PLANTS", true)) != null)
                    __result.Add(temp);
                if ((temp = CreateCodex<WarmLovingPlant>(PricklyLotusConfig.Id, speciesNameTemplate, $"STRINGS.CODEX.MIRTHLEAF.SUBTITLE",
                    speciesDescTemplate, "PLANTS", true)) != null)
                    __result.Add(temp);
                if ((temp = CreateCodex<ColdLovingPlant>(RustFernConfig.Id, speciesNameTemplate, $"STRINGS.CODEX.MIRTHLEAF.SUBTITLE",
                    speciesDescTemplate, "PLANTS", true)) != null)
                    __result.Add(temp);
                if ((temp = CreateCodex<WaterPlant>(ShlurpCoralConfig.Id, speciesNameTemplate, $"STRINGS.CODEX.FILAMENTPLANT.SUBTITLE",
                    speciesDescTemplate, "PLANTS", true)) != null)
                    __result.Add(temp);
                if ((temp = CreateCodex<ReactivePlant>(SporeLampConfig.Id, speciesNameTemplate, $"STRINGS.CODEX.MIRTHLEAF.SUBTITLE",
                    speciesDescTemplate, "PLANTS", true)) != null)
                    __result.Add(temp);
                if ((temp = CreateCodex<WaterPlant>(TropicalgaeConfig.Id, speciesNameTemplate, $"STRINGS.CODEX.FILAMENTPLANT.SUBTITLE",
                    speciesDescTemplate, "PLANTS", true)) != null)
                    __result.Add(temp);
            }
        }

        private static CodexEntry CreateCodex<T>(string id, string title, string subtitle, string body,
            string category, bool cutVersion = false) where T : SharlesPlant
        {
            GameObject go = Assets.GetPrefab(id);

            if (go == null)
                return null;

            List<ContentContainer> containers = new List<ContentContainer>
            {
                new ContentContainer(new List<ICodexWidget>()
                    {
                        new CodexText() { stringKey = string.Format(title, id.ToUpperInvariant()), style = CodexTextStyle.Title },
                        new CodexText() { stringKey = string.Format(subtitle, id.ToUpperInvariant()), style = CodexTextStyle.Subtitle },
                        new CodexDividerLine()
                    }, ContentContainer.ContentLayout.Vertical)
            };

            Sprite first = Def.GetUISprite(go).first;

            if (!cutVersion)
                CodexEntryGenerator.GenerateImageContainers(first, containers);

            List<ICodexWidget> content = new List<ICodexWidget>
            {
                new CodexText()
                {
                    stringKey = string.Format(body, id.ToUpperInvariant()),
                    style = CodexTextStyle.Body
                }
            };

            var pillDescriptors = go.GetComponent<T>().GetDescriptors(go);
            if (pillDescriptors.Count > 0)
            {
                content.Add(new CodexText(HEADERS.EQUIPMENTEFFECTS, CodexTextStyle.Subtitle));
                foreach (Descriptor descriptor in pillDescriptors)
                    content.Add(new CodexText("    " + descriptor.text));
                content.Add(new CodexSpacer());
            }

            ContentContainer contentContainer = new ContentContainer(content, ContentContainer.ContentLayout.Vertical);
            containers.Add(contentContainer);

            CodexEntry entry = new CodexEntry(category, containers, go.GetProperName());

            entry.icon = first;

            entry.id = id;
            entry.disabled = false;

            if (!cutVersion)
                entry.contentMadeAndUsed.Add(new CodexEntry_MadeAndUsed() { tag = id });

            return entry;
        }
    }
}