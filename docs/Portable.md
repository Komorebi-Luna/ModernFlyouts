# ModernFlyouts 经典音量和音乐控件

这是 [Komorebi-Luna 维护的社区分支](https://github.com/Komorebi-Luna/ModernFlyouts)，基于 [ModernFlyouts](https://github.com/ModernFlyouts-Community/ModernFlyouts)。微软商店提供的是上游版本。除本文的免安装 ZIP 外，发布页还提供需要先信任自签名证书的 [MSIX 安装包](MSIX.md)。

## 运行与恢复

从 [Releases](https://github.com/Komorebi-Luna/ModernFlyouts/releases) 下载 `ModernFlyouts-0.10.0-beta.6-win-x64.zip` 和同名 `.sha256` 文件，在 PowerShell 里核对：

```powershell
(Get-FileHash .\ModernFlyouts-0.10.0-beta.6-win-x64.zip -Algorithm SHA256).Hash.ToLower()
Get-Content .\ModernFlyouts-0.10.0-beta.6-win-x64.zip.sha256
```

1. 先退出正在运行的其他 ModernFlyouts 实例。完整解压 x64 压缩包，双击文件夹里的 `ModernFlyouts.exe`。免安装版已附带 .NET 桌面运行时，无需管理员权限。此包未做代码签名，SmartScreen 可能提示“已保护你的电脑”，点「更多信息 → 仍要运行」即可。
2. 在支持 Windows 系统媒体控制的播放器中播放一首歌，再按音量键或媒体键。Windows 11 22H2 起，首次运行默认在左上角显示经典面板。点击音量数字或静音图标可以切换静音，拖动竖条或滚动鼠标滚轮可以调节音量。
3. 再次打开 EXE 可进入设置。在「音频浮出控件模块 → 常规」里可以切换经典布局，分别控制调音量时是否显示媒体信息、按媒体键时是否显示音量。若已有自定义位置，请在「版式」里选择自动对齐和左上角。
4. 选择「常规 → 默认浮出控件 → Windows 默认」或从托盘退出即可恢复系统行为。免安装版不会自动设置开机启动。退出后可以直接移除程序文件夹，个人设置保存在 `%LOCALAPPDATA%\Komorebi-Luna\ModernFlyouts\settings.json`。

经典布局一次显示一个会话。无可用媒体会话时只显示音量。播放器决定能否显示封面和使用各个按钮。此版本不修改 Windows 文件，不能替换任务栏快速设置中的媒体卡片。

## Portable build

Exit other ModernFlyouts instances, extract the full archive and run `ModernFlyouts.exe`. Start playback in a Windows media session and press a volume or media key. Run the EXE again to open settings. The classic layout switch is under the audio module’s General tab. Select Windows Default or exit from the tray to restore the system flyout. This unsigned, self-contained x64 build stores preferences under `%LOCALAPPDATA%\Komorebi-Luna\ModernFlyouts`.

许可、第三方声明与免责声明见压缩包内的 `LICENSE`、`NOTICE.md` 和 `DISCLAIMER.md`。
License, third-party notices and disclaimer are included in the archive as `LICENSE`, `NOTICE.md` and `DISCLAIMER.md`.
