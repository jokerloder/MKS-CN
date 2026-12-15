# USI 汉化文件对比整理

> 整理时间：2026-12-14
> 来源：`<历史汉化包目录>/*.zip`（9 个包，只读分析，未改动原文件）
> 对比目标：`<主环境 KSP>\GameData` 当前安装的 USI 套件

---

## 一、这 9 个包分别是什么

| 包 | 性质 | 汉化方式 | 内容量 |
|---|---|---|---|
| USITooL | 完整包（000_USITools） | LOC 字典（zh/en/ru） | 16 键 |
| Akita | 完整包 | Parts 改 `#LOC_` 引用 + 字典 | 9 键 + 4 部件 cfg |
| Karibou | 完整包 | **直接硬编码中文** | 19 个部件 cfg，无字典 |
| Konstruction | 完整包 | LOC 字典（3 处子目录） | 116 键 |
| Malemute | 纯字典 | LOC 字典 | 29 键 |
| MKS汉化1.1补充 | Parts 覆盖 + 字典 | Parts 全改 `#LOC_` + 字典 | 459 键 + 94 部件 cfg |
| ReactorPack | 纯字典 | LOC 字典 | 6 键 |
| SrvPack | 纯字典 | LOC 字典 | 35 键 |
| SubPack | 纯字典 | LOC 字典 | 22 键 |

**三种汉化方式，安全性从高到低：**

1. **纯字典补丁**：只新增 `zh-cn.cfg`，不动任何原文件。前提是原版 cfg 已经用 `#LOC_` 引用。
2. **引用改造 + 字典**：把 Parts cfg 的 `title/description` 改成 `#LOC_` 键，再配字典。要覆盖原文件。
3. **直接硬编码中文**：把中文写进 Parts cfg 的字段里。最省事，但最怕版本更新。

---

## 二、覆盖矩阵（对比游戏当前安装）

| 模块 | 游戏内 | 汉化包 | 原版是否支持 LOC | 键匹配度 | 结论 |
|---|---|---|---|---|---|
| USITools | ✅ 112.0.1 | ✅ | 是 | 15/15 = **100%** | 只放 zh-cn.cfg 即可 |
| ReactorPack | ✅ | ✅ | 是（16 处引用） | 6/6 = **100%** | 只放 zh-cn.cfg 即可 |
| SrvPack | ✅ | ✅ | 是（74 处引用） | 35/35 = **100%** | 只放 zh-cn.cfg 即可 |
| SubPack | ✅ | ✅ | 是（44 处引用） | 22/22 = **100%** | 只放 zh-cn.cfg 即可 |
| Konstruction | ✅ 112.0.1 | ✅ | 是（117 处引用） | 116 键，缺 1 个 | 放 3 个 zh-cn.cfg，几乎全译 |
| Akita | ✅ | ✅ | **否**（硬编码） | 需覆盖 Parts | 覆盖 4 个 cfg + 放字典 |
| Karibou | ✅ | ✅ | **否**（硬编码） | 硬编码中文 | 覆盖 19 个 cfg（风险中等） |
| MKS | ✅ 112.0.1 | ✅ | **否**（硬编码） | 459 键 + 94 cfg | 覆盖 Parts + 放字典 |
| Malemute | ✅（在 FreeIva 下） | ✅ 仅字典 | 待验证 | 29 键 | 需实测能否直接生效 |

### 完全没被汉化的模块（缺口）

| 模块 | 规模 | 说明 |
|---|---|---|
| **WOLF** | **267 键** | 最大缺口，游戏端有完整 en-us 字典但无中文 |
| Kontainers | 55 键 | 有 en-us 字典，无中文 |
| ExpPack | 38 键 | 有 en-us 字典，无中文 |
| FTT | 无字典 | 原版硬编码，要动 cfg |
| LifeSupport | 无字典 | 原版硬编码，要动 cfg |
| USICore | 无字典 | 原版硬编码，要动 cfg |
| FX | — | 纯特效，无文本 |

---

## 三、关键发现

### 1. 游戏端现在一个中文都没有
所有 `Localization` 目录下都只有 `en-us.cfg`，中文字符数为 **0**。说明这些汉化包目前**没有装进游戏**（或装过被覆盖了）。

### 2. MKS 覆盖是安全的
- 汉化包独有文件：**0 个** → 覆盖不会新增任何多余文件，不会冒出旧部件。
- 游戏端独有 43 个文件，全是 `Patches/`、`ResourceConfigs/`、`Spaces/`、`Kolonists.cfg`、`Settings.cfg`，**本来就不需要汉化**，覆盖时不会被碰到。
- 与游戏端同名 92 个 cfg，剔除文本字段后对比：**差异主要来自格式**（`MODULE { name = X }` 单行 vs 多行、Tab vs 空格、行尾空格）和 `manufacturer` 字段（汉化包用 `#LOC_` 引用，游戏端是硬编码英文）。**没有发现资源量、质量、模块类型等功能参数差异** → 同版本谱系。

### 3. Konstruction 只差一个键
缺 `#LOC_USI_Construction_manufacturer`，补上就 100%。

### 4. Karibou 是硬编码路线
19 个部件 cfg 直接写成中文，没有字典。好处是马上能看；坏处是**若游戏端 Karibou 更新，覆盖会把新改动冲掉**。

### 5. 版本提示
Konstruction 和 USITools 的 `.version` 里 `KSP_VERSION_MIN` 写的是 **1.8.0**，但游戏是 1.12.3。实际 mod 版本号（112.0.1）与游戏一致，所以能用；只是声明年代较早，需注意作者后续是否有改动。

---

## 四、建议的执行顺序（暂不执行）

**阶段 1 — 零风险，立刻见效**
只新增字典文件，不覆盖任何原文件：
- `USITooL/Localization/zh-cn.cfg`
- `ReactorPack/Localization/zh-cn.cfg`
- `SrvPack/Localization/zh-cn.cfg`
- `SubPack/Otter/Localization/zh-cn.cfg`
- `Konstruction/Localization/` 下 3 个 zh-cn.cfg（顺手补上缺的 1 个键）

**阶段 2 — 需覆盖，先备份**
- Akita：覆盖 4 个 Parts cfg + 放字典
- MKS：覆盖 94 个 Parts cfg + 放字典（范围限定在 `MKS/Parts/`，不碰 Patches/ResourceConfigs）

**阶段 3 — 风险最高，单独评估**
- Karibou：硬编码覆盖 19 个 cfg

**阶段 4 — 缺口填补（工作量大）**
- WOLF（267 键）> Kontainers（55）> ExpPack（38）> FTT / LifeSupport / USICore

---

## 五、需要你确认的点

1. Malemute 在游戏里位于 `GameData\FreeIva\Malemute`，不在 `UmbraSpaceIndustries` 下。该目录没有 `Localization` 文件夹，需实测只放字典能否生效。
2. 缺口模块（WOLF 等）你是想自己译，还是从别处找现成汉化？
3. Karibou 的硬编码覆盖是否接受（前提是你确认游戏端 Karibou 没被其他补丁改过）。
