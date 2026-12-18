<div align="center">

# NBTExplorer

<p>
<a href="README.md"><img src="https://img.shields.io/badge/%E7%BF%BB%E8%AF%91-English-blue?logo=googletranslate&logoColor=white" alt="Translate"></a>
<a href="https://github.com/ezmeo/NBTExplorer/releases/latest"><img src="https://img.shields.io/badge/%E4%B8%8B%E8%BD%BD-Releases-green?Logo=github" alt="下载"></a>
</p>

</div>

NBTExplorer 是一个可用于所有常规 NBT 数据源的开源 NBT 编辑器，主要用来编辑 Minecraft Java 版游戏数据。

## 支持的格式

NBTExplorer 支持读写下列格式：

* 标准 NBT 文件（如 level.dat）
* 投影文件（\*.schematic、\*.nbt）
* 未压缩的 NBT 文件（如 idcounts.dat）
* Minecraft MCRegion 区域文件（\*.mcr）
* Minecraft Anvil 区域文件（\*.mca）
* Cubic Chunks 模组 区域文件（r2\*.mcr、r2\*.mca）

## 系统要求

### Windows

Windows XP 及以后的版本，.NET Framework 4.0 ~ 4.8.1.

### Linux

NBTExplorer 兼容 Mono 运行框架，版本至少为 2.6。

至少，你的系统需要 `mono-core` 和 `mono-winforms` 包，或者等效的包。

### MacOS

可以用 Windows 版的 NBTExplorer。你需要安装 Mono 运行框架，然后从命令行终端通过 Mono 运行 NBTExplorer。

## 构建

克隆仓库并更新子模块。

```bash
git clone --recursive https://github.com/ezmeo/NBTExplorer.git
```

要求：Visual Studio 2015, 2017 或 2019（2022 及以后的版本不支持旧版 .NET Framework 4.0）.NET 桌面开发，并安装 .NET Framework 4 - 4.6 开发工具。

打开 NBTExplorer.sln 并生成 `NBTExplorer` 项目。

或者在 VS 的开发人员命令提示符运行 `msbuild *path\to\ProjectDir*`。

构建 NBTExplorer.Installer 项目的额外需求：[WiX Toolset 3.x](https://github.com/wixtoolset/wix3/releases) 和 [Windows VBScript 支持](https://techcommunity.microsoft.com/blog/windows-itpro-blog/vbscript-deprecation-timelines-and-next-steps/4148301#community-4148301-toc-hId-813145336)。

## 许可证

以 [MIT 许可证](LICENSE) 发行。
