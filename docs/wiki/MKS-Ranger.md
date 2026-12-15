# MKS — Ranger 系列（轻型）

> 本页由 cfg 自动生成，数值取自游戏内配置。

Ranger 系列是轻型膨胀式模块，适合早期基地。

**共 18 个部件**

---

## 01. MKS-'游侠'农业模块

![MKS-'游侠'农业模块](thumbs/Ranger_AgModule.png)

| 项 | 值 |
|---|---|
| 成本 | 12725 |
| 质量 | 1.251t |
| 乘员容量 | 0 |
| 制造商 | USI-殖民部门 |
| 可存储 | 补给(250), 肥料(100), 护根(100), 机械(500), 可回收废料(500), Construction(1000) |

**描述**：一种可展开和收回的温室，可以配置为基于藻类的农场和生物过滤器，利用回收废料（呕！）或本地资源（如基质或土壤，加上水）维持运行。需要消耗化肥，并可用来辅助更大型的温室模块。为了达到最佳效率，请确保有经验丰富的科学家参与。

### 功能
可展开温室，含Agroponics、CultivateByS/D三种配方（造物资Supplies），并带温室效率增幅件(EfficiencyMultiplier 3.47)；存物资/肥料/覆盖物/机械/回收物/建材；可展开。

### 使用场景
Ranger小基地的食物生产单元，靠废料或基质+水维持，配合大型温室增效。

### 注意事项
持续消耗肥料(Fertilizer)，生物学家在场效率更佳；可展开，Ranger系列通常需EVA由工程师部署。

**包含模块**：`ModuleColorChanger`、`USIAnimation`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`、`ModuleCargoPart`

**可选配方**（4 种）：空气种植、耕种(基质)、耕种(污垢)、[温室]

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 02. MKS-'游侠'气闸

![MKS-'游侠'气闸](thumbs/Ranger_Airlock.png)

| 项 | 值 |
|---|---|
| 成本 | 450 |
| 质量 | 0.15t |
| 乘员容量 | 1 |
| 制造商 | USI-殖民部门 |

**描述**：一个小型气闸，适用于 MKS 游侠(Ranger)或'Duna'系列模块

### 功能
小型气闸通道，无转换器、无控制核心、无资源存储，仅作连接与出入。

### 使用场景
连接Ranger/Duna模块、提供EVA出入口的过渡件。

### 注意事项
本身不提供指挥控制或电力，需与带ModuleCommand的模块相连。

**包含模块**：`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 03. MKS-'游侠'锚定枢纽

![MKS-'游侠'锚定枢纽](thumbs/Ranger_AnchorHub.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 0.35t |
| 乘员容量 | 0 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量 |

**描述**：一个小型的充气式枢纽，用于连接管道——此版本配备了着陆支架，并内置一个小型探测器核心，非常适合作为基地的起始点。

### 功能
充气式锚定枢纽，内置ModuleCommand（小型探测核心）并配着陆支架，用于连接管道。

### 使用场景
基地起始锚点，先落地再向外扩展管道与模块。

### 注意事项
自带探测核心但需电力与天线；作为起点后仍需补电源与生产模块。

**包含模块**：`ModuleCommand`、`ModuleColorChanger`、`ModuleWeightDistributor`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 04. MKS-'游侠'辅助控制模块

![MKS-'游侠'辅助控制模块](thumbs/Ranger_AuxCon.png)

| 项 | 值 |
|---|---|
| 成本 | 1500 |
| 质量 | 0.75t |
| 乘员容量 | 1 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(500) |

**描述**：当你没有空间容纳完整的指挥舱时，这个辅助控制模块提供了单人使用的基础飞行控制和仪表功能。

### 功能
辅助控制模块，提供单人基础飞行控制(ModuleCommand、CrewCapacity 1)与电力分配/耦合；存电500。

### 使用场景
没有完整指挥舱时的低成本控制点，给小型Ranger基地提供指令与配电。

### 注意事项
仅基础控制、功能有限；需外部供电。

**包含模块**：`ModuleScienceContainer`、`ModuleCommand`、`ModulePowerDistributor`、`ModulePowerCoupler`、`MKSModule`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`ModulePowerDistributor`）：

- 读数：PDU 范围

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 05. MKS-'游侠'球形枢纽

![MKS-'游侠'球形枢纽](thumbs/Ranger_BallHub.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 0.25t |
| 制造商 | USI-殖民部门 |

**描述**：一个小型充气式枢纽，用于连接管道。

### 功能
充气式球形枢纽，用于汇接多条管道，无转换器/无控制/无存储。

### 使用场景
多方向扩展基地时的连接节点。

### 注意事项
纯结构件，不供电不控制，需连到有电源/控制的模块。

**包含模块**：`USI_InertialDampener`、`ModuleColorChanger`、`ModuleCargoPart`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 06. MKS-'游侠'电池组

![MKS-'游侠'电池组](thumbs/Ranger_BatPak.png)

| 项 | 值 |
|---|---|
| 成本 | 1000 |
| 质量 | 0.3t |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | 电量(6000) |

**描述**：为您耗电量巨大的殖民地运营准备的外置电池组！

### 功能
外置电池组，储电6000，无转换器。

### 使用场景
给耗电较大的Ranger小基地做缓冲储能。

### 注意事项
只储电不发电，需配合PowerPack/PDU等电源充电。

**包含模块**：`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 07. MKS-'游侠'通信实验室

![MKS-'游侠'通信实验室](thumbs/Ranger_CommPak.png)

| 项 | 值 |
|---|---|
| 成本 | 1500 |
| 质量 | 0.75t |
| 乘员容量 | 1 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(500) |

**描述**：一个小型实验室，集成了通信功能，适合用于行星早期探索和持续研究。尽管其性能不如 MPL ，但鉴于其设计紧凑、质量较低，仍然不失为一个有吸引力的选择。

### 功能
通信实验室，含ModuleScienceLab+ScienceConverter（研究转换）+DataTransmitter；CrewCapacity 1、存电500；带展开动画。

### 使用场景
Ranger早期科研点，做实验与持续研究并回传数据，适合行星初期探索。

### 注意事项
性能不如大型MPL实验室，需科学家驻留提高研究速率；需电力与通信链路。

**包含模块**：`ModuleScienceContainer`、`ModuleAnimateGeneric`、`ModuleScienceLab`、`ModuleScienceConverter`、`ModuleDataTransmitter`、`MKSModule`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`ModuleCargoPart`

**可选配方**（1 种）：科研

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 08. MKS-'游侠'“碎岩小能手”便携式采矿机

![MKS-'游侠'“碎岩小能手”便携式采矿机](thumbs/Ranger_Crusher.png)

| 项 | 值 |
|---|---|
| 成本 | 1684 |
| 质量 | 0.08t |
| 制造商 | USI-生产部门 |
| 可存储 | 机械(30), 可回收废料(30) |

**描述**：一种轻便的多资源提取器，适用于农业用途。可设置为将石膏或原矿转化为化肥。为保证最佳效率，请安排经验丰富的工程师在场操作。

### 功能
便携粉碎机，含FertilizerByG/M两种配方（石膏Gypsum或矿产Minerals→肥料Fertilizer）；存机械30、回收物30；带粉碎效率增幅(0.83)。

### 使用场景
早期把石膏/矿产就地转成肥料，喂给温室。

### 注意事项
效率增幅系数仅0.83，工程师在场更佳；持续耗机械与电；只产肥料。

**包含模块**：`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`、`ModuleCargoPart`

**可选配方**（3 种）：肥料(石膏)、肥料(矿产Mineral)、[破碎机]

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 09. MKS-'游侠'居住模块

![MKS-'游侠'居住模块](thumbs/Ranger_HabModule.png)

| 项 | 值 |
|---|---|
| 成本 | 3110 |
| 质量 | 1.9t |
| 乘员容量 | 0 |
| 制造商 | USI-殖民部门 |
| 可存储 | 补给(200), 护根(200), 机械(200), 可回收废料(200), Construction(8000) |

**描述**：灵活便捷，扩展性强，带给你家一般的舒适。可配置为私人生活空间，或改装为共享生活空间。

### 功能
可展开居住模块，含HabCommon(BaseHabMultiplier 5.2、CrewCapacity 4)与HabQuarters(BaseKerbalMonths 83.6)两种居住选项；展开后CrewCapacity 4；存物资/覆盖物/机械/回收物/建材；可展开。

### 使用场景
Ranger基地主力住人单元，兼顾群居加成与私人舱位。

### 注意事项
居住选项依赖 USI Life Support；可展开需EVA；持续消耗机械与电。

**包含模块**：`USIAnimation`、`ModuleColorChanger`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`MKSModule`、`ModuleCargoPart`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 10. MKS-'游侠'热控系统

![MKS-'游侠'热控系统](thumbs/Ranger_HeatPump.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 0.15t |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | 电量 |

**描述**：该模块利用地热井来转移热量，将多余的热量储存在行星表面。在寒冷的环境或夜间，该模块可发挥出更佳的效果。

### 功能
热控系统，ModuleHeatPump利用地热井把余热存入地表，无转换器。

### 使用场景
给产热模块（反应堆/钻机）散热，寒冷环境或夜间效果更佳。

### 注意事项
需电力驱动，仅转移热量不产电；着陆接触地表时效果更好。

**包含模块**：`ModuleHeatPump`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 11. MKS-'游侠'充气式储存模块

![MKS-'游侠'充气式储存模块](thumbs/Ranger_ISM.png)

| 项 | 值 |
|---|---|
| 成本 | 10000 |
| 质量 | 0.75t |
| 制造商 | USI-殖民部门 |

**描述**：MKS ILM 的小型版本，适合存储少量材料。

### 功能
充气式储存模块，含资源仓库(USI_ModuleResourceWarehouse)+FSfuelSwitch（可选存储多种资源）与回收桶；可展开，无固定资源。

### 使用场景
Ranger基地弹性仓储，按需存放不同物资。

### 注意事项
需先展开；存储资源类型需在切换中选定；本身不生产。

**包含模块**：`USIAnimation`、`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleColorChanger`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 12. MKS-'游侠'小型居住模块

![MKS-'游侠'小型居住模块](thumbs/Ranger_MiniHab.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 1.45t |
| 乘员容量 | 0 |
| 制造商 | USI-殖民部门 |

**描述**：游侠(Ranger)系列居住模块的小型版本，适合短期居住或紧急使用。在满员情况下可提供10个月的可居时间。

### 功能
小型居住模块，含Habitat选项(BaseKerbalMonths 10)；展开后CrewCapacity 2；可展开。

### 使用场景
短期居住或紧急住宿，满员约10个月可居时间。

### 注意事项
可居月数仅10，长期驻留需更大居住模块；依赖 USI Life Support；可展开需EVA。

**包含模块**：`USIAnimation`、`ModuleColorChanger`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`MKSModule`、`ModuleCargoPart`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 13. MKS-'游侠'连接口

![MKS-'游侠'连接口](thumbs/Ranger_MountPoint.png)

| 项 | 值 |
|---|---|
| 成本 | 150 |
| 质量 | 0.15t |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：一个方便的连接口，适用于 MKS 游侠(Ranger)系列部件。可轻松定位舱外安装的小型模块（如科学设备等）。还附带额外的电池电量补给。

### 功能
舱外安装连接口，附带1000电储，用于外挂小型模块（科学设备等）。

### 使用场景
在Ranger环上挂载小型仪器或设备的安装点。

### 注意事项
只提供电储与安装位，不提供控制/生产。

**包含模块**：`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 14. MKS-'游侠'侦-200电池组

![MKS-'游侠'侦-200电池组](thumbs/Ranger_PowerPack.png)

| 项 | 值 |
|---|---|
| 成本 | 83500 |
| 质量 | 0.75t |
| 制造商 | USI-殖民部门 |
| 可存储 | Plutonium-238(20), 电量(1000) |

**描述**：这个独立的电力模块采用实验性技术，可以为你的殖民地提供数年的稳定电力供应，但其电力输出会随时间逐渐减少。不可添加燃料。如果有工程师在场，还可搭配延长线以为附近的其他模块供电。

### 功能
独立核电模块，USI_Converter以钚-238(Plutonium-238)→电，储电1000；带电力分配/耦合器。

### 使用场景
给偏远Ranger小基地提供数年稳定电力。

### 注意事项
输出随时间衰减且不可加燃料；有工程师在场可拉延长线给邻近模块供电；钚-238仅20单位。

**包含模块**：`ModulePowerDistributor`、`ModulePowerCoupler`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`MKSModule`、`USI_Converter`、`ModuleCargoPart`

**可选配方**（1 种）：发电机

**右键菜单**（`ModulePowerDistributor`）：

- 读数：PDU 范围

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 15. MKS-'游侠'表层筛分器

![MKS-'游侠'表层筛分器](thumbs/Ranger_Sifter.png)

| 项 | 值 |
|---|---|
| 成本 | 2200 |
| 质量 | 0.09t |
| 制造商 | USI-生产部门 |
| 可存储 | 机械(50), 可回收废料(50) |

**描述**：铲一把土，晃动把手，筛出有用的东西。由于重量较轻，在初步探索时非常有用。但仅限于筛选含量超过1%的星球资源。

### 功能
表层筛分器，含Sifter(污垢Dirt→石头Rock+回收物)与LodeHarvester(ResourceLode→…)两种批量配方；存机械50、回收物50；带动画组。

### 使用场景
早期轻量勘探时就地筛土取有用成分。

### 注意事项
只能筛选含量>1%的星球资源；批量转换耗电与机械；地质学家(GeologySkill)在场更佳。

**包含模块**：`ModuleAnimationGroup`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`、`ModuleCargoPart`

**可选配方**（2 种）：筛分器、矿石采集器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 16. MKS-'游侠'“炼钢小能手”便携式冶炼炉

![MKS-'游侠'“炼钢小能手”便携式冶炼炉](thumbs/Ranger_Smelter.png)

| 项 | 值 |
|---|---|
| 成本 | 1684 |
| 质量 | 0.08t |
| 制造商 | USI-生产部门 |
| 可存储 | 机械(30), 可回收废料(30) |

**描述**：一款为工业用途设计的轻便型多功能冶炼炉。能够将矿产、金属矿石和基质转化为有用的产品。为保证最佳效率，请安排经验丰富的工程师在场操作。

### 功能
便携冶炼炉，含Chemicals(矿产Minerals)、Metals(金属矿MetallicOre)、Polymers(基质Substrate)三种配方；存机械30、回收物30；带冶炼效率增幅(0.83)。

### 使用场景
早期把矿产/金属矿/基质就地炼成化学品/金属/聚合物。

### 注意事项
效率增幅仅0.83，工程师在场更佳；持续耗机械与电；只做初级精炼。

**包含模块**：`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`、`ModuleCargoPart`

**可选配方**（4 种）：化学制品、金属、聚合物、[熔炼炉]

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 17. MKS-'游侠'垂直转接器（2.5m）

![MKS-'游侠'垂直转接器（2.5m）](thumbs/Ranger_VBracket.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.25t |
| 制造商 | 暗影太空工业（USI） |

**描述**：将较小的环连接到MKS游侠(Ranger)球形枢纽或锚定枢纽的顶部。这样，您就可以在苔原(Tundra)大型桁架上构建一个与之垂直的 MKS 基地，同时仍然能够与2.5m部件连接，并且不会浪费锚定/球形枢纽上的后部连接节点。

### 功能
垂直转接器，含分离器(ModuleDecouple)与交叉供油开关，无转换/无存储。

### 使用场景
把较小环接到球形/锚定枢纽顶部，构建垂直方向基地并连2.5m件。

### 注意事项
结构+分离件，分离后不可逆；不供电不控制。

**包含模块**：`ModuleDecouple`、`ModuleToggleCrossfeed`、`ModuleCargoPart`

---

## 18. MKS-'游侠'充气式车间

![MKS-'游侠'充气式车间](thumbs/Ranger_Workshop.png)

| 项 | 值 |
|---|---|
| 成本 | 90870 |
| 质量 | 1.832t |
| 乘员容量 | 0 |
| 制造商 | USI-生产部门 |
| 可存储 | 材料套装(200), 专业零件(200), 机械(2500), 可回收废料(2500), Construction(2000) |

**描述**：一个充气式车间，适用于小规模加工生产。当与更大的 MKS 加工模块组合使用时，可进一步提高效率。

### 功能
充气式车间，含MaterialKits(金属等→材料套装)与Machinery(材料套装→机械)两配方，带车间效率增幅(15)、自动维修、Konstruction工头/助手、回收桶；存材料套装/专业零件/机械/回收物/建材；可展开。

### 使用场景
Ranger小规模制造与维修点，造材料套装/机械并修理损坏部件。

### 注意事项
与更大MKS加工模块组合可提高效率；持续耗机械与电；可展开需EVA。

**包含模块**：`USIAnimation`、`USI_ModuleRecycleBin`、`ModuleColorChanger`、`ModuleAutoRepairer`、`ModuleCargoPart`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`ModuleWeightDistributableCargo`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`
（另有 1 个）

**可选配方**（3 种）：材料套装、机械、[车间]

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModuleKonstructionForeman`）：

- 按钮：**启用建造系统**

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

