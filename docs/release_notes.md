# Release Notes

## v0.10.0-beta.10 · 2026-12-30 · 完整设置与音量键接管 / Full settings and volume keys

- 开始菜单入口直接请求打开原有完整设置窗口，保留常规、个性化、版式、四个模块和关于页。简易选择器不再是默认首页。保留原有设置、包标识、托盘与启动任务。
- “Windows 10 · Metro”提供左上角竖向音量条和媒体卡片。“ModernFlyouts”继续使用自定义布局。选择“Windows 11”时，Windows 11（22000 起）交给系统，Windows 10 模拟底部居中布局。选择“Windows 默认”时使用系统行为。“无”只调节音量。
- 支持的音量键改为在接管模式下由 Core Audio 调节默认输出设备，避免同一按键又触发系统控件。媒体播放快捷键仍由播放器处理。未接管或无可用设备时保留系统路径。设备变更及音量通知异步更新界面。保留原系统窗口检测路径以兼容其他硬件触发方式。
- 版本 0.10.10.0，最低目标 17134。x86、x64、ARM64 包均自带相应桌面运行时。实验性 ARM32 包使用 ARM32 UWP 入口及 x86 桌面进程，仅适合同时支持这两项的旧款 Windows on Arm 桌面环境。Windows 11 24H2 起不支持 ARM32 应用，请使用 ARM64。纯 ARM32 系统、Mobile 和 IoT Core 不受支持。
- 同一证书签署四包，提供架构选择、文件校验、证书安装及当前用户安装脚本。仅将公开证书加入本机“受信任的人”。
- 已在 Windows 11 23H2 x64 上从 beta.9 覆盖安装并通过开始菜单激活，验证完整设置、退出重开、媒体卡片和播放控制。注入标准音量键事件并监测系统和软件窗口。x64 通过五种模式，x86 通过 Metro 和自定义模式。尚未在 Windows 10 1803、22H2、Windows 11 24H2、ARM 设备或第三方笔记本特殊热键上实测。
- Start opens the original full settings. Custom volume modes handle supported keys once via Core Audio. Windows 11 mode defers to the Windows 11 shell and is emulated on Windows 10. The legacy ARM UWP entry point requires x86 desktop emulation and is experimental.

## v0.10.0-beta.9 · 2026-12-29 · UWP 控制修复 / Manager commands

- 包含 beta.8 的蓝色启动页重复闪退修复。修复部分系统在启动参数前附加 `/InvokerPRAID: App` 时，管理页选项看似改变、实际浮层未切换的问题。
- 首次启动及向已有实例转发时，识别首个有效命令。五个样式、详细设置和退出浮层共用这一路径。
- x64 MSIX 版本为 0.10.9.0。沿用原包标识，可从 beta.7 或 beta.8 覆盖升级。安装前请核对并导入本次构建附带的新证书。
- 在 Windows 11 23H2 x64 上用签名 MSIX 从 beta.7 经 beta.8 覆盖升级至 beta.9。已验证开始菜单冷启动、重复激活、五项切换与保存、打开详细设置、退出并重新启动。模拟音量通知确认了两种预设的浮层位置。本轮未在 Windows 10 1803、22H2 或 Windows 11 24H2 实机验证。
- Includes the beta.8 startup fix. Handle Windows activation metadata before style, settings and exit commands on both cold and subsequent launches.

## v0.10.0-beta.8 · 2026-12-29 · UWP 启动修复 / Startup hotfix

- 修复 beta.7 从开始菜单打开时停在蓝色启动画面、窗口重复出现后退出的问题。在 Windows 11 23H2 上复现的首个 WinRT 异常为 RPC_E_WRONG_THREAD（0x8001010E）。将 UWP 进程入口改为多线程单元，由 XAML 框架创建界面线程。
- 管理页初始化遇到 WinRT 错误时显示错误码和说明。进程入口若在 XAML 启动前失败，返回原始 HRESULT 以便诊断。
- 保持包标识、五种样式、最低目标和桌面浮层不变。x64 MSIX 版本为 0.10.8.0。升级请使用与本次构建配套的证书。
- Fixed the beta.7 launch failure by starting the UWP bootstrap thread in an MTA. XAML owns the UI thread. Initialization errors now preserve the HRESULT for diagnosis.

## v0.10.0-beta.7 · 2026-12-29 · 测试构建 / Test build

### 安装与管理

- x64 自签名 MSIX 现在以 UWP 管理界面为入口，启动同一包内的桌面进程来处理全局按键和浮层。可在管理界面切换样式、打开详细设置或退出浮层。免安装版仍可直接运行桌面程序。
- 保留包标识 `KomorebiLuna.ModernFlyouts` 和发布者 `CN=Komorebi-Luna`。清单版本为 `0.10.7.0`，文件版本为 `0.10.0.7`。每次构建生成独立的自签名证书，请核对本次证书指纹，勿沿用旧证书。
- 改用 Windows SDK 直接生成资源索引、打包和签名，避免桌面打包工具覆盖 UWP 入口。运行时随包提供，移除旧宿主带来的外部 VC 运行库包依赖和单文件启动解压步骤。构建流程检查入口、最低版本、签名者和关键运行文件。

### 样式与兼容性

- 将音频模块的经典布局开关合入“常规 → 默认浮出控件”。提供 Windows 默认、Windows 10 样式（左上角）、Windows 11 样式（底部居中）、ModernFlyouts 和无。升级时读取旧开关，预设不会覆盖自定义布局的位置。
- Windows 11 样式使用圆角横向音量条和紧凑媒体卡片。保留 Windows 10 样式的竖向音量条，以及 ModernFlyouts 的多会话布局和进度条。
- 最低目标调整到 Windows 10 1803（17134）。1809 起按系统能力选择 GSMTC，1803 保留旧媒体路径。Windows 11 22H2 起单独匹配新版系统浮层。旧系统也可以使用音量键和媒体键补充触发。
- 针对 Windows 10 启动问题，普通桌面窗口改用标准创建接口。增加包身份检查、可选硬件和系统通知容错、语言配置回退、键盘钩子句柄修正和命令转发等待。未处理异常会在本机记录版本、异常类型、错误代码和调用栈，供后续排查。

### 验证与限制

Windows 11 23H2 x64 已验证桌面版五项切换、两种音频布局、播放控制、会话退出和无媒体时的音量条。Windows Server 2022 和 2025 的 CI 已通过桌面版启动及命令切换检查。签名包通过构建和清单校验，尚未实机验证 UWP 安装及启动。Windows 10 1803、22H2 和 Windows 11 24H2 的实机兼容性仍需确认。旧版系统可能需要支持 MSIX 的应用安装程序。

### English summary

- Added a UWP manager and a desktop flyout companion in one self-signed x64 package. The portable build retains its desktop settings window.
- Added named Windows 10 and Windows 11 audio presets alongside Windows default, ModernFlyouts and None. Preserved custom placement and migrated the previous classic switch.
- Lowered the target to build 17134, separated media API availability from shell detection, and hardened desktop startup. Builds check package contents and desktop startup on two Windows Server versions. Device testing on older Windows releases and end-to-end UWP activation remain pending.

---

## v0.10.0-beta.6 · 2026-12-29 · Komorebi-Luna fork

Based on [upstream beta.5](https://github.com/ModernFlyouts-Community/ModernFlyouts/tree/v0.10.0-beta.5) plus [the Polish translation update](https://github.com/ModernFlyouts-Community/ModernFlyouts/commit/ecf5708). [使用说明 / Portable guide](Portable.md) · [Test procedure](ClassicAudioTesting.md)

### 新增与修复

- Windows 11 22H2（内部版本 22621）及以后默认启用经典音频布局。沿用已有位置设置，首次运行默认左上角。左侧竖条支持拖动、滚轮和静音，右侧显示当前会话的曲名、歌手、可用封面和上一曲、播放或暂停、下一曲按钮。没有会话时按音量键只显示音量。
- 在音频模块的「常规」中加入中英文布局开关，保留原有的音量与媒体互显选项。关闭经典布局后可以使用上游的多会话面板和进度条。
- 修复第一次显示时漏识别新版 XAML 浮层和重复处理显示事件的问题。按窗口类、资源管理器进程、窗口层级与子窗口匹配，资源管理器重启后重新挂接。隐藏新版底部窗口时保留其内部控件，退出后由 Windows 恢复显示。
- 音量键及媒体键增加键盘事件补充路径，识别带设备和修饰键标记的 Shell 消息，合并重复通知，避免旧按键记录长期阻止后续触发。按键仍由 Windows 和播放器处理。
- 在新版 Windows 上改用系统媒体会话接口 GSMTC，跟踪当前会话和控制能力，处理同一应用的多个窗口、快速切歌时的过期封面、播放器退出时的空进程引用和重复音量订阅。旧系统保留原有窗口识别和 NPSM 路径。
- 免安装版独立保存设置，修正跳转列表路径，隐藏依赖安装包的开机启动开关。移除上游 App Center 初始化和相关发布依赖、未使用的商店 SDK 及重复的 MVVM 包引用。更新隐私说明和分支链接。
- 「关于」显示完整预发布版本号，文件版本为 `0.10.0.6`，MSIX 清单版本为 `0.10.6.0` 并声明媒体控制能力。新增自包含 x64 ZIP 构建脚本、校验文件生成、实测截图和无声测试播放器。
- 补全开源合规材料：新增 `DISCLAIMER.md`（非官方分支、按现状提供、下载完整性说明），`NOTICE.md` 增加随包分发的第三方 NuGet 组件清单，`SECURITY.md` 与贡献指南补充分支说明，免安装压缩包内一并附带上述许可、第三方声明与免责声明文件。
- 新增自签名 x64 MSIX 安装包：包标识改为 `KomorebiLuna.ModernFlyouts`、发布者 `CN=Komorebi-Luna`、显示名 `ModernFlyouts Classic`；GitHub Actions 自动构建、签名、校验并随 Release 上传 `.msix`、`.cer` 与校验文件，安装步骤见 `docs/MSIX.md`。

### English summary

- Added a switchable classic audio panel for build 22621 and later. Volume and media visibility preferences, placement and timeout still apply. The classic panel follows one Windows media session at a time.
- Fixed first-show detection, duplicate triggers and stale trigger state. Reattach after Explorer restarts and hide only the matched XAML host. Pass keyboard input through to Windows.
- Use GSMTC on newer Windows builds. Follow session changes, refresh button availability, discard stale artwork and handle players closing during initialization. Retain the older host and NPSM path on earlier builds.
- Persist unpackaged preferences, correct jump list paths, remove the unavailable startup toggle in portable builds, and drop App Center, unused Store SDK and duplicate MVVM dependencies. Updated version reporting, the package manifest and privacy notes. Added a portable build script and silent test player.

### 验证范围与限制 / Verification and limits

Windows 11 23H2 x64 (22631) was tested with a simulated volume-down key, a silent Windows media session, four transport commands, two sessions from one application, session removal, layout persistence and restoration of the native OSD on exit. This is a desktop replacement. It leaves Windows system files and Quick Settings unchanged. Availability of metadata and buttons depends on the player.

已实测 Windows 11 23H2 x64。尚未在 22H2、24H2 及后续系统、旧系统、ARM64 或 x86 上逐一验证，也未验证签名 MSIX、锁屏、全屏游戏或资源管理器重启。系统更新可能改变原生浮层的窗口结构，导致底部音量条仍会短暂显示。

---

## v0.9

### Bug Fixes

- Fixed [#29](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/29) - **Bug: Media Sessions are not updating in Windows 10 2004**. This bug is caused by an issue in a Windows 10 WinRT API called `GlobalSystemMediaTransportControlsSessionManager`. Its `SessionsChanged` event didn't get raised since Windows 10 2004 which they fixed in a later insider build. A huge thanks to [@ADeltaX](https://github.com/ADeltaX)! Also see [this section](#our-struggles-for-v09).

- Fixed [#32](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/32) - **Bug: ModernFlyouts gets hidden behind other topmost windows and not shown in Lockscreen**. This issue happens due to the restrictions laid down by Windows. Windows doesn't allow regular top-most top-level windows to be shown on top of several other windows (some full-screen apps, Start menu, Always-On-Top Task Manager and the lock screen). We had to do some dark magic to get this thing to show on-top of every window which the native flyout could. Thanks to [@ADeltaX](https://github.com/ADeltaX) for discovering the [CreateWindowInBand](https://blog.adeltax.com/window-z-order-in-windows-10/) private API and for getting the dll injection to work properly. Also see [this section](#our-struggles-for-v09).

- Fixed [#184](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/184) - **Bug: Win32 apps' information are not shown in the media session controls**. Another issue caused by the Windows 10 WinRT API `GlobalSystemMediaTransportControlsSessionManager`.

- Fixed [#305](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/305) - **Bug: Pressing and holding caps lock toggles flyout twice.**. Fixed as a part of [#306](https://github.com/ModernFlyouts-Community/ModernFlyouts/pull/306) by a community member [@Renzo904](https://github.com/Renzo904). Thank you [@Renzo904](https://github.com/Renzo904)! ❤❤❤

- Fixed [#312](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/312) - **Bug: Use mousewheel turn up volume will stuck at some value**. Fixed as a part of [#313](https://github.com/ModernFlyouts-Community/ModernFlyouts/pull/313). Thanks again [@Renzo904](https://github.com/Renzo904)!

### What's New

- Resolved [#327](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/327) - **Feature request: Multi-monitor support**. Now, you can select which monitor the flyout auto align to or be moved to (based on relative position).

- Resolved [#74](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/74) - **Feature Request: Offer some sensible default positions**. From now on, there are options to auto place the flyout to your desired alignment on your desired monitor.

- Resolved [#71](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/71) - **Feature Request: Add the ability to change whether the Media controls appears below or above the Volume controls and and the ability to control the expand direction**. Two new options called **"Content stacking direction"** and **"Expand direction"** (expand animation direction, to be precise) have been added.

- Resolved [#135](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/135) - **Feature Request: On Computers with multiple monitors, have a setting to change which monitor the flyout appears on**. Related to [#327](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/327)

- Resolved [#136](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/136) - **Feature Request: Split the Media session Flyouts and volume flyouts as it was pre 0.5**

- Resolved [#97](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/97) - **Feature proposal: Add support for seeking or changing the progress of the media playback**. The timeline info progress bar has now been replaced by a slider. This change allows you to seek the playback position easily from ModernFlyouts without having to open the source application.

- Resolved [#114](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/114) - **Timeline info suggestion**. The timeline info controls have been moved into the main flyout instead of being in a separate flyout.

- Resolved [#224](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/224) - **Feature Request: Option to toggle the album art background for media controls**. Fixed as a part of [#315](https://github.com/ModernFlyouts-Community/ModernFlyouts/pull/315) by another community member [@fheck](https://github.com/fheck). Thanks to you too [@fheck](https://github.com/fheck)! ❤❤❤.

- Resolved [#183](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/183) - **Feature Request: Move flyout default position setting to personalisation page from general**

- Resolved [#69](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/69) - **Support for DPI Awareness**

- Resolved [#361](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/361) - Fixed an issue where Spotify's thumbnail were scaled improperly. We had to crop the extra padding and their branding from the thumbnails provided by Spotify. 

- Reworked topbar animations.

### Known issues

- Tooltips gets hidden behind the main flyout. **I know!** I worked 3 weeks with this! I **AM** fully aware of this

- Flyout **bounces indefinitely** (lol XD XD hilarious) on hover sometimes when the topbar is set to auto-hide and the flyout is auto aligned to bottom.

- Users can't specify how close the flyout can get to the screen bounds (or can't set margin, to be precise) when it's auto placed. The ability has already been added internally but due to time limitations this feature couldn't make it to this release.

### Our struggles for v0.9

#### NowPlayingSessionManager

**INowPlayingSessionManager** (INPSM) is a private Windows 10 API (since 1511) which is also the core API used by the native flyout and a Windows 10 WinRT API called **GSMTC** ([GlobalSystemMediaTransportControlsSessionManager](https://docs.microsoft.com/en-us/uwp/api/windows.media.control.globalsystemmediatransportcontrolssessionmanager)) (since Windows 10 1809). We were previously using **GSMTC** for our media controls. But it lead to some dead ends like [#29](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/29) & [#184](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/184). In order to overcome the issues laid down by the **GSMTC** APIs, [@ADeltaX](https://github.com/ADeltaX) suggested to use a private API found in Windows 10 reserved for internal usage called **INowPlayingSessionManager**. But there were plenty of problems while doing so. Since **INPSM** is reserved for internal usage by Microsoft, they didn't care about breaking and altering it in every Windows 10 build.

[@ADeltaX](https://github.com/ADeltaX) had to do all the hard work to get it running across all Windows 10 versions properly.
He wrote a wrapper called **NPSMLib** which will execute OS specific functions and work on all Windows 10 versions from 1511 to the latest insider builds.
He made a standalone [Nuget package called NPSMLib](https://www.nuget.org/packages/NPSMLib) so that others could be benefited too.

If you're interested in the **NPSMLib**, please check out its [GitHub repository](https://github.com/ADeltaX/NPSMLib).

#### Above Lockscreen & Topmost Flyout

Some users were struggling with the flyout getting hidden behind some full-screen apps, Start Menu, Always-on-top Task Manager & the lock screen. While the native flyout had no problems with being topmost, we had no options other than doing some black magic.

[@ADeltaX](https://github.com/ADeltaX) [discovered and documented a private Windows API](https://blog.adeltax.com/window-z-order-in-windows-10/) called **`CreateWindowInBand`** which he made use of in his [AudioFlyout](https://github.com/ADeltaX/AudioFlyout) and [MobileShell](https://github.com/ADeltaX/MobileShell).

This **CreateWindowInBand** API is also reserved for internal usage by Microsoft and has plenty of restrictions in order to prevent it from being used by 3rd party applications. The **CreateWindowInBand** works fine if we target the normal window band but for higher bands MS has laid some serious restrictions.

> CreateWindowInBand/Ex **works ONLY if you pass ZBID_DEFAULT or ZBID_DESKTOP** as dwBand argument. Also **ZBID_UIACCESS is permitted only if the process has UIAccess token** (obtainable, for example, by setting `uiAccess=true` in `app.manifest`, more info [here](https://docs.microsoft.com/en-us/windows/win32/winauto/uiauto-securityoverview)). **Any other ZBID will fail with 0x5 (ACCESS DENIED)**.

> For CreateWindowInBand/Ex, to be able to use more ZBIDs, the program must have a special PE header, named **".imrsiv"** ( bss_seg), flagged with **IMAGE_DLLCHARACTERISTICS_FORCE_INTEGRITY** and be **signed with a Microsoft certificate "Microsoft Windows"**.

*Quoted from ADeltaX's blog*

So, in order to use the **CreateWindowInBand** API, we need the executable to be either
- an **UIAccess** enabled process which indeed requires it to be **signed by a proper certificate** (could be obtained but costs a lump amount of money).
- an **immersive process** and be **signed with a Microsoft certificate "Microsoft Windows"**.

Both of them won't happen obviously. This is where the ***black magic*** kicks in.

So, what we need is a **surrogate host** which has the ability to be an **immersive process** and be **signed with a Microsoft certificate "Microsoft Windows"** and won't do anything other than hosting our application. And guess what? [@ADeltaX](https://github.com/ADeltaX) strikes again! He discovered the proper host for this purpose which is called as the **"RuntimeBroker"** (an immersive, MS signed surrogate application found inside `C:\Windows\System32\`). He had to get 4 architecture specific **RuntimeBroker** executables from 4 different Windows 10 OSes (x86, x64, ARM and ARM64). He renamed it to **`Bro_(arch).exe`** for fun.

Using **RuntimeBroker** to host and execute our application was not a joke. It required us to do ***dll injection*** and host the .NET 5 **CoreCLR** inside of it. For further information see [this comment](https://github.com/ModernFlyouts-Community/ModernFlyouts/issues/32#issuecomment-735454172).

I can assure you this procedure is completely safe and secure. It won't affect your system and infringe your privacy. We guarantee you on that.

Somehow, we made it to work properly. We can't thank [@ADeltaX](https://github.com/ADeltaX) enough for all his help ❤. Attributing him is the only thing we can do in return.

#### Final Words

I [@ShankarBUS](https://github.com/ShankarBUS), the **author** and **lead developer** of this project will be leaving this team and this project in the hands of the other 3 core team members [@Samuel12321](https://github.com/Samuel12321), [@Cyberdroid1](https://github.com/Cyberdroid1) and [@ADeltaX](https://github.com/ADeltaX).

This will be the last release from myside.

Before leaving, I would like to give huge shout-outs to
- [@ADeltaX](https://github.com/ADeltaX), for [AudioFlyout](https://github.com/ADeltaX/AudioFlyout) and every single help from him.
- [@Samuel12321](https://github.com/Samuel12321) (co-owner, publisher and maintainer), for publishing this application to Microsoft Store, WinGet, dealing with users and helping me maintain this repo since its early stages.
- [@Cyberdroid1](https://github.com/Cyberdroid1), for his ideas, suggestions, motivation, help and enthusiasm for this project.
- And finally all the community members (either on Discord, Telegram or GitHub), for all the contributions, motivations, suggestions, ideas and help and everything!

It means a lot to me.

My final words: ***Change da world… my final message. Goodb ye***.
