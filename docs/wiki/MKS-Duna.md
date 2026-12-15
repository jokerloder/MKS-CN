# MKS — Duna 系列（中型）

> 本页由 cfg 自动生成，数值取自游戏内配置。

Duna 系列是中型模块，用 Ranger 模块增强。

**共 7 个部件**

---

## 01. MKS-'杜纳'农业模块

![MKS-'杜纳'农业模块](thumbs/Duna_Agriculture.png)

| 项 | 值 |
|---|---|
| 成本 | 5000 |
| 质量 | 0.663t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), 机械(100), 可回收废料(100), 有机物(100) |

**描述**：这个模块为您的殖民地带来了更先进的农业技术。虽然它自身的空间有限，但它可以利用其他更具拓展性的模块，通过各种农业途径来帮助您补充物资。

### 功能
农业模块，含5种转换配方：Agroponics（覆盖物Mulch+肥料→物资Supplies）、CultivateByS/D（基质/污垢+水+肥料→物资）、AgricultureByS/D（基质/污垢→有机物Organics）；存电1000、机械100、回收物100、有机物100；可展开、可控制，带MKS效率件（EfficiencyMultiplier≈1.163，ScienceBoost）。

### 使用场景
早期前哨的补给生产核心，用回收废料或本地基质/污垢造食物，与精炼、回收模块配套。

### 注意事项
主配方依赖生物学家(BotanySkill)/农业专家(AgronomySkill)在场才满效率，且持续消耗肥料、水与机械；可展开需先部署。

**包含模块**：`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`、`ModuleScienceContainer`、`ModuleAnimateGeneric`、`USIAnimation`、`ModuleWeightDistributor`

**可选配方**（5 种）：空气种植、耕种(基质)、耕种(污垢)、有机农业(基质)、有机农业(污垢)

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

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

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

---

## 02. MKS-'杜纳'坎巴拉太空家园

![MKS-'杜纳'坎巴拉太空家园](thumbs/Duna_Kerbitat.png)

| 项 | 值 |
|---|---|
| 成本 | 5000 |
| 质量 | 4.45t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：坎巴拉太空家园为您带来家一般的舒适体验，而且我们保证，与竞争对手相比，其爆炸性减压的可能性至少降低了30%。它可以设置为生命维持资源回收器（独立式或行星水过滤系统），或者作为您的坎巴拉人的共享生活空间。

### 功能
居住模块，可切换再循环器(Recycler)、水净化器(Purifier)、居住环境(Habitat：BaseHabMultiplier 1.4、CrewCapacity 4)；存电1000；可展开、可控制。

### 使用场景
早期基地住人核心，提供居住乘数加成与生命维持回收，配合农业模块维持长期驻留。

### 注意事项
居住/回收选项挂在 USILS 下，需装 USI Life Support 才出现；居住加成是乘数而非月数，长期驻留仍需叠加生活空间。

**包含模块**：`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`、`ModuleScienceContainer`、`ModuleAnimateGeneric`、`USIAnimation`、`ModuleWeightDistributor`

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

---

## 03. MKS-'杜纳'殖民模块

![MKS-'杜纳'殖民模块](thumbs/Duna_Kolonist.png)

| 项 | 值 |
|---|---|
| 成本 | 3500 |
| 质量 | 2t |
| 乘员容量 | 1 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：这个先进的殖民模块专为长期定居设计，提供了充足的空间和生活设施以供长期居住。可支持一名坎巴拉人生活。

### 功能
单人殖民模块，CrewCapacity 1；含LivingModule生命维持扩展选项（耗电+殖民地用品ColonySupplies）；存电1000；可展开、可控制。

### 使用场景
早期最小居住单元，容纳1名坎巴拉人维持基本生活。

### 注意事项
只有生活维持扩展、无生育/殖民增长模块；依赖 USI Life Support 与殖民地用品补给。

**包含模块**：`ModuleCommand`、`USI_InertialDampener`、`ModulePowerCoupler`、`MKSModule`、`ModuleScienceContainer`、`ModuleAnimateGeneric`、`USIAnimation`、`ModuleWeightDistributor`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

---

## 04. MKS-'杜纳'物资补给中心

![MKS-'杜纳'物资补给中心](thumbs/Duna_LogCenter.png)

| 项 | 值 |
|---|---|
| 成本 | 5000 |
| 质量 | 2.2t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), TransportCredits(100000) |

**描述**：物资补给中心使飞船（以及直接连接在其上的物资仓库）能够参与行星物资调配，从行星库存中取用或储存物资。

### 功能
物资补给中心，含物流传送转换器(TransportCredits：材料+燃料→物流点)；带行星/轨道物流、资源分配器、探测控制点；存物流点100000；可展开、可控制。

### 使用场景
基地物流枢纽，把本地材料转成物流点数，参与行星/轨道物资调配（取用或存储）。

### 注意事项
物流转换无指定专业技能加成；物流点需与殖民地库存联动，且要持续供给材料与电。

**包含模块**：`ModuleCommand`、`ModuleProbeControlPoint`、`ModulePowerCoupler`、`ModuleResourceDistributor`、`ModulePlanetaryLogistics`、`USI_InertialDampener`、`ModuleOrbitalLogistics`、`MKSModule`、`USI_Converter`、`ModuleScienceContainer`、`ModuleAnimateGeneric`、`USIAnimation`
（另有 1 个）

**可选配方**（1 种）：物流传送

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

---

## 05. MKS-'杜纳'医疗舱

![MKS-'杜纳'医疗舱](thumbs/Duna_MedBay.png)

| 项 | 值 |
|---|---|
| 成本 | 3500 |
| 质量 | 2.5t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：当您的坎巴拉人遭遇不幸，或是思乡情切时，只需将他们送入医疗舱，您船上的科学家就能帮助他们重拾快乐与健康。此功能仅对舱内的坎巴拉人有效，且会消耗殖民地物资。该医疗舱可容纳2名坎巴拉人接受治疗。

### 功能
医疗舱，含MedBay选项（耗电+殖民地用品，治疗/恢复舱内乘员）；CrewCapacity 2、BonusEffect=RepBoost；存电1000；可展开、可控制。

### 使用场景
早期基地医疗保障，配合居住/农业维持乘员健康与快乐，兼提供声望研究加成。

### 注意事项
仅对舱内乘员生效，需持续消耗殖民地用品；依赖 USI Life Support。

**包含模块**：`ModuleCommand`、`USI_InertialDampener`、`ModulePowerCoupler`、`MKSModule`、`ModuleScienceContainer`、`ModuleAnimateGeneric`、`USIAnimation`、`ModuleWeightDistributor`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

---

## 06. MKS-'杜纳'能源调配模块

![MKS-'杜纳'能源调配模块](thumbs/Duna_PDU.png)

| 项 | 值 |
|---|---|
| 成本 | 10000 |
| 质量 | 4.325t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(15000), 富铀(10), 核废料(10) |

**描述**：该模块配备有远程电力分配系统，包括大容量蓄电池组和小型核电站。但不包含散热器。

### 功能
能源调配模块，内置核反应堆转换器(富集铀EnrichedUranium→贫化燃料DepletedFuel+氙气XenonGas+电)、15000电储、电力分配器；含ModuleCoreHeat产热；可展开、可控制。

### 使用场景
早期前哨电源中心，为基地供电并副产氙气。

### 注意事项
cfg不含散热器，堆芯产热需外接散热否则过热停机；需补给富集铀并处理贫化燃料。

**包含模块**：`ModuleCommand`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`USI_InertialDampener`、`ModulePowerCoupler`、`ModulePowerDistributor`、`MKSModule`、`USI_Converter`、`ModuleScienceContainer`、`ModuleAnimateGeneric`、`USIAnimation`、`ModuleWeightDistributor`

**可选配方**（1 种）：核反应堆

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModulePowerDistributor`）：

- 读数：PDU 范围

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

---

## 07. MKS-'杜纳'先遣模块

![MKS-'杜纳'先遣模块](thumbs/Duna_Pioneer.png)

| 项 | 值 |
|---|---|
| 成本 | 5000 |
| 质量 | 0.8t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), 机械(400), 可回收废料(400) |

**描述**：作为长期殖民地的首批组建模块之一，先遣模块具备本地物资补给能力、基础训练设施、生命维持资源回收设施、KerbNet 接入功能，以及用于外星建造的勘测站功能。

### 功能
先遣模块，含Recycler再循环、KerbNet接入、经验管理、Konstruction工头/助手、资源勘测、殖民奖励；存机械400、回收物400、电1000；可展开、可控制。

### 使用场景
首批着陆的开拓核心，集补给回收、建造与勘测于一体，适合做基地起点。

### 注意事项
不含行星/轨道物流（物流另配LogCenter）；回收选项依赖 USI Life Support；自身不发电需外部供电。

**包含模块**：`ModuleCommand`、`ModuleProbeControlPoint`、`ModulePowerCoupler`、`ModuleKerbNetAccess`、`ModuleExperienceManagement`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`ModuleResourceDistributor`、`ModuleColonyRewards`、`ModuleResourceSurveyor`、`USI_InertialDampener`、`MKSModule`
（另有 4 个）

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModuleKonstructionForeman`）：

- 按钮：**启用建造系统**

**右键菜单**（`ModuleColonyRewards`）：

- 按钮：**查看殖民地奖励**

**右键菜单**（`ModuleResourceSurveyor`）：

- 按钮：**扫描资源矿脉**

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

---

