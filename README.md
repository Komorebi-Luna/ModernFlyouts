# ModernFlyouts Classic · v0.10.0-beta.6

[![Latest release](https://img.shields.io/github/v/release/Komorebi-Luna/ModernFlyouts?label=release)](https://github.com/Komorebi-Luna/ModernFlyouts/releases/latest) [![Downloads](https://img.shields.io/github/downloads/Komorebi-Luna/ModernFlyouts/total)](https://github.com/Komorebi-Luna/ModernFlyouts/releases)

[Komorebi-Luna 的社区分支](https://github.com/Komorebi-Luna/ModernFlyouts)，在 Windows 11 22H2 及以后的版本上，用 ModernFlyouts 重现 Windows 10 / Windows 11 21H2 的左上角音量与音乐控件。按音量键或媒体键即可看到当前曲目并控制播放；也可以切回上游布局，或退出并恢复 Windows 自带的底部音量条。

![Windows 11 23H2 上的经典面板，使用无声测试会话](docs/images/ClassicAudio.png)

## 下载安装

免安装 x64 版，已内置 .NET 桌面运行时，不需要管理员权限：

**[下载 ModernFlyouts-0.10.0-beta.6-win-x64.zip](https://github.com/Komorebi-Luna/ModernFlyouts/releases/download/v0.10.0-beta.6/ModernFlyouts-0.10.0-beta.6-win-x64.zip)**（约 80 MB） · [SHA-256 校验文件](https://github.com/Komorebi-Luna/ModernFlyouts/releases/download/v0.10.0-beta.6/ModernFlyouts-0.10.0-beta.6-win-x64.zip.sha256) · [发布页与更新记录](https://github.com/Komorebi-Luna/ModernFlyouts/releases)

**也可以安装自签名 MSIX**（装进开始菜单，使用打包版设置）：[ModernFlyouts-0.10.0-beta.6-x64.msix](https://github.com/Komorebi-Luna/ModernFlyouts/releases/download/v0.10.0-beta.6/ModernFlyouts-0.10.0-beta.6-x64.msix) + [自签名证书](https://github.com/Komorebi-Luna/ModernFlyouts/releases/download/v0.10.0-beta.6/ModernFlyouts-0.10.0-beta.6-selfsigned.cer) —— 先双击 `.cer` 信任证书，再双击 `.msix` 安装，详见 [MSIX 安装说明](docs/MSIX.md)。

1. 如果正在运行其他 ModernFlyouts（包括微软商店版或上游版），先从托盘退出。
2. 下载 ZIP 并**完整解压**到任意文件夹，不要直接在压缩包里双击运行。
3. 双击文件夹里的 `ModernFlyouts.exe`。在支持 Windows 系统媒体控制的播放器里播放音乐，然后按音量键或媒体键；Windows 11 22H2 起首次运行默认在左上角显示经典面板。
4. 需要改设置时再次运行 `ModernFlyouts.exe`。不想用了：从托盘退出后删除文件夹即可；个人设置保存在 `%LOCALAPPDATA%\Komorebi-Luna\ModernFlyouts\settings.json`，可一并删除。

- **系统要求**：Windows 11 22H2（内部版本 22621）或更高，x64。Windows 10 和 Windows 11 21H2 会走上游原有的宿主路径，本次未验证。
- **签名说明**：免安装 ZIP 未签名，首次运行 SmartScreen 可能提示“已保护你的电脑”，点「更多信息 → 仍要运行」即可；MSIX 为自签名证书（发布者 `CN=Komorebi-Luna`），需先信任随附的 `.cer`。两者都建议先核对 SHA-256。正式商店签名的安装包来自上游，见下方原版 README。
- **恢复系统默认**：设置 →「常规 → 默认浮出控件 → Windows 默认」，或从托盘图标退出。
- **实测范围**：Windows 11 23H2 x64（22631）。22H2、24H2 及以后、旧系统、ARM64 / x86 均未逐一验证，详见 [发布说明](docs/release_notes.md)。

校验下载的文件（PowerShell，两个输出应一致）：

```powershell
(Get-FileHash .\ModernFlyouts-0.10.0-beta.6-win-x64.zip -Algorithm SHA256).Hash.ToLower()
Get-Content .\ModernFlyouts-0.10.0-beta.6-win-x64.zip.sha256
```

### 这个分支改了什么

- 音频模块「常规」新增经典布局开关，Windows 11 22H2 及以后默认开启：左侧竖条是音量（可拖动、滚轮、点击静音），右侧显示当前会话的曲名、歌手、封面和上一曲 / 播放暂停 / 下一曲按钮。没有媒体会话时按音量键只显示音量。
- 适配 Windows 11 新版浮层：修复首次显示漏识别、重复触发、资源管理器重启后失联，以及旧按键记录挡住后续音量键 / 媒体键的问题；按键本身仍由 Windows 和播放器处理。
- 新系统改用系统媒体会话接口 GSMTC，处理同一应用多个窗口、快速切歌时的过期封面、播放器退出等情况；旧系统保留原有路径。
- 免安装版独立保存设置；移除 App Center 分析及相关发布依赖；更新隐私说明、版本号与分支链接。

### 已知限制

- 经典布局一次只显示一个媒体会话；封面和可用按钮取决于播放器。
- 不修改 Windows 任何系统文件，也不替换任务栏快速设置里的媒体卡片；个别系统版本上底部音量条可能仍会短暂闪现。
- 这是桌面浮层替代方案，锁屏、全屏独占游戏等场景尚未验证。

### 文档

[使用说明](docs/Portable.md) · [MSIX 安装说明](docs/MSIX.md) · [更新日志](docs/release_notes.md) · [回归测试步骤](docs/ClassicAudioTesting.md) · [隐私说明](Privacy.md) · [第三方声明](NOTICE.md) · [许可证 (MIT)](LICENSE) · [免责声明](DISCLAIMER.md) · [安全策略](SECURITY.md) · [上游项目](https://github.com/ModernFlyouts-Community/ModernFlyouts)

### 许可、署名与免责声明

- 本项目是基于 [ModernFlyouts](https://github.com/ModernFlyouts-Community/ModernFlyouts)（MIT 许可，版权归 Shankar 所有）修改的**非官方社区分支**，与上游维护者、ModernFlyouts-Community 及 Microsoft 均无隶属、合作或背书关系；“ModernFlyouts”名称与图标沿用自上游，Windows 是 Microsoft 的商标。
- 代码按 [MIT 许可证](LICENSE) 以“现状”提供，不附带任何明示或默示担保，使用风险自负。完整说明见 [DISCLAIMER.md](DISCLAIMER.md)，原版权声明与随包分发的第三方组件许可见 [LICENSE](LICENSE)、[NOTICE.md](NOTICE.md)。
- 本分支的修改部分同样以 MIT 许可证发布。你可以自由使用、修改和再分发，但须保留原版权与许可声明。
- 免安装 ZIP 未签名，MSIX 为自签名证书；两者都仅通过本仓库 Releases 分发，请先核对 SHA-256，并只信任随包附带的证书。

### English quick start

This fork restores the classic top-left Windows 10-style volume and media panel on Windows 11 build 22621 and later. Download `ModernFlyouts-0.10.0-beta.6-win-x64.zip` from [Releases](https://github.com/Komorebi-Luna/ModernFlyouts/releases), exit any other ModernFlyouts instance, extract the archive and run `ModernFlyouts.exe` (self-contained x64, no admin rights, unsigned). A self-signed x64 MSIX is published alongside it: trust the bundled `.cer` first, then install the `.msix` (see [docs/MSIX.md](docs/MSIX.md)). The classic layout is on by default; switch it in the audio module's General tab, or select Windows Default / exit from the tray to bring back the system flyout. The app does not touch Windows system files. The Microsoft Store links and badges in the original README below refer to upstream, not to this fork. This is an unofficial fork, not affiliated with or endorsed by the upstream project or Microsoft; it is provided under the MIT License as is, without warranty — see [DISCLAIMER.md](DISCLAIMER.md).

### 从源码构建 / Build from source

在装有 PowerShell 7 和 .NET 9 SDK 的 Windows 上，于仓库根目录运行：

```powershell
./scripts/Publish-Portable.ps1
```

脚本把自包含 ZIP 和 SHA-256 校验文件写到 `artifacts/`。测试用的无声媒体会话播放器见 [docs/ClassicAudioTesting.md](docs/ClassicAudioTesting.md)。推送 `v*` 标签时 GitHub Actions 会重新构建并更新 Release 附件（`.github/workflows/release.yml`）。

---

## Original upstream README

![ModernFlyouts](ModernFlyouts/Assets/Images/Readme_Banner.png)

#### An open source, modern, **Fluent Design-based** set of flyouts for Windows.

[![Microsoft Store](https://img.shields.io/badge/Microsoft-Store-blue?style=flat&logo=microsoft)](https://www.microsoft.com/store/apps/9MT60QV066RP?ocid=badge)
[![Github All Releases](https://img.shields.io/github/downloads/ModernFlyouts-Community/ModernFlyouts/total.svg?style=flat&logo=github)](https://github.com/ModernFlyouts-Community/ModernFlyouts/releases)
[![GitHub release](https://img.shields.io/github/release/ModernFlyouts-Community/ModernFlyouts.svg?style=flat&logo=github)](https://github.com/ModernFlyouts-Community/ModernFlyouts/releases)
[![Telegram](https://img.shields.io/badge/Telegram-channel-blue?style=flat&logo=telegram)](https://t.me/modernflyouts)
[![Discord](https://discordapp.com/api/guilds/772367965307404298/widget.png)](https://discord.gg/TcYskeyaYE)


[Overview](#overview--) • [Features](#features--) • [System Requirements](#system-requirements--%EF%B8%8F) • [Installation](#installation--%EF%B8%8F) • [Connect with us](#connect-with-us--) • [Contributing](#contributing--) • [Screenshots](#screenshots--)

## Overview  👀

**Default Flyout** | **ModernFlyouts**

![Overview](docs/images/Overview.png)

This application aims to provide a **Fluent Design System** based replacement for the old, built-in, **Metro Design** based **Audio/Airplane mode/Brightness** flyouts in **Windows** ~~*(which haven't been updated since Windows 8)*~~  which are shown while pressing the media or volume keys or even the brightness keys *(may be absent on Desktop PCs)* or when airplane/flight mode is toggled.

In case of Windows 11, this application will have the same UI but will provide additional features and customizability compared to the built-in redesigned flyouts.

This project has its roots in the app [AudioFlyout](https://github.com/ADeltaX/AudioFlyout) by [ADeltaX](https://github.com/ADeltaX/).
With additional implementations for **"Airplane mode"**, **"Brightness"** and **"LockKeys"** *(includes Insert key, Caps, Num & Scroll lock keys)* flyouts, this project stands as a complete replacement for the built-in flyouts.

> Note : The built-in flyout will not be permanently affected. It will be hidden temporarily while this application is running. So, no reason to fear breaking your system.
> For more information on how to recover the original flyouts, check out [this How To page](https://github.com/ModernFlyouts-Community/ModernFlyouts/wiki/How-Tos).

> Users are provided the freedom to choose between the Windows built-in flyouts or modern flyouts from ModernFlyouts or neither of them.

> It is impossible to have a flyout for the keyboard backlight brightness or the function (Fn) key because they are not passed as keys but as hardware signals (which the OEMs decide).  Any OS can receive those signals if they have the required driver.

### Please check out [the Wiki](https://github.com/ModernFlyouts-Community/ModernFlyouts/wiki) for additional information, guides and how-tos.

### Please check out [this document](docs/GSMTC-Support-And-Popular-Apps.md) for support regarding your media player/browser.

------------------------

## Features  ✨

- Fluent Design based UI.
- Supports **Light** and **Dark** mode.
- Redesigned **Volume + Media**, **Brightness** and **Airplane mode** flyouts.
- Media Controls have support for (not all app support the whole feature set. [More on this](docs/GSMTC-Support-And-Popular-Apps.md))
  - **Shuffle**,
  - **Repeat**,
  - **Stop**
  - and **Timeline Info**.
- Additional flyouts **Lock keys** and **Insert/Overtype**.
- Each module can be **disabled individually**.
- Fully customizable layout settings, i.e.
  - Auto or Manual Placement mode,
  - Flyout Alignment,
  - Flyout content stacking direction.
- Flyout's TopBar can be pinned, unpinned or hidden.
- Flyout is **Draggable** and autosaves the position. It also has feature for default position. (Check out the settings)
- Supports multi-monitor setup and users can select which monitor to show the flyout on.
- Smooth **Animations** & **Transitions**.
- **Opacity** of the background of flyouts can be changed.
- **Timeout** of flyouts is customizable.

------------------------

## System Requirements  🖥️
- **Windows 11**
- **Windows 10 1809 and above** 
> older versions such as [v0.3](https://github.com/ModernFlyouts-Community/ModernFlyouts/releases/tag/v0.3.0) and below support Windows 10 1803 downlevel till Windows 8, however v0.4 and above won't.

------------------------

## Installation  ⬇️

Modern Flyouts is available for you to install via  [Microsoft Store](https://www.microsoft.com/store/apps/9MT60QV066RP), [GitHub](https://github.com/ModernFlyouts-Community/ModernFlyouts/releases/latest), winget and [Chocolatey](https://chocolatey.org/packages/modernflyouts).

All the distribution methods mentioned above are supported, however installing the app from the **Microsoft Store** is **recommended** as it is easier to install and will automatically remain up to date.

**Microsoft Store**

<a href='https://www.microsoft.com/store/apps/9MT60QV066RP?ocid=badge'><img src='https://developer.microsoft.com/en-us/store/badges/images/English_get-it-from-MS.png' alt='Microsoft Store' width='160'/></a>

**GitHub**

1. Go to the [latest release on the Releases page](https://github.com/ModernFlyouts-Community/ModernFlyouts/releases/latest).
2. Download the latest ***.msixbundle** file and the [latest available] **.cer** file from the assets.
3. Install the certificate into the Trusted People directory.
4. Install the downloaded ***.msixbundle** file and launch the app from the **Start Menu**.

**winget**

_please note that due to how winget processes package updates, updates may take **longer** to be released to winget_.

`winget install --id=ModernFlyouts.ModernFlyouts -e`

**Chocolatey**

ModernFlyouts is **unofficially** available to install via Chocolatey [here](https://chocolatey.org/packages/modernflyouts), however as this is not maintained by us we can not verify its security or its update status.

------------------------

## Connect with us  🌐

You can join our [Discord Server](https://discord.gg/TcYskeyaYE) or [Telegram Group](https://t.me/ModernFlyouts) to connect with us. By doing so, we can have off-topic conversations, news about this app, development previews and providing & collecting feedback.

------------------------

## Contributing  🤝

This project welcomes all types of contributions such help planning, design, documentation, finding bugs are ways everyone can help on top of coding features/bug fixes. We are excited to work with the community to make this project reach its goals and beyond.

We ask that **before you start to work on a feature/bug fix that you would like to see happen**, please read [the Contributor's Guide](CONTRIBUTING.md). We will be happy to work with you to figure out the best approach, provide guidance and mentorship throughout the feature development, and help avoid any wasted or duplicate effort.

For guidance on developing for ModernFlyouts, please read [the developer guide](docs/developer_guide.md) for a detailed breakdown. This includes how to setup your computer to build and run the app.

------------------------

## NOTES 🗒️

### Credits

First of all, we must thank our good friend **[ADeltaX](https://github.com/ADeltaX/)** for one of his marvelous works **[AudioFlyout](https://github.com/ADeltaX/AudioFlyout)**. Since the project was stale for a while and it lacked support for brightness and airplane mode flyouts, this project was born. He not only let us use his source code but also helped us improve this app. And he still supports us 😄.
I must admit that this project wouldn't be here *how it is* without **[ADeltaX](https://github.com/ADeltaX/)**. Our heartful thanks to him ❤.

We must also say a big thanks to [our contributors](https://github.com/ModernFlyouts-Community/ModernFlyouts/graphs/contributors) for helping us with some important bug fixes, adding features and localization.

### Our Team 

- **[ShankarBUS](https://github.com/ShankarBUS/)** - Ex-Maintainer/co-owner & Developer.
- **[ADeltaX](https://github.com/ADeltaX/)** - Developer of innovative solutions to circumvent microsoft rubbish
- **[FireCubeStudios](https://github.com/FireCubeStudios/)** - Developer/Maintainer.
- **[Samuel12321](https://github.com/Samuel12321/)** - Maintainer/co-owner of this repository and application publisher (including **Microsoft Store**).
- **[PrakharB5](https://github.com/prakharb5)** - Repository Maintainer.

### Dependencies and References

- [NAudio](https://github.com/naudio/NAudio)
- [ModernWpf](https://github.com/Kinnara/ModernWpf) (Inspired the name **Modern**Flyouts)
- [Hardcodet.NotifyIcon.Wpf](https://github.com/hardcodet/wpf-notifyicon)

------------------------

## Beta Builds  🚧

The ability to signup for beta builds has been temporarily disabled while we work on a better way to release and manage them. Beta builds will still occasionally be available to download fron the releases tab on github. Thank to everyone who help us test new releases and find bugs before they go public.

------------------------

## Screenshots  📷

Screenshots are temporarily removed 😅. They will be restored during v1.0 release cycle.
