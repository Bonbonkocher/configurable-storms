using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace configurable_storms
{
    [BepInPlugin("ConfigurableStorms", "Configurable Storms (Revived)", "1.2.0")]
    public class ConfigStormsPlugin : BaseUnityPlugin
    {
        public static bool HasWeather;
        public static int FirstStormDelayDays;
        public static int WeatherMinimumCooldownDuration;
        public static int WeatherMaximumCooldownDuration;
        public static float WeatherMinimumDurationSeconds;
        public static float WeatherMaximumDurationSeconds;
        public static float StormWindStrength;
        public static float StormGroundedMaxSpeedMultiplier;
        public static float DynamicThingHealthDamage;

        private ConfigEntry<bool> configHW;
        private ConfigEntry<int> configFirstDelay;
        private ConfigEntry<int> configWMinCD;
        private ConfigEntry<int> configWMaxCD;
        private ConfigEntry<float> configWMinDur;
        private ConfigEntry<float> configWMaxDur;
        private ConfigEntry<float> configSWS;
        private ConfigEntry<float> configSGMSM;
        private ConfigEntry<float> configDTHD;

        public static void ModLog(string text)
        {
            UnityEngine.Debug.Log("[Configurable Storms] " + text);
        }

        private void Awake()
        {
            HandleConfig();
            ModLog("Patching...");
            var harmony = new Harmony("ConfigurableStorms");
            harmony.PatchAll();
            ModLog("Successfully loaded Configurable Storms");
        }

        private void HandleConfig()
        {
            configHW = Config.Bind("Settings", "WeatherEnabled", true,
                "Enables weather on appropriate maps (default is true)");

            configFirstDelay = Config.Bind("Settings", "FirstStormDelayDays", 6,
                "Minimum days before the first storm can occur on a new save, scaled by difficulty multiplier (default in game is 7; default is 6)");

            configWMinCD = Config.Bind("Settings", "WeatherMinimumCooldown", 3,
                "Lower bound of storm cooldown in game days (default is 3)");

            configWMaxCD = Config.Bind("Settings", "WeatherMaximumCooldown", 12,
                "Upper bound of storm cooldown in game days (default is 12)");

            configWMinDur = Config.Bind("Settings", "WeatherMinimumDurationSeconds", -1f,
                "Minimum storm duration in seconds (-1 = use vanilla/planet XML duration)");

            configWMaxDur = Config.Bind("Settings", "WeatherMaximumDurationSeconds", -1f,
                "Maximum storm duration in seconds (-1 = use vanilla/planet XML duration)");

            configSWS = Config.Bind("Settings", "StormWindStrength", 15f,
                "Strength of the storm's wind (default is 15)");

            configSGMSM = Config.Bind("Settings", "StormGroundedMaxSpeedMultiplier", 0.5f,
                "Multiplier to player movement speed during storms (default is 0.5)");

            configDTHD = Config.Bind("Settings", "DynamicThingHealthDamage", 1.0f,
                "Damage multiplier applied to loose items / dynamic things during storms (1.0 = vanilla, 0.0 = no damage)");

            HasWeather = configHW.Value;
            FirstStormDelayDays = configFirstDelay.Value;
            WeatherMinimumCooldownDuration = configWMinCD.Value;
            WeatherMaximumCooldownDuration = configWMaxCD.Value;
            WeatherMinimumDurationSeconds = configWMinDur.Value;
            WeatherMaximumDurationSeconds = configWMaxDur.Value;
            StormWindStrength = configSWS.Value;
            StormGroundedMaxSpeedMultiplier = configSGMSM.Value;
            DynamicThingHealthDamage = configDTHD.Value;
        }
    }
}