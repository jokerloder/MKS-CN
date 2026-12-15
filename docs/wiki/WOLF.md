# WOLF — 物流

> 本页由 cfg 自动生成，数值取自游戏内配置。

WOLF 独立物流系统的部件。

**共 33 个部件**

---

## 01. WOLF_AgricultureModule375

![WOLF_AgricultureModule375](thumbs/Agriculture.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule、WOLF_RecipeOptionController、WOLF_RecipeOption、WOLF_RecipeOption

---

## 02. WOLF_BioreactorModule375

![WOLF_BioreactorModule375](thumbs/Bioreactor.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：结构节点、结构节点、结构节点、结构节点、地面系绳、WOLF_ConverterModule、WOLF_RecipeOptionController、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 03. WOLF 货运集装箱（1.25m）

![WOLF 货运集装箱（1.25m）](thumbs/CargoKontainer_125.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>490</td></tr>
<tr><td>质量</td><td>1t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于在运输路线中确定该路线的载荷。

**包含模块**：WOLF_CargoModule

---

## 04. WOLF 货运集装箱（2.5m）

![WOLF 货运集装箱（2.5m）](thumbs/CargoKontainer_250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>8000</td></tr>
<tr><td>质量</td><td>3t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于在运输路线中确定该路线的载荷。

**包含模块**：WOLF_CargoModule

---

## 05. WOLF 货运集装箱（3.75m）

![WOLF 货运集装箱（3.75m）](thumbs/CargoKontainer_375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>25740</td></tr>
<tr><td>质量</td><td>7t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于在运输路线中确定该路线的载荷。

**包含模块**：WOLF_CargoModule

---

## 06. WOLF 货运集装箱（5m）

![WOLF 货运集装箱（5m）](thumbs/CargoKontainer_500.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>63360</td></tr>
<tr><td>质量</td><td>15t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于在运输路线中确定该路线的载荷。

**包含模块**：WOLF_CargoModule

---

## 07. WOLF_Connector

![WOLF_Connector](thumbs/ConnectorModule.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>800</td></tr>
<tr><td>质量</td><td>0.005t</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConnectorModule

---

## 08. WOLF 乘员货柜（1.25m）

![WOLF 乘员货柜（1.25m）](thumbs/CrewCargoKontainer_125.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>490</td></tr>
<tr><td>质量</td><td>3t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于在乘员运输路线中确定该路线的铺位。

**包含模块**：WOLF_CrewCargoModule

---

## 09. WOLF 乘员货柜（2.5m）

![WOLF 乘员货柜（2.5m）](thumbs/CrewCargoKontainer_250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>8000</td></tr>
<tr><td>质量</td><td>4.5t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于在乘员运输路线中确定该路线的铺位。

**包含模块**：WOLF_CrewCargoModule

---

## 10. WOLF 乘员货柜（3.75m）

![WOLF 乘员货柜（3.75m）](thumbs/CrewCargoKontainer_375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>25740</td></tr>
<tr><td>质量</td><td>21t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于在乘员运输路线中确定该路线的铺位。

**包含模块**：WOLF_CrewCargoModule

---

## 11. WOLF 乘员货柜（5m）

![WOLF 乘员货柜（5m）](thumbs/CrewCargoKontainer_500.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>63360</td></tr>
<tr><td>质量</td><td>45t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于在乘员运输路线中确定该路线的铺位。

**包含模块**：WOLF_CrewCargoModule

---

## 12. WOLF_Depot

![WOLF_Depot](thumbs/Depot.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_DepotModule

---

## 13. WOLF_ExtractorModule375

![WOLF_ExtractorModule375](thumbs/Extractor.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule、WOLF_RecipeOptionController、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption

---

## 14. WOLF_FabricatorModule375

![WOLF_FabricatorModule375](thumbs/Fabricator.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule、WOLF_RecipeOptionController、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption

---

## 15. WOLF_Habitation375

![WOLF_Habitation375](thumbs/Habitation.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>21000</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule

---

## 16. WOLF_Harvester_125

![WOLF_Harvester_125](thumbs/Harvester_125.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>12230</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
</tbody>
</table>

**包含模块**：WOLF_HarvesterModule、WOLF_RecipeOptionController、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption
（另有 3 个）

---

## 17. WOLF_Harvester_375

![WOLF_Harvester_375](thumbs/Harvester_375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
</tbody>
</table>

**包含模块**：WOLF_HarvesterModule、WOLF_RecipeOptionController、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption
（另有 3 个）

---

## 18. WOLF_FuelHopper250

![WOLF_FuelHopper250](thumbs/HopperFuel250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>3.457t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
</tbody>
</table>

**包含模块**：地面系绳、配方切换、WOLF_HopperBay、WOLF_HopperModule、结构节点、结构节点

**可选配方**（8 种）：料斗、#autoLOC_502026、#autoLOC_500999、#autoLOC_501002、#autoLOC_501003、液态氢、液态氧、#autoLOC_501000

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 19. WOLF_FuelHopper375

![WOLF_FuelHopper375](thumbs/HopperFuel375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>3.457t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
</tbody>
</table>

**包含模块**：地面系绳、配方切换、WOLF_HopperBay、WOLF_HopperModule、结构节点、结构节点、结构节点、结构节点

**可选配方**（8 种）：料斗、#autoLOC_502026、#autoLOC_500999、#autoLOC_501002、#autoLOC_501003、液态氢、液态氧、#autoLOC_501000

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 20. WOLF_HarvestingHopper250

![WOLF_HarvestingHopper250](thumbs/HopperHarvesting250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>3.457t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
</tbody>
</table>

**包含模块**：地面系绳、配方切换、WOLF_HopperBay、WOLF_HopperModule、结构节点、结构节点

**可选配方**（12 种）：料斗、污垢、奇异矿物、石膏、水合物、金属矿物、矿产、#autoLOC_501007、稀有金属、硅酸盐
…共 12 种

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 21. WOLF_HarvestingHopper375

![WOLF_HarvestingHopper375](thumbs/HopperHarvesting375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>3.457t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
</tbody>
</table>

**包含模块**：结构节点、结构节点、结构节点、结构节点、地面系绳、配方切换、WOLF_HopperBay、WOLF_HopperModule

**可选配方**（12 种）：料斗、污垢、奇异矿物、石膏、水合物、金属矿物、矿产、#autoLOC_501007、稀有金属、硅酸盐
…共 12 种

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 22. WOLF_ManufacturingHopper250

![WOLF_ManufacturingHopper250](thumbs/HopperManufacturing250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>3.457t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
</tbody>
</table>

**包含模块**：地面系绳、配方切换、WOLF_HopperBay、WOLF_HopperModule、结构节点、结构节点

**可选配方**（9 种）：料斗、化学制品、机械、材料套装、金属、聚合物、精炼奇异矿物、硅、专业零件

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 23. WOLF_ManufacturingHopper375

![WOLF_ManufacturingHopper375](thumbs/HopperManufacturing375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>3.457t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
</tbody>
</table>

**包含模块**：结构节点、结构节点、结构节点、结构节点、地面系绳、配方切换、WOLF_HopperBay、WOLF_HopperModule

**可选配方**（9 种）：料斗、化学制品、机械、材料套装、金属、聚合物、精炼奇异矿物、硅、专业零件

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 24. WOLF_LifeSupport375

![WOLF_LifeSupport375](thumbs/LifeSupport.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>21000</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule

---

## 25. WOLF_MaintenanceModule375

![WOLF_MaintenanceModule375](thumbs/MaintenanceModule.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>55620</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule

---

## 26. WOLF_PowerModule375

![WOLF_PowerModule375](thumbs/PowerModule.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>55620</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule、WOLF_RecipeOptionController、WOLF_RecipeOption、WOLF_RecipeOption

---

## 27. WOLF_RefineryModule375

![WOLF_RefineryModule375](thumbs/Refinery.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule、WOLF_RecipeOptionController、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption、WOLF_RecipeOption

---

## 28. WOLF_ScienceModule375

![WOLF_ScienceModule375](thumbs/ScienceModule.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>21000</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule

---

## 29. WOLF 终端（10m）

![WOLF 终端（10m）](thumbs/Terminal_10m.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>35165</td></tr>
<tr><td>质量</td><td>24.223t</td></tr>
<tr><td>乘员容量</td><td>12</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
<tr><td>可存储</td><td>电量(12000)</td></tr>
</tbody>
</table>

**描述**：坎巴拉人搭乘 WOLF 运输路线的候车点。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、指令舱、ModuleProbeControlPoint
（另有 6 个）

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**电力耦合器** — 着陆或溅落后，从附近的电力分配器接收电力。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>电力耦合器</td><td>读数</td><td>飞行中只读状态：未着陆也未溅落时提示 Not landed!；在地面则显示范围内可接入的电力分配器数量，没有就提示范围内无分配器。</td></tr>
</tbody>
</table>

**重量分配器** — 把直接挂接、无子件的可分配货物重心移到分配器处，只平衡重心。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>关闭重量转移</td><td>按钮</td><td>点击关闭重量转移，并把上述货物重心复位到各自默认位置；总质量与资源量不变，也不会固定飞船。仅启用状态时显示。</td></tr>
<tr><td>启用重量转移</td><td>按钮</td><td>把每个直接挂接、无子件且可分配重量的货物重心移到本分配器所在位置；只改重心，不改总质量，也不是地面锁定。飞行与编辑器都能切换。</td></tr>
</tbody>
</table>

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

**MKS 模块** — 殖民地生产核心：统计船员与殖民地加成，为转换器提效。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>效率调节</td><td>读数</td><td>飞行中的 0–1 滑块（步进 0.1，默认 1）：设定本模块的效率系数，与殖民地、效率部件等加成相乘，作用于本部件转换器的效率。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 30. WOLF 终端（3.75m）

![WOLF 终端（3.75m）](thumbs/Terminal_375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>21000</td></tr>
<tr><td>质量</td><td>12t</td></tr>
<tr><td>乘员容量</td><td>6</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：坎巴拉人搭乘 WOLF 运输路线的候车点。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、ModuleScienceContainer、电力耦合器、地面系绳、MKS 模块、WOLF_TerminalModule

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**电力耦合器** — 着陆或溅落后，从附近的电力分配器接收电力。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>电力耦合器</td><td>读数</td><td>飞行中只读状态：未着陆也未溅落时提示 Not landed!；在地面则显示范围内可接入的电力分配器数量，没有就提示范围内无分配器。</td></tr>
</tbody>
</table>

**地面系绳** — 出舱开启后把已着陆的整船固定在地面，避免滑动和被推动。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>地面系绳</td><td>按钮</td><td>需 EVA 在 3m 内点击切换，并同步全船同类模块。仅飞船着陆时生效：持续把接触设为永久并逐部件清零刚体速度和角速度；空中切换只提示，不锁定。</td></tr>
</tbody>
</table>

**MKS 模块** — 殖民地生产核心：统计船员与殖民地加成，为转换器提效。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>效率调节</td><td>读数</td><td>飞行中的 0–1 滑块（步进 0.1，默认 1）：设定本模块的效率系数，与殖民地、效率部件等加成相乘，作用于本部件转换器的效率。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 31. WOLF_TransportModule375

![WOLF_TransportModule375](thumbs/TransportModule.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule

---

## 32. WOLF_WasteProcessor375

![WOLF_WasteProcessor375](thumbs/WasteProcessor.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**包含模块**：WOLF_ConverterModule

---

## 33. WOLF_Transporter

![WOLF_Transporter](thumbs/Transporter.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>800</td></tr>
<tr><td>质量</td><td>0.005t</td></tr>
</tbody>
</table>

**包含模块**：WOLF_CrewTransporterModule、WOLF_TransporterModule

---

