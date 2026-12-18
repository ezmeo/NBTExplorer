<div align="center">

# NBTExplorer

<p>
<a href="README.zh-CN.md"><img src="https://img.shields.io/badge/%E7%BF%BB%E8%AF%91-%E7%AE%80%E4%BD%93%E4%B8%AD%E6%96%87-blue?logo=googletranslate&logoColor=white" alt="翻译"></a>
<a href="https://github.com/ezmeo/NBTExplorer/releases/latest"><img src="https://img.shields.io/badge/Download-Releases-green?Logo=github" alt="Download"></a>
</p>

</div>

NBTExplorer is an open-source NBT editor for all common sources of NBT data. It's mainly intended for editing Minecraft Java Edition game data.

## Supported Formats

NBTExplorer supports reading and writing the following formats:

* Standard NBT files (e.g. level.dat)
* Schematic files (\*.schematic, \*.nbt)
* Uncompressed NBT files (e.g. idcounts.dat)
* Minecraft MCRegion region files (\*.mcr)
* Minecraft Anvil region files (\*.mca)
* Cubic Chunks mod region files (r2\*.mcr, r2\*.mca)

## System Requirements

### Windows

Windows XP or later, .NET Framework 4.0 ~ 4.8.1.

### Linux

NBTExplorer is compatible with Mono runtime, version at least 2.6.

Minimally, your system needs the `mono-core` and `mono-winforms` packages, or whatever package set is equivalent.

### MacOS

The Windows version of NBTExplorer can be used. You will need to install the Mono runtime, and then run NBTExplorer with Mono from the command line.

## Build

Clone and SubModule update.

```bash
git clone --recursive https://github.com/ezmeo/NBTExplorer.git
```

Requirements: Visual Studio 2015, 2017 or 2019 (2022 or later does not support legacy .NET Framework 4.0) .NET Desktop Development, with .NET Framework 4 - 4.6 Development Tools installed.

Open NBTExplorer.sln and build `NBTExplorer` project.

Or run `msbuild *path\to\ProjectDir*` in Developer Command Prompt for VS.

Additional Requirements for building NBTExplorer.Installer project: [WiX Toolset 3.x](https://github.com/wixtoolset/wix3/releases) and [Windows VBScript Support](https://techcommunity.microsoft.com/blog/windows-itpro-blog/vbscript-deprecation-timelines-and-next-steps/4148301#community-4148301-toc-hId-813145336).

## License

Licensed under [The MIT License](LICENSE).
