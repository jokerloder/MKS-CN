# MKS 系列汉化

**适用于 Umbra Space Industries 系列模组的非官方中文补丁**

> 版本：**v1.2**　|　基于上游：**USI 系列 v112.0.1**
>
> 内部代号：USI-CN（仅用于本地目录，不对外使用）

版本详情见 [`docs/版本历史/版本发布-v1.2.md`](docs/版本历史/版本发布-v1.2.md)；技术问题与规范见 [`docs/汉化问题与规范.md`](docs/汉化问题与规范.md)。

**完整 Wiki（机制篇、附录、12 篇部件手册、301 个部件章节）在线浏览**：https://github.com/jokerloder/MKS-CN/wiki

---

## 这是什么

MKS 系列模组（Modular Kolonization System 及其配套的 USI Tools、Konstruction、USI-LS、WOLF 等）在原作者的实现中，绝大多数界面文本是**硬编码**在 C# 代码和 cfg 里的，没有走 KSP 的本地化接口，因此无法通过外部词典汉化。

本项目逐个程序集把这些硬编码字面量改造为 KSP 本地化接口（`#LOC`），并补全 `zh-cn` 词典，从而在不改变任何游戏逻辑的前提下实现中文显示。

**本项目是非官方的玩家作品，与原模组作者无关。** 原作者从未认可、背书或参与本项目。

---

## 覆盖范围

### 程序集改造

四套程序集的硬编码界面文本已全部改为 KSP 本地化接口（`#LOC`），源码中引用键数与词典定义数如下：

| 程序集 | 硬编码 UI 句（原始统计） | 源码 `#LOC` 引用键 | 状态 |
|---|---:|---:|---|
| `USITools.dll` | 136 | 200 | 已完成 |
| `Konstruction.dll` | 67 | 119 | 已完成 |
| `USILifeSupport.dll` | 93 | 102 | 已完成 |
| `KolonyTools.dll`（MKS） | 122 | 96 | 已完成 |
| `USI_WOLF.dll` | 61 | — | 按决定不汉化 |
| `USIToolsUI.dll` / `KonstructionUI.dll` / `WOLFUI.dll` | 4 | — | 不涉及 |

### 词典

共 11 份 `zh-cn.cfg`，合计 **1448 条**键值：

| 词典位置 | 键数 |
|---|---:|
| `000_USITools/Localization/zh-cn.cfg` | 168 |
| `UmbraSpaceIndustries/MKS/Localization/zh-cn.cfg` | 656 |
| `UmbraSpaceIndustries/Konstruction/Localization/zh-cn.cfg` | 252 |
| `UmbraSpaceIndustries/LifeSupport/Localization/zh-cn.cfg` | 140 |
| `UmbraSpaceIndustries/Kontainers/Localization/zh-cn.cfg` | 81 |
| `UmbraSpaceIndustries/WOLF/Localization/zh-cn.cfg` | 53 |
| `UmbraSpaceIndustries/Karibou/Localization/zh-cn.cfg` | 36 |
| `UmbraSpaceIndustries/Konstruction/Localization/Konstructor/zh-cn.cfg` | 33 |
| `UmbraSpaceIndustries/ReactorPack/Localization/zh-cn.cfg` | 11 |
| `UmbraSpaceIndustries/Akita/Localization/zh-cn.cfg` | 9 |
| `UmbraSpaceIndustries/Konstruction/Localization/ResourceTransfers/zh-cn.cfg` | 9 |

### 部件配置

207 个部件 cfg 的 `title` / `description` / `manufacturer` 改为指向 `#LOC` 键：

| 模块 | 部件数 | 模块 | 部件数 |
|---|---:|---|---:|
| MKS | 92 | Kontainers | 38 |
| Konstruction | 24 | Karibou | 18 |
| LifeSupport | 18 | WOLF | 8 |
| ReactorPack | 5 | Akita | 4 |

### Wiki

6 篇机制文档、2 篇附录、1 篇快速入门、12 篇部件手册，覆盖 **301 个部件章节**，全部章节配有 256×256 渲染缩略图。在线浏览：https://github.com/jokerloder/MKS-CN/wiki

> 原始硬编码统计见 `analysis/USI_硬编码总量.md`；逐文件改动见 `docs/改动清单.md`。

---

## 安装方式

本项目以**覆盖安装**的方式发布，包含改动过的程序集、中文词典、修改后的部件 cfg 与补丁配置，不含模型或贴图。请先通过官方渠道安装原版模组（[Spacedock](https://spacedock.info/) / [CKAN](https://ckan.github.io/) / [原作者 GitHub Releases](https://github.com/UmbraSpaceIndustries)）。

1. 退出游戏，安装原版模组，确认游戏语言为**简体中文**；
2. 安装前备份会被覆盖的原始文件（DLL、cfg、词典；最省事是备份整个 `GameData` 目录）；
3. 把本项目 `GameData/` 下的内容覆盖到游戏 `GameData/` 对应目录。

**卸载 / 回滚**：

1. 用安装前的备份恢复被覆盖的原始文件；如果没有备份，请重新安装原版模组覆盖回原始 DLL、cfg 和词典。
2. 删除本补丁独有的 `GameData/MKS-CN/` 目录（内含 `Patches/ResourceAbbreviations.cfg`）。该目录不属于原版模组，重装原版不会删除它，会留下残留文件。

不要直接删除被补丁覆盖的同名文件，否则会把原模组的 DLL、cfg 和词典一起删掉，导致模组残缺。

---

## 版权、许可与作者权益

本项目的立场是**完整尊重原作者的一切权益**，具体做法：

### 1. 版权归属

- 原模组的代码、配置文件、模型、贴图，版权全部归原作者 **Robert Palmer（RoverDude / BobPalmer）** 及 **Umbra Space Industries** 所有；
- 本项目不对原模组主张任何权利，仅依据其许可证授予的权限进行修改。

### 2. 授权依据

上游 `License.txt` 原文（原件见 `LICENSE-上游原文.txt`）：

```
(c) 2016, Robert Palmer

Umbra Space Industries(tm), nor the name of this project may be used in a
derivative work without permission.

Configuration files and code are licensed under the GPL v3 license (included separately).

Assets, including Models (*.mu) and Textures (*.png/*.dds) are All Rights Reserved.
If you wish to use any of these assets in your project, just ask nicely :)
```

本项目的合规处理：

| 条款 | 本项目的做法 |
|---|---|
| 代码与 cfg 为 GPL v3 | 本项目源码完全公开，附带完整 `LICENSE-GPLv3.txt`，并按 GPL v3 分发 |
| 美术资源 All Rights Reserved | **`GameData/` 安装层不分发任何 `.mu` / `.dds` / `.png`**，模型和贴图由玩家已安装的原版模组提供。仓库 `docs/wiki/thumbs/` 中的 232 张缩略图仅用于 wiki 展示，不参与游戏安装 |
| 项目名 / 商标不得用于衍生作品 | 本项目命名为「**MKS 系列汉化**」，不使用 `Umbra Space Industries` 全称；此处 `MKS` 仅用来**说明补丁作用于哪个模组**，不用于标识本项目来源，亦不暗示作者背书 |
| 作者可要求处理 | 若原作者或权利方对本项目有任何异议，将在收到通知后立即下架相关内容 |

### 3. 改动声明

GPL v3 要求标明修改。本项目对上游源码的每一处改动都记录在 [`docs/改动清单.md`](docs/改动清单.md)，源码可自由比对。

### 4. 致谢

- **Robert Palmer（RoverDude / BobPalmer）** —— MKS 系列模组原作者；
- **[GallyYoko2024](https://github.com/GallyYoko2024/MKS)** —— 早期的 MKS 中文化工作（v1.1 及之前），本项目在资源名与术语上参考了其成果；
- **CommunityResourcePack 中文译者** —— 本项目的资源名映射大量指向 CRP 的 `#LOC_CRP_*` 键；
- **KSP 中文社区** —— 术语与反馈来源。

原模组官方页面：

- GitHub：https://github.com/UmbraSpaceIndustries
- 论坛发布页：https://forum.kerbalspaceprogram.com/topic/154587-112x-modular-kolonization-system-mks/

---

## 关于 AI 参与

**本项目的汉化改造工作由 AI 辅助完成。** 具体分工：

| 环节 | 执行方 |
|---|---|
| 需求定义、模块优先级、发布决策 | 项目维护者 |
| 源码分析、硬编码条目统计、`#LOC` 键设计、C# 改造 | AI |
| 中文词条翻译、词典编写、文档撰写 | AI |
| 编译、安装、游戏内实测、最终审校 | 项目维护者 |

需要说明的几点：

- 所有改动都经过人工复核后才会进入 `GameData/` 发布；
- 翻译文本可能仍有不准确、或用词不符合 KSP 中文社区习惯的地方——发现了欢迎提 Issue；
- 安装层不包含模型、贴图等美术资源；文档目录中的缩略图仅用于 wiki 展示。

如果你不希望使用有 AI 参与制作的汉化包，请勿安装本补丁。

---

## 目录结构

```
USI-CN/                      （内部代号，对外称「MKS 系列汉化」）
├── LICENSE-GPLv3.txt        上游 GPL v3 原件
├── LICENSE-上游原文.txt      上游 License.txt 原件
├── src/                     各程序集的 C# 源码（基于上游 tag，仅作汉化改造）
│   ├── USITools/
│   ├── Konstruction/
│   ├── KolonyTools/
│   └── USILifeSupport/
├── GameData/                发布产物：直接覆盖到游戏 GameData 下
├── docs/
│   ├── 键名规范.md           #LOC 键的命名约定
│   ├── 上游版本.md           各仓库基线版本与编译环境
│   ├── 改动清单.md           逐文件改动记录（GPL 标明修改）
│   ├── 版本历史/              历史版本发布说明（追溯用）
│   │   ├── 版本发布-v1.0.0.md
│   │   ├── 版本发布-v1.1.md
│   │   └── 版本发布-v1.2.md
│   ├── 已知问题记录.md       已修复问题的根因与验证记录
│   └── wiki/                 机制文档、附录与 12 篇部件手册
├── analysis/                前期分析：硬编码统计、原文对照、CRP 词典核对
├── build/                   编译脚本
├── release/                 打包好的发布 ZIP 与校验值
└── tools/                   可复用工具库
    └── PartIconExporter/     KSP 部件图标批量导出器（任意模组通用，见其 README）
```

> 仓库只包含本项目编写与修改的内容。上游原模组的模型、贴图、音效、官方 wiki 抓取稿等原作者素材不随本仓库分发，需从官方渠道获取。

---

## 已知限制

- 仅适用于上游 `v112.0.1`。作者若发布新版本，本补丁的 DLL 覆盖可能导致崩溃；
- 与其他修改同名 DLL 的补丁不兼容（同一文件只能有一个版本）；
- 存档安全：本项目只改字符串与新增静态字典，不触碰任何持久化字段、部件名、事件名，理论上不影响旧存档。但**首次安装前仍建议备份存档**。
