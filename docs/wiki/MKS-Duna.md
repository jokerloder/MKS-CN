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
可展开的农业模块，把回收废料、本地基质和污垢加工成食物补给与有机物。

### 使用场景
早期前哨的食物生产核心，配合回收模块和储罐组成闭合补给链。

### 注意事项
主要配方需要生物学家或农业专家在场才满效率，并持续消耗肥料、水和机械。可展开，落地后要先部署。

**包含模块**：指令舱、电力耦合器、地面系绳、殖民地模块、配方切换、可换舱段、转换器、ModuleScienceContainer、通用动画、展开动画、ModuleWeightDistributor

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
可展开的居住模块，提供再循环、水净化和居住三种模式，可住4人并提升居住舒适度。

### 使用场景
早期基地的住人核心，配合农业和医疗模块维持长期驻留。

### 注意事项
居住和回收功能要装生命维持扩展才生效；居住加成只是乘数，长期驻留还得靠更多生活空间。

**包含模块**：指令舱、电力耦合器、地面系绳、殖民地模块、ModuleScienceContainer、通用动画、展开动画、ModuleWeightDistributor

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
小型单人殖民舱，能容纳1名坎巴拉人，并提供基本的生活维持扩展。

### 使用场景
早期最小的居住单元，用来安置第一名驻守队员。

### 注意事项
只提供生活维持，没有生育和殖民增长功能；需要殖民地用品补给，并依赖生命维持扩展。

**包含模块**：指令舱、地面系绳、电力耦合器、殖民地模块、ModuleScienceContainer、通用动画、展开动画、ModuleWeightDistributor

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
基地物流中心，把材料和燃料转换成物流点，并参与行星与轨道间的物资调配。

### 使用场景
基地扩张期的物流枢纽，把本地产出转运到其他基地或轨道站。

### 注意事项
物流转换没有专业技能加成，但要持续供给材料和电，物流点还要与殖民地库存联动才能用。

**包含模块**：指令舱、ModuleProbeControlPoint、电力耦合器、ModuleResourceDistributor、行星物流、地面系绳、轨道物流、殖民地模块、转换器、ModuleScienceContainer、通用动画、展开动画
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
小型医疗舱，能容纳2人，为舱内乘员提供日常的治疗与恢复服务。

### 使用场景
早期基地的医疗保障，配合居住模块维持乘员健康。

### 注意事项
只对舱内乘员生效，并持续消耗殖民地用品和电；需要生命维持扩展。

**包含模块**：指令舱、地面系绳、电力耦合器、殖民地模块、ModuleScienceContainer、通用动画、展开动画、ModuleWeightDistributor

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
核电调配模块，用富集铀发电，附带氙气副产物和15000电量储能。

### 使用场景
早期前哨的电源中心，可为整座基地供电并副产氙气。

### 注意事项
反应堆产热，必须外接散热器，否则会过热停机；还要定期补给富集铀并处理贫化燃料。

**包含模块**：指令舱、过热显示、堆芯热量、地面系绳、电力耦合器、ModulePowerDistributor、殖民地模块、转换器、ModuleScienceContainer、通用动画、展开动画、ModuleWeightDistributor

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
可展开的先遣模块，集补给回收、建造辅助、资源勘测和殖民奖励于一身，是基地的起点。

### 使用场景
首批着陆时的开拓核心，适合作为基地的第一块拼图。

### 注意事项
自身不发电，需要外部供电；不带行星物流，物流要另配补给中心；回收功能依赖生命维持扩展。

**包含模块**：指令舱、ModuleProbeControlPoint、电力耦合器、ModuleKerbNetAccess、ModuleExperienceManagement、建造工头、建造辅助、ModuleResourceDistributor、殖民地奖励、资源勘测、地面系绳、殖民地模块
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

