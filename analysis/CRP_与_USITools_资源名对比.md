# CRP 与 USITools 资源名本地化对比

CRP zh-cn 键数: 236，en-us 键数: 236
USITools zh-cn 键数: 16

## 一、CRP 里「不同资源指向同一个中文名」的情况

| 中文名 | 指向的键 |
|---|---|
| 液态氮 | `#LOC_CRP_LqdNitrogen_DisplayName`<br>`#LOC_CRP_Nitrogen_DisplayName` |

## 二、所有「电力 / 电荷」相关条目

| 键 | en-us | zh-cn |
|---|---|---|
| `#LOC_CRP_ChargedParticles_Abbreviation` | CP | 带电粒子 |
| `#LOC_CRP_ChargedParticles_DisplayName` | ChargedParticles | 带电粒子 |
| `#LOC_CRP_StoredCharge_Abbreviation` | SC | 存储的电力 |
| `#LOC_CRP_StoredCharge_DisplayName` | Stored Charge | 存储的电力 |
| `#LOC_CRP_ThermalPower_Abbreviation` | ThP | 热能 |
| `#LOC_CRP_ThermalPower_DisplayName` | ThermalPower | 热能 |

## 三、USITools\Localization\zh-cn.cfg 全部条目

| 键 | zh-cn |
|---|---|
| `#LOC_USI_agency_usi_title` | Umbra太空工业公司 |
| `#LOC_USI_agency_usi_description` | 作为瓦楞纸产品的世界领导者，Umbra空间工业公司正在将其强大的装箱和包装技术应用于一系列产品中，用于殖民，勘探和资源开发！ |
| `#LOC_USI_CCK_Construction` | USI建造产品 |
| `#LOC_USI_CCK_Kolonization` | USI殖民产品 |
| `#LOC_USI_CCK_Logistics` | USI后勤产品 |
| `#LOC_USI_CCK_Manufacturing` | USI制造业产品 |
| `#LOC_USI_Deployable_DeployDisplayName` | 部署脚架 |
| `#LOC_USI_Deployable_PAWGroupDisplayName` | 部署 |
| `#LOC_USI_Deployable_PartInfoTitle` | 资源成本: |
| `#LOC_USI_Deployable_PayDisplayName` | 存储资源 |
| `#LOC_USI_Deployable_PercentPaidDisplayName` | 支付 |
| `#LOC_USI_Deployable_RetractDisplayName` | 收回脚架 |
| `#LOC_USI_Deployable_ToggleDisplayName` | 切换部署脚架/收回脚架 |
| `#LOC_USI_Deployable_DepositMadeMessage` | ｢1｣ 所需的资源已存入 ｢0｣%！ |
| `#LOC_USI_Deployable_PartIsCrewedErrorMessage` | ｢0｣ 仍然包含机组人员！ |
| `#LOC_USI_ElectricCharge` | 电力 |

## 四、你字典 40 条最终显示什么

| 键 | 来源 | 最终中文 | 状态 |
|---|---|---|---|
| `#LOC_USI_ElectricCharge` | USITools | 电力 | OK(自己补的) |
| `#LOC_CRP_Hydrates_DisplayName` | CRP | 水合物 | OK |
| `#LOC_CRP_Gypsum_DisplayName` | CRP | 石膏 | OK |
| `#LOC_CRP_IntakeLqd_DisplayName` | CRP | 摄入液体 | OK |
| `#LOC_CRP_ColonySupplies_DisplayName` | CRP | 殖民地用品 | OK |
| `#LOC_CRP_Lead_DisplayName` | CRP | 鉛者 | OK |
| `#LOC_CRP_CarbonDioxide_DisplayName` | CRP | 二氧化碳 | OK |
| `#LOC_CRP_Chemicals_DisplayName` | CRP | 化学制品 | OK |
| `#LOC_CRP_Dirt_DisplayName` | CRP | 污垢 | OK |
| `#LOC_CRP_ExoticMinerals_DisplayName` | CRP | 奇异矿物 | OK |
| `#LOC_CRP_Food_DisplayName` | CRP | 食物 | OK |
| `#LOC_CRP_Fertilizer_DisplayName` | CRP | 肥料 | OK |
| `#LOC_CRP_Supplies_DisplayName` | CRP | 资源 | OK |
| `#LOC_CRP_Mulch_DisplayName` | CRP | 护根 | OK |
| `#LOC_CRP_Machinery_DisplayName` | CRP | 机械 | OK |
| `#LOC_CRP_SpecializedParts_DisplayName` | CRP | 专业零件 | OK |
| `#LOC_CRP_Recyclables_DisplayName` | CRP | 可回收 | OK |
| `#LOC_CRP_Hydrogen_DisplayName` | CRP | 气态氢 | OK |
| `#LOC_CRP_Karbonite_DisplayName` | CRP | Karbonite | OK |
| `#LOC_CRP_Karborundum_DisplayName` | CRP | Karborundum | OK |
| `#LOC_CRP_LqdCO2_DisplayName` | CRP | 液态二氧化碳 | OK |
| `#LOC_CRP_LqdCO_DisplayName` | CRP | 液态一氧化碳 | OK |
| `#LOC_CRP_MaterialKits_DisplayName` | CRP | 材料套装 | OK |
| `#LOC_CRP_Metals_DisplayName` | CRP | 金属 | OK |
| `#LOC_CRP_Minerals_DisplayName` | CRP | 矿产 | OK |
| `#LOC_CRP_MetallicOre_DisplayName` | CRP | 金属矿物 | OK |
| `#LOC_CRP_Organics_DisplayName` | CRP | 有机物 | OK |
| `#LOC_CRP_Oxygen_DisplayName` | CRP | 气态氧 | OK |
| `#LOC_CRP_Polymers_DisplayName` | CRP | 聚合物 | OK |
| `#LOC_CRP_RareMetals_DisplayName` | CRP | 稀有金属 | OK |
| `#LOC_CRP_RefinedExotics_DisplayName` | CRP | 精炼奇异矿物 | OK |
| `#LOC_CRP_Rock_DisplayName` | CRP | 石头 | OK |
| `#LOC_CRP_RocketParts_DisplayName` | CRP | 火箭零件 | OK |
| `#LOC_CRP_SpareParts_DisplayName` | CRP | 回收的部件 | OK |
| `#LOC_CRP_Substrates_DisplayName` | — | — | **缺失** |
| `#LOC_CRP_Uraninite_DisplayName` | CRP | 沥青铀矿 | OK |
| `#LOC_CRP_Waste_DisplayName` | CRP | 垃圾 | OK |
| `#LOC_CRP_WastePlants_DisplayName` | — | — | **缺失** |
| `#LOC_CRP_Water_DisplayName` | CRP | 液态水 | OK |
| `#LOC_CRP_DepletedFuel_DisplayName` | CRP | 核废料 | OK |
