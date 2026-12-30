# 自签名 MSIX 安装说明

## beta.10 多架构测试包

完整解压带时间的 ZIP 后运行 `Install.cmd`。脚本选择架构并校验哈希，只有导入证书的操作请求管理员权限。详见[安装说明](Install-Classic.txt)和[验证范围](Beta10-Testing.md)。

在 Windows 构建机上用 `scripts/Build-Manager.cmd` 分别编译 x64、x86、arm64、arm 入口并单独保留输出。ARM32 使用 Windows SDK 22621。每次调用 `scripts/Package-Uwp.ps1` 指定相同的签名指纹和对应的 `-Architecture`、`-LauncherPath`、`-OutputPath`。输出目录使用 `ModernFlyouts-<版本>-<架构>.msix` 和 `ModernFlyouts-<版本>.cer`，其中 arm 的文件名标为 ARM32。运行 `scripts/New-Installer.ps1 -Path <目录>` 生成固定哈希的安装脚本，再运行 `scripts/Test-Distribution.ps1 -Path <目录>`。不要分发私钥。

## 以往版本的手动安装

发布页同时提供两种安装方式：

- **免安装 ZIP**（推荐，最简单）：解压后直接运行 `ModernFlyouts.exe`，不需要安装，也不需要证书。
- **自签名 MSIX**（本文）：像普通应用一样安装到开始菜单，可在「设置 → 应用」里卸载；需要先信任随包附带的自签名证书。

MSIX 发布者固定为 `CN=Komorebi-Luna`，包标识为 `KomorebiLuna.ModernFlyouts`，显示名为 `ModernFlyouts Classic`。证书是自签名的，每次 CI 构建都会重新生成，需要独立核实证书与安装包来源，不代表 Microsoft、上游项目或任何第三方的认可。

## 发布页上的文件

| 文件 | 说明 |
| --- | --- |
| `ModernFlyouts-0.10.0-beta.6-x64.msix` | x64 安装包（自签名） |
| `ModernFlyouts-0.10.0-beta.6-x64.msix.sha256` | 安装包的 SHA-256 校验文件 |
| `ModernFlyouts-0.10.0-beta.6-selfsigned.cer` | 自签名证书（公钥） |

## 安装步骤（Windows 11）

1. 若正在运行其他 ModernFlyouts（包括微软商店版、上游版或免安装版），先从托盘退出。
2. 把 `.cer` 证书安装到「受信任的人」：
   - 图形方式：双击 `.cer` → **安装证书** → 选择 **本地计算机** → 下一步 → 选择 **将所有的证书都放入下列存储** → 浏览 → 选 **受信任的人**（Trusted People）→ 完成。
   - 或者以管理员身份运行 PowerShell：

     ```powershell
     Import-Certificate -FilePath .\ModernFlyouts-0.10.0-beta.6-selfsigned.cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople
     ```

   - 如果双击 `.msix` 时仍提示证书不受信任，可再把同一个 `.cer` 按同样的方式装到「受信任的根证书颁发机构」。
3. 双击 `.msix` → **安装**，然后从开始菜单启动 **ModernFlyouts Classic**。也可以在 PowerShell 里安装：

   ```powershell
   Add-AppxPackage .\ModernFlyouts-0.10.0-beta.6-x64.msix
   ```

4. 安装后首次启动同样按音量键或媒体键即可看到左上角经典面板。设置入口：再次运行 `ModernFlyouts.exe` 或从开始菜单重新打开应用。

## 卸载与清理

- 卸载应用：**设置 → 应用 → 已安装的应用 → ModernFlyouts Classic → 卸载**，或运行：

  ```powershell
  Get-AppxPackage KomorebiLuna.ModernFlyouts | Remove-AppxPackage
  ```

- 不再使用时，可在 certlm.msc 的“受信任的人”里按指纹定位本次证书并单独移除。

## 升级与常见问题

- **升级到新版本**：本分支每个版本的 MSIX 都可能使用新的自签名证书，安装新版本前请先按上面的步骤信任新版本附带的 `.cer`，再双击新的 `.msix` 覆盖安装。
- **提示“证书链不受信任”或安装按钮不可用**：说明证书还没装进「受信任的人」，回到第 2 步；装完重试。
- **提示已存在更高版本 / 无法降级**：先卸载旧版本（`Get-AppxPackage KomorebiLuna.ModernFlyouts | Remove-AppxPackage`），再安装。
- **和免安装版的关系**：两者可以同时存在但请只运行其中一个；MSIX 版使用打包版设置，免安装版设置保存在 `%LOCALAPPDATA%\Komorebi-Luna\ModernFlyouts\settings.json`，互不影响。
- **许可证、第三方声明与免责声明**：见仓库的 [LICENSE](../LICENSE)、[NOTICE.md](../NOTICE.md)、[DISCLAIMER.md](../DISCLAIMER.md)。
