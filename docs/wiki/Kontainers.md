# Kontainers — 集装箱与储罐

> 本页由 cfg 自动生成，数值取自游戏内配置。

集装箱、储罐、专用容器。

**共 38 个部件**

---

## 01. 核废料储罐

![核废料储罐](thumbs/C3_DepletedFuelTank.png)

| 项 | 值 |
|---|---|
| 成本 | 3800 |
| 质量 | 0.1t |
| 制造商 | USI-后勤部门 |
| 可存储 | 核废料(300) |

**描述**：用于储存核废料的专用储罐。

### 功能
核废料储罐：存 DepletedFuel（maxAmount 300），带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin 与 ModuleWeightDistributableCargo。

### 使用场景
核反应堆/核引擎排出废料的暂存与回收。

### 注意事项
只能装核废料，不可切换资源；回收桶属性可用于处理废料。

**包含模块**：`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 02. 核废料储罐（大型）

![核废料储罐（大型）](thumbs/C3_DepletedFuelTank_Lg.png)

| 项 | 值 |
|---|---|
| 成本 | 30400 |
| 质量 | 0.8t |
| 制造商 | USI-后勤部门 |
| 可存储 | 核废料(2400) |

**描述**：用于储存核废料的大型专用储罐。

### 功能
大型核废料储罐：存 DepletedFuel（maxAmount 2400），带 Warehouse/RecycleBin/WeightDistributableCargo，质量 0.8t。

### 使用场景
大型核动力基地的废料集中暂存。

### 注意事项
仅存核废料，不可切换；大容量自重较高。

**包含模块**：`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 03. 集装箱储罐 - 集束型（1.25m）

![集装箱储罐 - 集束型（1.25m）](thumbs/C3_FlatRnd_01.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 0.075t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
燃料/工质货罐：FSfuelSwitch 可在 11 种资源（Karborundum、XenonGas、ArgonGas、LFO、Water、Chemicals、Mulch、LqdHydrogen、LiquidFuel、MonoPropellant、Oxidizer）间切换，容量 600，并带 USI_ModuleResourceWarehouse。

### 使用场景
储备/运输推进剂与工质，可贴舱壁省空间。

### 注意事项
只能装上述 11 类燃料资源，不能装矿石/建造材料；资源类型可切换。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 04. 集装箱储罐 - 集束型（2.5m）

![集装箱储罐 - 集束型（2.5m）](thumbs/C3_FlatRnd_02.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 0.5625t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
燃料/工质货罐：FSfuelSwitch 可在 11 种资源间切换，容量 4500，并带 USI_ModuleResourceWarehouse。

### 使用场景
储备/运输推进剂与工质，可贴舱壁省空间。

### 注意事项
只能装上述 11 类燃料资源，不能装矿石/建造材料；资源类型可切换。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 05. 集装箱储罐 - 集束型（3.75m）

![集装箱储罐 - 集束型（3.75m）](thumbs/C3_FlatRnd_03.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 1.8750t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
燃料/工质货罐：FSfuelSwitch 可在 11 种资源间切换，容量 15000，并带 USI_ModuleResourceWarehouse。

### 使用场景
储备/运输推进剂与工质，可贴舱壁省空间。

### 注意事项
只能装上述 11 类燃料资源，不能装矿石/建造材料；资源类型可切换。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 06. 集装箱储罐 - 集束型（5m）

![集装箱储罐 - 集束型（5m）](thumbs/C3_FlatRnd_04.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 4.6875t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
燃料/工质货罐：FSfuelSwitch 可在 11 种资源间切换，容量 37500，并带 USI_ModuleResourceWarehouse。

### 使用场景
储备/运输推进剂与工质，可贴舱壁省空间。

### 注意事项
只能装上述 11 类燃料资源，不能装矿石/建造材料；资源类型可切换。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 07. 集装箱储罐 - 扁平型（1.25m）

![集装箱储罐 - 扁平型（1.25m）](thumbs/C3_FlatTank_01.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | .075t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
扁平货柜：FSfuelSwitch 可在约 30 种资源（矿石 MetallicOre、Uraninite、Minerals、Karbonite、Metals、MaterialKits、SpecializedParts、Supplies 等）间切换，容量 600，带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin。

### 使用场景
基地建造材料/补给的就近储运，扁平外形贴舱壁。

### 注意事项
可切换资源类型；换装需先清空，装载后自重大。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 08. 集装箱储罐 - 扁平型（2.5m）

![集装箱储罐 - 扁平型（2.5m）](thumbs/C3_FlatTank_02.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 0.5625t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
扁平货柜：FSfuelSwitch 可在约 30 种资源间切换，容量 4500，带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin。

### 使用场景
基地建造材料/补给的就近储运，扁平外形贴舱壁。

### 注意事项
可切换资源类型；换装需先清空，装载后自重大。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 09. 集装箱储罐 - 扁平型（3.75m）

![集装箱储罐 - 扁平型（3.75m）](thumbs/C3_FlatTank_03.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 1.875t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
扁平货柜：FSfuelSwitch 可在约 30 种资源间切换，容量 15000，带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin。

### 使用场景
基地建造材料/补给的就近储运，扁平外形贴舱壁。

### 注意事项
可切换资源类型；换装需先清空，装载后自重大。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 10. 集装箱储罐 - 扁平型（5m）

![集装箱储罐 - 扁平型（5m）](thumbs/C3_FlatTank_04.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 4.6875t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
扁平货柜：FSfuelSwitch 可在约 30 种资源间切换，容量 37500，带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin。

### 使用场景
基地建造材料/补给的就近储运，扁平外形贴舱壁。

### 注意事项
可切换资源类型；换装需先清空，装载后自重大。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 11. 货物集装箱（1.25m）

![货物集装箱（1.25m）](thumbs/C3_Kontainer_01.png)

| 项 | 值 |
|---|---|
| 成本 | 490 |
| 质量 | 0.25t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类资源货物的集装箱，可切换所装资源类型。

### 功能
标准货物集装箱：FSfuelSwitch 可在约 30 种资源间切换，容量 2000，带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin（大箱另有 ModuleWeightDistributableCargo）。

### 使用场景
补给车队与基地的主储运容器。

### 注意事项
可切换资源、容量大但自重高（如 04 约 16t），注意重心与推力。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 12. 货物集装箱（2.5m）

![货物集装箱（2.5m）](thumbs/C3_Kontainer_02.png)

| 项 | 值 |
|---|---|
| 成本 | 8000 |
| 质量 | 2t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类资源货物的集装箱，可切换所装资源类型。

### 功能
标准货物集装箱：FSfuelSwitch 可在约 30 种资源间切换，容量 16000，带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin。

### 使用场景
补给车队与基地的主储运容器。

### 注意事项
可切换资源、容量大但自重高，注意重心与推力。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 13. 货物集装箱（3.75m）

![货物集装箱（3.75m）](thumbs/C3_Kontainer_03.png)

| 项 | 值 |
|---|---|
| 成本 | 25740 |
| 质量 | 6.75t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类资源货物的集装箱，可切换所装资源类型。

### 功能
标准货物集装箱：FSfuelSwitch 可在约 30 种资源间切换，容量 54000，带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin、ModuleWeightDistributableCargo。

### 使用场景
补给车队与基地的主储运容器。

### 注意事项
可切换资源、容量大但自重高，注意重心与推力。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 14. 货物集装箱（5m）

![货物集装箱（5m）](thumbs/C3_Kontainer_04.png)

| 项 | 值 |
|---|---|
| 成本 | 63360 |
| 质量 | 16t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类资源货物的集装箱，可切换所装资源类型。

### 功能
标准货物集装箱：FSfuelSwitch 可在约 30 种资源间切换，容量 128000，带 USI_ModuleResourceWarehouse、USI_ModuleRecycleBin、ModuleWeightDistributableCargo。

### 使用场景
补给车队与基地的主储运容器。

### 注意事项
可切换资源、容量大但自重高（约 16t），注意重心与推力。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 15. 物品集装箱（1.25m）

![物品集装箱（1.25m）](thumbs/C3_Kontainer_INV_01.png)

| 项 | 值 |
|---|---|
| 成本 | 3800 |
| 质量 | 0.32t |
| 制造商 | USI-后勤部门 |

**描述**：用于存放物品部件的集装箱。

### 功能
物品集装箱：ModuleInventoryPart 提供 20 个库存格、容量 2000L，存放 KIS 工具、部件与科学样本。

### 使用场景
存放建造备件/工具/样本，供 EVA 取用。

### 注意事项
存的是“物品”而非资源，格数上限 20 格；超出格数/体积无法放入。

**包含模块**：`ModuleInventoryPart`

---

## 16. 物品集装箱（2.5m）

![物品集装箱（2.5m）](thumbs/C3_Kontainer_INV_02.png)

| 项 | 值 |
|---|---|
| 成本 | 3800 |
| 质量 | 2.56t |
| 制造商 | USI-后勤部门 |

**描述**：用于存放物品部件的集装箱。

### 功能
物品集装箱：ModuleInventoryPart 提供 40 个库存格、容量 16000L，存放 KIS 工具、部件与科学样本。

### 使用场景
存放建造备件/工具/样本，供 EVA 取用。

### 注意事项
存的是“物品”而非资源，格数上限 40 格；超出格数/体积无法放入。

**包含模块**：`ModuleInventoryPart`

---

## 17. 物品集装箱（3.75m）

![物品集装箱（3.75m）](thumbs/C3_Kontainer_INV_03.png)

| 项 | 值 |
|---|---|
| 成本 | 3800 |
| 质量 | 8.64t |
| 制造商 | USI-后勤部门 |

**描述**：用于存放物品部件的集装箱。

### 功能
物品集装箱：ModuleInventoryPart 提供 54 个库存格、容量 54000L，存放 KIS 工具、部件与科学样本。

### 使用场景
存放建造备件/工具/样本，供 EVA 取用。

### 注意事项
存的是“物品”而非资源，格数上限 54 格；超出格数/体积无法放入。

**包含模块**：`ModuleInventoryPart`

---

## 18. 物品集装箱（5m）

![物品集装箱（5m）](thumbs/C3_Kontainer_INV_04.png)

| 项 | 值 |
|---|---|
| 成本 | 3800 |
| 质量 | 20.48t |
| 制造商 | USI-后勤部门 |

**描述**：用于存放物品部件的集装箱。

### 功能
物品集装箱：ModuleInventoryPart 提供 128 个库存格、容量 128000L，存放 KIS 工具、部件与科学样本。

### 使用场景
存放建造备件/工具/样本，供 EVA 取用。

### 注意事项
存的是“物品”而非资源，格数上限 128 格；超出格数/体积无法放入。

**包含模块**：`ModuleInventoryPart`

---

## 19. 物品集装箱（收纳包）

![物品集装箱（收纳包）](thumbs/C3_Kontainer_INV_M.png)

| 项 | 值 |
|---|---|
| 成本 | 3800 |
| 质量 | 0.08t |
| 制造商 | USI-后勤部门 |

**描述**：用于存放物品部件的径向收纳包。

### 功能
径向物品收纳包：ModuleInventoryPart 5 格、容量 500L，质量 0.08t，可贴外壳收纳物品部件。

### 使用场景
随身/贴壳的小型零件包。

### 注意事项
格数少（5 格），只适合装零散小件。

**包含模块**：`ModuleInventoryPart`

---

## 20. 集装箱储罐 - 四联圆桶（1.8m x 7.5m）

![集装箱储罐 - 四联圆桶（1.8m x 7.5m）](thumbs/C3_LqdTrussTank.png)

| 项 | 值 |
|---|---|
| 成本 | 405 |
| 质量 | 1.75t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
四联圆桶燃料罐（1.8m×7.5m）：FSfuelSwitch 可在 11 种燃料资源间切换，容量 14000，带 USI_ModuleResourceWarehouse。

### 使用场景
桁架式储运燃料/工质。

### 注意事项
仅燃料类资源，不可装矿石/建造材料。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 21. SK-62L 补给罐

![SK-62L 补给罐](thumbs/MountableLqdTank.png)

| 项 | 值 |
|---|---|
| 成本 | 198 |
| 质量 | 0.06875t |
| 制造商 | USI-后勤部门 |

**描述**：一个能塞进狭缝的鼓形补给罐——空间不够时，工程师们总能在机翼根部找到地方。

### 功能
SK-62L 鼓形补给罐：FSfuelSwitch 可在 8 种燃料/推进剂（LFO、Water、Chemicals、Mulch、LqdHydrogen、LiquidFuel、MonoPropellant、Oxidizer）间切换，容量约 550（LFO 为 49.5/60.5），带 Warehouse 与 RecycleBin。

### 使用场景
塞进机翼根部等狭缝的应急补给罐。

### 注意事项
容量很小，仅适合少量补给。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 22. SK-62 补给集装箱

![SK-62 补给集装箱](thumbs/MountableSupPack.png)

| 项 | 值 |
|---|---|
| 成本 | 770 |
| 质量 | 0.06875t |
| 制造商 | USI-后勤部门 |

**描述**：扁平化的补给包，贴在船壳上几乎不占空间。坎巴拉人的原则：只要还能外挂，就不算超重。

### 功能
SK-62 扁平补给集装箱：FSfuelSwitch 可在约 30 种资源间切换，容量约 550，带 Warehouse、RecycleBin、WeightDistributableCargo。

### 使用场景
贴壳几乎不占空间的补给包。

### 注意事项
可切换资源、容量小，适合补缺。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 23. 核燃料储罐

![核燃料储罐](thumbs/C3_NukeFuelTank.png)

| 项 | 值 |
|---|---|
| 成本 | 269500 |
| 质量 | 0.1t |
| 制造商 | USI-后勤部门 |
| 可存储 | 富铀(300) |

**描述**：用于储存核燃料的专用储罐。

### 功能
核燃料储罐：存 EnrichedUranium（maxAmount 300），带 USI_ModuleResourceWarehouse、RecycleBin、WeightDistributableCargo。

### 使用场景
核反应堆/核热引擎的燃料供给。

### 注意事项
只装浓缩铀，不可切换资源。

**包含模块**：`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 24. 核燃料储罐（大型）

![核燃料储罐（大型）](thumbs/C3_NukeFuelTank_Lg.png)

| 项 | 值 |
|---|---|
| 成本 | 2156000 |
| 质量 | 0.8t |
| 制造商 | USI-后勤部门 |
| 可存储 | 富铀(2400) |

**描述**：用于储存核燃料的大型专用储罐。

### 功能
大型核燃料储罐：存 EnrichedUranium（maxAmount 2400），带 Warehouse/RecycleBin/WeightDistributableCargo，质量 0.8t。

### 使用场景
大型核动力基地/舰队的燃料库。

### 注意事项
仅装浓缩铀，不可切换。

**包含模块**：`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 25. MK-V 鞍式储罐

![MK-V 鞍式储罐](thumbs/RadialLqdTank.png)

| 项 | 值 |
|---|---|
| 成本 | 450 |
| 质量 | 0.15625t |
| 制造商 | USI-后勤部门 |

**描述**：当你只需要少量补给、又懒得改动主结构时，这东西就是救急用的。价格便宜到可以随便扔。

### 功能
MK-V 鞍式储罐：FSfuelSwitch 可在 8 种燃料/推进剂间切换，容量约 1250（LFO 为 112.5/137.5），径向贴壳安装。

### 使用场景
只需少量补给、不想改主结构的应急油罐。

### 注意事项
容量小、可切换资源；径向安装不占轴向节点。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`、`ModuleCargoPart`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 26. MK-V 补给便携包

![MK-V 补给便携包](thumbs/RadialSupPack.png)

| 项 | 值 |
|---|---|
| 成本 | 1750 |
| 质量 | 0.15625t |
| 制造商 | USI-后勤部门 |

**描述**：给短途任务准备的应急口粮包。设计初衷：让那些"再飞五分钟"的飞行员不至于饿着回来。

### 功能
MK-V 补给便携包：FSfuelSwitch 可在约 30 种资源间切换，容量 1250，带 Warehouse、RecycleBin 与 ModuleCargoPart（可被 KIS 收纳携带）。

### 使用场景
短途任务的应急口粮/补给。

### 注意事项
可切换资源；因带 CargoPart 可装进库存随身带。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`、`ModuleCargoPart`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 27. 集装箱储罐 - 圆形（0.313m）

![集装箱储罐 - 圆形（0.313m）](thumbs/C3_RTank_00.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 0.05625t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
圆形燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 450，带 USI_ModuleResourceWarehouse。

### 使用场景
轨道拖船、着陆器、深空加油站的储罐。

### 注意事项
仅燃料类资源；大罐容积大气罐质量也高。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 28. 集装箱储罐 - 圆形（1.8m）

![集装箱储罐 - 圆形（1.8m）](thumbs/C3_RTank_01.png)

| 项 | 值 |
|---|---|
| 成本 | 405 |
| 质量 | 0.4375t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
圆形燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 3500，带 USI_ModuleResourceWarehouse。

### 使用场景
轨道拖船、着陆器、深空加油站的储罐。

### 注意事项
仅燃料类资源；大罐容积大气罐质量也高。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 29. 集装箱储罐 - 圆形（3.75m）

![集装箱储罐 - 圆形（3.75m）](thumbs/C3_RTank_02.png)

| 项 | 值 |
|---|---|
| 成本 | 2640 |
| 质量 | 3.75t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
圆形燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 30000，带 USI_ModuleResourceWarehouse。

### 使用场景
轨道拖船、着陆器、深空加油站的储罐。

### 注意事项
仅燃料类资源；大罐容积大气罐质量也高。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 30. 集装箱储罐 - 圆形（5.6m）

![集装箱储罐 - 圆形（5.6m）](thumbs/C3_RTank_03.png)

| 项 | 值 |
|---|---|
| 成本 | 8875 |
| 质量 | 12.5t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
圆形燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 100000，带 USI_ModuleResourceWarehouse。

### 使用场景
轨道拖船、着陆器、深空加油站的储罐。

### 注意事项
仅燃料类资源；大罐容积大气罐质量也高。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 31. 集装箱储罐 - 圆形（7.5m）

![集装箱储罐 - 圆形（7.5m）](thumbs/C3_RTank_04.png)

| 项 | 值 |
|---|---|
| 成本 | 20400 |
| 质量 | 28.75t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
圆形燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 230000，带 USI_ModuleResourceWarehouse。

### 使用场景
轨道拖船、着陆器、深空加油站的储罐。

### 注意事项
仅燃料类资源；大罐容积大气罐质量也高。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 32. 集装箱储罐 - 圆形（11m）

![集装箱储罐 - 圆形（11m）](thumbs/C3_RTank_06.png)

| 项 | 值 |
|---|---|
| 成本 | 66600 |
| 质量 | 93.75t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
圆形燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 750000，带 USI_ModuleResourceWarehouse。

### 使用场景
轨道拖船、着陆器、深空加油站的储罐。

### 注意事项
仅燃料类资源；大罐容积大气罐质量也高。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 33. 集装箱储罐 - 圆形（15m）

![集装箱储罐 - 圆形（15m）](thumbs/C3_RTank_08.png)

| 项 | 值 |
|---|---|
| 成本 | 159750 |
| 质量 | 225t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
圆形燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 1800000，带 USI_ModuleResourceWarehouse。

### 使用场景
轨道拖船、着陆器、深空加油站的储罐。

### 注意事项
仅燃料类资源；大罐容积大气罐质量也高。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 34. 集装箱收纳包

![集装箱收纳包](thumbs/StowPakSup.png)

| 项 | 值 |
|---|---|
| 成本 | 95 |
| 质量 | 0.05625t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的径向收纳包。

### 功能
集装箱收纳包：FSfuelSwitch 可在约 30 种资源间切换，容量约 250，带 Warehouse 与 RecycleBin。

### 使用场景
贴壳的小件储运包。

### 注意事项
容量小、可切换资源。

**包含模块**：`FStextureSwitch2`、`FSfuelSwitch`、`USI_ModuleResourceWarehouse`、`USI_ModuleRecycleBin`、`ModuleWeightDistributableCargo`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 35. 集装箱储罐（1.25m）

![集装箱储罐（1.25m）](thumbs/C3_Tank_01.png)

| 项 | 值 |
|---|---|
| 成本 | 345 |
| 质量 | 0.3125t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
标准圆筒燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 2500，带 USI_ModuleResourceWarehouse。

### 使用场景
着陆器、地面站的主油箱。

### 注意事项
仅燃料类资源；大罐自重大，注意发射/着陆质量。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 36. 集装箱储罐（2.5m）

![集装箱储罐（2.5m）](thumbs/C3_Tank_02.png)

| 项 | 值 |
|---|---|
| 成本 | 1770 |
| 质量 | 2.5t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
标准圆筒燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 20000，带 USI_ModuleResourceWarehouse。

### 使用场景
着陆器、地面站的主油箱。

### 注意事项
仅燃料类资源；大罐自重大，注意发射/着陆质量。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 37. 集装箱储罐（3.75m）

![集装箱储罐（3.75m）](thumbs/C3_Tank_03.png)

| 项 | 值 |
|---|---|
| 成本 | 5770 |
| 质量 | 8.125t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
标准圆筒燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 65000，带 USI_ModuleResourceWarehouse。

### 使用场景
着陆器、地面站的主油箱。

### 注意事项
仅燃料类资源；大罐自重大，注意发射/着陆质量。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

## 38. 集装箱储罐（5m）

![集装箱储罐（5m）](thumbs/C3_Tank_04.png)

| 项 | 值 |
|---|---|
| 成本 | 14200 |
| 质量 | 20t |
| 制造商 | USI-后勤部门 |

**描述**：用于运输各类货物的货运集装箱。

### 功能
标准圆筒燃料罐：FSfuelSwitch 可在 11 种燃料资源间切换，容量 160000，带 USI_ModuleResourceWarehouse。

### 使用场景
着陆器、地面站的主油箱。

### 注意事项
仅燃料类资源；大罐自重大，注意发射/着陆质量。

**包含模块**：`FSfuelSwitch`、`FStextureSwitch2`、`FStextureSwitch2`、`USI_ModuleResourceWarehouse`

**右键菜单**（`USI_ModuleResourceWarehouse`）：

- 读数：行星仓库
- 读数：本地仓库

---

