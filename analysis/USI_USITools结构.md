# USITools 结构分析

## 目录分布（.cs 数）

- Logistics: 18
- Converters: 16
- Experience: 9
- DependencyInjection: 8
- Traits: 7
- UI: 7
- AquaticModules: 6
- EnginesAndTanks: 5
- Deployables: 4
- Airbags: 3
- MonoBehaviours: 3
- Helpers: 2
- Properties: 2
- Robotics: 2
- UITools: 2
- Interfaces: 2
- FloaterModule.cs: 1
- LifeBoat.cs: 1
- ModuleAnimationExtended.cs: 1
- ModuleAutoStrut.cs: 1
- ModuleEditorMesh.cs: 1
- ModuleHeatPump.cs: 1
- ModuleStabilization.cs: 1
- ModuleStoredResource.cs: 1
- PartCatalog.cs: 1
- RepBoost.cs: 1
- ScienceBoost.cs: 1
- USIAnimation.cs: 1
- USI_Balloon.cs: 1
- USI_BaseAnchor.cs: 1
- USI_ClearIVA.cs: 1
- USI_DifficultyOptions.cs: 1
- USI_GlobalBonuses.cs: 1
- USI_InertialDampener.cs: 1
- USI_ToolbarWrapper.cs: 1
- Extensions: 1

## PartModule / 转换器类（49 个）

- `ModuleAirbag` : PartModule  ← USITools\Airbags\ModuleAirbag.cs
- `USI_ModuleBounce` : PartModule  ← USITools\Airbags\USI_ModuleBounce.cs
- `ModuleAquaticEmitter` : PartModule  ← USITools\AquaticModules\ModuleAquaticEmitter.cs
- `ModuleAquaticEngine` : PartModule  ← USITools\AquaticModules\ModuleAquaticEngine.cs
- `ModuleAquaticIntake` : PartModule  ← USITools\AquaticModules\ModuleAquaticIntake.cs
- `ModuleAquaticRCS` : PartModule  ← USITools\AquaticModules\ModuleAquaticRCS.cs
- `ModuleAquaticSAS` : PartModule  ← USITools\AquaticModules\ModuleAquaticSAS.cs
- `ModuleBallast` : PartModule  ← USITools\AquaticModules\ModuleBallast.cs
- `AbstractSwapOption` : PartModule  ← USITools\Converters\AbstractSwapOption.cs
- `USI_ConverterSwapOption` : AbstractSwapOption<USI_Converter>  ← USITools\Converters\USI_ConverterSwapOption.cs
- `USI_HarvesterSwapOption` : AbstractSwapOption<USI_Harvester>  ← USITools\Converters\USI_HarvesterSwapOption.cs
- `USI_SwapController` : PartModule  ← USITools\Converters\USI_SwapController.cs
- `USI_SwappableBay` : PartModule  ← USITools\Converters\USI_SwappableBay.cs
- `AbstractDeployModule` : PartModule  ← USITools\Deployables\AbstractDeployModule.cs
- `USIAnimation` : PartModule, IMultipleDragCube  ← USITools\Deployables\USIAnimation.cs
- `USI_DeployableMeshModule` : PartModule  ← USITools\Deployables\USI_DeployableMeshModule.cs
- `USIAnimatedFuelTank` : PartModule  ← USITools\EnginesAndTanks\USIAnimatedFuelTank.cs
- `USI_DropTank` : PartModule  ← USITools\EnginesAndTanks\USI_DropTank.cs
- `USI_Falloff` : PartModule  ← USITools\EnginesAndTanks\USI_DropTank.cs
- `USI_ModuleTorchDrive` : PartModule  ← USITools\EnginesAndTanks\USI_ModuleTorchDrive.cs
- `USI_PulseDrive` : PartModule  ← USITools\EnginesAndTanks\USI_PulseDrive.cs
- `USI_WiggleEngine` : PartModule  ← USITools\EnginesAndTanks\USI_WiggleEngine.cs
- `FloaterModule` : PartModule  ← USITools\FloaterModule.cs
- `LifeBoat` : PartModule  ← USITools\LifeBoat.cs
- `ModuleAutoRepairer` : PartModule  ← USITools\Logistics\ModuleAutoRepairer.cs
- `ModuleDistributedWarehouse` : PartModule  ← USITools\Logistics\ModuleDistributedWarehouse.cs
- `ModuleLogisticsCenter` : PartModule  ← USITools\Logistics\ModuleDistributedWarehouse.cs
- `ModuleLogisticsConsumer` : PartModule  ← USITools\Logistics\ModuleLogisticsConsumer.cs
- `ModulePowerCoupler` : PartModule  ← USITools\Logistics\ModulePowerCoupler.cs
- `ModulePowerDistributor` : PartModule  ← USITools\Logistics\ModulePowerDistributor.cs
- `ModuleResourceDistributor` : PartModule  ← USITools\Logistics\ModuleResourceDistributor.cs
- `ModuleWeightDistributableCargo` : PartModule  ← USITools\Logistics\ModuleWeightDistributableCargo.cs
- `ModuleWeightDistributor` : PartModule  ← USITools\Logistics\ModuleWeightDistributor.cs
- `USI_ModuleCleaningBin` : PartModule  ← USITools\Logistics\USI_ModuleCleaningBin.cs
- `USI_ModuleDemolition` : PartModule  ← USITools\Logistics\USI_ModuleDemolition.cs
- `USI_ModuleFieldRepair` : PartModule  ← USITools\Logistics\USI_ModuleFieldRepair.cs
- `USI_ModuleRecycleBin` : PartModule  ← USITools\Logistics\USI_ModuleRecycleBin.cs
- `USI_ModuleRecycleablePart` : PartModule  ← USITools\Logistics\USI_ModuleRecycleablePart.cs
- `USI_ModuleResourceWarehouse` : PartModule  ← USITools\Logistics\USI_ModuleResourceWarehouse.cs
- `ModuleAutoStrut` : PartModule  ← USITools\ModuleAutoStrut.cs
- `ModuleEditorMesh` : PartModule  ← USITools\ModuleEditorMesh.cs
- `ModuleStoredResource` : PartModule  ← USITools\ModuleStoredResource.cs
- `USIModuleHitch` : PartModule  ← USITools\Robotics\USIModuleHitch.cs
- `USIModuleRotator` : PartModule  ← USITools\Robotics\USIModuleRotator.cs
- `USIAnimation` : PartModule, IMultipleDragCube  ← USITools\USIAnimation.cs
- `USI_Balloon` : PartModule  ← USITools\USI_Balloon.cs
- `USI_BaseAnchor` : PartModule  ← USITools\USI_BaseAnchor.cs
- `USI_ClearIVA` : PartModule  ← USITools\USI_ClearIVA.cs
- `USI_InertialDampener` : PartModule  ← USITools\USI_InertialDampener.cs

## #LOC_ 引用（24 处）

- #LOC_USI_Deployable_DeployDisplayName  ← USITools\Deployables\AbstractDeployModule.cs
- #LOC_USI_Deployable_DepositMadeMessage  ← USITools\Deployables\AbstractDeployModule.cs
- #LOC_USI_Deployable_PAWGroupDisplayName  ← USITools\Deployables\AbstractDeployModule.cs
- #LOC_USI_Deployable_PartInfoTitle  ← USITools\Deployables\AbstractDeployModule.cs
- #LOC_USI_Deployable_PartIsCrewedErrorMessage  ← USITools\Deployables\AbstractDeployModule.cs
- #LOC_USI_Deployable_PayDisplayName  ← USITools\Deployables\AbstractDeployModule.cs
- #LOC_USI_Deployable_PercentPaidDisplayName  ← USITools\Deployables\AbstractDeployModule.cs
- #LOC_USI_Deployable_RetractDisplayName  ← USITools\Deployables\AbstractDeployModule.cs
- #LOC_USI_Deployable_ToggleDisplayName  ← USITools\Deployables\AbstractDeployModule.cs

## 资源名硬编码显示点（4 处）

- `USITools\Converters\AbstractSwapOption.cs:95`  .Append(resource.ResourceName)
- `USITools\Converters\AbstractSwapOption.cs:113`  .Append(resource.ResourceName)
- `USITools\Converters\AbstractSwapOption.cs:131`  .Append(resource.ResourceName)
- `USITools\Deployables\AbstractDeployModule.cs:403`  .AppendFormat("{0} {1}", resource.Ratio, resource.ResourceName)