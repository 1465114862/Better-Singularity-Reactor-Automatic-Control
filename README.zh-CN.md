# Better Singularity Reactor Automatic Control

这是一个可从源码自行构建的 Barotrauma Mod，用 Harmony 前缀替换
`HomeAndHarbor.SingularityReactor.UpdateAutoTemp`。
以实现更好的奇点反应堆自动控制。

仓库**不包含编译好的 Mod DLL**。使用者需要在本地构建，生成可直接放入
`LocalMods` 的完整内容包。

## AI 使用说明

本项目的 C# 插件框架、Harmony 接入、构建配置、打包脚本和文档在
**OpenAI Codex** 协助下完成，项目所有者提供了实际控制逻辑并进行了审查与
测试。如果您不信任二进制文件，可以自行从源码进行构建。

## 构建方法与依赖

### 依赖

- Windows 和 PowerShell 7 或 Windows PowerShell 5.1。
- .NET SDK 8.0.300 或同一 8.0 功能带。
- 已安装正版 Barotrauma。
- 已安装 Home & Harbor Expansion。
- 首次构建需要联网还原 NuGet 依赖。

构建会读取已安装游戏中的 `Barotrauma.dll`、`DedicatedServer.dll`、
`BarotraumaCore.dll`、`0Harmony.dll`、`MonoMod.Utils.dll`，以及对应平台的
`HomeAndHarborClient/Server.dll`。构建不会修改游戏原文件。

### 构建 Mod 包

在仓库根目录运行：

```powershell
.\build.ps1 -NoDeploy
```

如果无法自动找到游戏：

```powershell
.\build.ps1 -NoDeploy -BarotraumaDir "D:\SteamLibrary\steamapps\common\Barotrauma"
```

生成结果：

```text
artifacts/Better Singularity Reactor Automatic Control/
artifacts/Better Singularity Reactor Automatic Control.zip
```

六个构建目标全部成功时应显示 0 警告、0 错误。

### 构建并安装

```powershell
.\build.ps1
```

该命令还会把内容包复制到：

```text
<Barotrauma>/LocalMods/Better Singularity Reactor Automatic Control
```

覆盖 DLL 前请先关闭游戏。启用 Home & Harbor Expansion 和本 Mod，然后接受
代码 Mod 警告。

## 预期结果

补丁安装成功时，F3 控制台会显示
`Installed the SingularityReactor.UpdateAutoTemp replacement patch.`。

打开奇点反应堆自动控制时，自动匹配波形振幅与偏移。
