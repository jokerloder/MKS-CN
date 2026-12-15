# Konstruction — 建造部件

> 本页由 cfg 自动生成，数值取自游戏内配置。

建造系统：船厂、建造机、PAL 机械、焊接端口。

**共 24 个部件**

---

## 01. KS-250-O建造者-轨道造船厂

![KS-250-O建造者-轨道造船厂](thumbs/Konstruction_Orbital_Shipyard_250.png)

| 项 | 值 |
|---|---|
| 成本 | 56410 |
| 质量 | 8t |
| 乘员容量 | 1 |
| 制造商 | USI-建造部门 |

**描述**：用于在轨道上建造中小型飞船的轨道造船厂。

### 功能
轨道造船厂：OrbitalKonstructorModule 在轨道建造飞船，ModuleKonFabricator（massLimit 10、volLimit 600）制造部件，ModuleInventoryPart 提供 12 格/1200L 库存，ModuleDekonstructor 以 0.8 比例拆解返还，并带 KonstructionForeman/Helper（建造点数 10）；部署需消耗 MaterialKits 4000。

### 使用场景
空间站/轨道船坞的总装阶段：先用货运把 MaterialKits 等材料送上轨道，再现场建造中小型飞船与部件，可与材料仓库、物流消耗器配合补料。

### 注意事项
必须处于 ORBITING 状态，且 200m（KEEPOUT_ZONE_RADIUS）内不得有其他飞船；建造要求船上有工程师（Engineer），材料不足或无空余库存槽会报错；本体质量 8t。

**包含模块**：`OrbitalKonstructorModule`、`ModuleKonFabricator`、`ModuleInventoryPart`、`ModuleDekonstructor`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`USI_BasicDeployableModule`、`USI_DeployableMeshModule`、`USI_DeployableMeshModule`、`USI_DeployableMeshModule`、`USI_DeployableMeshModule`、`USI_DeployableMeshModule`

**右键菜单**（`ModuleKonFabricator`）：

- 按钮：**建造机**

**右键菜单**（`ModuleDekonstructor`）：

- 按钮：**拆解回收**

**右键菜单**（`ModuleKonstructionForeman`）：

- 按钮：**启用建造系统**

---

## 02. KS-500-O建造者-轨道造船厂

![KS-500-O建造者-轨道造船厂](thumbs/Konstruction_Orbital_Shipyard_500.png)

| 项 | 值 |
|---|---|
| 成本 | 56410 |
| 质量 | 53t |
| 乘员容量 | 1 |
| 制造商 | USI-建造部门 |

**描述**：可建造任意尺寸飞船的大型轨道造船厂。

### 功能
大型轨道造船厂：同为 OrbitalKonstructorModule + ModuleKonFabricator（cfg 中 massLimit 10、volLimit 600）+ 12 格库存，Dekonstructor 返还率 0.9、Helper 建造点数 16，部署需消耗 MaterialKits 27000。

### 使用场景
后期大型轨道船坞、殖民舰队总装；描述称可建造任意尺寸飞船，适合与大型材料仓库和物流网配套。

### 注意事项
质量 53t，需提前囤积大量 MaterialKits 部署；同样要求 ORBITING、200m 净空与船上工程师；单件质量/体积上限 cfg 实际仍写 10/600（与“任意尺寸”描述有出入，以 cfg 为准）。

**包含模块**：`OrbitalKonstructorModule`、`ModuleKonFabricator`、`ModuleInventoryPart`、`ModuleDekonstructor`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`USI_BasicDeployableModule`、`USI_DeployableMeshModule`、`USI_DeployableMeshModule`、`USI_DeployableMeshModule`、`USI_DeployableMeshModule`、`USI_DeployableMeshModule`
（另有 6 个）

**右键菜单**（`ModuleKonFabricator`）：

- 按钮：**建造机**

**右键菜单**（`ModuleDekonstructor`）：

- 按钮：**拆解回收**

**右键菜单**（`ModuleKonstructionForeman`）：

- 按钮：**启用建造系统**

---

## 03. KF-250 船厂制造机

![KF-250 船厂制造机](thumbs/Kosntruction_Workshop_250.png)

| 项 | 值 |
|---|---|
| 成本 | 5000 |
| 质量 | 2.75t |
| 乘员容量 | 1 |
| 制造商 | USI-建造部门 |
| 可存储 | 电量(600), 材料套装(200), 专业零件(200) |

**描述**：建造机的制造单元，可将材料套装加工成各类建造部件。

### 功能
地面工作坊（cfg 文件名 Konstruction_Workshop_250，内部 name 为 Kosntruction_Workshop_250）：ModuleKonFabricator 造件、ModuleDekonstructor 以 0.7 比例拆解、Foreman/Helper（点数 8）、12 格库存；另带 ModuleResourceConverter 用 Ore+ElectricCharge 加工出 MaterialKits（乐高式组装，受 ConstructionSkill 工程师加成），自存 EC600/MaterialKits200/SpecializedParts200。

### 使用场景
地面基地的就地建造站：一边用矿石炼 MaterialKits，一边造船或造件，适合着陆型基地自给。

### 注意事项
按描述用于着陆状态（代码中着陆强制检查已被注释，实机不强制）；建造需工程师，加工需供电与 Ore；受库存槽与资源限制。

**包含模块**：`ModuleKonFabricator`、`ModuleDekonstructor`、`ModuleKonstructionForeman`、`ModuleKonstructionHelper`、`ModuleInventoryPart`、`ModuleResourceConverter`

**可选配方**（1 种）：乐高式组装

**右键菜单**（`ModuleKonFabricator`）：

- 按钮：**建造机**

**右键菜单**（`ModuleDekonstructor`）：

- 按钮：**拆解回收**

**右键菜单**（`ModuleKonstructionForeman`）：

- 按钮：**启用建造系统**

---

## 04. PAL 机械爪

![PAL 机械爪](thumbs/PAL_Claw.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 1.25t |
| 制造商 | USI-建造部门 |

**描述**：全关节机械臂，可抓取、搬运部件，或把部件固定到位。不可用于营救坎巴拉人。

### 功能
全关节机械爪，由多组 ModuleServo 组成肩/臂/肘/腕/夹钳关节，可抓取、搬运、固定部件，附 ModuleKonstructionHelper（KonstructionPoints 10）为 EVA 建造提供点数。

### 使用场景
PAL 建造车上抓取并摆放部件，或把部件压紧固定到位。

### 注意事项
描述明确不能用于营救坎巴拉人；关节靠伺服模块驱动，需要电力。

**包含模块**：`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`
（另有 2 个）

**右键菜单**（`ModuleServoConfig`）：

- 按钮：**设置配置**

**动作组**（`ModuleServoConfig`）：Set Config

**动作组**（`ModuleServo`）：Increase Speed、Decrease Speed

---

## 05. PAL 配重

![PAL 配重](thumbs/PAL_Counterweight.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.75t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量(100), 石头(1000) |

**描述**：用于建造载具的内置式配重。可在原地用本地材料（也就是太空石头和太空泥土！）装载与卸载。

### 功能
内置配重：ModuleCounterweight 可原地装载/卸载 Rock（cfg 中 Rock 容量 1000）作压舱物，带 ModuleCommand（minimumCrew 0）与 EC100。

### 使用场景
给 PAL 建造车提供轴向配重，防止吊装重物时前后倾翻。

### 注意事项
装载的是本地岩石/泥土类资源；通过右键“装载压舱物/卸载压舱物”操作，不占库存格。

**包含模块**：`ModuleCommand`、`ModuleCounterweight`、`ModuleKonstructionHelper`

**右键菜单**（`ModuleCounterweight`）：

- 按钮：**装载压舱物**
- 按钮：**卸载压舱物**

---

## 06. 托架（2.5m）

![托架（2.5m）](thumbs/PAL_Cradle250.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.5t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量(100) |

**描述**：适合水平部署 2.5m模块的平台，配有可独立调节的稳定器。

### 功能
2.5m 水平部署托架，含 4 条可独立调节的稳定支腿（ModuleAnimateGeneric），并带 ModuleCommand（minimumCrew 0）与 USI_InertialDampener、EC100。

### 使用场景
水平放置、组装 2.5m 模块时的支撑平台。

### 注意事项
支腿需逐条展开调平，消耗电力；无人可操作（minimumCrew 0）。

**包含模块**：`ModuleAnimateGeneric`、`ModuleAnimateGeneric`、`ModuleAnimateGeneric`、`ModuleAnimateGeneric`、`ModuleCommand`、`USI_InertialDampener`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 07. 托架（3.75m）

![托架（3.75m）](thumbs/PAL_Cradle375.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 1.5t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量(100) |

**描述**：适合水平部署 3.75m模块的平台，配有可独立调节的稳定器。

### 功能
3.75m 水平部署托架，同样 4 条可独立调节稳定支腿，带 ModuleCommand、USI_InertialDampener 与 EC100，质量 1.5t。

### 使用场景
水平部署 3.75m 大模块的支撑台。

### 注意事项
同 Cradle250，需电力逐条调平；无人可操作。

**包含模块**：`ModuleAnimateGeneric`、`ModuleAnimateGeneric`、`ModuleAnimateGeneric`、`ModuleAnimateGeneric`、`ModuleCommand`、`USI_InertialDampener`

**右键菜单**（`USI_InertialDampener`）：

- 按钮：**地面系绳**

**动作组**（`USI_InertialDampener`）：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 08. PAL 起重机

![PAL 起重机](thumbs/PAL_Crane.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 1.25t |
| 制造商 | USI-建造部门 |

**描述**：带一体式磁铁的移动起重机，专门把东西从这里搬到那里！

### 功能
移动式起重机：ModuleServo 控制转台/吊臂伸缩/水平/垂直，末端 ModuleMagneticNode（baseForce 1.5、raycastRange 15m、powerCost 0.0015）电磁铁吊运部件，附 Helper（点数 10）。

### 使用场景
PAL 车上把大型部件从一处吊到另一处。

### 注意事项
电磁铁持续耗电，需充足供电；抓取靠磁力节点对准目标（MagPad）。

**包含模块**：`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleMagneticNode`、`ModuleKonstructionHelper`

**动作组**（`ModuleServo`）：Increase Speed、Decrease Speed

**右键菜单**（`ModuleMagneticNode`）：

- 读数：磁力强度
- 按钮：**启用磁铁**
- 按钮：**停用磁铁**
- 按钮：**启用瞄准**
- 按钮：**停用瞄准**

**动作组**（`ModuleMagneticNode`）：Increase Power、Decrease Power、Toggle Magnets

---

## 09. PAL 叉车

![PAL 叉车](thumbs/PAL_Forklift.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 1.25t |
| 制造商 | USI-建造部门 |

**描述**：铰接式叉车，用于搬运大型部件。

### 功能
铰接式叉车：多个 ModuleServo 关节（Pivot/Piston/Spreader 等）驱动可伸缩叉臂搬运大型部件，附 Helper（点数 10）。

### 使用场景
地面搬运大型部件与集装箱。

### 注意事项
叉臂动作靠伺服模块，需要电力。

**包含模块**：`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleKonstructionHelper`

**右键菜单**（`ModuleServoConfig`）：

- 按钮：**设置配置**

**动作组**（`ModuleServoConfig`）：Set Config

**动作组**（`ModuleServo`）：Increase Speed、Decrease Speed

---

## 10. PAL 磁力机械臂

![PAL 磁力机械臂](thumbs/PAL_Gripper.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 1.25t |
| 制造商 | USI-建造部门 |

**描述**：全关节多节机械臂，末端装有一组磁力垫。非常适合把部件摆到正确位置。

### 功能
全关节磁力机械臂：多节 ModuleServo + 末端 ModuleMagneticNode（baseForce 1、raycastRange 15m、powerCost 0.001）磁力垫，可把部件精确摆到位，附 Helper（点数 10）。

### 使用场景
把部件精细对位到对接口或安装点。

### 注意事项
磁力吸附耗电，需供电。

**包含模块**：`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`
（另有 2 个）

**右键菜单**（`ModuleServoConfig`）：

- 按钮：**设置配置**

**动作组**（`ModuleServoConfig`）：Set Config

**动作组**（`ModuleServo`）：Increase Speed、Decrease Speed

**右键菜单**（`ModuleMagneticNode`）：

- 读数：磁力强度
- 按钮：**启用磁铁**
- 按钮：**停用磁铁**
- 按钮：**启用瞄准**
- 按钮：**停用瞄准**

**动作组**（`ModuleMagneticNode`）：Increase Power、Decrease Power、Toggle Magnets

---

## 11. PAL 驼峰桁架

![PAL 驼峰桁架](thumbs/PAL_Humpback.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.5t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量(100) |

**描述**：开放式短桁架段，可为绞盘、耦合器等提供更高的安装点。

### 功能
PAL 驼峰式开放式高架短桁架（内部 name PAL_Humpback），为绞盘、耦合器等提供较高安装点，带 EC100、Helper（点数 4）。

### 使用场景
PAL 建造车的结构件，抬高安装位。

### 注意事项
结构桁架，非动力件；提供少量建造点数。

**包含模块**：`ModuleKonstructionHelper`

---

## 12. PAL 梯子

![PAL 梯子](thumbs/PAL_Ladder.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 0.05t |
| 制造商 | USI-建造部门 |

**描述**：超长梯子，便于爬上基于 PAL 的建造载具。

### 功能
超长可展开梯子（ModuleAnimateGeneric 控制升降），便于攀爬 PAL 建造车。

### 使用场景
乘员/工程师上下 PAL 建造车。

### 注意事项
纯结构/动画件，无需电力。

**包含模块**：`ModuleAnimateGeneric`

---

## 13. PAL 磁力垫

![PAL 磁力垫](thumbs/PAL_MagPad.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.1t |
| 制造商 | USI-建造部门 |

**描述**：专用垫片，让磁铁瞄准飞行器上的特定点位。

### 功能
磁铁瞄准板：为磁力节点提供飞行器上的特定瞄准点（专用垫片），本身无动力模块。

### 使用场景
贴在被吊部件上，作为磁吸的定位目标。

### 注意事项
被动结构件，不带模块、不耗电。

---

## 14. PAL 磁力耦合器

![PAL 磁力耦合器](thumbs/PAL_Magnet.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 1.0t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量(1000) |

**描述**：该模块底部装有强力电磁铁，可固定并搬运大型或笨重的部件。

### 功能
磁力耦合器：底盘装 ModuleMagneticNode（baseForce 1.5、raycastRange 15m、powerCost 0.0015）强力电磁铁，可固定并搬运大型笨重部件，自存 EC1000，附 Helper（点数 8）。

### 使用场景
固定或吊运大型/笨重部件。

### 注意事项
电磁铁耗电，需保证 EC 充足。

**包含模块**：`ModuleCommand`、`ModuleMagneticNode`、`ModuleKonstructionHelper`

**右键菜单**（`ModuleMagneticNode`）：

- 读数：磁力强度
- 按钮：**启用磁铁**
- 按钮：**停用磁铁**
- 按钮：**启用瞄准**
- 按钮：**停用瞄准**

**动作组**（`ModuleMagneticNode`）：Increase Power、Decrease Power、Toggle Magnets

---

## 15. PAL 小型车轮

![PAL 小型车轮](thumbs/PAL_MiniWheel.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 0.5t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量 |

**描述**：PAL 强化全地形车轮的小型版本。

### 功能
小型全地形车轮：ModuleWheelBase/Suspension/Steering/Motor/Brakes 组合，附 Helper（点数 4）。

### 使用场景
PAL 建造车的小型行走轮。

### 注意事项
电机驱动需电力。

**包含模块**：`ModuleWheelBase`、`ModuleWheelSuspension`、`ModuleWheelSteering`、`ModuleWheelMotor`、`ModuleWheelBrakes`、`ModuleKonstructionHelper`

---

## 16. PAL 多安装点桁架段

![PAL 多安装点桁架段](thumbs/PAL_MultiMount.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.3t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量(100) |

**描述**：短桁架段，上下两侧都带安装点，建造更好用！

### 功能
PAL 多安装点短桁架段（内部 name PAL_MultiMount），上下两侧都有安装点，可连接各种建造部件，带 EC100、Helper（点数 2）。

### 使用场景
PAL 车上转接/挂载各类建造部件的节点段。

### 注意事项
结构件，提供少量建造点数。

**包含模块**：`ModuleKonstructionHelper`

---

## 17. PAL 稳定器

![PAL 稳定器](thumbs/PAL_Stabilizer.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 1.25t |
| 制造商 | USI-建造部门 |

**描述**：可展开的稳定器，能升降，也能伸出以提供水平稳定性。

### 功能
可展开稳定器：多组 ModuleServo + ModuleServoGroup，可升降、伸出以保持水平稳定，附 Helper（点数 10）。

### 使用场景
支撑、调平 PAL 建造车，防止作业时晃动。

### 注意事项
伺服驱动需电力。

**包含模块**：`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServoGroup`、`ModuleKonstructionHelper`

**右键菜单**（`ModuleServoConfig`）：

- 按钮：**设置配置**

**动作组**（`ModuleServoConfig`）：Set Config

**动作组**（`ModuleServo`）：Increase Speed、Decrease Speed

---

## 18. PAL 桁架

![PAL 桁架](thumbs/PAL_Truss.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.6t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量(100) |

**描述**：大型结构桁架，可用来安装各种建造部件。

### 功能
大型结构桁架，用于连接各种建造部件，带 EC100。

### 使用场景
PAL 车或基地的骨架结构。

### 注意事项
纯结构件，不提供建造点数。

---

## 19. PAL 车轮

![PAL 车轮](thumbs/PAL_Wheel.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 1.25t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量 |

**描述**：强化全地形车轮，不用时可收起。

### 功能
加固全地形车轮：ModuleWheelBase/Suspension/Steering/Motor/Brakes 及 ModuleWheelDeployment，不用时可收起。

### 使用场景
PAL 建造车的主行走轮。

### 注意事项
电机驱动需电力；可收放。

**包含模块**：`ModuleWheelBase`、`ModuleWheelSuspension`、`ModuleWheelSteering`、`ModuleWheelMotor`、`ModuleWheelBrakes`、`ModuleWheelDeployment`

---

## 20. PAL 可调车轮（横向）

![PAL 可调车轮（横向）](thumbs/PAL_Wheel_2.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 1.25t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量 |

**描述**：强化全地形车轮，不用时可收起。

### 功能
PAL 可调节车轮（侧向）：车轮组件外加 ModuleServo/ServoGroup，可调整轮子横向姿态。

### 使用场景
需要调节轮距/角度姿态的 PAL 车。

### 注意事项
伺服调节需电力。

**包含模块**：`ModuleWheelBase`、`ModuleWheelSuspension`、`ModuleWheelSteering`、`ModuleWheelMotor`、`ModuleWheelBrakes`、`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServoConfig`、`ModuleServo`、`ModuleServo`、`ModuleServo`、`ModuleServoGroup`

**右键菜单**（`ModuleServoConfig`）：

- 按钮：**设置配置**

**动作组**（`ModuleServoConfig`）：Set Config

**动作组**（`ModuleServo`）：Increase Speed、Decrease Speed

---

## 21. PAL 可调车轮（纵向）

![PAL 可调车轮（纵向）](thumbs/PAL_Wheel_3.png)

| 项 | 值 |
|---|---|
| 成本 | 750 |
| 质量 | 1.25t |
| 制造商 | USI-建造部门 |
| 可存储 | 电量 |

**描述**：强化全地形车轮，不用时可收起。

### 功能
PAL 可调节车轮（轴向）：车轮组件加 ModuleServo/ServoGroup，可沿轴向调整姿态。

### 使用场景
需要纵向调节轮子姿态的 PAL 车。

### 注意事项
伺服调节需电力。

**包含模块**：`ModuleWheelBase`、`ModuleWheelSuspension`、`ModuleWheelSteering`、`ModuleWheelMotor`、`ModuleWheelBrakes`、`ModuleServoConfig`、`ModuleServo`、`ModuleServo`、`ModuleServoGroup`

**右键菜单**（`ModuleServoConfig`）：

- 按钮：**设置配置**

**动作组**（`ModuleServoConfig`）：Set Config

**动作组**（`ModuleServo`）：Increase Speed、Decrease Speed

---

## 22. Clamp-O-Tron 建造对接口 Jr.

![Clamp-O-Tron 建造对接口 Jr.](thumbs/ConstructionPort0.png)

| 项 | 值 |
|---|---|
| 成本 | 800 |
| 质量 | 0.02t |
| 制造商 | USI-建造部门 |

**描述**：经典 Clamp-O-Tron 对接口的变体，可压缩以便建造，并支持角度吸附。

### 功能
小型建筑对接口（内部 name ConstructionPort0）：ModuleDockingNode（ConSize0）+ ModuleWeldablePort（portSnap false），可压缩使两个端口的母体永久连接并支持角度吸附。

### 使用场景
在轨道或地面把两个部件焊成刚性一体，消除对接晃动。

### 注意事项
由 EVA 操作，交互距离 10m（unfocusedRange），代码未强制工程师；两侧都须是可焊接端口且各自连到别的部件，根部件不能焊，飞船至少 4 个部件。

**包含模块**：`ModuleDockingNode`、`ModuleWeldablePort`

**右键菜单**（`ModuleWeldablePort`）：

- 按钮：**压缩部件**
- 按钮：**压缩部件（旋转）**
- 按钮：**重置获取**
- 按钮：**多重焊接**
- 读数：端口力度
- 读数：端口扭矩
- 读数：端口滚转
- 读数：端口范围
- 读数：角度
- 读数：吸附

---

## 23. Clamp-O-Tron 建造对接口

![Clamp-O-Tron 建造对接口](thumbs/ConstructionPort1.png)

| 项 | 值 |
|---|---|
| 成本 | 280 |
| 质量 | 0.05t |
| 制造商 | USI-建造部门 |

**描述**：经典 Clamp-O-Tron 对接口的变体，可压缩以便建造，并支持角度吸附。

### 功能
标准建筑对接口（内部 name ConstructionPort1）：ModuleDockingNode（ConSize1）+ ModuleWeldablePort（portSnap false），可压缩永久焊接并角度吸附。

### 使用场景
把中型部件焊成一体。

### 注意事项
EVA 操作、10m 内可用，不限工程师但需满足两端口连接、非根部件、船≥4 部件等条件。

**包含模块**：`ModuleDockingNode`、`ModuleWeldablePort`

**右键菜单**（`ModuleWeldablePort`）：

- 按钮：**压缩部件**
- 按钮：**压缩部件（旋转）**
- 按钮：**重置获取**
- 按钮：**多重焊接**
- 读数：端口力度
- 读数：端口扭矩
- 读数：端口滚转
- 读数：端口范围
- 读数：角度
- 读数：吸附

---

## 24. Clamp-O-Tron 建造对接口 Sr.

![Clamp-O-Tron 建造对接口 Sr.](thumbs/ConstructionPort2.png)

| 项 | 值 |
|---|---|
| 成本 | 980 |
| 质量 | 0.2t |
| 制造商 | USI-建造部门 |

**描述**：经典 Clamp-O-Tron 对接口的变体，可压缩以便建造，并支持角度吸附。

### 功能
大型建筑对接口（内部 name ConstructionPort2）：ModuleDockingNode（ConSize2）+ ModuleWeldablePort（portSnap false），可压缩永久焊接并角度吸附，质量 0.2t。

### 使用场景
把大型部件焊成刚性整体。

### 注意事项
EVA 操作、10m 内可用，代码未强制工程师；须两端口相连、非根部件、船≥4 部件。

**包含模块**：`ModuleDockingNode`、`ModuleWeldablePort`

**右键菜单**（`ModuleWeldablePort`）：

- 按钮：**压缩部件**
- 按钮：**压缩部件（旋转）**
- 按钮：**重置获取**
- 按钮：**多重焊接**
- 读数：端口力度
- 读数：端口扭矩
- 读数：端口滚转
- 读数：端口范围
- 读数：角度
- 读数：吸附

---

