using Assets.Scripts;
using Assets.Scripts.Objects;
using HarmonyLib;
using UnityEngine;
using Weather;

namespace configurable_storms
{
    internal class Patches
    {
        [HarmonyPatch(typeof(WeatherEvent), nameof(WeatherEvent.Initialize))]
        public class WeatherEvent_Initialize_Patch
        {
            static void Postfix(WeatherEvent __instance)
            {
                __instance.FirstStormDelayDays = ConfigStormsPlugin.FirstStormDelayDays;

                if (__instance.WindStrength != null)
                {
                    __instance.WindStrength.Value = ConfigStormsPlugin.StormWindStrength;
                }

                if (__instance.MovementSpeedMultiplier != null)
                {
                    __instance.MovementSpeedMultiplier.Value = ConfigStormsPlugin.StormGroundedMaxSpeedMultiplier;
                }
            }
        }

        [HarmonyPatch(typeof(WeatherEvent), nameof(WeatherEvent.GetCoolDown))]
        public class WeatherEvent_GetCoolDown_Patch
        {
            static void Postfix(global::System.Random random, ref int __result)
            {
                int min = Mathf.Min(ConfigStormsPlugin.WeatherMinimumCooldownDuration, ConfigStormsPlugin.WeatherMaximumCooldownDuration);
                int max = Mathf.Max(ConfigStormsPlugin.WeatherMinimumCooldownDuration, ConfigStormsPlugin.WeatherMaximumCooldownDuration);
                __result = random.Next(min, max + 1);
            }
        }

        [HarmonyPatch(typeof(WeatherEvent), nameof(WeatherEvent.GetRandomWeatherDuration))]
        public class WeatherEvent_GetRandomWeatherDuration_Patch
        {
            static void Postfix(global::System.Random random, ref float __result)
            {
                if (ConfigStormsPlugin.WeatherMinimumDurationSeconds >= 0f && ConfigStormsPlugin.WeatherMaximumDurationSeconds >= 0f)
                {
                    float min = Mathf.Min(ConfigStormsPlugin.WeatherMinimumDurationSeconds, ConfigStormsPlugin.WeatherMaximumDurationSeconds);
                    float max = Mathf.Max(ConfigStormsPlugin.WeatherMinimumDurationSeconds, ConfigStormsPlugin.WeatherMaximumDurationSeconds);
                    __result = min + (float)random.NextDouble() * (max - min);
                }
            }
        }

        [HarmonyPatch(typeof(WeatherManager), "HasWorldStartCooldownPastInDays")]
        public class WeatherManager_HasWorldStartCooldownPastInDays_Patch
        {
            static void Postfix(ref bool __result)
            {
                __result = WorldManager.DaysPast > (float)ConfigStormsPlugin.FirstStormDelayDays * DifficultySetting.Current.StartingWeatherMultiplier;
            }
        }

        [HarmonyPatch(typeof(DynamicThing), nameof(DynamicThing.DoWeatherDamage))]
        public class DynamicThing_DoWeatherDamage_Patch
        {
            static void Prefix(ref float damageMultiplier)
            {
                damageMultiplier *= ConfigStormsPlugin.DynamicThingHealthDamage;
            }
        }

        [HarmonyPatch(typeof(WeatherManager), nameof(WeatherManager.WorldHasWeather), MethodType.Getter)]
        public class WeatherManager_WorldHasWeather_Patch
        {
            static void Postfix(ref bool __result)
            {
                if (__result)
                {
                    __result = ConfigStormsPlugin.HasWeather;
                }
            }
        }
    }
}