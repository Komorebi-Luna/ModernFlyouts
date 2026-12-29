# NOTICES AND INFORMATION

This repository is a modified version of ModernFlyouts
(https://github.com/ModernFlyouts-Community/ModernFlyouts), Copyright (c) 2020 Shankar,
released under the MIT License (see LICENSE). Modifications in this fork
(Copyright (c) 2026 Komorebi-Luna) are released under the same MIT License.
This fork is an unofficial community fork and is not affiliated with or endorsed by
the upstream project or by Microsoft Corporation (see DISCLAIMER.md).

本仓库基于 ModernFlyouts（MIT 许可，版权归 Shankar 所有）修改而来，修改部分同样以 MIT 许可发布。
原版权声明与以下第三方声明均予保留。

This software incorporates material from third parties.

## Third-party NuGet packages bundled in the portable build

The portable build in Releases contains the assemblies of the packages below. Each is
distributed under the MIT License; the MIT permission text reproduced further down
applies to each of them with the respective copyright holder noted in the package.

| Package | Version | Author | License | Source |
| --- | --- | --- | --- | --- |
| NAudio (NAudio, NAudio.Core, NAudio.Wasapi, NAudio.WinMM, NAudio.Asio, NAudio.Midi, NAudio.WinForms) | 2.2.1 | Mark Heath & Contributors (Copyright 2020 Mark Heath) | MIT | https://github.com/naudio/NAudio |
| NPSMLib | 0.9.14 | ADeltaX | MIT | https://github.com/ADeltaX/NPSMLib |
| CommunityToolkit.Mvvm | 8.3.2 | Microsoft | MIT | https://github.com/CommunityToolkit/dotnet |
| ModernWpfUI | 0.9.6 | Yimeng Wu | MIT | https://github.com/Kinnara/ModernWpf |
| ModernWpf.Toolkit, ModernWpf.Toolkit.UI, ModernWpf.Toolkit.UI.Controls | 0.1.0 | ModernWpf.Toolkit | MIT | https://github.com/ModernWpf-Community/ModernWpfCommunityToolkit |
| Hardcodet.NotifyIcon.Wpf.NetCore | 1.0.18 | havendv (Lakritzator and Philipp Sumi) | MIT | https://github.com/HavenDV/H.NotifyIcon.WPF |
| H.NotifyIcon | 1.0.18 | havendv (Lakritzator and Philipp Sumi) | MIT | https://github.com/HavenDV/H.NotifyIcon |
| Microsoft.Xaml.Behaviors.Wpf | 1.1.135 | Microsoft | MIT | https://github.com/Microsoft/XamlBehaviorsWpf |
| System.Drawing.Common (9.0.0-rc.2.24474.1), System.Management (9.0.0-rc.2.24473.5), System.CodeDom, Microsoft.Win32.SystemEvents, Microsoft.Win32.Registry, System.Security.AccessControl, System.Security.Principal.Windows | see versions | Microsoft / .NET Foundation | MIT | https://github.com/dotnet/runtime |
| .NET 9 runtime and Windows Desktop runtime (runtimepack Microsoft.NETCore.App 9.0.23, Microsoft.WindowsDesktop.App 9.0.23) and Microsoft.Windows.SDK.NET | see versions | Microsoft / .NET Foundation | MIT | https://github.com/dotnet/runtime |

## ModernFlyouts: Audio-flyout module

### ADeltaX's AudioFlyout

**Source :** https://github.com/ADeltaX/AudioFlyout

MIT License

Copyright (c) 2019 ADeltaX

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

### Tsuda Kageyu's IconExtractor

**Source :** https://github.com/TsudaKageyu/IconExtractor

Used for extracting icons from libraries such as `*.exe` and `*.dll` in [SourceDesktopAppInfo](ModernFlyouts.Core/Media/Source/SourceDesktopAppInfo.cs).

**Usage :** ModernFlyouts.Core/Utilities/IconExtractor.cs

IconExtractor/IconUtil for .NET
Copyright (C) 2014 Tsuda Kageyu. All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions
are met:

 1. Redistributions of source code must retain the above copyright
    notice, this list of conditions and the following disclaimer.
 2. Redistributions in binary form must reproduce the above copyright
    notice, this list of conditions and the following disclaimer in the
    documentation and/or other materials provided with the distribution.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED
TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A
PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER
OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL,
EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO,
PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR
PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF
LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING
NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

## ModernFlyouts: Flyout Positioning

### File-New-Project's EarTrumpet

**Source :** https://github.com/File-New-Project/EarTrumpet

**Usage :** ModernFlyouts.Core/Interop/WindowsTaskbar.cs

The MIT License (MIT)

Copyright (c) 2015

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
