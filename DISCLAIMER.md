# 免责声明 / Disclaimer

最后更新：2026-12-29

## 1. 这不是官方版本

本仓库（[Komorebi-Luna/ModernFlyouts](https://github.com/Komorebi-Luna/ModernFlyouts)）是开源项目 **ModernFlyouts** 的非官方社区分支（fork），基于上游 [ModernFlyouts-Community/ModernFlyouts](https://github.com/ModernFlyouts-Community/ModernFlyouts)（MIT 许可，上游仓库现已归档）修改而来，主要改动是恢复 Windows 11 上的经典左上角音量与媒体面板，并提供免安装版本。

- 本分支由个人维护，**与上游项目 ModernFlyouts-Community 及其维护者、贡献者没有隶属、合作或背书关系**，也不代表他们的立场。
- 本分支**与 Microsoft Corporation 没有关联**，未获 Microsoft 的授权、赞助或认可。
- “ModernFlyouts”名称与图标沿用自上游 MIT 许可项目，仅用于说明来源；“Windows”“Microsoft”是 Microsoft Corporation 的商标；其他应用与产品名称属于各自权利人。
- README 中的 Microsoft Store 徽章与链接指向**上游发布的商店版本**，不是本分支。本分支只通过本仓库的 GitHub Releases 分发。

## 2. 按“现状”提供，不附带担保

本软件及其源代码按 [MIT 许可证](LICENSE) 以“现状（AS IS）”提供，不附带任何明示或默示的担保，包括但不限于适销性、特定用途适用性和不侵权的担保。完整条款以 [LICENSE](LICENSE) 为准。

在适用法律允许的最大范围内，作者、维护者和贡献者不对因使用或无法使用本软件而产生的任何直接、间接、附带、特殊、惩罚性或后果性损害承担责任，包括但不限于数据丢失、设备或系统异常、业务中断、利润损失等，即使已被告知发生此类损害的可能性。

## 3. 使用风险自担

- 本软件通过系统接口监听音量键、媒体键等按键并显示浮层。运行时 Windows 自带的音量浮层会暂时不显示，退出后由系统恢复；它不修改 Windows 系统文件，也不需要管理员权限。
- 本软件是桌面浮层替代方案，不保证在所有 Windows 版本、播放器、多显示器、DPI 缩放、全屏独占游戏、锁屏等场景下正常工作。Windows 更新、播放器更新、显卡驱动变化或系统设置改动都可能影响其表现。
- 若程序异常退出，系统原生浮层通常会自动恢复；也可以随时在设置中选择「Windows 默认」或从托盘退出，恢复系统默认行为。
- 请自行评估是否使用；对稳定性要求高的环境，建议先创建系统还原点或备份重要数据。

## 4. 下载与完整性

- 本分支发布的**免安装 ZIP 未做代码签名**，Windows SmartScreen 可能给出提示；**MSIX 使用自签名证书**（发布者 `CN=Komorebi-Luna`，每次构建重新生成），安装前必须先信任随包附带的 `.cer`。自签名只说明安装包由本仓库的构建流程生成，不代表任何第三方的认可。
- 官方发布渠道只有本仓库的 [GitHub Releases](https://github.com/Komorebi-Luna/ModernFlyouts/releases)。每个版本附带 `.sha256` 校验文件，下载后请先核对；从网盘、下载站、论坛或他人转发获取的副本可能被修改或捆绑其他内容，本分支对此不承担责任。
- 发现仿冒分发或安全问题，请按 [SECURITY.md](SECURITY.md) 私密反馈。

## 5. 隐私

本分支不包含遥测、分析或崩溃上报。程序读取哪些信息、本地保存哪些设置，见 [Privacy.md](Privacy.md)。

## 6. 许可与署名

- 本分支沿用上游的 [MIT 许可证](LICENSE)。原版权声明 `Copyright (c) 2020 Shankar` 与第三方组件声明保留在 [LICENSE](LICENSE)、[NOTICE.md](NOTICE.md) 中，本分支的修改部分同样以 MIT 许可证发布。
- 任何人都可以依照 MIT 许可证自由使用、修改和再分发本项目代码，包括商业用途，但需要保留原版权声明与许可声明，且不得移除本免责声明中的非官方分支说明来暗示获得上游或 Microsoft 的背书（MIT 本身不授予商标使用权）。

---

## English summary

This repository is an unofficial community fork of [ModernFlyouts](https://github.com/ModernFlyouts-Community/ModernFlyouts). It is **not affiliated with, sponsored by, or endorsed by** the upstream ModernFlyouts-Community project or Microsoft Corporation. "ModernFlyouts" and its logo come from the upstream MIT-licensed project and are kept to describe the origin; Windows and Microsoft are trademarks of Microsoft Corporation.

The software is provided **"AS IS"**, without warranty of any kind, express or implied, under the [MIT License](LICENSE). You use it at your own risk. The portable ZIP is unsigned; the MSIX is signed with a self-signed certificate (`CN=Komorebi-Luna`) that must be trusted before installing. Both are distributed only through this repository's GitHub Releases; verify the published SHA-256 checksums before running them. Third-party notices are listed in [NOTICE.md](NOTICE.md).
