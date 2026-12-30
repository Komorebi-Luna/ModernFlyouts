# beta.10 验证记录

2026-12-30，Windows 11 家庭中文版 23H2，内部版本 22631，x64。

## 检查方法

- 备份上游 main 的 ecf57081572b1b567c47c0f18aba78010e2fecb1 和 beta.9 的 397856b。对照原始 NativeFlyoutHandler、FlyoutHandler、设置导航和音量设备处理。
- 使用标准虚拟音量减键按下与释放事件，观测音量端点、软件窗口和系统浮层窗口。通过进程、窗口类与层级识别，约 1.2 秒内多次采样。对照组关闭软件时能观测到系统控件。测试结束恢复音量及静音状态。未按实体笔记本 Fn 键。
- 签名包用 Install.ps1 自动选中 x64 并从 beta.9 升级。启动入口打开原完整设置，常规、个性化、版式、音频、亮度、飞行模式、锁定键、关于均可见。重复激活保留一个桌面进程。完整退出并重开后 Metro 选择保留。
- 调用无声测试媒体会话。Metro 显示标题、作者及封面。测试播放器依次收到 Previous、Pause、Play 和 Next。

## 音量键结果

| 已安装 x64 版，从设置页选择 | 软件窗口 | 系统控件 |
| --- | --- | --- |
| Windows 10 · Metro | 左上角竖向，存在媒体会话时带卡片 | 未观测到 |
| ModernFlyouts | 自定义布局 | 未观测到 |
| Windows 11 | 未观测到 | 系统底部控件 |
| Windows 默认 | 未观测到 | 系统底部控件 |
| 无 | 未观测到 | 未观测到 |

每项均观测到单次音量变化。x86 桌面进程在本机 WOW64 下通过 Metro 和自定义布局测试。独立测试副本仅将两处 Windows 11 布局判断设为否，确认 Windows 10 逻辑下的 Windows 11 模拟控件在底部居中、Metro 在左上角。该副本未用于打包。

## 包检查与范围

四种包的清单、原生入口、桌面程序、CoreCLR、WPF 图形运行库、资源、证书与签名通过检查。安装脚本用损坏的测试文件验证了拒装路径。ARM32 包是原生 ARM32 UWP 入口配合 x86 仿真桌面进程。未在 ARM 设备、Windows 10 或 Windows 11 24H2 实机验证。厂商专有热键及第三方 OSD 仍需实测。

- [微软关于 ARM32 的说明](https://learn.microsoft.com/windows/arm/arm32-to-arm64)
- [Windows on Arm 的仿真支持](https://learn.microsoft.com/windows/arm/apps-on-arm-x86-emulation)
- [键盘回调](https://learn.microsoft.com/windows/win32/winmsg/lowlevelkeyboardproc)
- [音频端点](https://learn.microsoft.com/windows/win32/api/endpointvolume/nn-endpointvolume-iaudioendpointvolume)
