# PartIconExporter — KSP 部件图标批量导出器

一次性 KSP 插件，把任意模组部件的 3D 模型渲染成 **256×256 透明 PNG** 图标。
用于给 wiki / 文档批量补图，不要求模组自带 `@thumbs`。

---

## 为什么不用 KSP 自带的图标接口

KSP 内部有 `CraftThumbnail.TakePartSnapshot()`，但它会把部件材质换成
`KSP/ScreenSpaceMask*` 一系列 shader。结果很多白色/高光材质渲染出来是半透明碎片，
只适合游戏内 UI 的遮罩合成，不适合直接当图片用。

本插件改为：

1. 实例化部件的 `iconPrefab`，**保留原始材质**
2. 正交相机按包围盒紧密取景
3. 三点平行光（key / fill / rim）+ 中性环境光
4. 渲染到 `ARGB32` RenderTexture，输出透明背景 PNG

---

## 使用步骤

### 1. 编译

```powershell
$msbuild = "C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe"
& $msbuild PartIconExporter.csproj /p:Configuration=Release /p:KspDir="D:\Kerbal Space Program"
```

`KspDir` 指向你的 KSP 安装目录（默认可在 csproj 里改）。

产物：`bin\Release\PartIconExporter.dll`

### 2. 部署到测试游戏

```
GameData/PartIconExporter/
├── Plugins/
│   └── PartIconExporter.dll
└── targets.txt
```

`targets.txt` 每行一个部件名，支持三种写法：

| 写法 | 说明 |
|---|---|
| `MKS_Drill_02` | cfg 文件里的 `name` |
| `MKS.Drill.02` | 游戏运行时显示名（`_` 会变成 `.`，插件自动归一化匹配） |
| `*` | **导出全部已加载部件**（几百个，耗时较长） |

用 `#` 开头可写注释。

### 3. 启动游戏

插件在 **MainMenu** 阶段自动执行：逐个渲染、写文件、最后写 `done.txt` 并退出游戏。

### 4. 取结果

```
GameData/PartIconExporter/
├── Output/
│   ├── <部件名>.png
│   └── manifest.json      # 部件名 -> 文件名
├── done.txt               # ok=N / fail=N
└── error.txt              # 只有致命错误才产生
```

`done.txt` 存在时插件会跳过。要重跑：删掉 `done.txt`（和 `Output/`）。

---

## 注意事项

- **只读渲染，不修改任何模组文件**。图标写入独立的 `PartIconExporter/Output/`。
- 导出的是 `iconPrefab`，不是场景里的实体部件；需要模组正确定义 `iconPrefab`，否则会报「没有可渲染网格」。
- 某些部件（如纯结构件、节点辅助器）模型本身就是细线或小方块，导出结果会很小，这是模型本身的形状。
- 若部件有多个变体（variant），本插件只渲染默认变体。
- 输出为透明背景，可直接放进 Markdown / HTML。

---

## 已验证场景

- **MKS 系列汉化**（2026-12）：为 163 个无 `@thumbs` 图标的部件生成真实缩略图，
  覆盖 MKS / Kontainers / Konstruction / LifeSupport / Karibou / Akita / ReactorPack / WOLF。
  结果见 `docs/wiki/thumbs/`。

---

## 文件说明

| 文件 | 作用 |
|---|---|
| `PartIconExporter.cs` | 插件源码 |
| `PartIconExporter.csproj` | MSBuild 工程（`KspDir` 可覆盖） |
| `README.md` | 本文件 |
