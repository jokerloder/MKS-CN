# MKS — 通用部件

> 本页由 cfg 自动生成，数值取自游戏内配置。

MKS 全部部件（含 Duna/Tundra/Atlas/Ranger 各系列）。

**共 92 个部件**

---

## 01. 爆破装置

![爆破装置](thumbs/USI_DeomlitionBlock.png)

| 项 | 值 |
|---|---|
| 成本 | 100 |
| 质量 | 0.001t |
| 制造商 | 暗影太空工业（USI） |

**描述**：这种爆破装药可用来拆解并回收单个部件、清除已连接的部件，或者直接摧毁整艘飞行器。切勿食用。

### 功能
爆破装置（成本100、质量0.001 t、货舱体积10）挂载两个 USI_ModuleDemolition 模块：一个把被拆部件的质量换算为 Recyclables（Efficiency=0.8），另一个换算为 MaterialKits（Efficiency=0.5）。每个模块都提供 EVA 菜单的 part／attached parts／vessel 三种拆解范围；USI_ModuleDemolition.cs 按「部件质量÷资源密度×Efficiency」发放产物，并只存入2000 m内装有 USI_ModuleRecycleBin 且能容纳该资源的回收仓。

### 使用场景
适合基地扩建后拆除旧舱段、清理冗余部件，把废件现场回收成 Recyclables 或 MaterialKits；先布置好能接收对应资源的回收仓再拆。

### 注意事项
事件均 externalToEVAOnly、作用距离5 m，触发即爆炸并摧毁目标部件，属不可逆操作，先存档；产出没有被回收仓接收的部分会损失（余量大于1时会提示），模块本身不耗电、不耗燃料，也没有技能检查。

**包含模块**：`USI_ModuleDemolition`、`USI_ModuleDemolition`、`ModuleCargoPart`

**右键菜单**（`USI_ModuleDemolition`）：

- 按钮：**报废部件**
- 按钮：**报废舱段**
- 按钮：**报废飞行器**

---

## 02. MKS-'杜纳'农业模块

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

## 03. MKS-'杜纳'坎巴拉太空家园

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

## 04. MKS-'杜纳'殖民模块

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

## 05. MKS-'杜纳'物资补给中心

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

## 06. MKS-'杜纳'医疗舱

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

## 07. MKS-'杜纳'能源调配模块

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

## 08. MKS-'杜纳'先遣模块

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

## 09. “向日葵”便携式照明套件

![“向日葵”便携式照明套件](thumbs/MKS_LightGlobe.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 0.01t |
| 乘员容量 | 0 |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | 电量(100) |

**描述**：一款可完全展开的、便携式的照明套件。内置有太阳能板。当太阳能板电力不足时，也可以使用电力耦合装置供电。

### 功能
“向日葵”便携式照明套件（成本500、质量0.01 t、CrewCapacity=0）由 USIAnimation 的 Deploy 动画展开，内置 chargeRate=1.5/s 的 ModuleDeployableSolarPanel、耗电的 ModuleLight（resourceAmount=0.01）、100 EC 储能、持续耗电0.02777778/s 的 ModuleCommand（minimumCrew=0）、ModulePowerCoupler 与 ModuleLogisticsConsumer，兼作可部署灯具、太阳能电源和无人指挥节点。

### 使用场景
早期行星前哨、临时营地和基地外侧的便携照明兼应急电源，白天靠自带非追踪太阳能板回充100 EC电池，夜间或阴影区给作业面补光。

### 注意事项
照明和无人 ModuleCommand 都耗电，长时间无光时留意余量。cfg 的 PowerCouplingRange=250 在所给 ModulePowerCoupler 源码中未被使用，实际取电由 ModuleLogisticsConsumer 在已着陆时寻找带 ModulePowerDistributor 的PDU并按 ActiveDistributionRange 判定，不是写了250就能隔250 m随便取电。

**包含模块**：`ModuleDeployableSolarPanel`、`USIAnimation`、`ModuleLight`、`ModulePowerCoupler`、`ModuleLogisticsConsumer`、`ModuleCommand`、`ModuleCargoPart`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

---

## 10. MEU-100 脉冲式钻机

![MEU-100 脉冲式钻机](thumbs/MKS_Drill_01.png)

| 项 | 值 |
|---|---|
| 成本 | 1112 |
| 质量 | 0.2t |
| 制造商 | USI-生产部门 |

**描述**：MEU-100 脉冲式钻机可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。

### 功能
MEU-100 脉冲式钻机（成本1112、质量0.2 t）是地表 USI_Harvester，工作时耗 ElectricCharge 12.2/s、ImpactRange=7，带 ModuleCoreHeat（CoreTempGoal=500、CoreShutdownTemp=1000、MaxCoolant=50）并产热。它由 USI_SwappableBay 选择一个 USI_HarvesterSwapOption：Dirt 的 Efficiency=6.1，其余基础配方均为1.22，可选 Dirt、Gypsum、Minerals、Substrate、MetallicOre、Water、Hydrates、Uraninite、RareMetals、ExoticMinerals、Silicates、Rock、Ore；每个选项只把采集器设为一种 ResourceName。cfg 另有 NEEDS[Karbonite] 的 Karbonite、Karborundum 选项（同为1.22），当前 MM 缓存未包含。

### 使用场景
早中期行星表面基地的紧凑采矿机，成本低、质量小，适合先采 Dirt 或 Ore 等一种当地资源给后续产线，用小型着陆器运上地表或装在基地边缘。

### 注意事项
非A型选项全部 UseSpecialistBonus=true、ExperienceEffect=DrillSkill（另有 SpecialistEfficiencyFactor=0.2、SpecialistBonusBase=0.05），可吃对应专家加成；它产热且 AutoShutdown=true，cfg 的 ThermalEfficiency 在500处峰值1、偏离即下降，要配散热器和供电。飞行中切换配方默认需具 RepairSkill 的乘员 EVA 操作，并消耗 SpecializedParts 1、MaterialKits 5、ElectricCharge 5（USI_ConverterOptions 默认成本倍率1）。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 11. MEU-100A 脉冲式钻机

![MEU-100A 脉冲式钻机](thumbs/MKS_Drill_01A.png)

| 项 | 值 |
|---|---|
| 成本 | 1223 |
| 质量 | 0.278t |
| 制造商 | USI-生产部门 |

**描述**：这是MEU-100 脉冲式钻机的自动化型号，可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。

### 功能
MEU-100A 是 MEU-100 的自动化型号（成本1223、质量0.278 t），USI_Harvester 耗 ElectricCharge 8/s、ImpactRange=7、产热且 AutoShutdown=true，核心热参数 CoreTempGoal=500、CoreShutdownTemp=1000、MaxCoolant=50。USI_HarvesterSwapOption 的 Efficiency 为 Dirt=4、其余基础选项=0.8，13种基础 ResourceName 与01相同；cfg 另有 NEEDS[Karbonite] 的 Karbonite、Karborundum（0.8，当前 MM 缓存未启用）。

### 使用场景
无人值守前哨或想把钻探专家留给别处的早期自动化采矿区，以较低的效率参数换取不依赖专家加成。

### 注意事项
cfg 明确关闭专家加成（USI_Harvester UseSpecialistBonus=false，所有选项也未启用），但仍耗电并产热，不能当成免散热版本。切换配方同样默认需 RepairSkill 乘员 EVA，消耗 SpecializedParts 1、MaterialKits 5、ElectricCharge 5；编辑器内切换不扣资源。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 12. MEU-500 脉冲式钻机

![MEU-500 脉冲式钻机](thumbs/MKS_Drill_02.png)

| 项 | 值 |
|---|---|
| 成本 | 7997 |
| 质量 | 0.984t |
| 制造商 | USI-生产部门 |

**描述**：MEU-500 脉冲式钻机可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。每个钻头的产热量、功率和产量都是独立的。

### 功能
MEU-500 脉冲式钻机（成本7997、质量0.984 t，模型有灰红、灰绿、灰黄、灰白和Stock涂装变体）是地表 USI_Harvester，耗 ElectricCharge 20/s、ImpactRange=5，产热且 AutoShutdown=true，核心热参数 CoreTempGoal=500、CoreShutdownTemp=1000、MaxCoolant=100。其 USI_HarvesterSwapOption 的 Efficiency 为 Dirt=10、其余基础配方=2，ResourceName 有 Dirt、Gypsum、Minerals、Substrate、MetallicOre、Water、Hydrates、Uraninite、RareMetals、ExoticMinerals、Silicates、Rock、Ore；cfg 另列 NEEDS[Karbonite] 的 Karbonite、Karborundum（2，当前 MM 缓存未启用）。

### 使用场景
中期地表工业基地的采矿主力，比01型单位时间产出更高；适合与加工机、较大储罐和稳定发电散热配套，持续供应某种地表矿物。

### 注意事项
非A型选项 UseSpecialistBonus=true、ExperienceEffect=DrillSkill，可获钻探专家加成；工作产热，ThermalEfficiency 在500处峰值1，AutoShutdown=true，应按 MaxCoolant=100 配散热（cfg 注释50≈一台小型散热器）。飞行中换配方默认需 RepairSkill 乘员 EVA，消耗 SpecializedParts 2、MaterialKits 10、ElectricCharge 10；编辑器内免费。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`ModulePartVariants`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 13. MEU-500A 脉冲式钻机

![MEU-500A 脉冲式钻机](thumbs/MKS_Drill_02A.png)

| 项 | 值 |
|---|---|
| 成本 | 8796 |
| 质量 | 0.983t |
| 制造商 | USI-生产部门 |

**描述**：这是MEU-500 脉冲式钻机的自动化型号，可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。每个钻头的产热量、功率和产量都是独立的。

### 功能
MEU-500A 自动化脉冲式钻机（成本8796、质量0.983 t）是耗 ElectricCharge 13.1/s、ImpactRange=5 的产热 USI_Harvester，AutoShutdown=true，CoreTempGoal=500、CoreShutdownTemp=1000、MaxCoolant=100。其选项 Efficiency 为 Dirt=6.55、其余基础 ResourceName=1.31，13种基础矿种与02相同；cfg 另有 NEEDS[Karbonite] 的 Karbonite、Karborundum（1.31，当前 MM 缓存未启用）。

### 使用场景
无人前哨的中型自动采矿或中期不想给钻机配专家的基地，适合接替01A上量，并接入加工机和储罐组成的供矿线。

### 注意事项
cfg 关闭专家加成（USI_Harvester UseSpecialistBonus=false，选项未启用），Efficiency 全面低于02，但耗电也降到13.1/s；仍会产热且 AutoShutdown=true，散热不能省。换配方默认要 RepairSkill 乘员 EVA，耗 SpecializedParts 2、MaterialKits 10、ElectricCharge 10；编辑器内不扣。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`ModulePartVariants`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 14. 工业条带采矿机

![工业条带采矿机](thumbs/MKS_Drill_03.png)

| 项 | 值 |
|---|---|
| 成本 | 6000 |
| 质量 | 8.332t |
| 制造商 | USI-生产部门 |

**描述**：这款工业条带采矿机可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。每个钻头的产热量、功率和产量都是独立的。

### 功能
工业条带采矿机（成本6000、质量8.332 t，模型放大2倍并有多色涂装变体）的 USI_Harvester 耗 ElectricCharge 60/s、ImpactRange=15，产热且 AutoShutdown=true，CoreTempGoal=500、CoreShutdownTemp=1000、MaxCoolant=200。其选项 Efficiency 为 Dirt=30、其余基础矿种=6，13种基础 ResourceName 同02（Dirt、Gypsum、Minerals、Substrate、MetallicOre、Water、Hydrates、Uraninite、RareMetals、ExoticMinerals、Silicates、Rock、Ore）；cfg 另列 NEEDS[Karbonite] 的 Karbonite、Karborundum（6，当前 MM 缓存未启用）。

### 使用场景
中后期大型行星基地的工业级持续供矿，适合给多台加工机和大储罐喂料；要按 EC60/s 与 MaxCoolant=200 的体量准备发电和散热阵列。

### 注意事项
非A型选项 UseSpecialistBonus=true、ExperienceEffect=DrillSkill，可吃钻探专家加成；它自质量大、产热强，AutoShutdown=true，散热不足会降效甚至停机。换配方默认需 RepairSkill 乘员 EVA，消耗 SpecializedParts 8、MaterialKits 40、ElectricCharge 40；编辑器内切换不扣。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`ModulePartVariants`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 15. 自动化工业条带采矿机

![自动化工业条带采矿机](thumbs/MKS_Drill_03A.png)

| 项 | 值 |
|---|---|
| 成本 | 43993 |
| 质量 | 6.55t |
| 制造商 | USI-生产部门 |

**描述**：这款自动化工业条带采矿机可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。每个钻头的产热量、功率和产量都是独立的。

### 功能
自动化工业条带采矿机（成本43993、质量6.55 t）的 USI_Harvester 耗 ElectricCharge 52.4/s、ImpactRange=15，产热且 AutoShutdown=true，CoreTempGoal=500、CoreShutdownTemp=1000、MaxCoolant=200。其选项 Efficiency 为 Dirt=26.2、其余基础矿种=5.24，13种基础 ResourceName 同03；cfg 另有 NEEDS[Karbonite] 的 Karbonite、Karborundum（5.24，当前 MM 缓存未启用）。

### 使用场景
大型前哨的自动化规模采矿，适合后期要稳定大批量供矿、又不想把钻探专家绑在钻机上的基地；配合三型加工设备和大型散热阵列使用。

### 注意事项
A型的 USI_Harvester UseSpecialistBonus=false，选项也不启用专家加成，定位是关闭这项依赖的自动化型号；与03比 Dirt26.2低于30、其余5.24低于6，耗电52.4/s略低，但仍产热并 AutoShutdown=true，散热不可省。换配方默认需 RepairSkill 乘员 EVA，耗 SpecializedParts 7、MaterialKits 35、ElectricCharge 35；编辑器内不扣。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`ModulePartVariants`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 16. MKS-坎巴拉轨道™柔性管道

![MKS-坎巴拉轨道™柔性管道](thumbs/MKS_FlexOTube.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.05t |
| 制造商 | 暗影太空工业（USI） |

**描述**：可扩展、可弯曲、可连接的管状通道，长度可达50m。需要KAS模组才能正常使用。

### 功能
MKS柔性管道（成本200、质量0.05 t）在原始 cfg 中是两端 size1／可堆叠并可表面连接的管段，fuelCrossFeed=True，带可开关发光的 ModuleColorChanger（_EmissiveColor），未包含柔性伸缩或 KAS 连接模块。中文本地化虽称它是可伸缩、弯曲、连接至50 m且需要KAS的通道，但当前安装的 MM 缓存中也没有 KASLinkSourceInteractive，仅见颜色控制等模块。

### 使用场景
可作为基地或空间站的固定短管连接／装饰；只有另装KAS并确认补丁实际生效后才按可伸缩通道使用，当前环境按硬质结构管规划。

### 注意事项
按原始 cfg 与最近 MM 缓存核对，它当前没有自动弯曲、抓钩对接或乘员通道逻辑，不能指望它跨接间隙；描述中的50 m和KAS依赖是本地化说明，实机柔性行为（未核实）。

**包含模块**：`ModuleColorChanger`

---

## 17. 充气式燃料罐

![充气式燃料罐](thumbs/MKS_InflationTank.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 0.25t |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | 液体燃料(315), 氧化剂(385) |

**描述**：一个充气式液燃液氧储罐！

### 功能
充气式燃料罐（成本500、质量0.25 t）是普通 FuelTank，RESOURCE 储量 LiquidFuel=315、Oxidizer=385，初始 amount 均为0，资源流动模式为 STACK_PRIORITY_FLOW。USIAnimatedFuelTank 每个 FixedUpdate 按「已装资源总量÷总容量」驱动 Inflate 充气动画，ModuleFuelJettison 提供燃料抛射／泄放。

### 使用场景
给以 LiquidFuel/Oxidizer 为推进剂的着陆器或上升级当轻量充气油箱，适合空罐运输、到轨或到面后加注再使用。

### 注意事项
充气外观只是油量指示（动画归一化时间=usedCap/totCap），没有手动部署步骤，也不是扩容魔法；它确实有315+385的固定容量。ModuleFuelJettison 泄放推进剂不可逆，着陆前或基地旁使用前先确认剩余油量。

**包含模块**：`USIAnimatedFuelTank`、`ModuleFuelJettison`

---

## 18. 着陆稳定器

![着陆稳定器](thumbs/MKS_LandingLeg.png)

| 项 | 值 |
|---|---|
| 成本 | 100 |
| 质量 | 0.053t |
| 制造商 | 暗影太空工业（USI） |

**描述**：一个大型稳定器，能确保你的载荷或基地组件安全着陆，非常适合在你找不到平坦地面降落时使用！

### 功能
着陆稳定器（成本100、质量0.053 t）带 ModuleAnimateGeneric 的 Deploy 动画，可反复切换展开／收起稳定器，并安装 USI_InertialDampener 提供地面系留（Ground tether）。它没有轮子、引擎或储能，是纯支撑加稳定部件。

### 使用场景
行星着陆器、基地舱的着陆支承和落地固定，尤其适合不平坦地表的基地组件；降落后展开，并由EVA菜单或动作组启用Ground tether防滑移。

### 注意事项
USI_InertialDampener 的 isActive 初值为false，需在部件菜单EVA切换或用动作组开启，切换会同步整船所有同类模块；cfg 没有为它声明耗电、耗材或展开条件，但稳定性来自接地系留，它本身不提供轮组机动或发电。

**包含模块**：`ModuleAnimateGeneric`、`USI_InertialDampener`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 19. 着陆模块化轮组

![着陆模块化轮组](thumbs/MKS_LandingWheel.png)

| 项 | 值 |
|---|---|
| 成本 | 100 |
| 质量 | 0.05t |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | 电量 |

**描述**：一个小型车轮，用于移动基地组件。

### 功能
着陆模块化轮组（成本100、质量0.05 t）是半径0.16的小型电动脚轮：ModuleWheelBase 标注 Motorized，含悬挂（suspensionDistance=0.1、springRatio=5、damperRatio=1.0）、转向（steeringResponse=1.5）、驱动（wheelSpeedMax=11、driveResponse=2）、制动（maxBrakeTorque=0.34）及可收放的 ModuleWheelDeployment。ModuleWheelMotor 声明 ElectricCharge rate=1、idleDrain=0，轮组本身无EC储量。

### 使用场景
用于在地面搬移已着陆的基地模块、小车或摆渡底座，配合展开的支腿低速定位，而不是高速长途行驶。

### 注意事项
驱动会耗电，脱离基地电网前确认供电；cfg 的 idleDrain=0 只说明怠速排放为零，不代表行驶不耗电，也没有自带发电机。部署／收起通过 ModuleWheelDeployment 切换 LandingWheel 动画状态，wheelSpeedMax=11 的设定适合小车，别拿它当高速越野轮。

**包含模块**：`ModuleWheelBase`、`ModuleWheelSuspension`、`ModuleWheelSteering`、`ModuleWheelMotor`、`ModuleWheelBrakes`、`ModuleWheelDeployment`

---

## 20. 微波电能收发器

![微波电能收发器](thumbs/UKS_PowerAntenna.png)

| 项 | 值 |
|---|---|
| 成本 | 3800 |
| 质量 | 0.1t |
| 制造商 | 暗影太空工业（USI） |

**描述**：允许通过微波来传递电能。这项先进技术足够可靠，即使在没有技术人员留守的偏远基地也能正常运作。

### 功能
微波电能收发器（成本3800、质量0.1 t）带 ModulePowerDistributor（PowerDistributionRange=2000，cfg 把 RequiredSkill 置空，所以 isDistributingPower 恒为真）、ModulePowerCoupler（PowerCouplingRange=2000）和 ModuleLogisticsConsumer，是远距离电力物流的PDU节点，本身没有EC储量也不发电。

### 使用场景
行星表面分散基地之间的电力调度：让已着陆、带 ModulePowerCoupler 的用电设备从2000 m内装有此 PDU 的富电飞行器取EC，可配合太阳能／反应堆、储能仓给LightGlobe等远征设备补电。

### 注意事项
所给源码中 ModulePowerCoupler 本身只负责状态显示，PowerCouplingRange 字段未被读取；真正搬运的是 ModuleLogisticsConsumer，它只对已着陆（LandedOrSplashed）目标工作，扫描活动PDU的 ActiveDistributionRange，在EC低于50%时从PDU所在飞行器分批补到约60%。不能给在轨或飞行中目标送电，也不要把它当电池。

**包含模块**：`ModulePowerDistributor`、`ModulePowerCoupler`、`ModuleLogisticsConsumer`

**右键菜单**（`ModulePowerDistributor`）：

- 读数：PDU 范围

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

---

## 21. 电力耦合器

![电力耦合器](thumbs/UKS_PowerBox.png)

| 项 | 值 |
|---|---|
| 成本 | 3800 |
| 质量 | 0.05t |
| 制造商 | 暗影太空工业（USI） |

**描述**：允许通过物理电缆来传输电能。

### 功能
电力耦合器（成本3800、质量0.05 t）是短程配电PDU，带 ModulePowerDistributor（PowerDistributionRange=500）、ModulePowerCoupler（PowerCouplingRange=500）和 ModuleLogisticsConsumer，没有自带EC储量或发电，定位为基地内部／近距设备配电节点。

### 使用场景
同一基地或相距较近的地面设备之间调配EC，给500 m内带耦合器的部件供电；可与2000 m的MKS_PowerAntenna分工，近距用PowerBox、跨基地用天线。

### 注意事项
与PowerAntenna不同，cfg 没把 RequiredSkill 置空，ModulePowerDistributor 源码默认值为 ConverterSkill；附近没有具备该技能的乘员时 ActiveDistributionRange=0，PDU不工作并提示 No Engineer。它同样只在已着陆时由LogisticsConsumer搬运EC、本身不储电；源码距离判定用 ActiveDistributionRange，cfg 的 PowerCouplingRange 只是声明字段。

**包含模块**：`ModulePowerDistributor`、`ModulePowerCoupler`、`ModuleLogisticsConsumer`

**右键菜单**（`ModulePowerDistributor`）：

- 读数：PDU 范围

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

---

## 22. 材料加工设备（1.25m）

![材料加工设备（1.25m）](thumbs/MKS_Processor125.png)

| 项 | 值 |
|---|---|
| 成本 | 10000 |
| 质量 | 0.031t |
| 制造商 | USI-生产部门 |
| 可存储 | 机械(90), 可回收废料(90) |

**描述**：材料加工设备（ MPU ）使您能够快速将星球资源加工成有用的产品。它既可独立使用，也可用于提高苔原(Tundra)系列精炼机的生产效率。MPU还具备先进的自动化控制功能，可在无需人员在场的情况下高效运行。

### 功能
1.25m材料加工设备（成本10000、质量0.031 t）有1个 USI_Converter 和1个 USI_SwappableBay，内部储 Machinery 90、Recyclables 90；工作产热，CoreTempGoal=1000、CoreShutdownTemp=2000、MaxCoolant=250，UseSpecialistBonus=false 且 MKSModule.ApplyBonuses=false。以下为满效率理论值，资源按 cfg 的 Ratio×21600秒换算为每KSP日、EC按每秒：LFO 用 Ore 280.8/日→LiquidFuel 25.272/日＋Oxidizer 30.888/日、耗EC1.56/s；LiquidFuel 或 MonoPropellant 各为 Ore 280.8/日→产物56.16/日、EC1.56/s；Chemicals 为 Minerals 28.08/日→Chemicals 5.616/日、EC1.56/s；Metals 为 MetallicOre 28.08/日→Metals 5.616/日、EC1.56/s；Polymers 为 Substrate 28.08/日→Polymers 5.616/日、EC1.56/s；肥料为 Gypsum 17.712/日→Fertilizer 8.856/日耗EC1.23/s，或 Minerals 28.08/日→Fertilizer 5.616/日耗EC1.56/s；Silicon 为 Silicates 28.08/日→Silicon 5.616/日、EC1.56/s。所有普通配方及两种助推模式还伴随 Machinery 0.00972/日→Recyclables 0.00972/日，并须保有 Machinery≥90；[破碎机]（EfficiencyTag=Crusher）与[熔炼炉]（Smelter）都是 USI_EfficiencyBoosterSwapOption，EfficiencyMultiplier=0.481、耗ElectricCharge 2.405/s及同量Machinery维护，给匹配标签的转换器提供效率加成而不直接生产普通物料。

### 使用场景
小型前哨或早期基地的入门加工机，可把当地 Ore 就地变成 LFO／单组元推进剂，或把 Minerals、MetallicOre、Substrate、Gypsum、Silicates 做成 Chemicals、Metals、Polymers、Fertilizer、Silicon；后期可切[破碎机]或[熔炼炉]给带对应 EfficiencyTag 的工业设备做效率助推。

### 注意事项
cfg 原值 AutoShutdown=true，但当前 000_USITools/Patches/Converters.cfg 把本机唯一的 USI_Converter 改为 AutoShutdown=false（最近MM缓存确认），不能依赖自动停机控温；ThermalEfficiency 在1000附近为峰值1，转换器也不吃专家加成，必须自备散热并保障EC。切换配方默认需具 RepairSkill 的乘员EVA（USI_ConverterOptions 默认开启EVA与技能要求），每次耗 SpecializedParts 2、MaterialKits 10、ElectricCharge 10，成本倍率默认1，编辑器内不扣；实际产量受温度、原料和供电影响，Recyclables 的 DumpExcess=true。cfg 中 LFO／LiquidFuel／MonoPropellant 三条 NEEDS[ART] 的 Rock 副产各56.16/日只在安装ART时生效，本机最近MM缓存未保留这些节点。

**包含模块**：`ModuleOverheatDisplay`、`ModuleCoreHeat`、`USI_InertialDampener`、`ModulePlanetaryLogistics`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`

**可选配方**（11 种）：液体燃料/氧化剂、液体燃料、单组元推进剂、化学制品、金属、聚合物、肥料(石膏)、肥料(矿产Mineral)、硅、[破碎机]
…共 11 种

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

## 23. 材料加工设备（2.5m）

![材料加工设备（2.5m）](thumbs/MKS_Processor250.png)

| 项 | 值 |
|---|---|
| 成本 | 20000 |
| 质量 | 0.887t |
| 制造商 | USI-生产部门 |
| 可存储 | 机械(650), 可回收废料(650) |

**描述**：材料加工设备（ MPU ）使您能够快速将星球资源加工成有用的产品。它既可独立使用，也可用于提高苔原(Tundra)系列精炼机的生产效率。MPU还具备先进的自动化控制功能，可在无需人员在场的情况下高效运行。

### 功能
2.5m材料加工设备（成本20000、质量0.887 t）有2个 USI_Converter 和2个 USI_SwappableBay，内部储 Machinery 650、Recyclables 650；工作产热，CoreTempGoal=1000、CoreShutdownTemp=3000、MaxCoolant=1000，UseSpecialistBonus=false 且 MKSModule.ApplyBonuses=false。以下为满效率理论值，资源按 Ratio×21600秒换算为每KSP日、EC按每秒：LFO 用 Ore 1015.2/日→LiquidFuel 91.368/日＋Oxidizer 111.672/日、耗EC5.64/s；LiquidFuel 或 MonoPropellant 各为 Ore 1015.2/日→产物203.04/日、EC5.64/s；Chemicals 为 Minerals 101.52/日→Chemicals 20.304/日、EC5.64/s；Metals 为 MetallicOre 101.52/日→Metals 20.304/日、EC5.64/s；Polymers 为 Substrate 101.52/日→Polymers 20.304/日、EC5.64/s；肥料为 Gypsum 64.8/日→Fertilizer 32.4/日耗EC4.5/s，或 Minerals 101.52/日→Fertilizer 20.304/日耗EC5.64/s；Silicon 为 Silicates 101.52/日→Silicon 20.304/日、EC5.64/s。所有普通配方及两种助推模式还伴随 Machinery 0.0702/日→Recyclables 0.0702/日，并须保有 Machinery≥650；[破碎机]（EfficiencyTag=Crusher）与[熔炼炉]（Smelter）两种 USI_EfficiencyBoosterSwapOption 的 EfficiencyMultiplier 各为1.728，耗ElectricCharge 17.282/s及同量Machinery维护，匹配对应标签时给转换器加成。

### 使用场景
中等规模殖民地的主加工设备，适合已有多路采矿和稳定电力／散热的中期基地；两个转换模块可分别选不同配方并行加工（例如一路LFO、一路建材），也可留一个做[破碎机]／[熔炼炉]助推、另一个继续出料。

### 注意事项
本型号是双转换器：cfg 原值均 AutoShutdown=true，但当前 USI 的 Converters.cfg 补丁只把首个 USI_Converter 改为 AutoShutdown=false，最近MM缓存显示第二个仍为true，热管理不能只看第一个；ThermalEfficiency 在1000附近峰值1、CoreShutdownTemp=3000、MaxCoolant=1000，转换器均不吃专家加成。切换配方默认需 RepairSkill 乘员EVA，每次耗 SpecializedParts 9、MaterialKits 45、ElectricCharge 45（倍率默认1，编辑器内不扣），实际产量受温度、原料和供电影响。cfg 中 LFO／LiquidFuel／MonoPropellant 三条 NEEDS[ART] 的 Rock 副产各203.04/日只在装ART时生效，本机MM缓存未保留这些节点。

**包含模块**：`ModuleOverheatDisplay`、`ModuleCoreHeat`、`USI_InertialDampener`、`ModulePlanetaryLogistics`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_SwappableBay`、`USI_Converter`、`USI_Converter`

**可选配方**（11 种）：液体燃料/氧化剂、液体燃料、单组元推进剂、化学制品、金属、聚合物、肥料(石膏)、肥料(矿产Mineral)、硅、[破碎机]
…共 11 种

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

## 24. 材料加工设备（3.75m）

![材料加工设备（3.75m）](thumbs/MKS_Processor375.png)

| 项 | 值 |
|---|---|
| 成本 | 50000 |
| 质量 | 2.901t |
| 制造商 | USI-生产部门 |
| 可存储 | 机械(2000), 可回收废料(2000) |

**描述**：材料加工设备（ MPU ）使您能够快速将星球资源加工成有用的产品。它既可独立使用，也可用于提高苔原(Tundra)系列精炼机的生产效率。MPU还具备先进的自动化控制功能，可在无需人员在场的情况下高效运行。

### 功能
3.75m材料加工设备（成本50000、质量2.901 t）有3个 USI_Converter 和3个 USI_SwappableBay，内部储 Machinery 2000、Recyclables 2000；工作产热，CoreTempGoal=1500、CoreShutdownTemp=4000、MaxCoolant=2000，各 USI_Converter 模块未显式写 UseSpecialistBonus，MKSModule.ApplyBonuses=false。以下为满效率理论值，资源按 Ratio×21600秒换算为每KSP日、EC按每秒：LFO 用 Ore 2160/日→LiquidFuel 194.4/日＋Oxidizer 237.6/日、耗EC12/s；LiquidFuel 或 MonoPropellant 各为 Ore 2160/日→产物432/日、EC12/s；Chemicals 为 Minerals 216/日→Chemicals 43.2/日、EC12/s；Metals 为 MetallicOre 216/日→Metals 43.2/日、EC12/s；Polymers 为 Substrate 216/日→Polymers 43.2/日、EC12/s；肥料为 Gypsum 129.6/日→Fertilizer 64.8/日、EC12/s，或 Minerals 216/日→Fertilizer 43.2/日、EC12/s；Silicon 为 Silicates 216/日→Silicon 43.2/日、EC12/s。所有普通配方及两种助推模式还伴随 Machinery 0.216/日→Recyclables 0.216/日，并须保有 Machinery≥2000；[破碎机]（EfficiencyTag=Crusher）与[熔炼炉]（Smelter）两种 USI_EfficiencyBoosterSwapOption 的 EfficiencyMultiplier 各为3.767，耗ElectricCharge 56.501/s及同量Machinery维护，匹配对应标签时给转换器加成。

### 使用场景
大规模工业殖民地或大型加工中心的后期旗舰设备，3个槽位可各选一种配方并行加工，适合大功率发电、强散热和大量原料储备齐全的基地；也可分出模块做[破碎机]／[熔炼炉]助推，其余继续生产。

### 注意事项
本型号有3个转换器：cfg 原值均 AutoShutdown=true，当前 USI 的 Converters.cfg 补丁只把首个改为 AutoShutdown=false，最近MM缓存显示第二、第三个仍为true；ThermalEfficiency 在1500附近峰值1、CoreShutdownTemp=4000、MaxCoolant=2000，仍需按高热耗配散热，不能因为部分模块自动停机就忽略控温。切换配方默认需 RepairSkill 乘员EVA，每次耗 SpecializedParts 18、MaterialKits 90、ElectricCharge 90（倍率默认1，编辑器内不扣），3个槽位可独立选型。cfg 中 LFO／LiquidFuel／MonoPropellant 三条 NEEDS[ART] 的 Rock 副产各432/日只在装ART时生效，本机MM缓存未保留这些节点。

**包含模块**：`ModuleOverheatDisplay`、`ModuleCoreHeat`、`USI_InertialDampener`、`ModulePlanetaryLogistics`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_SwappableBay`、`USI_SwappableBay`、`USI_Converter`、`USI_Converter`、`USI_Converter`

**可选配方**（11 种）：液体燃料/氧化剂、液体燃料、单组元推进剂、化学制品、金属、聚合物、肥料(石膏)、肥料(矿产Mineral)、硅、[破碎机]
…共 11 种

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

## 25. 空中吊车

![空中吊车](thumbs/MKS_SkyCrane.png)

| 项 | 值 |
|---|---|
| 成本 | 800 |
| 质量 | 0.65t |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | 电量(1000) |

**描述**：一台空中吊车，配备有4个可展开的引擎。

### 功能
空中吊车（成本800、质量0.65 t）由 ModuleAnimateGeneric 的 Deploy 菜单控制引擎展开／收起；ModuleEngines 以 LiquidFuel／Oxidizer 为推进剂（ratio=0.9／1.1、maxThrust=100、heatProduction=150、真空Isp290／海平面250）且 exhaustDamage=true。另带 Pitch／Yaw／Roll 各15的 ModuleReactionWheel（耗EC0.45/s）、内部1000 EC储能、ModuleKonstructionHelper（KonstructionPoints=8），无自带燃料或乘员舱。

### 使用场景
行星表面吊装、空投或原位放置基地模块时的空中吊车，用反推和姿控低速定位；配合 Konstruction 施工链，或给带 ModuleKonstructionForeman 的舱（如Salamander）贡献8个施工点。

### 注意事项
先用 Deploy 展开引擎再点火（菜单为展开／收起引擎，allowAnimationWhileShielded=False），引擎自耗 LiquidFuel／Oxidizer，1000 EC只是姿控等电源而不是燃料；工作 heatProduction=150 且 exhaustDamage=true，要防自身过热和尾焰损坏周围部件。它的8点只写在 ModuleKonstructionHelper，需由附近的 ModuleKonstructionForeman 汇总才会计入 Konstruction 的施工重量上限，单独放它不会改限值。

**包含模块**：`ModuleAnimateGeneric`、`ModuleEngines`、`ModuleReactionWheel`、`ModuleKonstructionHelper`

---

## 26. 大跨度着陆器

![大跨度着陆器](thumbs/WideLeg.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.05t |
| 制造商 | 暗影太空工业（USI） |

**描述**：内置旋转功能的大跨度着陆器，适用于紧凑型载荷。

### 功能
大跨度着陆器（成本200、质量0.05 t）以三个 ModuleAnimateGeneric 分别控制 WideLegCW（顺时针向下／逆时针向上）、WideLegCCW（逆时针向下／顺时针向上）两向旋转，以及 DeployLeg（展开／收起稳定器）；另有 USI_InertialDampener 地面系留，没有自带能源或动力。

### 使用场景
紧凑型着陆载荷、基座或需要从不同方向放下宽支腿的地面基地：先用两向旋转把支腿对准落点，再展开稳定器，降落后启用 Ground tether 防漂移。

### 注意事项
三个动画都可反复切换，旋转与稳定是独立动作，展开时按地形选方向避免穿模（实际碰撞体行为未核实）；USI_InertialDampener 初值关闭，需EVA菜单或动作组开启并会同步整船同类模块。cfg 的 crashTolerance=6、breakingForce／breakingTorque=20，强度不高，别把它当重型硬着陆缓冲。

**包含模块**：`ModuleAnimateGeneric`、`ModuleAnimateGeneric`、`ModuleAnimateGeneric`、`USI_InertialDampener`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 27. MKS-'游侠'农业模块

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

## 28. MKS-'游侠'气闸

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

## 29. MKS-'游侠'锚定枢纽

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

## 30. MKS-'游侠'辅助控制模块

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

## 31. MKS-'游侠'球形枢纽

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

## 32. MKS-'游侠'电池组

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

## 33. MKS-'游侠'通信实验室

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

## 34. MKS-'游侠'“碎岩小能手”便携式采矿机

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

## 35. MKS-'游侠'居住模块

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

## 36. MKS-'游侠'热控系统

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

## 37. MKS-'游侠'充气式储存模块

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

## 38. MKS-'游侠'小型居住模块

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

## 39. MKS-'游侠'连接口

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

## 40. MKS-'游侠'侦-200电池组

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

## 41. MKS-'游侠'表层筛分器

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

## 42. MKS-'游侠'“炼钢小能手”便携式冶炼炉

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

## 43. MKS-'游侠'垂直转接器（2.5m）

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

## 44. MKS-'游侠'充气式车间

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

## 45. 探索岩石

![探索岩石](thumbs/UsiExplorationRock.png)

| 项 | 值 |
|---|---|
| 成本 | 25 |
| 质量 | 0.01t |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | ResourceLode(5000) |

**描述**：一块易于开采的资源矿脉

### 功能
探索岩石（part name=UsiExplorationRock，成本25、质量0.01 t、crashTolerance=8000）是 category=none、TechRequired=Unresearcheable 的矿脉物件，模型缩放0.6，自带 RESOURCE ResourceLode 储量／上限5000（isTweakable=true）及 ModuleResourceLode。该模块本身不产出资源：ResourceLode 低于10时会让部件爆炸，并在它单独构成飞行器且高度低于地形时每个 FixedUpdate 上推1.1。

### 使用场景
小型 ResourceLode 矿源，可作为勘探／采矿点位；Ranger_Sifter、Tundra_RegSifter 的矿脉采集模式读取 ResourceLode，适合与筛分器产线配套。Rock2 是同模块的400万储量大型版。

### 注意事项
储量低于10会自爆，别把矿源抽空到阈值以下；两型岩块的成本、质量、耐撞和热参数相同，差别在模型缩放与储量。原 cfg 将它放在常规科技／编辑目录之外，正常游戏如何取得（未核实）。

**包含模块**：`ModuleResourceLode`

---

## 46. 探索岩石（大）

![探索岩石（大）](thumbs/UsiExplorationRock2.png)

| 项 | 值 |
|---|---|
| 成本 | 25 |
| 质量 | 0.01t |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | ResourceLode(4e+06) |

**描述**：一块易于开采的资源矿脉

### 功能
探索岩石（大）（part name=UsiExplorationRock2，成本25、质量0.01 t、crashTolerance=8000）同样是 category=none、TechRequired=Unresearcheable 的矿脉物件，模型缩放4，自带 ResourceLode 储量／上限4,000,000（isTweakable=true）和 ModuleResourceLode。该模块本身不采矿，只在 ResourceLode 低于10时令部件爆炸，并在它是整船唯一部件且低于地形时将其上推1.1。

### 使用场景
需要超大 ResourceLode 矿源的大型工业殖民地或筛分器矿脉采集产线，适合长周期消耗；与 Ranger／Tundra 筛分器中以 ResourceLode 为输入的矿脉采集模式配套。

### 注意事项
储量虽为4,000,000，耗尽到低于10同样会爆炸，别为了最后一点矿炸掉矿源；成本、质量、耐撞等参数与Rock相同，只改了模型 scale=4 和容量。原 cfg 不在常规科技／编辑目录，具体获取方式（未核实）。

**包含模块**：`ModuleResourceLode`

---

## 47. “火蜥蜴”指挥舱

![“火蜥蜴”指挥舱](thumbs/SalamanderPod.png)

| 项 | 值 |
|---|---|
| 成本 | 2500 |
| 质量 | 2.0t |
| 乘员容量 | 2 |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | 电量(150) |

**描述**：一个加固型双人舱，配备有集成式航天电子系统和基本的维生循环系统，非常适合殖民运输舰使用。

### 功能
“火蜥蜴”双人指挥舱（成本2500、质量2 t、CrewCapacity=2）的 ModuleCommand 要求 minimumCrew=1，带 ModuleSAS（ServiceLevel=2）、三轴各15的 ModuleReactionWheel（EC1.2/s）、ModuleDataTransmitter（INTERNAL、antennaPower=5000、optimumRange=2500、packetResourceCost=12 EC）、Crew Report 科研实验和只收EVA存储的 ModuleScienceContainer（storageRange=2.0）。另带 ModuleJettison 可抛离整流罩、ModulePowerCoupler、USI_InertialDampener、ModuleKonstructionForeman、提供4点的 ModuleKonstructionHelper、3格／容量上限180的 ModuleInventoryPart、150 EC 储能，以及 ApplyBonuses=false 的 MKSModule。安装 USILifeSupport 时还会启用 USI_SwapController／USI_SwappableBay／USI_Converter 与 USILS_LifeSupportRecyclerSwapOption：CrewCapacity=2、RecyclePercent=0.25、UseSpecialistBonus=false，运行输入 EC Ratio=1；源码按正在工作的回收器计算 1−合计回收比例（以最高回收率封顶），单台对最多2人可降低25%维生消耗，人更多时按2／人数折算。

### 使用场景
小型殖民运输舰、前哨指挥舱或双人往返舱，适合需要载人的短中途运输；装 USILifeSupport 时可兼作2人维生回收器为基地节省维生消耗，也能用自带 Foreman 与4点 Helper 充当施工现场指挥节点。

### 注意事项
至少1名乘员在舱内才能指挥；cfg 列反应轮耗EC1.2/s、天线每包耗12 EC，而内部只有150 EC储能，长期值守要接入供电，EVA-only科研储物需出舱搬运。ModuleKonstructionForeman 的 SetupKonstruction 是EVA菜单事件（unfocusedRange=1000），源码统计2000 m内乘员与 Helper 点数，该舱无 Engineer 乘员时总点数减半，再以 g0×点数×25 设置 ConstructionWeightLimit。维生回收模式在编辑器内可切换；飞行中按通用 USI_SwappableBay 规则默认需具 RepairSkill 的乘员EVA（其 SwapController 未设 ResourceCosts），且只有转换器实际运行并输入 EC1/s 时才提供该回收效果，关闭或停运就没有这25%。

**包含模块**：`ModuleCommand`、`ModuleDataTransmitter`、`ModuleSAS`、`ModuleReactionWheel`、`ModuleJettison`、`ModuleScienceExperiment`、`ModuleScienceContainer`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`
（另有 1 个）

**右键菜单**（`ModuleKonstructionForeman`）：

- 按钮：**启用建造系统**

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 48. “侦查”Mk2着陆模块

![“侦查”Mk2着陆模块](thumbs/ScoutLanderMk2.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 1.5t |
| 制造商 | 暗影太空工业（USI） |
| 可存储 | 电量(4000) |

**描述**：“侦查”着陆模块轻便且着陆支架宽大，是首批殖民模块着陆的理想选择，即使在崎岖地形上也能稳稳着陆。

### 功能
“侦查”Mk2着陆模块（成本200、质量1.5 t）是 category=Ground 的基础着陆支架，带 ModuleAnimateGeneric 的 Deploy 展开／收起稳定器、USI_InertialDampener 地面系留、ModuleWeightDistributor，以及4个 pod 节点和上下堆叠节点，没有自带引擎、指挥模块或乘员容量。它内置4000 EC储能和12格／容量上限1000的 ModuleInventoryPart 货舱。

### 使用场景
早期殖民舱或轻量载荷的宽大着陆底座，稳定着陆后可充当货舱／货架；适合与载人舱、空中吊车投放、USI_InertialDampener 防滑和模块化货物运输配合。

### 注意事项
它不发电、不指挥、无乘员容量，4000 EC只是储能，持续任务要靠外部供电或发电。ModuleWeightDistributor 默认 transferEnabled=false，可在菜单启用，把自己的质心位置写到直接连接且带 ModuleWeightDistributableCargo 的叶子货物上以调整重心，仅影响这些货物质心，不是悬浮推力。Ground tether 初值关闭，应经EVA菜单或动作组启用并会同步整船同类模块。

**包含模块**：`ModuleAnimateGeneric`、`ModuleWeightDistributor`、`USI_InertialDampener`、`ModuleInventoryPart`

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 49. MKS-'苔原'转接器（2.5m）

![MKS-'苔原'转接器（2.5m）](thumbs/Tundra_250Cap.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 0.1t |
| 制造商 | USI-殖民部门 |

**描述**：适用于2.5m部件的转接器。

### 功能
2.5m转接器（适配盖），无转换器、无控制、无存储。

### 使用场景
连接或封盖2.5m苔原模块与其它部件的过渡件。

### 注意事项
纯结构件，不供电不控制。

---

## 50. MKS-'苔原'可扩展居住舱（2.75m）

![MKS-'苔原'可扩展居住舱（2.75m）](thumbs/Tundra_275_Hab.png)

| 项 | 值 |
|---|---|
| 成本 | 17750 |
| 质量 | 1.875t |
| 乘员容量 | 0 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(100), 机械(500), 可回收废料(500), Construction(1000) |

**描述**：一个可扩展的模块，可配置为农业舱段或生活舱段。

### 功能
可扩展居住舱，含Habitat选项(BaseKerbalMonths 19.8)，另带温室效率增幅件(2.875)；展开后CrewCapacity 6；存电/机械/回收物/建材；可展开、可控制。

### 使用场景
中期基地住人与温室增效单元。

### 注意事项
可居19.8月有限；居住选项依赖 USI Life Support；可展开需部署。

**包含模块**：`ModuleCommand`、`USIAnimation`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`

**可选配方**（1 种）：[温室]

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

## 51. MKS-'苔原'转接器（3.75m）

![MKS-'苔原'转接器（3.75m）](thumbs/Tundra_375Cap.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 0.2t |
| 制造商 | USI-殖民部门 |

**描述**：适用于3.75m部件的转接器。

### 功能
3.75m转接器（适配盖），无转换器、无控制、无存储。

### 使用场景
连接或封盖3.75m苔原模块与其它部件的过渡件。

### 注意事项
纯结构件，不供电不控制。

---

## 52. MKS-'苔原'可扩展居住舱（4.25m）

![MKS-'苔原'可扩展居住舱（4.25m）](thumbs/Tundra_425_Hab.png)

| 项 | 值 |
|---|---|
| 成本 | 24250 |
| 质量 | 2.225t |
| 乘员容量 | 0 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(100), 机械(500), 可回收废料(500), Construction(8000) |

**描述**：一个可扩展的模块，可配置为农业舱段或生活舱段。

### 功能
大可扩展居住舱，Habitat选项(BaseKerbalMonths 77)，温室效率增幅(10.225)；展开后CrewCapacity 6；可展开、可控制。

### 使用场景
中期较大基地的主力居住+温室增效。

### 注意事项
依赖 USI Life Support；可展开需部署；建材需求(Construction 8000)较高。

**包含模块**：`ModuleCommand`、`USIAnimation`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`

**可选配方**（1 种）：[温室]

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

## 53. MKS-'苔原'农业支持模块

![MKS-'苔原'农业支持模块](thumbs/Tundra_ASM.png)

| 项 | 值 |
|---|---|
| 成本 | 55620 |
| 质量 | 3.471t |
| 乘员容量 | 4 |
| 制造商 | USI-生产部门 |
| 可存储 | 电量(1000), 机械(2000), 可回收废料(2000) |

**描述**：农业模块旨在支持工业化规模的外太空农业作业，其配备三个可配置舱室，可用于化肥生产或从各种材料中提取水。

### 功能
农业支持模块，含FertilizerByG/M(→肥料Fertilizer)与H2OByHyd/Ore/Kar(→水Water)配方；CrewCapacity 4、存电1000、机械2000、回收物2000；MKS效率4.48。

### 使用场景
为大型温室就地供应肥料与水，工业规模支撑农业。

### 注意事项
产肥料/水不直接产食物，需配农业模块；技术员(ConverterSkill)在场满效率；持续耗机械。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleScienceContainer`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_SwappableBay`
（另有 4 个）

**可选配方**（4 种）：肥料(石膏)、肥料(矿产Mineral)、水(水合物)、水(矿物Ore)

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

---

## 54. MKS-'苔原'农业模块（2.5m）

![MKS-'苔原'农业模块（2.5m）](thumbs/Tundra_Agriculture250.png)

| 项 | 值 |
|---|---|
| 成本 | 8000 |
| 质量 | 2.98t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), 机械(100), 可回收废料(100), 有机物(100) |

**描述**：MKS-苔原(Tundra)农业模块可以配置为水培单元、土培单元或农业单元，支持多种设置，用于生产物资和有机物。

### 功能
2.5m农业模块，5配方(Agroponics/CultivateByS·D/AgricultureByS·D)；存电1000、机械100、回收物100、有机物100；MKS效率1.505(ScienceBoost)。

### 使用场景
中期基地食物与有机物生产。

### 注意事项
生物学家/农业专家在场满效率；持续耗肥料与水；产量中等。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`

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

---

## 55. MKS-'苔原'农业模块（3.75m）

![MKS-'苔原'农业模块（3.75m）](thumbs/Tundra_Agriculture375.png)

| 项 | 值 |
|---|---|
| 成本 | 13600 |
| 质量 | 3.695t |
| 乘员容量 | 4 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), 有机物(400), 机械(400), 可回收废料(400) |

**描述**：MKS-苔原(Tundra)农业模块可以配置为水培单元、土培单元或农业单元，支持多种设置，用于生产物资和有机物。

### 功能
3.75m农业模块，5配方同上，双转换器可并行；存电1000、有机物400、机械400、回收物400；MKS效率2.847(ScienceBoost)。

### 使用场景
中后期规模化农业生产。

### 注意事项
产量更大也更大耗料/耗电；生物学家/农业专家在场满效率。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_SwappableBay`、`USI_Converter`
（另有 1 个）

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

---

## 56. MKS-'苔原'气闸

![MKS-'苔原'气闸](thumbs/Tundra_Airlock.png)

| 项 | 值 |
|---|---|
| 成本 | 1500 |
| 质量 | 0.5t |
| 乘员容量 | 4 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(100) |

**描述**：一个气闸模块，适用于 MKS 苔原(Tundra)系列基地建设。

### 功能
气闸模块，带ModuleCommand（可控制）与电力耦合器；CrewCapacity 4、存电100。

### 使用场景
苔原基地出入口与乘员通行，兼作控制点。

### 注意事项
自身不产电不生产，需连电源；主要是通道/控制件。

**包含模块**：`ModuleStructuralNode`、`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 57. MKS-'苔原'培训基地

![MKS-'苔原'培训基地](thumbs/Tundra_Akademy.png)

| 项 | 值 |
|---|---|
| 成本 | 13600 |
| 质量 | 7.5t |
| 乘员容量 | 12 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：一个用于培训您的坎巴拉宇航员的实地培训中心。当进行培训时，学员将依据他们的教练和选择的领域获得经验。在Kerbin上培训时，最多可获得一颗星；在轨道上培训时，可获得两颗星；如果另一颗行星或卫星上进行培训，则可获得三颗星。

### 功能
培训基地，含SpaceAcademy+经验管理；CrewCapacity 12、存电1000。

### 使用场景
就地训练宇航员（Kerbin最多1星/轨道2星/其他天体3星），提升基地乘员等级。

### 注意事项
需比学员高一级的教练；训练耗电、学员越多越慢；需驻留。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleScienceContainer`、`MKSModule`、`SpaceAcademy`、`ModuleCommand`、`ModulePowerCoupler`、`ModuleExperienceManagement`、`USI_InertialDampener`

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`SpaceAcademy`）：

- 按钮：**进行训练**

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 58. MKS-'苔原'装配工厂

![MKS-'苔原'装配工厂](thumbs/Tundra_AssemblyPlant.png)

| 项 | 值 |
|---|---|
| 成本 | 55620 |
| 质量 | 3.475t |
| 乘员容量 | 4 |
| 制造商 | USI-生产部门 |
| 可存储 | 电量(1000), 机械(2000), 可回收废料(2000) |

**描述**：一个外太空制造工厂，能够生产各种成品。

### 功能
装配工厂，含MaterialKits/SpecializedParts/Machinery/ColonySupplies/Alloys/Electronics/Prototypes/Robotics/Synthetics共9配方，带自动维修；CrewCapacity 4、存机械/回收物；MKS效率4.49。

### 使用场景
中后期基地的成品制造中心（专业零件、电子、机器人等）。

### 注意事项
技术员(ConverterSkill)在场满效率；持续耗机械与电；配方多需多种原料输入。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleScienceContainer`、`ModulePowerCoupler`、`ModuleAutoRepairer`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`
（另有 5 个）

**可选配方**（4 种）：材料套装、专业零件、机械、殖民地用品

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

---

## 59. MKS-'苔原'环形居住舱

![MKS-'苔原'环形居住舱](thumbs/Tundra_HabRing.png)

| 项 | 值 |
|---|---|
| 成本 | 100000 |
| 质量 | 5.1888t |
| 乘员容量 | 0 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), 机械(2500), 可回收废料(2500), Construction(46000) |

**描述**：灵活便捷，扩展性强，带给你家一般的舒适。不可用作充气城堡。可配置为农业舱段或生活舱段。

### 功能
环形居住舱，Habitat选项(BaseKerbalMonths 497.5)，温室效率增幅(63.188)；展开后CrewCapacity 10；存电1000、机械2500、回收物、建材46000。

### 使用场景
后期巨型基地的超大居住环，提供极长可居时间与强力温室增效。

### 注意事项
建造材料需求极高(Construction 46000)，需重件运输/轨道建造；依赖 USI Life Support；可展开。

**包含模块**：`USIAnimation`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`

**可选配方**（1 种）：[温室]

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

## 60. MKS-'苔原'枢纽（2.5m）

![MKS-'苔原'枢纽（2.5m）](thumbs/Tundra_Hub250.png)

| 项 | 值 |
|---|---|
| 成本 | 1500 |
| 质量 | 0.5t |
| 乘员容量 | 1 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(100) |

**描述**：当需要扩展基地时，可以使用这个枢纽来连接桁架和其他模块。适用于苔原(Tundra)2.5m模块及其他基地组件。

### 功能
2.5m枢纽，带ModuleCommand、多个结构节点；CrewCapacity 1、存电100。

### 使用场景
扩展基地时汇接桁架与苔原2.5m模块。

### 注意事项
提供控制但不产电，需连电源。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`USI_InertialDampener`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 61. MKS-'苔原'短枢纽（2.5m）

![MKS-'苔原'短枢纽（2.5m）](thumbs/Tundra_Hub250_Short.png)

| 项 | 值 |
|---|---|
| 成本 | 1500 |
| 质量 | 0.5t |
| 乘员容量 | 1 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(100) |

**描述**：当需要扩展基地时，可以使用这个枢纽来连接桁架和其他模块。适用于苔原(Tundra)2.5m模块及其他基地组件。

### 功能
2.5m短枢纽，带ModuleCommand、多个结构节点；CrewCapacity 1、存电100。

### 使用场景
空间受限处汇接桁架与苔原2.5m模块。

### 注意事项
提供控制但不产电，需连电源。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`USI_InertialDampener`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 62. MKS-'苔原'充气式储存模块

![MKS-'苔原'充气式储存模块](thumbs/Tundra_ISM.png)

| 项 | 值 |
|---|---|
| 成本 | 10000 |
| 质量 | 0.75t |
| 制造商 | USI-殖民部门 |

**描述**：一个可扩展的模块，可以储存多种物资。

### 功能
充气式储存模块，含资源仓库(USI_ModuleResourceWarehouse)+FSfuelSwitch（可选资源）与回收桶；可展开，无固定资源。

### 使用场景
苔原基地弹性仓储，按需存多种物资。

### 注意事项
需先展开；存储资源类型需设定；本身不生产。

**包含模块**：`USIAnimation`、`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`USI_InertialDampener`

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

## 63. MKS-'苔原'坎巴拉太空家园（2.5m）

![MKS-'苔原'坎巴拉太空家园（2.5m）](thumbs/Tundra_Kerbitat250.png)

| 项 | 值 |
|---|---|
| 成本 | 8000 |
| 质量 | 7.65t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：MKS 坎巴拉太空家园作为乘员支持模块，可以配置为维生循环系统、乘员宿舍，也可以配备娱乐和锻炼功能，让您的坎巴拉人居住环境更加舒适。

### 功能
2.5m太空家园，含再循环器(Recycler)、水净化(Purifier)与居住(HabCommon BaseHabMultiplier 2.35；HabQuarters BaseKerbalMonths 18.5)；CrewCapacity 2/4、存电1000。

### 使用场景
中期基地住人与生命维持回收。

### 注意事项
依赖 USI Life Support；持续消耗机械与电。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 64. MKS-'苔原'坎巴拉太空家园（3.75m）

![MKS-'苔原'坎巴拉太空家园（3.75m）](thumbs/Tundra_Kerbitat375.png)

| 项 | 值 |
|---|---|
| 成本 | 13600 |
| 质量 | 9.48t |
| 乘员容量 | 4 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：MKS 坎巴拉太空家园作为乘员支持模块，可以配置为维生循环系统、乘员宿舍，也可以配备娱乐和锻炼功能，让您的坎巴拉人居住环境更加舒适。

### 功能
3.75m太空家园，含再循环/净化/居住(HabCommon 5.42；HabQuarters 65月)；CrewCapacity 4/6、存电1000。

### 使用场景
中后期更大规模住人与生命维持。

### 注意事项
依赖 USI Life Support；持续消耗机械与电。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`USI_InertialDampener`、`ModulePowerCoupler`、`MKSModule`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 65. MKS-'苔原'殖民模块（2.5m）

![MKS-'苔原'殖民模块（2.5m）](thumbs/Tundra_Kolonist250.png)

| 项 | 值 |
|---|---|
| 成本 | 7000 |
| 质量 | 4t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：这款先进的殖民模块专为长期定居点打造，能够提供充足的空间和设施。可支持最多2名坎巴拉人使用。

### 功能
2.5m殖民模块，含LivingModule生命维持扩展+KolonyGrowth殖民地生育模块；CrewCapacity 2、存电1000。

### 使用场景
长期定居单元，有男女乘员且有空铺时可自然增员。

### 注意事项
依赖 USI Life Support；生育需空闲铺位与男女乘员、周期很长（约112天/乘员数）；耗殖民地用品。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 66. MKS-'苔原'殖民模块（3.75m）

![MKS-'苔原'殖民模块（3.75m）](thumbs/Tundra_Kolonist375.png)

| 项 | 值 |
|---|---|
| 成本 | 21000 |
| 质量 | 12t |
| 乘员容量 | 6 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：这款先进的殖民模块专为长期定居点打造，能够提供充足的空间和设施。可支持最多12名坎巴拉人使用（原文如此，但实测只能支持6人）。

### 功能
3.75m殖民模块，含LivingModule+KolonyGrowth；CrewCapacity 6、存电1000。

### 使用场景
更大规模长期定居与自然增员。

### 注意事项
依赖 USI Life Support；描述称最多12人但实测约6人（本地化注记）；生育同样需男女乘员与空铺。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleScienceContainer`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 67. MKS-'苔原'医疗舱（2.5m）

![MKS-'苔原'医疗舱（2.5m）](thumbs/Tundra_MedBay250.png)

| 项 | 值 |
|---|---|
| 成本 | 7000 |
| 质量 | 5t |
| 乘员容量 | 4 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：当您的坎巴拉人遭遇不幸，或是思乡情切时，只需将他们送入医疗舱，您船上的科学家就能帮助他们重拾快乐与健康。此功能仅对舱内的坎巴拉人有效，且会消耗殖民地物资。该医疗舱可容纳4名坎巴拉人接受治疗。

### 功能
2.5m医疗舱，含MedBay选项（耗电+殖民地用品ColonySupplies）；CrewCapacity 4、存电1000。

### 使用场景
基地医疗保障，恢复舱内乘员健康与快乐。

### 注意事项
仅对舱内乘员生效；需殖民地用品；依赖 USI Life Support；描述称可容纳4人。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 68. MKS-'苔原'医疗舱（3.75m）

![MKS-'苔原'医疗舱（3.75m）](thumbs/Tundra_MedBay375.png)

| 项 | 值 |
|---|---|
| 成本 | 21000 |
| 质量 | 15t |
| 乘员容量 | 4 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000) |

**描述**：当您的坎巴拉人遭遇不幸，或是思乡情切时，只需将他们送入医疗舱，您船上的科学家就能帮助他们重拾快乐与健康。此功能仅对舱内的坎巴拉人有效，且会消耗殖民地物资。该医疗舱可容纳12名坎巴拉人接受治疗（原文如此，但实测只能支持4人）。

### 功能
3.75m医疗舱，含MedBay选项；CrewCapacity 4、存电1000。

### 使用场景
更大基地的医疗保障。

### 注意事项
描述称12人但实测约4人（本地化注记）；依赖 USI Life Support；需殖民地用品。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleScienceContainer`、`ModuleCommand`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 69. MKS-'苔原'小型气闸

![MKS-'苔原'小型气闸](thumbs/Tundra_MiniAirlock.png)

| 项 | 值 |
|---|---|
| 成本 | 450 |
| 质量 | 0.15t |
| 乘员容量 | 1 |
| 制造商 | USI-殖民部门 |

**描述**：一个小型气闸模块，适用于 MKS 苔原(Tundra)系列基地建设。

### 功能
小型气闸，仅惯性阻尼，无控制/无存储；CrewCapacity 1。

### 使用场景
苔原基地的小型出入通道。

### 注意事项
纯通道件，不供电不控制。

**包含模块**：`USI_InertialDampener`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 70. MKS-小型桁架

![MKS-小型桁架](thumbs/Tundra_MiniTruss.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 0.25t |
| 制造商 | USI-殖民部门 |

**描述**：一种小型管状结构，可用于连接各种 MKS 模块。支持多种连接方式，包括游侠(Ranger)系列环形连接器、标准1.25m节点、以及适合桁架连接的平滑接口，也可以连接到更大的平面上。

### 功能
小型桁架，多个结构节点，无控制/无存储。

### 使用场景
连接各MKS模块的管状结构，兼容Ranger环形连接器、1.25m节点与平面。

### 注意事项
纯结构件。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 71. MKS-'苔原'多功能枢纽

![MKS-'苔原'多功能枢纽](thumbs/Tundra_MultiHub.png)

| 项 | 值 |
|---|---|
| 成本 | 1500 |
| 质量 | 0.6t |
| 乘员容量 | 1 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(100) |

**描述**：多功能枢纽具有多个连接点，适用于 MKS 游侠(Ranger)和苔原(Tundra)系列模块（包括2.5m和3.75m型）。

### 功能
多功能枢纽，多个结构节点+ModuleCommand；CrewCapacity 1、存电100。

### 使用场景
多方向扩展基地的汇接点，兼容Ranger与苔原2.5/3.75m。

### 注意事项
提供控制需电力，不生产。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`
（另有 2 个）

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 72. MKS-大型桁架

![MKS-大型桁架](thumbs/Tundra_MultiTruss.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 0.5t |
| 制造商 | USI-殖民部门 |

**描述**：一种管状结构，可用于连接各种 MKS 模块。支持多种连接方式，包括游侠(Ranger)系列环形连接器、标准1.25m节点、以及适合桁架连接的平滑接口，也可以连接到更大的平面上。

### 功能
大型桁架，多个结构节点，无控制/无存储。

### 使用场景
大跨度连接各MKS模块。

### 注意事项
纯结构件。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`USI_InertialDampener`、`ModuleCargoPart`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 73. 节点辅助器

![节点辅助器](thumbs/NodeHelper.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.05t |
| 制造商 | USI-殖民部门 |

**描述**：在使用具有动态节点的部件（例如 MKS 苔原(Tundra)模块）时，可以使用该节点来“屏蔽”在建造过程中可能被误选的节点。完成后可将其移除。

### 功能
节点辅助器，用于屏蔽/占位建造时可能误选的动态节点，无其它功能。

### 使用场景
建造苔原等动态节点部件时临时占用节点，完成即可移除。

### 注意事项
非功能件，用完拆除；无资源/控制。

---

## 74. MKS-'苔原'核燃料工厂

![MKS-'苔原'核燃料工厂](thumbs/Tundra_NukeProc.png)

| 项 | 值 |
|---|---|
| 成本 | 93600 |
| 质量 | 3.411t |
| 乘员容量 | 4 |
| 制造商 | USI-生产部门 |
| 可存储 | 电量(1000), 机械(2000), 可回收废料(2000) |

**描述**：核燃料生产和精炼加工厂。该工厂利用高速旋转的机器对铀矿进行离心处理，生产富集铀。同时，还可以利用USI增殖技术重新处理贫化燃料，榨取出其中剩余的每一丝富集铀。该工厂适用于星际作业、航天器、空间站以及地面基地（不含散热器）。请注意，离心机不适用于坎巴拉人的娱乐目的。

### 功能
核燃料工厂，含Centrifuge(沥青铀矿Uraninite→富集铀EnrichedUranium)与Breeder(贫化燃料DepletedFuel→富集铀)配方，带场效应修复；CrewCapacity 4、存机械/回收物/电。

### 使用场景
就地生产富集铀并为反应堆增殖贫化燃料，供PDU/反应堆使用。

### 注意事项
产热需散热（描述明确不含散热器）；技术员(ConverterSkill)在场满效率；持续耗机械与电。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleScienceContainer`、`ModulePowerCoupler`、`USI_ModuleRecycleBin`、`USI_ModuleFieldRepair`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`
（另有 4 个）

**可选配方**（2 种）：离心机、增殖反应堆

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_ModuleFieldRepair`）：

- 按钮：**执行维护**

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

## 75. MKS-'苔原'电力分配单元（2.5m）

![MKS-'苔原'电力分配单元（2.5m）](thumbs/Tundra_PDU.png)

| 项 | 值 |
|---|---|
| 成本 | 30000 |
| 质量 | 6.825t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(24000), 富铀(20), 核废料(20) |

**描述**：该模块配备有长距离电力分配系统，包括大型电池储能装置和一座小型核电站。但不包括散热器。

### 功能
2.5m电力分配单元，核反应堆转换器(富集铀→贫化燃料+氙气+电)、24000电储、电力分配；含ModuleCoreHeat产热。

### 使用场景
中期基地主电源。

### 注意事项
需散热器否则过热停机；补给富集铀、处理贫化燃料。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleCoreHeat`、`ModulePowerCoupler`、`ModuleOverheatDisplay`、`ModulePowerDistributor`、`USI_InertialDampener`、`MKSModule`、`USI_Converter`

**可选配方**（1 种）：核反应堆

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModulePowerDistributor`）：

- 读数：PDU 范围

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 76. MKS-'苔原'电力分配单元（3.75m）

![MKS-'苔原'电力分配单元（3.75m）](thumbs/Tundra_PDU_375.png)

| 项 | 值 |
|---|---|
| 成本 | 101250 |
| 质量 | 23t |
| 乘员容量 | 4 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(81000), 富铀(68), 核废料(68) |

**描述**：该模块配备有长距离电力分配系统，包括大型电池储能装置和一座小型核电站。但不包括散热器。

### 功能
3.75m电力分配单元，更大型反应堆、81000电储、富集铀68。

### 使用场景
后期大基地主电源。

### 注意事项
产热更大需更强散热；补给富集铀、处理贫化燃料。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleCoreHeat`、`ModulePowerCoupler`、`ModuleOverheatDisplay`、`ModulePowerDistributor`、`USI_InertialDampener`、`MKSModule`、`USI_Converter`

**可选配方**（1 种）：核反应堆

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModulePowerDistributor`）：

- 读数：PDU 范围

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 77. MKS-'苔原'先遣+物资补给模块（2.5m）

![MKS-'苔原'先遣+物资补给模块（2.5m）](thumbs/Tundra_PioneerLC.png)

| 项 | 值 |
|---|---|
| 成本 | 24000 |
| 质量 | 1.6t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), 机械(400), 可回收废料(400), TransportCredits(100000) |

**描述**：作为长期殖民地的首批组建模块之一，先遣模块具备本地物资补给能力、基础训练设施、生命维持资源回收设施、KerbNet 接入功能，以及用于外星建造的勘测站功能。包含物资补给系统，使飞船（以及直接连接在其上的物资仓库）能够参与行星物资调配，从行星库存中取用或储存物资。

### 功能
先遣+物资补给模块，含Recycler、物流传送(TransportCredits)、KerbNet、Konstruction工头/助手、行星/轨道物流、资源勘测、殖民奖励；CrewCapacity 2、存机械400/回收物400/电/物流点100000。

### 使用场景
中期基地的开拓核心兼物流枢纽，一站集补给、建造、物流。

### 注意事项
回收依赖 USI Life Support；物流点需材料转化；需外部供电。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleProbeControlPoint`、`ModulePowerCoupler`、`ModuleKerbNetAccess`、`ModuleExperienceManagement`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`ModulePlanetaryLogistics`、`ModuleResourceDistributor`、`ModuleColonyRewards`
（另有 5 个）

**可选配方**（1 种）：物流传送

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

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 78. MKS-'苔原'先遣+物资补给模块（3.75m）

![MKS-'苔原'先遣+物资补给模块（3.75m）](thumbs/Tundra_Pioneer_375.png)

| 项 | 值 |
|---|---|
| 成本 | 81000 |
| 质量 | 5.4t |
| 乘员容量 | 4 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), 机械(1350), 可回收废料(1350), TransportCredits(337525) |

**描述**：作为长期殖民地的首批组建模块之一，先遣模块具备本地物资补给能力、基础训练设施、生命维持资源回收设施、KerbNet 接入功能，以及用于外星建造的勘测站功能。包含物资补给系统，使飞船（以及直接连接在其上的物资仓库）能够参与行星物资调配，从行星库存中取用或储存物资。

### 功能
3.75m先遣+补给模块，同PioneerLC但更大（物流点337525、机械1350、Recycler可容13）；CrewCapacity 4。

### 使用场景
后期大型基地的开拓兼物流核心。

### 注意事项
回收依赖 USI Life Support；需外部供电；物流点需材料转化。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleProbeControlPoint`、`ModulePowerCoupler`、`ModuleKerbNetAccess`、`ModuleExperienceManagement`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`ModulePlanetaryLogistics`
（另有 7 个）

**可选配方**（1 种）：物流传送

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

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 79. MKS-'苔原'回收再生模块

![MKS-'苔原'回收再生模块](thumbs/Tundra_RecyclingPlant.png)

| 项 | 值 |
|---|---|
| 成本 | 56410 |
| 质量 | 3.416t |
| 乘员容量 | 4 |
| 制造商 | USI-生产部门 |
| 可存储 | 电量(1000), 机械(2000), 可回收废料(2000) |

**描述**：一个大型移动式回收工厂，能够接收损坏的部件和其他可回收物，并回收其中一部分原材料。

### 功能
回收再生模块，USI_Converter再回收(回收物Recyclables→金属Metals/化学品Chemicals/聚合物Polymers)；CrewCapacity 4、存机械2000/回收物2000/电1000。

### 使用场景
处理损坏部件与可回收物，回收部分原材料。

### 注意事项
只回收不精炼；持续耗机械与电。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModulePowerCoupler`、`ModuleScienceContainer`、`USI_InertialDampener`、`MKSModule`、`USI_Converter`

**可选配方**（1 种）：回收

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 80. MKS-'苔原'精炼工厂

![MKS-'苔原'精炼工厂](thumbs/Tundra_Refinery.png)

| 项 | 值 |
|---|---|
| 成本 | 55620 |
| 质量 | 3.420t |
| 乘员容量 | 4 |
| 制造商 | USI-生产部门 |
| 可存储 | 电量(1000), 机械(2000), 可回收废料(2000) |

**描述**：一个旨在支持工业化规模外太空资源开采的大型精炼厂，配备三个可配置舱室，可将各种资源精炼成有用产品。

### 功能
精炼工厂，含Metals/Polymers/Chemicals/Silicon/RefinedExotics五配方、三个可配置舱；CrewCapacity 4、存机械2000/回收物2000/电；MKS效率4.48。

### 使用场景
中期基地把矿产精炼成金属/聚合物/化学品/硅/精炼奇异矿物。

### 注意事项
技术员(ConverterSkill)满效率；持续耗机械与电；多配方需对应原料。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleScienceContainer`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_SwappableBay`
（另有 4 个）

**可选配方**（5 种）：金属、聚合物、化学制品、硅、精炼奇异矿物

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

---

## 81. MKS-'苔原'工业级表层筛分机

![MKS-'苔原'工业级表层筛分机](thumbs/Tundra_RegSifter.png)

| 项 | 值 |
|---|---|
| 成本 | 56410 |
| 质量 | 3.457t |
| 乘员容量 | 4 |
| 制造商 | USI-生产部门 |
| 可存储 | 电量(1000), 机械(2000), 可回收废料(2000) |

**描述**：这个工业级筛分机旨在接收大量泥土并提取其中的有用成分，重新定义了“资源开采”的含义。

### 功能
工业级表层筛分机，含Sifter(污垢Dirt)与LodeHarvester(ResourceLode)批量配方；CrewCapacity 4、存机械2000/回收物2000/电。

### 使用场景
大规模筛土取有用成分。

### 注意事项
只能筛含量>1%资源；地质学家(GeologySkill)在场更佳；耗电与机械大。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleScienceContainer`、`ModulePowerCoupler`、`USI_InertialDampener`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Converter`

**可选配方**（2 种）：筛分器、矿石采集器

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

---

## 82. MKS-'苔原'移动式车间（2.5m）

![MKS-'苔原'移动式车间（2.5m）](thumbs/Tundra_Workshop250.png)

| 项 | 值 |
|---|---|
| 成本 | 26200 |
| 质量 | 1.410t |
| 乘员容量 | 2 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(1000), 材料套装(200), 机械(500), 可回收废料(500), 专业零件(200) |

**描述**：这个车间模块适用于小规模制造。当与更大的MKS制造模块结合使用时，还可以帮助提高效率。

### 功能
移动式车间，含MaterialKits/Machinery两配方，带车间效率增幅(3.855)、自动维修、Konstruction工头/助手、回收桶；CrewCapacity 2、存材料套装/专业零件/机械/回收物/电。

### 使用场景
中期小规模制造与维修。

### 注意事项
与更大MKS制造模块组合增效；持续耗机械与电；技术员更佳。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModulePowerCoupler`、`ModuleColorChanger`、`ModuleAutoRepairer`、`USI_InertialDampener`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`USI_ModuleRecycleBin`、`MKSModule`、`USI_SwapController`
（另有 2 个）

**可选配方**（3 种）：材料套装、机械、[车间]

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`ModuleKonstructionForeman`）：

- 按钮：**启用建造系统**

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 83. '擎天神'载人大型采矿机

!['擎天神'载人大型采矿机](thumbs/ATLAS_Harvester_Lg.png)

| 项 | 值 |
|---|---|
| 成本 | 354000 |
| 质量 | 131t |
| 制造商 | 暗影太空工业（USI） |

**描述**：自动化行星资源开采的终极解决方案。擎天神(Atlas)采矿机配备旋转铲斗和粉碎机，可以大量开采资源，满足您最宏大的建设项目的材料需求。

### 功能
载人大型采矿机，15种资源可切换，带工程师专业加成；质量约131t。

### 使用场景
后期大规模资源开采。

### 注意事项
需工程师在场享加成；产热大需散热；质量约131t，运输困难。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 84. '擎天神'自动化大型采矿机

!['擎天神'自动化大型采矿机](thumbs/ATLAS_Harvester_Lg_a.png)

| 项 | 值 |
|---|---|
| 成本 | 354000 |
| 质量 | 131t |
| 制造商 | 暗影太空工业（USI） |

**描述**：自动化行星资源开采的终极解决方案。擎天神(Atlas)采矿机配备旋转铲斗和粉碎机，可以大量开采资源，满足您最宏大的建设项目的材料需求。

### 功能
自动化大型采矿机，15种资源可切换、无人运行、无专业加成；质量约131t。

### 使用场景
大规模无人采矿。

### 注意事项
产量低于载人版；产热大需散热；质量约131t。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 85. '擎天神'载人小型采矿机

!['擎天神'载人小型采矿机](thumbs/ATLAS_Harvester_Sm.png)

| 项 | 值 |
|---|---|
| 成本 | 45040 |
| 质量 | 32.75t |
| 制造商 | 暗影太空工业（USI） |

**描述**：自动化行星资源开采的终极解决方案。擎天神(Atlas)采矿机配备旋转铲斗和粉碎机，可以大量开采资源，满足您最宏大的建设项目的材料需求。

### 功能
载人小型采矿机，含USI_Harvester+15种HarvesterSwapOption(污垢/石膏/矿产/基质/金属矿/水/水合物/沥青铀矿/稀有金属/奇异矿物/硅酸盐/石头/矿物Ore/Karbonite/Karborundum)，带ModuleCoreHeat与动画组；含工程师专业加成(SpecialistEfficiencyFactor 0.2)。

### 使用场景
就地开采各类行星资源供精炼/农业链。

### 注意事项
载人版需工程师在场才享专业加成；开采产热需散热；质量约32.75t，不可展开。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 86. '擎天神'自动化小型采矿机

!['擎天神'自动化小型采矿机](thumbs/ATLAS_Harvester_Sm_a.png)

| 项 | 值 |
|---|---|
| 成本 | 45040 |
| 质量 | 32.75t |
| 制造商 | 暗影太空工业（USI） |

**描述**：自动化行星资源开采的终极解决方案。擎天神(Atlas)采矿机配备旋转铲斗和粉碎机，可以大量开采资源，满足您最宏大的建设项目的材料需求。

### 功能
自动化小型采矿机，同样15种资源可切换，去除专业加成字段，可无人自动运行。

### 使用场景
无人值守的自动化采矿点。

### 注意事项
无工程师专业加成，产量低于载人版；开采产热需散热；质量约32.75t。

**包含模块**：`ModuleAnimationGroup`、`ModuleOverheatDisplay`、`ModuleCoreHeat`、`MKSModule`、`USI_SwapController`、`USI_SwappableBay`、`USI_Harvester`

**可选配方**（13 种）：污垢、石膏、矿产(Minerals)、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

**右键菜单**（`MKSModule`）：

- 读数：效率调节

**右键菜单**（`USI_SwappableBay`）：

- 读数：配方：
- 按钮：**B1：安装 [无]**
- 按钮：**B1：下一个配置**
- 按钮：**B1：上一个配置**

---

## 87. MKS-'擎天神'工厂（10m）

![MKS-'擎天神'工厂（10m）](thumbs/Atlas_Factory_10m.png)

| 项 | 值 |
|---|---|
| 成本 | 227440 |
| 质量 | 52.0t |
| 乘员容量 | 12 |
| 制造商 | USI-生产部门 |
| 可存储 | 电量(12000), 机械(8000), 可回收废料(8000), TransportCredits(100000) |

**描述**：一个外太空制造工厂，能够生产各种成品。

### 功能
10m巨型工厂，含19种配方(ColonySupplies/Fertilizer/LFO/LiquidFuel/Machinery/MaterialKits/MonoPropellant/Recycling/SpecializedParts/TransportCredits/Water/Alloys/Electronics/Prototypes/Robotics/Synthetics等)、6个可切换工位；CrewCapacity 12、存电12000/机械8000/回收物/物流点100000；MKS效率18。

### 使用场景
后期巨型殖民地的成品制造中心，几乎可产全部高级产品。

### 注意事项
体量巨大需重型发射/轨道建造，不可展开；技术员(ConverterSkill)满效率；持续耗机械与电。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleProbeControlPoint`
（另有 25 个）

**可选配方**（13 种）：殖民地用品、肥料(石膏)、肥料(矿产Mineral)、液体燃料/氧化剂、液体燃料、机械、材料套装、单组元推进剂、回收、专业零件
…共 13 种

**右键菜单**（`ModuleColonyRewards`）：

- 按钮：**查看殖民地奖励**

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModuleResourceSurveyor`）：

- 按钮：**扫描资源矿脉**

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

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

## 88. MKS-'擎天神'工厂（20m）

![MKS-'擎天神'工厂（20m）](thumbs/Atlas_Factory_20m.png)

| 项 | 值 |
|---|---|
| 成本 | 1722000 |
| 质量 | 421.5t |
| 乘员容量 | 96 |
| 制造商 | USI-生产部门 |
| 可存储 | 电量(96000), 机械(60000), 可回收废料(60000), TransportCredits(1e+06) |

**描述**：一个外太空制造工厂，能够生产各种成品。

### 功能
20m巨型工厂，配方同10m版；CrewCapacity 96、存电96000/机械60000/回收物/物流点1000000；MKS效率144。

### 使用场景
后期超大型殖民地的制造枢纽。

### 注意事项
体量极大需轨道建造；不可展开；技术员满效率；持续耗机械与电。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleProbeControlPoint`
（另有 25 个）

**可选配方**（13 种）：殖民地用品、肥料(石膏)、肥料(矿产Mineral)、液体燃料/氧化剂、液体燃料、机械、材料套装、单组元推进剂、回收、专业零件
…共 13 种

**右键菜单**（`ModuleColonyRewards`）：

- 按钮：**查看殖民地奖励**

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModuleResourceSurveyor`）：

- 按钮：**扫描资源矿脉**

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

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

## 89. MKS-'擎天神'农业模块（10m）

![MKS-'擎天神'农业模块（10m）](thumbs/Atlas_Farm_10m.png)

| 项 | 值 |
|---|---|
| 成本 | 80815 |
| 质量 | 24.223t |
| 乘员容量 | 12 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(12000), 机械(2000), 有机物(100), 可回收废料(2000) |

**描述**：此模块为您的殖民地带来了更先进的农业技术。

### 功能
10m巨型农场，5农业配方(Agroponics/CultivateByS·D/AgricultureByS·D)；CrewCapacity 12、存电12000/机械2000/有机物100/回收物；MKS效率18(ScienceBoost)。

### 使用场景
后期巨型殖民地规模化食物与有机物生产。

### 注意事项
生物学家/农业专家在场满效率；持续耗肥料、水与机械；不可展开。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleProbeControlPoint`
（另有 24 个）

**可选配方**（5 种）：有机农业(污垢)、有机农业(基质)、空气种植、耕种(污垢)、耕种(基质)

**右键菜单**（`ModuleColonyRewards`）：

- 按钮：**查看殖民地奖励**

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModuleResourceSurveyor`）：

- 按钮：**扫描资源矿脉**

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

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

## 90. MKS-'擎天神'农业模块（20m）

![MKS-'擎天神'农业模块（20m）](thumbs/Atlas_Farm_20m.png)

| 项 | 值 |
|---|---|
| 成本 | 503055 |
| 质量 | 155.915t |
| 乘员容量 | 96 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(96000), 机械(10000), 有机物(100), 可回收废料(10000) |

**描述**：此模块为您的殖民地带来了更先进的农业技术。

### 功能
20m巨型农场，5农业配方同上；CrewCapacity 96、存电96000/机械10000/有机物100/回收物；MKS效率144(ScienceBoost)。

### 使用场景
后期超大型殖民地农业生产。

### 注意事项
生物学家/农业专家在场满效率；耗料耗电大；不可展开。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleProbeControlPoint`
（另有 24 个）

**可选配方**（5 种）：有机农业(污垢)、有机农业(基质)、空气种植、耕种(污垢)、耕种(基质)

**右键菜单**（`ModuleColonyRewards`）：

- 按钮：**查看殖民地奖励**

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModuleResourceSurveyor`）：

- 按钮：**扫描资源矿脉**

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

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

## 91. MKS-'擎天神'坎巴拉太空家园（10m）

![MKS-'擎天神'坎巴拉太空家园（10m）](thumbs/Atlas_Kerbitat_10m.png)

| 项 | 值 |
|---|---|
| 成本 | 35165 |
| 质量 | 24.223t |
| 乘员容量 | 12 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(12000) |

**描述**：MKS 坎巴拉太空家园作为乘员支持模块，可以配置为维生循环系统、乘员宿舍，也可以配备娱乐和锻炼功能，让您的坎巴拉人居住环境更加舒适。

### 功能
10m巨型太空家园，含再循环/水净化/居住(HabMultiply 1.45、HabMonths 35月)/LivingModule/MedBay/殖民地生育(KolonyGrowth)；CrewCapacity 12、存电12000；MKS效率18(RepBoost)。

### 使用场景
后期巨型殖民地的居住与生命维持核心。

### 注意事项
依赖 USI Life Support；不可展开、体量巨大需重型发射；持续耗机械/水/殖民地用品。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleProbeControlPoint`
（另有 11 个）

**右键菜单**（`ModuleColonyRewards`）：

- 按钮：**查看殖民地奖励**

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModuleResourceSurveyor`）：

- 按钮：**扫描资源矿脉**

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

## 92. MKS-'擎天神'坎巴拉太空家园（20m）

![MKS-'擎天神'坎巴拉太空家园（20m）](thumbs/Atlas_Kerbitat_20m.png)

| 项 | 值 |
|---|---|
| 成本 | 275005 |
| 质量 | 155.915t |
| 乘员容量 | 96 |
| 制造商 | USI-殖民部门 |
| 可存储 | 电量(96000) |

**描述**：MKS 坎巴拉太空家园作为乘员支持模块，可以配置为维生循环系统、乘员宿舍，也可以配备娱乐和锻炼功能，让您的坎巴拉人居住环境更加舒适。

### 功能
20m巨型太空家园，HabMultiply 1.7、HabMonths 332.5月，其余同上；CrewCapacity 96、存电96000；MKS效率144(RepBoost)。

### 使用场景
超大型殖民地的核心居住模块。

### 注意事项
依赖 USI Life Support；不可展开；持续耗机械/水/殖民地用品。

**包含模块**：`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleStructuralNode`、`ModuleCommand`、`ModuleProbeControlPoint`
（另有 11 个）

**右键菜单**（`ModuleColonyRewards`）：

- 按钮：**查看殖民地奖励**

**右键菜单**（`ModuleOrbitalLogistics`）：

- 读数：可用传输积分
- 按钮：**轨道物流**

**右键菜单**（`ModulePowerCoupler`）：

- 读数：电力耦合器

**右键菜单**（`ModuleResourceSurveyor`）：

- 按钮：**扫描资源矿脉**

**右键菜单**（`ModuleWeightDistributor`）：

- 按钮：**关闭重量转移**
- 按钮：**启用重量转移**

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

**右键菜单**（`MKSModule`）：

- 读数：效率调节

---

