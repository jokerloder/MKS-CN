# Karibou — 远征漫游车

> 本页由 cfg 自动生成，数值取自游戏内配置。

Karibou 系列是双人/四人级远征漫游车模块。

**共 18 个部件**

---

## 01. Karibou 转接板

![Karibou 转接板](thumbs/KER_Adapter.png)

| 项 | 值 |
|---|---|
| 成本 | 2000 |
| 质量 | 0.5t |
| 制造商 | USI-载具部门 |

**描述**：用于驯鹿(Karibou)远征漫游车的 2.5m 转接板，带一体化着陆支柱和少量存储空间。

### 功能
Karibou 2.5m 转接板，带可展开着陆支柱（USIAnimation Deploy），内置 FS 燃料切换（默认 LFO 225/275）与 ResourceWarehouse、RecycleBin，干重 0.5t。

### 使用场景
把 Karibou 漫游车与 2.5m 标准部件连接的过渡件，兼作小型储罐。

### 注意事项
默认装 LFO，可切到水/化学品/护根/补给等多种资源；储量为该 2.5m 级的最小档。

**包含模块**：`USIAnimation`、`FStextureSwitch2`、`FSfuelSwitch`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 02. Karibou 货舱

![Karibou 货舱](thumbs/KER_CargoBay.png)

| 项 | 值 |
|---|---|
| 成本 | 4000 |
| 质量 | 2.5t |
| 制造商 | USI-载具部门 |

**描述**：为驯鹿(Karibou)远征漫游车设计的大型货舱。配有可展开坡道和充足的安装点。

### 功能
Karibou 大型货舱，带可展开坡道（USIAnimation Deploy）与多个内部/顶部安装点，干重 2.5t，无自带资源。

### 使用场景
运输大件货物/载荷，作为漫游车货舱，坡道便于装卸。

### 注意事项
本身不储资源，需另装货箱/储罐；坡道展开前不便上下货。

**包含模块**：`USIAnimation`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 03. Karibou 货箱

![Karibou 货箱](thumbs/KER_Crate.png)

| 项 | 值 |
|---|---|
| 成本 | 1000 |
| 质量 | 0.4t |
| 制造商 | USI-载具部门 |

**描述**：为驯鹿(Karibou)远征漫游车设计的扁平储物箱，也可作为低矮的径向载荷使用。

### 功能
Karibou 扁平储物箱，FS 燃料切换支持 28 种资源（每种 2500，如 Supplies 2500），带 Warehouse 与 RecycleBin，干重 0.4t。

### 使用场景
漫游车/前哨的通用小储箱，可作低矮径向载荷。

### 注意事项
单资源固定 2500 上限，初始为空；切换资源前注意存量处理。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`

---

## 04. Karibou 乘员舱

![Karibou 乘员舱](thumbs/KER_CrewCab.png)

| 项 | 值 |
|---|---|
| 成本 | 2500 |
| 质量 | 3t |
| 乘员容量 | 4 |
| 制造商 | USI-载具部门 |
| 可存储 | 补给(500), 护根(500), 电量(150) |

**描述**：这个强化乘员舱能让四名坎巴拉人还算舒适地待着。

### 功能
Karibou 强化乘员舱，CrewCapacity=4、vesselType=Rover，含乘员报告实验；接 USILifeSupport 时提供可居 BaseKerbalMonths=21、影响 4 人、耗电 0.525/s，并储 500 补给/500 护根、150 电。

### 使用场景
4 人远征漫游车/移动基地的居住核心，提供较长可居时间。

### 注意事项
21 乘员月按 4 人分摊，超 4 人递减；需供电维持可居模块运转。

**包含模块**：`ModuleScienceExperiment`、`ModuleScienceContainer`、`USIAnimation`、`ModuleColorChanger`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 05. Karibou 平板轮舱

![Karibou 平板轮舱](thumbs/KER_FlatBed.png)

| 项 | 值 |
|---|---|
| 成本 | 2500 |
| 质量 | 1.25t |
| 制造商 | USI-载具部门 |

**描述**：驯鹿(Karibou)大型轮舱的平板版本，尤其适合安装不规则或笨重的部件以便运输。

### 功能
Karibou 平板轮舱，带 10 个 bed 安装节点与左右轮节点、可展开动画，干重 1.25t，无自带资源。

### 使用场景
作为底盘承载不规则/笨重部件（大型设备、货箱）运输。

### 注意事项
纯结构件，需自行加装轮子/储罐/设备。

**包含模块**：`USIAnimation`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 06. Karibou UKS 多向枢纽

![Karibou UKS 多向枢纽](thumbs/KER_Hub.png)

| 项 | 值 |
|---|---|
| 成本 | 11650 |
| 质量 | 1.5t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(400), 机械(500), 补给(500), 护根(500) |

**描述**：用于驯鹿(Karibou)远征漫游车的模块，可安装标准 MKS Mark-V 模块，也可用于空间站。

### 功能
Karibou UKS 多向枢纽，可安装 MKS Mark-V 标准模块，带 Warehouse、RecycleBin，储 400 电、500 Machinery、500 补给、500 护根，干重 1.5t。

### 使用场景
把漫游车扩展成可对接 MKS 模块的移动基地核心/空间站节点。

### 注意事项
Machinery 用于 MKS 设备维护；多向节点多，装配时注意朝向。

**包含模块**：`USIAnimation`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 07. Karibou 储物箱

![Karibou 储物箱](thumbs/KER_INVCrate.png)

| 项 | 值 |
|---|---|
| 成本 | 1000 |
| 质量 | 0.4t |
| 制造商 | USI-载具部门 |

**描述**：为驯鹿(Karibou)远征漫游车设计的扁平储物箱，也可作为低矮的径向载荷使用。

### 功能
Karibou 储物箱（库存型），ModuleInventoryPart 提供 24 个槽位、packedVolumeLimit=2500，干重 0.4t。

### 使用场景
存放 KIS/KSP 可搬物件（工具、部件）的仓库。

### 注意事项
只存库存物件、不存资源，与 KER_Crate（资源箱）用途不同。

**包含模块**：`ModuleInventoryPart`

---

## 08. Karibou 客舱

![Karibou 客舱](thumbs/KER_PassengerCab.png)

| 项 | 值 |
|---|---|
| 成本 | 2500 |
| 质量 | 3t |
| 乘员容量 | 10 |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(150), 补给(500), 护根(500) |

**描述**：一些会计在核算登月任务的数字时，纳闷为什么短途飞行需要那么多电视。于是比尔拆掉了一台，装上了座椅。现在它能装“宰”更多坎巴拉人，尽管有人抱怨这简直是“沙丁鱼罐头”。

### 功能
Karibou 客舱，CrewCapacity=10（本身无可居模块）、vesselType=Rover，储 150 电/500 补给/500 护根，干重 3t。

### 使用场景
大批人员短途转运（如从着陆点到基地）。

### 注意事项
10 人挤一舱、长住舒适度差，且无可居加成，需另配居住舱。

**包含模块**：`USIAnimation`、`ModuleColorChanger`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 09. Karibou 控制模块

![Karibou 控制模块](thumbs/KER_RCSBlock.png)

| 项 | 值 |
|---|---|
| 成本 | 2000 |
| 质量 | 0.8t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(1000), 单组元推进剂(500) |

**描述**：2.5m 直列式控制模块，配有反作用轮和高推力 RCS 模块。

### 功能
Karibou 2.5m 直列控制模块，反作用轮 30 扭矩、RCS 推力 5（单组元），储 500 MonoPropellant、1000 电，干重 0.8t。

### 使用场景
给大型漫游车/VTOL 提供强姿态控制与 RCS 平移。

### 注意事项
RCS 耗单组元燃料需储备；反作用轮耗电 0.6/s。

**包含模块**：`ModuleReactionWheel`、`ModuleRCS`

---

## 10. Karibou 径向探针

![Karibou 径向探针](thumbs/KER_RadialProbe.png)

| 项 | 值 |
|---|---|
| 成本 | 1500 |
| 质量 | 0.1t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(10) |

**描述**：专门用于辅助对准 VTOL 飞行器（例如驯鹿(Karibou)漫游车）的小型径向探针。

### 功能
Karibou 径向探针，ModuleCommand(minCrew 0)、0.3 扭矩反应轮、SAS、内置天线，储 10 电，vesselType=Probe，干重 0.1t。

### 使用场景
为 VTOL/漫游车提供无人控制与姿态辅助对正。

### 注意事项
电力仅 10，长时间无人操控需外部供电；控制力矩小，主要作辅助。

**包含模块**：`ModuleCommand`、`ModuleReactionWheel`、`ModuleDataTransmitter`

---

## 11. Karibou 远征漫游车

![Karibou 远征漫游车](thumbs/KER_RoverCab.png)

| 项 | 值 |
|---|---|
| 成本 | 4500 |
| 质量 | 3t |
| 乘员容量 | 3 |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(500), 补给(500), 护根(500) |

**描述**：驯鹿(Karibou)远征漫游车是一款强化、长程漫游车，能运货、探索并执行常规建造任务。

### 功能
Karibou 远征漫游车驾驶舱，ModuleCommand(minCrew 1)、CrewCapacity=3、15 扭矩反应轮、乘员报告、资源分配器与天线；接 USILifeSupport 时可居 BaseKerbalMonths=1，储 500 电/500 补给/500 护根，干重 3t。

### 使用场景
漫游车中枢驾驶舱，集操控、科研、通信与基础居住。

### 注意事项
需至少 1 名驾驶员；可居仅 1 乘员月，长住仍需专门居住模块。

**包含模块**：`ModuleCommand`、`ModuleReactionWheel`、`ModuleScienceExperiment`、`ModuleScienceContainer`、`USIAnimation`、`ModuleColorChanger`、`FlagDecal`、`FlagDecal`、`ModuleDataTransmitter`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 12. Karibou S.A.B.R.E. 引擎

![Karibou S.A.B.R.E. 引擎](thumbs/KER_SABRE.png)

| 项 | 值 |
|---|---|
| 成本 | 6000 |
| 质量 | 3t |
| 制造商 | USI-载具部门 |
| 可存储 | 进气(2) |

**描述**：可径向安装的 S.A.B.R.E. 引擎。

### 功能
Karibou 可径向安装 S.A.B.R.E. 引擎，双模式：吸气 175kN（大气 ISP 3200）、闭循环 300kN（真空 ISP 305），带 10° 矢量与进气道，干重 3t。

### 使用场景
给漫游车/飞行器提供大气内喷气+真空火箭两用动力，节省氧化剂。

### 注意事项
吸气模式需大气含氧，高空/真空须切闭循环耗氧化剂；heatProduction 高，注意散热。

**包含模块**：`MultiModeEngine`、`ModuleEnginesFX`、`ModuleEnginesFX`、`ModuleGimbal`、`ModuleSurfaceFX`、`ModuleSurfaceFX`、`ModuleResourceIntake`

---

## 13. 可展开应急庇护所

![可展开应急庇护所](thumbs/KER_Shelter.png)

| 项 | 值 |
|---|---|
| 成本 | 2500 |
| 质量 | .24t |
| 乘员容量 | 0 |
| 制造商 | USI-载具部门 |

**描述**：这个应急庇护所可为两名坎巴拉人提供充足空间，适合短期任务或行星表面的应急居住。

### 功能
可展开应急庇护所，充气后 CrewCapacity=2（USIAnimation inflatable），接 USILifeSupport 时可居 BaseKerbalMonths=1.2，干重仅 0.24t。

### 使用场景
行星表面短期任务/应急居住，或给漫游车临时加 2 个床位。

### 注意事项
必须完全充气才提供乘员位与可居；基础 CrewCapacity=0。

**包含模块**：`ModuleColorChanger`、`USIAnimation`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 14. Karibou 货罐

![Karibou 货罐](thumbs/KER_Tank.png)

| 项 | 值 |
|---|---|
| 成本 | 1000 |
| 质量 | 0.4t |
| 制造商 | USI-载具部门 |

**描述**：为驯鹿(Karibou)远征漫游车设计的扁平储罐，也可作为低矮的径向载荷使用。

### 功能
Karibou 扁平货罐，FS 燃料切换 8 种（LFO 225/275、水/化学品/护根各 2500、LH2 25000、LiquidFuel/MonoProp/Oxidizer 各 500），带 Warehouse，干重 0.4t。

### 使用场景
漫游车的通用燃料/资源储罐，可作低矮径向载荷。

### 注意事项
仅 8 种资源可选，容量按资源差异极大（LH2 远大于其它），初始为空。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`

---

## 15. Karibou VTOL 引擎

![Karibou VTOL 引擎](thumbs/KER_VTOL.png)

| 项 | 值 |
|---|---|
| 成本 | 2500 |
| 质量 | 3t |
| 制造商 | USI-载具部门 |
| 可存储 | 液体燃料(180), 氧化剂(220), 电量, 单组元推进剂 |

**描述**：重型双联 VTOL 引擎，用于辅助驯鹿(Karibou)远征漫游车着陆。一体化设计。

### 功能
Karibou 重型双联 VTOL 引擎，单台 250kN、双喷管各 20° 矢量，附 2 个 ModuleAlternator 各产 12 电/秒与 12 单组元/秒，自带 180 LF/220 Ox，干重 3t。

### 使用场景
辅助 Karibou 漫游车垂直着陆/短距起降。

### 注意事项
大气 ISP 345→海平面 125，消耗大；同时产单组元与电，可作应急电源。

**包含模块**：`ModuleAlternator`、`ModuleAlternator`、`ModuleEngines`、`ModuleGimbal`、`ModuleGimbal`

---

## 16. Karibou 轮式储物柜

![Karibou 轮式储物柜](thumbs/KER_WheelBay.png)

| 项 | 值 |
|---|---|
| 成本 | 2500 |
| 质量 | 2t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(1000) |

**描述**：这个轮舱有插槽，可以为你的驯鹿(Karibou)漫游车添加轮子，大型电池组，以及存储资源和其他物品的空间。

### 功能
Karibou 轮式储物柜，带左右轮节点与可展开动画，FS 燃料切换（默认满 10000 补给，另有多种资源），储 1000 电，带 Warehouse、RecycleBin，干重 2t。

### 使用场景
既是挂轮子的轮舱又是大容量储箱，适合远征漫游车底盘。

### 注意事项
默认初始补给 10000，切换资源会占用容量；轮节点需另装 KER_Wheel。

**包含模块**：`USIAnimation`、`FStextureSwitch2`、`FSfuelSwitch`

**右键菜单**（`USIAnimation`）：

- 读数：已展开
- 按钮：**展开**
- 按钮：**收回**

**动作组**（`USIAnimation`）：Deploy Module、Retract Module、Toggle Module

---

## 17. Karibou 轮式储物舱（short）

![Karibou 轮式储物舱（short）](thumbs/KER_WheelBay_Short.png)

| 项 | 值 |
|---|---|
| 成本 | 2000 |
| 质量 | 1t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(1000) |

**描述**：这个轮舱有插槽，可以为你的驯鹿(Karibou)漫游车添加轮子，大型电池组，以及存储资源和其他物品的空间。

### 功能
Karibou 轮式储物舱（短款），带轮节点与可展开动画，FS 燃料切换（默认 5000 补给），储 1000 电，带 Warehouse、RecycleBin，干重 1t。

### 使用场景
短轴距/紧凑漫游车的轮舱兼储箱。

### 注意事项
容量约为长款一半；同样需另装轮子。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`

---

## 18. Karibou 模块化轮胎

![Karibou 模块化轮胎](thumbs/KER_Wheel_01.png)

| 项 | 值 |
|---|---|
| 成本 | 500 |
| 质量 | 0.05t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量 |

**描述**：一个可折叠的轮子，设计与驯鹿(Karibou)探险漫游者集成。

### 功能
Karibou 模块化可折叠轮胎，轮径 0.45、悬架行程 0.125、最高 37m/s、电机耗电 3.5/s、带转向与刹车、可收放（Deploy），干重 0.05t。

### 使用场景
Karibou 漫游车的标准驱动轮，装于轮舱/车架轮节点。

### 注意事项
耗电 3.5/s 需电池/发电支持；收放需电力动作。

**包含模块**：`ModuleWheelBase`、`ModuleWheelSuspension`、`ModuleWheelSteering`、`ModuleWheelMotor`、`ModuleWheelBrakes`、`FXModuleLookAtConstraint`、`ModuleWheelDeployment`

---

