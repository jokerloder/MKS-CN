# USI-LS — 生命维持

> 本页由 cfg 自动生成，对应汉化版本。数值取自游戏内配置。

MKS 通用部件：钻头、处理器、电源、枢纽等基础设备。

## 部件总览

| # | 名称 | 说明 | 成本 | 质量(t) | 满电耗/分 | 乘员 | 可存储资源 |
|---|---|---|---|---|---|---|---|
| 01 | CT-25 Cryogenic Coolant Tank | A radial tank for storing extra cryogenic coolant | 3800 | 0.1 | — | — | 甘油(250) |
| 02 | Kerbcicle-250 CryoTank | Keeps up to two Kerbals safe and snug for long journeys.  Re | 50000 | 5.0	//Modder note:  1.25 tons per Kerbal per Year is about right | — | 2 | 甘油(500) |
| 03 | Fertilizer Tank (1.25) | A tank filled to the brim with Super-Gro Fertilizer.  It's w | 1500 | 0.1 | — | — | 肥料(500) |
| 04 | Fertilizer Tank (2.5) | A tank filled to the brim with Super-Gro Fertilizer.  It's w | 10000 | 0.9 | — | — | 肥料(4500) |
| 05 | Fertilizer Tank (3.75) | A tank filled to the brim with Super-Gro Fertilizer.  It's w | 31500 | 3.0 | — | — | 肥料(15000) |
| 06 | Nom-O-Matic 25000 | The Nom-O-Matic offers the latest in automated gardening and | 5000 | 0.708 | 79.2 | — | 补给(100)、肥料(100)、护根(100)、电力(200) |
| 07 | Nom-O-Matic 25000-I | The Nom-O-Matic offers the latest in automated gardening and | 5000 | 1.52 | 158.4 | 2 | 补给(300)、肥料(300)、护根(300)、电力(600) |
| 08 | Nom-O-Matic 5000 | The Nom-O-Matic offers the latest in automated gardening and | 700 | 0.154 | 15.6 | — | 补给(50)、肥料(50)、护根(50)、电力(100) |
| 09 | RT-5000 Recycling Module | A large, in-line recycler that uses various mechanical and b | 5000 | 3.75 | — | 3 | — |
| 10 | Life Support MiniPak (Supplies) | While we firmly believe you can never have enough snacks, th | 350 | 0.02 | — | — | 补给(100) |
| 11 | Life Support MiniPak (Fertilizer) | For the larger Nom-O-Matic, provided a starter (Fertilizer)  | 300 | 0.02 | — | — | 肥料(100) |
| 12 | Life Support MiniPak (Mulch) | When tossing stuff out the airlock is simply not an option. | 100 | 0.02 | — | — | 护根(100) |
| 13 | RT-500 Recycling Module | Some say it makes the crew consume 60% less snacks by ration | 100 | 0.1 | — | 1 | — |
| 14 | Observation Cupola | A small window into the stars! | 100 | 0.35 | — | 1 | — |
| 15 | Life Support Tank (1.25) | A tank filled to the brim with Nutritional Organic Meal Subs | 1750 | 0.1 | — | — | 补给(500)、护根(10) |
| 16 | Life Support Tank (2.5) | A tank filled to the brim with Nutritional Organic Meal Subs | 12250 | 0.9 | — | — | 补给(4500)、护根(150) |
| 17 | Life Support Tank (3.75) | A tank filled to the brim with Nutritional Organic Meal Subs | 39000 | 3.0 | — | — | 补给(15000)、护根(300) |
| 18 | Viewing Cupola | A small window into the stars!  One Kerbal at a time only.   | 100 | 0.35 | — | 1 | — |

## 转换器与居住选项

### Nom-O-Matic 25000

| 类型 | 选项 | 输入（/分钟） | 输出（/分钟） | 需求（阈值） |
|---|---|---|---|---|
| 转换器 | Agroponics | 护根 0.036、肥料 0.0036、电力 79.2 | 补给 0.0396 | — |

### Nom-O-Matic 25000-I

| 类型 | 选项 | 输入（/分钟） | 输出（/分钟） | 需求（阈值） |
|---|---|---|---|---|
| 转换器 | Agroponics | 护根 0.072、肥料 0.0072、电力 158.4 | 补给 0.0792 | — |

### Nom-O-Matic 5000

| 类型 | 选项 | 输入（/分钟） | 输出（/分钟） | 需求（阈值） |
|---|---|---|---|---|
| 转换器 | Agroponics | 护根 0.0072、肥料 0.00072、电力 15.6 | 补给 0.00792 | — |

### Observation Cupola

| 类型 | 选项 | 输入（/分钟） | 输出（/分钟） | 需求（阈值） |
|---|---|---|---|---|
| 居住 | Habitat | — | — | 乘员月 0 / 倍数 ×0.7 |

### Viewing Cupola

| 类型 | 选项 | 输入（/分钟） | 输出（/分钟） | 需求（阈值） |
|---|---|---|---|---|
| 居住 | Habitat | — | — | 乘员月 0 / 倍数 ×0.5 |
