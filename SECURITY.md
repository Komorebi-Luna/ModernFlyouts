# 安全策略 / Security Policy

## 支持的版本

本分支只维护最新发布的版本（当前为 `v0.10.0-beta.6`），旧版本不再单独提供修复。

## 报告安全问题

**请不要为安全问题公开提交 issue。** 请通过 GitHub 的私密漏洞报告提交：

https://github.com/Komorebi-Luna/ModernFlyouts/security/advisories/new

（也可以在仓库的 **Security → Report a vulnerability** 进入。）报告里请尽量写明：受影响的版本、Windows 版本、复现步骤和影响范围。这是个人维护的社区分支，会在 7 天内确认收到，修复时间取决于问题复杂程度。

## 关于本分支的安装包

- 本分支提供的是**未签名**的免安装 ZIP，只通过本仓库的 [GitHub Releases](https://github.com/Komorebi-Luna/ModernFlyouts/releases) 发布。从其他网盘、下载站或他人转发的压缩包获取时请自行判断风险；发现仿冒分发也欢迎通过上面的渠道告知。
- 每个发布版本都附带 `.sha256` 校验文件，下载后请先核对（PowerShell）：

  ```powershell
  (Get-FileHash .\ModernFlyouts-0.10.0-beta.6-win-x64.zip -Algorithm SHA256).Hash.ToLower()
  Get-Content .\ModernFlyouts-0.10.0-beta.6-win-x64.zip.sha256
  ```

- 程序不需要管理员权限，不写入系统目录，不修改 Windows 系统文件，也不会自动设置开机启动。它读取系统音量、媒体会话信息和按键事件用于显示与控制系统浮层；设置保存在 `%LOCALAPPDATA%\Komorebi-Luna\ModernFlyouts\settings.json`。详见 [Privacy.md](Privacy.md)。

## English

Only the latest release is supported. Report vulnerabilities privately through [GitHub Security Advisories](https://github.com/Komorebi-Luna/ModernFlyouts/security/advisories/new), not in a public issue. Builds for this fork are unsigned portable ZIPs distributed only through this repository's Releases page; verify the published SHA-256 checksum before running them. The app requires no administrator rights and does not modify Windows system files.
