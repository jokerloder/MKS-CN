# 附录 · 第三方模组兼容性

> 基于 MKS v112.0.1 的 `Patches/` 目录与官方 `Mod Support` 页整理。
> MKS 的生态很大一部分建立在「其他模组主动适配它」之上——本文分成两个视角：**玩家视角**（装什么能一起用）和**开发者视角**（怎么让自己的部件接入 MKS）。

---

## 一、玩家视角：装什么能一起用

### 1.1 必需（Bundled - Must-Haves）

| 模组 | 作用 | 缺了会怎样 |
|---|---|---|
| **Community Resource Pack (CRP)** | MKS 使用的全部资源定义 | 一切转换器报错，资源不存在 |
| **Firespitter** | 集装箱内容切换（`FSfuelSwitch`） | Kontainers 无法切换装载的资源 |
| **Module Manager** | 补丁引擎 | 所有 cfg 补丁失效，部件缺失 |

> 这三个通常随 MKS 一起打包，但如果你手动装，要确认它们都在。

### 1.2 强烈推荐（Recommended）

| 模组 | 作用 | MKS 对它的支持 |
|---|---|---|
| **USI 全家桶** | USI-LS / Karibou / Malemute / Karbonite / Karbonite+ / Asteroid Recycling Technologies | 全部显式支持，同一套设计哲学 |
| **Connected Living Space (CLS)** | 舱段连通性规则 | MKS 提供全部部件的 CLS 配置 |
| **Ground Construction (GC)** | 地面建造 | MKS 已用 GC 替代 Extraplanetary Launchpads，部分部件直接支持 GC |
| **Community Tech Tree (CTT)** | 扩展科技树 | 全部 USI 部件有 CTT 节点配置 |
| **KAS + KIS + OSE Workshop** | EVA 装配/库存/作坊 | 全部 MKS 部件鼓励配合 KAS 使用 |

**USI 全家桶里对 MKS 最重要的三个**：

| 模组 | 提供什么 |
|---|---|
| **USI-LS** | 生命维持（MKS 的部件按 USI-LS 设计） |
| **Karibou / Malemute** | 资源配送物流（漫游车） |
| **Karbonite / Karbonite+** | 额外的钻头/资源链，有 Kontainer 适配 |

### 1.3 兼容（Compatible）

| 模组 | 兼容方式 |
|---|---|
| **ScanSAT** | 资源扫描地图；可用 MKS 部件配合扫描 |
| **Near Future Electrical (NFE)** | 大型电池、核反应堆、电容，补足 MKS 的电力短板 |
| **SXT Continued** | 自带补丁，把部分 SXT 部件转成**可居住模块** |
| **RasterPropMonitor (RPM)** | IVA 数据；注意 Karibou 漫游车可能卡顿 |
| **Extraplanetary Launchpads (EPL)** | 旧版建造方案；MKS 现在主推 GC，但仍有兼容 |
| **Infernal Robotics** | 机器人部件，可与 Konstruction 的伺服互补 |
| **Snacks!** | 兼容；可用矿石转换出 Snacks |
| **TAC Life Support** | 有 MM 补丁把转换器改成 TAC 循环；但容器要自己改配置 |

### 1.4 不兼容

| 模组 | 原因 |
|---|---|
| **Kerbalism** | 与 USI-LS 的生命维持机制根本冲突（两套系统都接管补给/辐射/故障） |

### 1.5 有专门补丁的模组（`Patches/` 目录）

MKS 自带以下补丁，装了对应模组就会自动生效：

| 补丁文件 | 对应模组 | 作用 |
|---|---|---|
| `AddConsumers.cfg` | （无需模组） | **给所有带 `USI_Harvester` 的部件自动加物流消耗器** |
| `StockTweaks.cfg` | （原版） | 调整原版部件的 MKS 兼容性 |
| `MKS.restockwhitelist` | ReStock | 贴图替换白名单 |
| `MKS_CTT.cfg` | Community Tech Tree | 科技树节点 |
| `MKS_CLS.cfg` | Connected Living Space | 舱段连通 |
| `MKS_GC.cfg` | Ground Construction | 建造集成 |
| `MKS_DRE.cfg` | Deadly Reentry | 再入热防护（含 Karbonite 钻头适配） |
| `MKS_RT2.cfg` | RemoteTech 2 | 通信 |
| `RR.cfg` | RealFuels / Realism Overhaul | 真实燃料 |
| `ScrapParts.cfg` | ScrapParts | 拆解 |
| `CryoTanks.cfg` | CryoTanks | 低温燃料 |
| `KIS.cfg` | KIS | 库存 |
| `TAC-LS.cfg` | TAC Life Support | 生命维持替换 |
| `USI-LS.cfg` | USI-LS | 生命维持集成 |
| `MKS_FilterExt_Octo3.cfg` | Filter Extension | 资源过滤 |
| `PatchManager/EL_*.cfg` | Extraplanetary Launchpads | 旧版建造 |

---

## 二、开发者视角：第三方部件怎么接入 MKS

MKS 通过一套**公共 PartModule 接口**让第三方部件接入。只要你的部件用了下面这些模块，MKS 就会自动识别。

### 2.1 采集器（Harvester）

```csharp
[KSPModule("#LOC_...")]
public class USI_Harvester : ModuleResourceHarvester, IConverterWithAddons<USI_Harvester>, ISwappableConverter
```

**关键点**：
- 继承 `ModuleResourceHarvester`（KSP 原版），但用 `USI_Harvester` 包装
- 只有一个 `_swapOption`（单工位）
- **第三方可以写自己的多工位实现**（多个 `USI_Harvester` 模块）

**自动兼容规则**（`AddConsumers.cfg`）：

```
@PART[*]:HAS[@MODULE[USI_Harvester],!MODULE[ModuleLogisticsConsumer]]
{
    MODULE { name = ModuleLogisticsConsumer }
}
```

任何带 `USI_Harvester` 的部件**自动获得物流消耗器**。

### 2.2 转换器（Converter）

```csharp
[KSPModule("#LOC_...")]
public class USI_Converter : ModuleResourceConverter, IConverterWithAddons<USI_Converter>, ISwappableConverter
```

**多工位**：一个部件可以放多个 `USI_Converter` 模块（如 Tundra 精炼厂 3 个、Atlas 6 个）。

### 2.3 配方切换（Swap）

| 模块 | 作用 |
|---|---|
| `USI_SwapController` | 管理部件的配方切换 |
| `USI_SwappableBay` | 多工位部件的「舱位」管理 |
| `USI_ConverterSwapOption` | 每个可选配方的定义 |
| `USI_HarvesterSwapOption` | 采集器可选资源定义 |

**最小实现**：即使只有一个配方，也要配 `USI_SwapController` + `USI_SwappableBay`（官方问答明确说明）。

### 2.4 附加效果（ConverterAddon）

`AbstractConverterAddon<T>` 是**非 PartModule** 的副作用挂件：

- 不写在 cfg 里
- 由代码动态挂载
- 用于「降低补给消耗」「提高效率」等

### 2.5 物流

| 模块 | 作用 |
|---|---|
| `USI_ModuleResourceWarehouse` | 仓库（本地/行星两种模式） |
| `ModuleLogisticsConsumer` | 主动取货 |
| `ModuleResourceDistributor` | 主动送货（默认 2000m） |
| `ModulePowerDistributor` | 电力分配（默认 2000m） |
| `ModulePowerCoupler` | 电力接收 |

### 2.6 生命维持

| 模块 | 作用 |
|---|---|
| `USILS_LifeSupportRecyclerConverterAddon` | 回收器（降低补给消耗） |
| `USILS_HabitationConverterAddon` | 居住（提供可居月数/倍率） |
| `USILS_LifeSupportExtenderSwapOption` | 生命维持延长 |

### 2.7 其他

| 模块 | 作用 |
|---|---|
| `USIAnimation` | 可展开部件的动画 |
| `ModuleKonFabricator` | 建造机 |
| `ModuleKonstructor` | 船厂 |
| `ModuleWeldablePort` | 焊接端口 |
| `ModuleMagneticNode` | 磁力节点 |

---

## 三、已知兼容模组清单（按类型）

### 3.1 部件/组件类（直接提供 MKS 可用部件）

| 模组 | 类型 | 适配方式 |
|---|---|---|
| **Karbonite / Karbonite+** | 资源/钻头 | 官方适配，有 Kontainer 选项 |
| **Malemute** | 漫游车 | 官方适配，提供资源配送 |
| **Karibou** | 漫游车 | 官方部件（USI 自家） |
| **Asteroid Recycling Technologies** | 小行星基地 | 官方适配 |
| **SXT Continued** | 部件包 | 自带补丁转居住模块 |
| **Near Future Electrical** | 电力部件 | 兼容（大电池/反应堆/电容） |
| **Extraplanetary Launchpads** | 建造部件 | 旧版兼容 |
| **Infernal Robotics** | 机器人部件 | 兼容（与 Konstruction 伺服互补） |
| **Ground Construction** | 建造部件 | MKS 主推的建造方案 |
| **KAS / KIS / OSE Workshop** | EVA/库存/作坊 | 官方推荐 |

### 3.2 功能类（改变玩法但不提供部件）

| 模组 | 作用 |
|---|---|
| **USI-LS** | 生命维持（MKS 设计基准） |
| **ScanSAT** | 资源扫描 |
| **Connected Living Space** | 舱段连通 |
| **Community Tech Tree** | 科技树 |
| **TAC Life Support** | 替代生命维持（有 MM 补丁） |
| **Snacks!** | 简化食物系统 |
| **RemoteTech 2** | 通信 |
| **Deadly Reentry** | 再入热 |
| **CryoTanks** | 低温燃料 |
| **RealFuels / RO** | 真实燃料 |
| **ScrapParts** | 拆解 |
| **Filter Extension** | 资源过滤 |

### 3.3 不兼容

| 模组 | 原因 |
|---|---|
| **Kerbalism** | 生命维持机制冲突 |

---

## 四、给模组作者的适配建议

如果你的模组想接入 MKS：

1. **采集器**：用 `USI_Harvester` 而不是 `ModuleResourceHarvester`（自动获得物流消耗器）
2. **转换器**：用 `USI_Converter` + `USI_ConverterSwapOption`
3. **配方切换**：配 `USI_SwapController` + `USI_SwappableBay`
4. **仓库**：加 `USI_ModuleResourceWarehouse`
5. **资源**：用 CRP 的资源名（不要自造）
6. **本地化**：所有 `guiName`/`ConverterName` 用 `#LOC_` 键

MKS 的 `AddConsumers.cfg` 会自动给带 `USI_Harvester` 的部件加物流消耗器，所以**你不需要自己写兼容补丁**。

---

## 五、安装建议

| 场景 | 建议 |
|---|---|
| **纯净 MKS 体验** | MKS + CRP + Firespitter + MM + USI-LS |
| **完整 USI 生态** | 上述 + Karibou + Malemute + Karbonite + ART |
| **建造向** | 上述 + Ground Construction + KAS/KIS |
| **真实向** | 上述 + TAC-LS + RemoteTech + Deadly Reentry + RealFuels |
| **避免** | Kerbalism（冲突） |