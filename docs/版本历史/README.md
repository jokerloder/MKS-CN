# 版本历史

历史版本发布说明，供追溯查询。**最新版本见本目录最后一份**，正式发布信息以 GitHub Releases 为准。

---

## 索引

| 版本 | 发布日期 | 主题 | 文档 |
|---|---|---|---|
| **v1.3** | 2026-12-25 | 不再修改社区包 CRP；修复资源缩写/显示名导致的加载崩溃与运行期越界 | [版本发布-v1.3.md](版本发布-v1.3.md) |
| v1.2 | 2026-12-17 | 修复两个本地化逻辑 bug | [版本发布-v1.2.md](版本发布-v1.2.md) |
| v1.1.0 | 2026-12-16 | 内容补完 + 依据核实 | [版本发布-v1.1.md](版本发布-v1.1.md) |
| v1.0.0 | 2026-12-15 | 首个正式版，全链路界面中文化 | [版本发布-v1.0.0.md](版本发布-v1.0.0.md) |

---

## 版本脉络

```
v1.0.0  全链路界面中文化（4 套程序集 + 207 部件 cfg + 1600 键词典）
   │     首个可用版本；WOLF 按决定不汉化
   ↓
v1.1.0  内容补完（35 处右键菜单、66 个标题统一、32 个描述差异化）
   │     建立 Wiki 体系（22 篇）；逐条核对源码修正 30 处文档错误
   ↓
v1.2    修复两个只在非英文环境暴露的逻辑 bug
   │      · 建造不认工程师（TypeName 被本地化，5 处改 Config.Name）
   │      · 船厂不认本地资源（displayName 当字典键）
   ↓
v1.3    不再修改社区公用模组 CommunityResourcePack
          · 移除随包覆盖的 CRP zh-cn.cfg，CRP 保持官方原样
          · 42 条 CRP 译名覆盖改写到 000_USITools/Localization/zh-cn.cfg
            （Localizer 先加载优先：000_USITools 排在 CRP 之前才生效）
          · 修复 Lead 单字显示名导致的启动崩溃（铅 → 铅（Pb））
          · 修复官方 CRP zh-cn 18 个单字 abbreviation 的运行期越界（Fluorine→FL、Sulphur→SU）
          · ResourceAbbreviations.cfg 改 :FINAL + %abbreviation
```

---

## 升级路径

**从 v1.2 升级到 v1.3**（必须额外还原 CRP 词典）：

1. 退出游戏与 CKAN，备份 `GameData`；
2. 把新包 `GameData/` 覆盖到游戏 `GameData/`；
3. 在 CKAN 里对 `CommunityResourcePack` 点 **Reinstall**，或从备份恢复 `GameData/CommunityResourcePack/Localization/zh-cn.cfg`（V1.2 曾覆盖它，V1.3 不再提供该文件，解压不会删除旧文件）。还原正确的标志是文件里 `#LOC_CRP_Lead_DisplayName = 鉛者`；
4. 确认游戏语言为简体中文，启动自检（日志出现 `Resource Lead added to database`、`Resource Hydrazine added to database`，无 `PartResourceDefinition.GetShortName` 异常；游戏内 Supplies 显示「补给」）。

v1.1.0 及更早版本未覆盖 CRP 词典，直接覆盖安装即可。

v1.3 只改词典与 MM 补丁，未改 DLL 逻辑，**存档兼容**。

---

## 各版本文件校验

| 版本 | 发布包 | SHA-256 |
|---|---|---|
| v1.3 | `MKS-CN-v1.3.zip` | 见 `release/MKS-CN-v1.3.zip.sha256` |
| v1.2 | `MKS-CN-v1.2.zip` | 已撤回，不保留 |

---

## 说明

- 本目录只保留**发布说明**，不含发布包（发布包在 `release/`）
- 逐文件代码改动见 [`../改动清单.md`](../改动清单.md)
- 已修复问题的根因与验证见 [`../已知问题记录.md`](../已知问题记录.md)
- 上游基线版本见 [`../上游版本.md`](../上游版本.md)
