# Configurable Storms (Revived)

A BepInEx / Harmony mod for **Stationeers** that allows detailed configuration of in-game weather and storm parameters.

> **Credits & Attribution:**  
> This repository is a maintained fork/revival of [configurable-storms](https://github.com/daniellovell/configurable-storms), originally created by **daniellovell**. Updated for modern Stationeers builds, extended with duration/grace-period controls, and fixed unbound cooldown config values.

---

### Features

- :heavy_check_mark: Enable or disable weather completely
- :heavy_check_mark: Configure new-world grace period before the first storm (`FirstStormDelayDays`)
- :heavy_check_mark: Configure weather event minimum/maximum cooldown duration (in game days)
- :heavy_check_mark: Configure weather event minimum/maximum duration (in seconds, or `-1` for planet default)
- :heavy_check_mark: Adjust storm wind strength
- :heavy_check_mark: Adjust player ground movement speed multiplier during storms
- :heavy_check_mark: Adjust storm damage multiplier on loose items (`DynamicThings`)

---

### Project Structure

```text
configurable-storms/
├── About/
│   └── About.xml                   # Steam Workshop & StationeersLaunchPad metadata
├── src/
│   ├── ConfigStormsPlugin.cs       # BepInEx entry point & configuration bindings
│   ├── Patches.cs                  # Harmony patches for WeatherEvent, WeatherManager & DynamicThing
│   └── configurable-storms.csproj  # .NET Standard 2.1 project file
├── .gitignore
└── README.md
```

---

### Compatibility

#### With existing saves
- Safe to add or remove on existing saves. Always back up your save files before adding or updating mods.

#### With other mods
- Compatible with **StationeersLaunchPad** and custom planet/weather XML mods (such as *Deadly Storms*).
- Do not combine with other C#/Harmony mods that patch `WeatherEvent.GetCoolDown` or `WeatherManager.WorldHasWeather`.

---

### Installation

#### Option A: Steam Workshop (with StationeersLaunchPad)
1. Subscribe to **Configurable Storms (Revived)** on the Steam Workshop and ensure **StationeersLaunchPad** is installed.
2. Enable the mod in the in-game Workshop menu and restart Stationeers.
3. Edit `Stationeers\BepInEx\config\ConfigurableStorms.cfg` to customize your settings.

#### Option B: Manual BepInEx Installation
1. Install **BepInEx 5 (x64)** into your Stationeers root folder.
2. Place `ConfigurableStorms.dll` into `Stationeers\BepInEx\plugins\ConfigurableStorms\`.
3. Launch Stationeers once to generate `Stationeers\BepInEx\config\ConfigurableStorms.cfg`.

---

### Building from Source

1. Clone this repository.
2. Ensure Stationeers with BepInEx 5 is installed (uses the `Steam` environment variable or defaults to `C:\Program Files (x86)\Steam\steamapps\common\Stationeers`).
3. Run `dotnet build -c Release` inside the `src/` directory.

---

### Contributions

- Issues and pull requests are welcome!