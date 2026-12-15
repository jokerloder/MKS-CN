# Akita — 小型运输车

> 本页由 cfg 自动生成，数值取自游戏内配置。

Akita 系列是小型越野运输车。

**共 4 个部件**

---

## 01. Akita 车板

![Akita 车板](thumbs/Akita_Bed.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.1t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(50) |

**描述**：一个给秋田犬(Akita)漫游车使用的可展开平板，可以运送所有你需要的货物。

### 功能
Akita 可展开平板车板，提供货物安装节点（node_stack_cargo）与轮/轴节点，储 50 电，干重 0.1t（vesselType=Rover）。

### 使用场景
作为 Akita 漫游车的载货平板，运输各类货物。

### 注意事项
仅结构车板，无自带货舱/资源，需另接货箱或用 KIS 固定。

---

## 02. Akita 核心舱

![Akita 核心舱](thumbs/Akita_Cab.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.12t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量(50), 单组元推进剂(40) |

**描述**：秋田犬(Akita)核心舱带有各种连接点，可以连接车轮、货物架和乘员舱。它也带有照明设备、集成单组元燃料发电机和地面固定模块。

### 功能
Akita 核心舱，含照明（ModuleLight）、地面固定模块（USI_InertialDampener）与单组元燃料电池（0.003/s 单组元→1.2/s 电），储 50 电、40 单组元，干重 0.12t。

### 使用场景
Akita 漫游车核心连接件，汇总车轮/货架/座椅并自带发电。

### 注意事项
燃料电池耗单组元，40 单位有限，长途需补；本身非指挥舱（cfg 无 ModuleCommand）。

**包含模块**：`ModuleLight`、`ModuleResourceConverter`

**可选配方**（1 种）：燃料电池

---

## 03. Akita 控制座椅

![Akita 控制座椅](thumbs/Akita_Seat.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.07t |
| 乘员容量 | 1 |
| 制造商 | USI-载具部门 |

**描述**：一个给秋田犬(Akita)漫游车使用的外部控制座椅，也适合用于载人建筑设备。

### 功能
Akita 外部控制座椅，KerbalSeat、CrewCapacity=1，干重 0.07t（vesselType=Rover）。

### 使用场景
给 Akita 漫游车/载人建筑设备提供露天驾驶位。

### 注意事项
cfg 仅含 KerbalSeat、无 ModuleCommand（能否单独操控未核实）；乘员暴露在外。

**包含模块**：`KerbalSeat`

---

## 04. Akita 车轮

![Akita 车轮](thumbs/Akita_Wheel.png)

| 项 | 值 |
|---|---|
| 成本 | 200 |
| 质量 | 0.05t |
| 制造商 | USI-载具部门 |
| 可存储 | 电量 |

**描述**：给秋田犬(Akita)使用的小型电动车轮。

### 功能
Akita 小型电动车轮，轮径 0.275、悬架 0.1、最高 20m/s、电机耗电 3.5/s、带转向与刹车，干重 0.05t。

### 使用场景
Akita 漫游车/小型工程车的驱动轮。

### 注意事项
比 Karibou 轮更小更慢；耗电 3.5/s 相对轮体偏大，需电池。

**包含模块**：`ModuleWheelBase`、`ModuleWheelSuspension`、`ModuleWheelSteering`、`ModuleWheelMotor`、`ModuleWheelBrakes`

---

