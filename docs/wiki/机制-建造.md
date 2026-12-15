# 机制篇 · 建造（Konstruction）

> 基于 **Konstruction v112.0.1** 的 `AbstractKonstructorModule` / `ModuleKonFabricator` / `ModuleDekonstructor` / `ModuleWeldablePort` 代码整理。

---

## 一、四个核心功能

Konstruction 提供四套独立但互补的建造能力：

| 功能 | 模块 | 作用 |
|---|---|---|
| **船厂** | `ModuleKonstructor` | 把 craft 蓝图变成实体飞船 |
| **建造机** | `ModuleKonFabricator` | 把材料加工成单个部件 |
| **拆解** | `ModuleDekonstructor` | 把部件变回材料 |
| **焊接** | `ModuleWeldablePort` | 把两个部件焊成一体 |

---

## 二、船厂（Shipyard）

### 2.1 船厂类型

**实际只有轨道船厂**（代码与 cfg 核实）：

| 部件 | 模块 | 限制 |
|---|---|---|
| `KS-250-O` | `OrbitalKonstructorModule` | 必须在**轨道**（`_notInOrbitErrorText`） |
| `KS-500-O` | `OrbitalKonstructorModule` | 同上 |

**注意**：代码里还有一个 `GroundKonstructorModule`（要求`vessel.landed`），但 **MKS/Konstruction 的 cfg 里没有任何部件使用它**——它是预留/未使用代码，不要照着它写攻略。

**所以**：「地面船厂」在 MKS 里**不存在**，只有轨道船厂。

### 2.2 建造流程

游戏内的船厂窗口分三步：

```
第一步：选择一艘船
  ↓
第二步：审查构建需求（材料清单 / 已选船 / 干质量 / 干成本）
  ↓
第三步：建造
```

### 2.3 材料需求（按 `PartUtilities.GetPartCost` 代码）

**基础材料**（每个部件都算）：

```csharp
Quantity = ceil(part.mass × massMultiplier / baseResource.density)
// 默认 massMultiplier = 2，baseResource = MaterialKits
```

**注意**：是**质量 × 倍率 ÷ 密度**，不是简单的「质量 × 倍率」。

**额外材料**（按部件模块追加）：

```csharp
foreach (module in settings.GetModuleResources())
    if (part.Modules.Contains(module.moduleName))
        Quantity = ceil(part.mass × module.massMultiplier / moduleResource.density)
```

**成本资源**：还有 `costResourceName`（第二种资源）参与计算。

**免费资源**（`FREE_RESOURCES`）：

```csharp
"Ablator", "ElectricCharge"
```

**其余资源清空** —— 建出来的船是「空船」。

### 2.4 建造工头（ModuleKonstructionForeman）

**实际作用**：控制 **EVA 建造的最大质量限制**，不是船厂建造速度。

```csharp
newMass = PhysicsGlobals.GravitationalAcceleration × points × constructionWeightMultiplier(25)
PhysicsGlobals.ConstructionWeightLimit = newMass;
```

- `[KSPEvent(... externalToEVAOnly = true)]` —— **仅 EVA 可用**
- 建造点数来自 `GetConstructionPoints()`
- 效果是修改全局的 `ConstructionWeightLimit`（EVA 建造质量上限）

**注意**：这跟船厂（`OrbitalKonstructorModule`）的建造流程没有关系。船厂建造不看这个模块。

---

## 三、建造机（KonFabricator）

### 3.1 与船厂的区别

| | 船厂 | 建造机 |
|---|---|---|
| 产物 | 整艘飞船 | **单个部件** |
| 输入 | craft 文件 | 部件列表 |
| 用途 | 造新船 | 补造损坏/缺失的部件 |

### 3.2 材料需求（与船厂同一套算法）

建造机调用 `FabricationGUI` → `PartUtilities.GetPartCost(currentPart, _persistence)`：

```csharp
// 与船厂完全相同的算法
Quantity = ceil(part.mass × massMultiplier / baseResource.density)
// + 按模块追加的额外材料
```

**没有单独的「体积收费」** —— 我之前的写法是错的。材料只看**质量**和**模块**。

**显示方式**（`FabricationGUI`）：`资源名 当前量/需求量`（如 `MaterialKits 0.0/35.0`）。

### 3.3 使用前提

- 需要**工程师**在船上（否则报「当前飞行器上没有工程师」）
- 需要足够的**库存槽位**（Inventory Slots）
- 需要足够的**材料**

---

## 四、拆解（Dekonstructor）

### 4.1 作用

把**已有部件**拆解成材料，回收一部分：

```
部件 → MaterialKits + Prototypes（按比例返还）
```

### 4.2 返还比例（代码默认 80%）

`USI_ModuleRecycleablePart` 的字段：

```csharp
[KSPField] public float Efficiency = 0.8f;   // 默认 80%
[KSPField] public string ResourceName = "Recyclables";
```

**计算公式**：

```csharp
resAmount = part.mass / res.density × Efficiency
```

即：**部件质量 ÷ 资源密度 × 80%**，产出的资源是 `Recyclables`（可回收废料）。

**注意**：不是 `Settings.cfg` 配置的——是模块字段 `Efficiency`，默认 0.8，可在部件 cfg 里覆盖。

### 4.3 限制

- 只能拆**没有子部件**的部件（末端部件）
- 拆解后部件消失，不可撤销

---

## 五、焊接（WeldablePort）

### 5.1 作用

把两个**可焊接端口**焊成**一个刚体**：

```
部件A（端口） + 部件B（端口） → 焊接 → 单一部件
```

焊接后：
- 两个部件变成一个
- 减少部件数量（省性能）
- 结构更稳固（不会晃动）

### 5.2 要求

| 条件 | 代码依据 |
|---|---|
| 两个端口都必须是 `ModuleWeldablePort` | 普通对接口没有这个模块 |
| **10 米内**（`unfocusedRange = 10`） | `[KSPEvent(... unfocusedRange = 10 ...)]` |
| **不需要 EVA** | 事件没有 `externalToEVAOnly` 标记 |

### 5.3 焊接面板（6 个字段）

右键端口 → 显示（`KSPField`）：

| 字段 | 键名 | 作用 |
|---|---|---|
| **力度** | `#LOC_USI_Weld_Force` | 焊接力度 |
| **扭矩** | `#LOC_USI_Weld_Torque` | 焊接扭矩 |
| **滚转** | `#LOC_USI_Weld_Roll` | 滚转角度 |
| **范围** | `#LOC_USI_Weld_Range` | 作用范围 |
| **角度** | `#LOC_USI_Konstruct_Weld_Angle` | 焊接角度 |
| **吸附** | `#LOC_USI_Konstruct_Weld_Snap` | 是否自动对齐 |

**事件**：`Compress Parts` / `Compress Parts (Rotate)` / `Reset Acquire` / `Multi-Weld`。

---

## 六、磁力节点与地面锚

### 6.1 磁力节点（`ModuleMagneticNode`）

用于**临时固定**：
- 通电时产生磁力，吸附附近的部件
- 断电后释放
- 常用于吊装、对接辅助

**限制**：需要电力，断电即失效。

### 6.2 地面锚（`ModuleGroundAnchor`）

用于**固定**：
- 把飞船/基地钉在地面上
- `impactRange = 1f`（作用范围 1 米）
- 事件：`Anchor`（锚定）/ `UnAnchor`（解除锚定）

**代码里没有「需要工程师」的限制**，`KSPEvent` 无 EVA 标记。

### 6.3 配重（`ModuleCounterweight`）

装载/卸载**本地材料**（矿石、泥土）作为压舱物：
- 可以就地取材
- 用于平衡重心

---

## 七、伺服与机器人（Robotics）

Konstruction 提供了一套**自定义伺服系统**，独立于 KSP 原版 Robotics：

| 模块 | 作用 |
|---|---|
| `ModuleServo` | 单个伺服关节 |
| `ModuleServoGroup` | 伺服组（多个关节联动） |
| `ModuleServoConfig` | 伺服配置 |
| `ModulePiston` | 活塞 |
| `ModuleFlexiLeg` | 柔性支腿 |

### 7.1 伺服监控器（ServoMonitor）

游戏内窗口，显示所有伺服的状态：

| 显示 | 含义 |
|---|---|
| **组：主控** | Master，主导其他伺服 |
| **组：从属** | Slave，跟随主控 |
| **组：无** | 独立 |
| **全部自由** | 所有伺服可自由转动 |
| **全部到位** | 所有伺服到达目标角度 |
| **全部停止** | 所有伺服锁定 |

### 7.2 模块清单（代码事实）

| 模块 | 文件 | 说明 |
|---|---|---|
| `ModuleServo` | `Robotics/ModuleServo.cs` | 伺服关节（8 个 KSPField） |
| `ModuleServoGroup` | `Robotics/ModuleServoGroup.cs` | 伺服组 |
| `ModuleServoConfig` | `Robotics/ModuleServoConfig.cs` | 配置 |
| `ModulePiston` | `Robotics/ModulePiston.cs` | 活塞 |
| `ModuleFlexiLeg` | `Robotics/ModuleFlexiLeg.cs` | 柔性支腿 |

**具体部件用途以部件 cfg 的 `description` 为准**，不要凭模块名猜。

---

## 八、PAL 系列（建造载具部件）

PAL 是 Konstruction 的**地面建造车辆**部件家族：

| 部件 | 用途 |
|---|---|
| PAL 机械爪 | 抓取/搬运部件 |
| PAL 磁力机械臂 | 精细定位 |
| PAL 起重机 | 吊装 |
| PAL 叉车 | 搬运大件 |
| PAL 轮式舱（Wheel/Wheel_2/Wheel_3） | 车轮与轮舱 |
| PAL 托架（2.5m/3.75m） | 水平部署模块 |
| PAL 稳定器 | 防止倾覆 |
| PAL 多安装点桁架 | 扩展挂载点 |

**注**：PAL 系列里**有**起重机（`PAL_Crane.cfg`，带一体式磁铁的移动起重机），不能说"不需要起重机"。

---

## 九、EVA 建造辅助

`ModuleKonstructionHelper` 提供 **Konstruction 点数**：

```csharp
[KSPField] public int KonstructionPoints = 0;   // 代码默认 0
```

**实际值由各部件 cfg 覆盖**（从 cfg 提取）：

| 部件 | KonstructionPoints |
|---|---|
| 船厂 KS-250-O | 10 |
| 船厂 KS-500-O | 16 |
| 工坊 250 | 8 |
| PAL 机械爪 / 起重机 / 叉车 / 抓取器 / 稳定器 | 10 |
| PAL 磁力机械臂 | 8 |
| PAL 配重 | 6 |
| PAL 驼峰桁架 / 小型车轮 | 4 |
| PAL 多安装点桁架 | 2 |

**用途**：这些点数参与 `PhysicsGlobals.ConstructionWeightLimit` 的计算（见 2.4），决定 EVA 建造的质量上限。

---

## 十、常见误区

| 误区 | 代码事实 |
|---|---|
| 「船厂能造出满油的船」 | 除 `Ablator`/`ElectricCharge` 外**资源全空**（`FREE_RESOURCES`） |
| 「拆解能 100% 回收」 | `Efficiency = 0.8f`，默认返还 **80%** |
| 「焊接任意两个部件」 | 只有 `ModuleWeldablePort` 端口能焊（`unfocusedRange = 10`） |
| 「没有工程师也能建」 | **船厂**可以（无工程师检查）；**建造机不行**（`FabricationGUI` 检查 `Engineer`） |
| 「建造机 = 船厂」 | 建造机只造单个部件，且材料算法与船厂相同（`GetPartCost`） |

---

## 十一、参数速查

| 参数 | 代码默认值 | 位置 |
|---|---|---|
| `massResourceName` | `MaterialKits` | `KonstructionPersistance.cs:175` |
| `massMultiplier` | `2` | 同上 `:176` |
| `FREE_RESOURCES` | `Ablator`, `ElectricCharge` | `AbstractKonstructorModule.cs` |
| `Efficiency`（拆解返还） | `0.8f` | `USI_ModuleRecycleablePart.cs:23` |
| `constructionWeightMultiplier` | `25f` | `ModuleKonstructionForeman.cs:12` |
| `KonstructionPoints` | `0`（各 cfg 覆盖 2~16） | `ModuleKonstructionHelper.cs` |

---

## 十二、与物流的关系

建造系统的材料来自**本地仓库**（`PartUtilities.cs:119-141`）：

```
采矿 → 精炼 → MaterialKits → 本地仓库（150m 内、localTransferEnabled）→ 船厂取用
```

**行星仓库（`soiTransferEnabled`）不参与**——`GetResourceQty` 里明确 `if(!wh.localTransferEnabled) continue;`。

所以一个完整的建造基地需要：

| 环节 | 部件 |
|---|---|
| 采矿 | 钻头 + 物流消耗器 |
| 精炼 | 转换器（矿石→金属→材料套装） |
| 存储 | 仓库（行星模式） |
| 建造 | 船厂 / 建造机 |

没有物流链，船厂就是无源之水。