# MKS — Tundra 系列（主力）

> 本页由 cfg 自动生成，数值取自游戏内配置。

Tundra 系列是大型永久模块，可用于地表或轨道。

**共 34 个部件**

---

## 01. MKS-'苔原'转接器（2.5m）

![MKS-'苔原'转接器（2.5m）](thumbs/Tundra_250Cap.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>500</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
</tbody>
</table>

**描述**：适用于2.5m部件的转接器。

### 功能
2.5m转接盖，用来连接或封住2.5m的Tundra模块接口。

### 使用场景
Tundra基地里做过渡或封口的连接件。

### 注意事项
纯结构件，不提供电力、控制或存储功能，只负责连接。

---

## 02. MKS-'苔原'可扩展居住舱（2.75m）

![MKS-'苔原'可扩展居住舱（2.75m）](thumbs/Tundra_275_Hab.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>17750</td></tr>
<tr><td>质量</td><td>1.875t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(100), 机械(500), 可回收废料(500), Construction(1000)</td></tr>
</tbody>
</table>

**描述**：一个可扩展的模块，可配置为农业舱段或生活舱段。

### 功能
可扩展居住舱，展开后可住6人，提供约19.8个月可居时间，还带温室增效。

### 使用场景
中期基地的住人单元，同时给温室提供效率加成。

### 注意事项
可居时间有限，居住功能依赖生命维持扩展；展开需要部署，还要消耗建材。

**包含模块**：指令舱、USI 动画、地面系绳、MKS 模块、配方切换、可换装工位、转换器

**可选配方**（1 种）：[温室]

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**USI 动画** — 可展开部件：播放展开或收回动画，并联动启停设备与乘员容量。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>已展开</td><td>读数</td><td>只读显示部署材料已付清的进度百分比，不代表是否已展开。只有材料不足、只付了一部分时才出现；付满后归零并隐藏。</td></tr>
<tr><td>展开</td><td>按钮</td><td>消耗材料后播放展开动画，启用随动设备、控制面，或扩增乘员和资源容量；材料不足会先付一部分并记进度。带成本的展开需 EVA 在 10m 内点，编辑器免料。</td></tr>
<tr><td>收回</td><td>按钮</td><td>播放反向动画，停用随动设备并关闭控制面；充气型舱内有乘员时不能收回，成功收回会撤销扩增的乘员与资源容量，已付材料不退。</td></tr>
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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module；地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 03. MKS-'苔原'转接器（3.75m）

![MKS-'苔原'转接器（3.75m）](thumbs/Tundra_375Cap.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>0.2t</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
</tbody>
</table>

**描述**：适用于3.75m部件的转接器。

### 功能
3.75m转接盖，用来连接或封住3.75m的Tundra模块接口。

### 使用场景
大型Tundra模块之间的过渡或封口件。

### 注意事项
纯结构件，不提供电力、控制或存储功能，只负责连接。

---

## 04. MKS-'苔原'可扩展居住舱（4.25m）

![MKS-'苔原'可扩展居住舱（4.25m）](thumbs/Tundra_425_Hab.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>24250</td></tr>
<tr><td>质量</td><td>2.225t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(100), 机械(500), 可回收废料(500), Construction(8000)</td></tr>
</tbody>
</table>

**描述**：一个可扩展的模块，可配置为农业舱段或生活舱段。

### 功能
大可扩展居住舱，展开后可住6人，提供约77个月可居时间，温室增效更强。

### 使用场景
中期较大基地的主力住人单元，兼作温室增效件。

### 注意事项
建材需求很高，建造前要备足材料；依赖生命维持扩展，展开需部署。

**包含模块**：指令舱、USI 动画、地面系绳、MKS 模块、配方切换、可换装工位、转换器

**可选配方**（1 种）：[温室]

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**USI 动画** — 可展开部件：播放展开或收回动画，并联动启停设备与乘员容量。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>已展开</td><td>读数</td><td>只读显示部署材料已付清的进度百分比，不代表是否已展开。只有材料不足、只付了一部分时才出现；付满后归零并隐藏。</td></tr>
<tr><td>展开</td><td>按钮</td><td>消耗材料后播放展开动画，启用随动设备、控制面，或扩增乘员和资源容量；材料不足会先付一部分并记进度。带成本的展开需 EVA 在 10m 内点，编辑器免料。</td></tr>
<tr><td>收回</td><td>按钮</td><td>播放反向动画，停用随动设备并关闭控制面；充气型舱内有乘员时不能收回，成功收回会撤销扩增的乘员与资源容量，已付材料不退。</td></tr>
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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module；地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 05. MKS-'苔原'农业支持模块

![MKS-'苔原'农业支持模块](thumbs/Tundra_ASM.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>55620</td></tr>
<tr><td>质量</td><td>3.471t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(2000), 可回收废料(2000)</td></tr>
</tbody>
</table>

**描述**：农业模块旨在支持工业化规模的外太空农业作业，其配备三个可配置舱室，可用于化肥生产或从各种材料中提取水。

### 功能
农业支持模块，用石膏、矿产或水合物生产肥料和水，给温室供料。

### 使用场景
大型温室的后勤配套，就地解决肥料和水的供应。

### 注意事项
只产肥料和水，不直接产食物；技术员在场满效率，并持续消耗机械。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、ModuleScienceContainer、电力耦合器、地面系绳、MKS 模块、配方切换、可换装工位、可换装工位
（另有 4 个）

**可选配方**（4 种）：肥料(石膏)、肥料(矿产Mineral)、水(水合物)、水(矿物Ore)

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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 06. MKS-'苔原'农业模块（2.5m）

![MKS-'苔原'农业模块（2.5m）](thumbs/Tundra_Agriculture250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>8000</td></tr>
<tr><td>质量</td><td>2.98t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(100), 可回收废料(100), 有机物(100)</td></tr>
</tbody>
</table>

**描述**：MKS-苔原(Tundra)农业模块可以配置为水培单元、土培单元或农业单元，支持多种设置，用于生产物资和有机物。

### 功能
2.5m农业模块，能生产食物补给和有机物，是基地的粮食来源。

### 使用场景
中期基地的食物和有机物生产，配合温室和储罐。

### 注意事项
生物学家或农业专家在场才有满效率；持续消耗肥料和水，产量中等。

**包含模块**：结构节点、结构节点、指令舱、电力耦合器、地面系绳、MKS 模块、配方切换、可换装工位、转换器

**可选配方**（5 种）：空气种植、耕种(基质)、耕种(污垢)、有机农业(基质)、有机农业(污垢)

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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 07. MKS-'苔原'农业模块（3.75m）

![MKS-'苔原'农业模块（3.75m）](thumbs/Tundra_Agriculture375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>13600</td></tr>
<tr><td>质量</td><td>3.695t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 有机物(400), 机械(400), 可回收废料(400)</td></tr>
</tbody>
</table>

**描述**：MKS-苔原(Tundra)农业模块可以配置为水培单元、土培单元或农业单元，支持多种设置，用于生产物资和有机物。

### 功能
3.75m农业模块，双转换器可并行生产食物补给和有机物，规模更大。

### 使用场景
中后期规模化农业生产，支撑大型殖民地的人口。

### 注意事项
产量更大，耗料和耗电也更高；生物学家或农业专家在场才能满效率。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、电力耦合器、地面系绳、MKS 模块、配方切换、可换装工位、可换装工位、转换器
（另有 1 个）

**可选配方**（5 种）：空气种植、耕种(基质)、耕种(污垢)、有机农业(基质)、有机农业(污垢)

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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 08. MKS-'苔原'气闸

![MKS-'苔原'气闸](thumbs/Tundra_Airlock.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1500</td></tr>
<tr><td>质量</td><td>0.5t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：一个气闸模块，适用于 MKS 苔原(Tundra)系列基地建设。

### 功能
气闸模块，可容纳4人进出，并自带控制核心，兼作基地的出入口。

### 使用场景
Tundra基地的乘员通道，也能当备用控制点。

### 注意事项
自身不发电也不生产，必须连到电源上；主要功能就是通道和控制。

**包含模块**：结构节点、指令舱、电力耦合器、地面系绳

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 09. MKS-'苔原'培训基地

![MKS-'苔原'培训基地](thumbs/Tundra_Akademy.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>13600</td></tr>
<tr><td>质量</td><td>7.5t</td></tr>
<tr><td>乘员容量</td><td>12</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：一个用于培训您的坎巴拉宇航员的实地培训中心。当进行培训时，学员将依据他们的教练和选择的领域获得经验。在Kerbin上培训时，最多可获得一颗星；在轨道上培训时，可获得两颗星；如果另一颗行星或卫星上进行培训，则可获得三颗星。

### 功能
培训基地，能同时容纳12人，把驻留的宇航员就地训练到更高等级。

### 使用场景
中期基地的乘员培养中心，省去回Kerbin训练的往返。

### 注意事项
需要比学员高一级的教练；训练耗电，学员越多越慢，而且要驻留训练。

**包含模块**：结构节点、结构节点、结构节点、结构节点、ModuleScienceContainer、MKS 模块、太空学院、指令舱、电力耦合器、ModuleExperienceManagement、地面系绳

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

**太空学院** — 让同职业的高阶船员当老师，带低阶船员训练升级。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>进行训练</td><td>按钮</td><td>点击后同职业经验最高者带教：老师等级更高时，学员学到其飞行资历而升级。Kerbin 着陆/溅落最高升 1 级、轨道 2 级、其他天体着陆 3 级。</td></tr>
</tbody>
</table>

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 10. MKS-'苔原'装配工厂

![MKS-'苔原'装配工厂](thumbs/Tundra_AssemblyPlant.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>55620</td></tr>
<tr><td>质量</td><td>3.475t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(2000), 可回收废料(2000)</td></tr>
</tbody>
</table>

**描述**：一个外太空制造工厂，能够生产各种成品。

### 功能
装配工厂，能生产材料套装、专业零件、电子和机器人等9类成品。

### 使用场景
中后期基地的成品制造中心，支撑基地扩建和高级建造。

### 注意事项
技术员在场才有满效率；持续消耗机械和电，配方多、原料种类也多。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、ModuleScienceContainer、电力耦合器、ModuleAutoRepairer、地面系绳、MKS 模块、配方切换、可换装工位
（另有 5 个）

**可选配方**（4 种）：材料套装、专业零件、机械、殖民地用品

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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 11. MKS-'苔原'环形居住舱

![MKS-'苔原'环形居住舱](thumbs/Tundra_HabRing.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>100000</td></tr>
<tr><td>质量</td><td>5.1888t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(2500), 可回收废料(2500), Construction(46000)</td></tr>
</tbody>
</table>

**描述**：灵活便捷，扩展性强，带给你家一般的舒适。不可用作充气城堡。可配置为农业舱段或生活舱段。

### 功能
环形居住舱，展开后可住10人，可居时间极长，并大幅提升温室效率。

### 使用场景
后期巨型基地的核心居住环，适合长期殖民。

### 注意事项
建造材料需求极高，得靠重件运输或轨道建造；依赖生命维持扩展，展开需部署。

**包含模块**：USI 动画、地面系绳、MKS 模块、配方切换、可换装工位、转换器

**可选配方**（1 种）：[温室]

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**USI 动画** — 可展开部件：播放展开或收回动画，并联动启停设备与乘员容量。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>已展开</td><td>读数</td><td>只读显示部署材料已付清的进度百分比，不代表是否已展开。只有材料不足、只付了一部分时才出现；付满后归零并隐藏。</td></tr>
<tr><td>展开</td><td>按钮</td><td>消耗材料后播放展开动画，启用随动设备、控制面，或扩增乘员和资源容量；材料不足会先付一部分并记进度。带成本的展开需 EVA 在 10m 内点，编辑器免料。</td></tr>
<tr><td>收回</td><td>按钮</td><td>播放反向动画，停用随动设备并关闭控制面；充气型舱内有乘员时不能收回，成功收回会撤销扩增的乘员与资源容量，已付材料不退。</td></tr>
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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module；地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 12. MKS-'苔原'枢纽（2.5m）

![MKS-'苔原'枢纽（2.5m）](thumbs/Tundra_Hub250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1500</td></tr>
<tr><td>质量</td><td>0.5t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：当需要扩展基地时，可以使用这个枢纽来连接桁架和其他模块。适用于苔原(Tundra)2.5m模块及其他基地组件。

### 功能
2.5m枢纽，自带控制核心和多个结构节点，可容纳1名乘员驻留。

### 使用场景
扩展基地时汇接桁架和2.5m模块的节点。

### 注意事项
只提供控制功能，不发电，必须外接电源才能持续工作。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、地面系绳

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

## 13. MKS-'苔原'短枢纽（2.5m）

![MKS-'苔原'短枢纽（2.5m）](thumbs/Tundra_Hub250_Short.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1500</td></tr>
<tr><td>质量</td><td>0.5t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：当需要扩展基地时，可以使用这个枢纽来连接桁架和其他模块。适用于苔原(Tundra)2.5m模块及其他基地组件。

### 功能
2.5m短枢纽，自带控制核心和多个结构节点，可容纳1名乘员。

### 使用场景
空间受限的地方用来汇接桁架和2.5m模块。

### 注意事项
只提供控制功能，不发电，必须外接电源才能持续工作。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、地面系绳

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

## 14. MKS-'苔原'充气式储存模块

![MKS-'苔原'充气式储存模块](thumbs/Tundra_ISM.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>10000</td></tr>
<tr><td>质量</td><td>0.75t</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
</tbody>
</table>

**描述**：一个可扩展的模块，可以储存多种物资。

### 功能
小型充气式储存模块，展开后可按需存放多种资源，还附带回收桶。

### 使用场景
Tundra基地的弹性仓储，随任务切换存储内容。

### 注意事项
要先展开，资源类型也要提前设定；本身不生产任何东西。

**包含模块**：USI 动画、贴图切换、燃料切换、USI 仓库、回收桶、地面系绳

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**USI 动画** — 可展开部件：播放展开或收回动画，并联动启停设备与乘员容量。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>已展开</td><td>读数</td><td>只读显示部署材料已付清的进度百分比，不代表是否已展开。只有材料不足、只付了一部分时才出现；付满后归零并隐藏。</td></tr>
<tr><td>展开</td><td>按钮</td><td>消耗材料后播放展开动画，启用随动设备、控制面，或扩增乘员和资源容量；材料不足会先付一部分并记进度。带成本的展开需 EVA 在 10m 内点，编辑器免料。</td></tr>
<tr><td>收回</td><td>按钮</td><td>播放反向动画，停用随动设备并关闭控制面；充气型舱内有乘员时不能收回，成功收回会撤销扩增的乘员与资源容量，已付材料不退。</td></tr>
</tbody>
</table>

**USI 仓库** — 决定本部件里的资源是否对本地设备或整个天体的物流开放。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>行星仓库</td><td>读数</td><td>开关，默认关：开启后本仓库的资源可由行星物流在同一天体各基地间自动调拨；需要行星物流设备及具备物流技能的船员。</td></tr>
<tr><td>本地仓库</td><td>读数</td><td>开关，默认开：允许本船其他设备（如换装工位、现场维修、展开机构）取用这里的资源；关闭后这些本地取用会跳过它。</td></tr>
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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module；地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 15. MKS-'苔原'坎巴拉太空家园（2.5m）

![MKS-'苔原'坎巴拉太空家园（2.5m）](thumbs/Tundra_Kerbitat250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>8000</td></tr>
<tr><td>质量</td><td>7.65t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：MKS 坎巴拉太空家园作为乘员支持模块，可以配置为维生循环系统、乘员宿舍，也可以配备娱乐和锻炼功能，让您的坎巴拉人居住环境更加舒适。

### 功能
2.5m太空家园，提供再循环、水净化和居住功能，可住2到4人。

### 使用场景
中期基地的住人与生命维持核心，配合农业模块。

### 注意事项
居住功能依赖生命维持扩展，并持续消耗机械和电力补给。

**包含模块**：结构节点、结构节点、指令舱、电力耦合器、地面系绳、MKS 模块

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

## 16. MKS-'苔原'坎巴拉太空家园（3.75m）

![MKS-'苔原'坎巴拉太空家园（3.75m）](thumbs/Tundra_Kerbitat375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>13600</td></tr>
<tr><td>质量</td><td>9.48t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：MKS 坎巴拉太空家园作为乘员支持模块，可以配置为维生循环系统、乘员宿舍，也可以配备娱乐和锻炼功能，让您的坎巴拉人居住环境更加舒适。

### 功能
3.75m太空家园，提供再循环、水净化和居住功能，可住4到6人。

### 使用场景
中后期更大规模基地的住人与生命维持单元。

### 注意事项
居住功能依赖生命维持扩展，并持续消耗机械和电力补给。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、地面系绳、电力耦合器、MKS 模块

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

## 17. MKS-'苔原'殖民模块（2.5m）

![MKS-'苔原'殖民模块（2.5m）](thumbs/Tundra_Kolonist250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>7000</td></tr>
<tr><td>质量</td><td>4t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：这款先进的殖民模块专为长期定居点打造，能够提供充足的空间和设施。可支持最多2名坎巴拉人使用。

### 功能
2.5m殖民模块，能容纳2人，带基础生活维持和殖民地生育功能。

### 使用场景
长期定居单元，有男女乘员和空铺时会自然增员。

### 注意事项
生育需要空铺位和男女乘员，周期很长且乘员越多越慢，还要持续消耗殖民地用品。

**包含模块**：结构节点、结构节点、指令舱、电力耦合器、地面系绳、MKS 模块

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

## 18. MKS-'苔原'殖民模块（3.75m）

![MKS-'苔原'殖民模块（3.75m）](thumbs/Tundra_Kolonist375.png)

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
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：这款先进的殖民模块专为长期定居点打造，能够提供充足的空间和设施。可支持最多12名坎巴拉人使用（原文如此，但实测只能支持6人）。

### 功能
3.75m殖民模块，能容纳6人，带生活维持和殖民地生育功能。

### 使用场景
规模更大的长期定居单元，可持续自然增员。

### 注意事项
说明写可住12人，实测约6人；生育同样需要男女乘员和空铺，并消耗殖民地用品。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、ModuleScienceContainer、电力耦合器、地面系绳、MKS 模块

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

## 19. MKS-'苔原'医疗舱（2.5m）

![MKS-'苔原'医疗舱（2.5m）](thumbs/Tundra_MedBay250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>7000</td></tr>
<tr><td>质量</td><td>5t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：当您的坎巴拉人遭遇不幸，或是思乡情切时，只需将他们送入医疗舱，您船上的科学家就能帮助他们重拾快乐与健康。此功能仅对舱内的坎巴拉人有效，且会消耗殖民地物资。该医疗舱可容纳4名坎巴拉人接受治疗。

### 功能
中型医疗舱，专门治疗游客：为舱内游客延长可居时长和返家时限；计时恢复后，因思乡变成游客的乘员会恢复原职业。

### 使用场景
中期基地的疗养设施。乘员因思乡变成游客时，把他们送入舱内并开启治疗。

### 注意事项
仅对本舱内当前身份为游客的乘员生效，普通乘员不受影响；不补充补给，也不处理缺电或断粮引起的闹脾气。运行要持续耗电量和殖民地用品，医疗专家在场可提高效率，需装 USI-LS。

**包含模块**：结构节点、结构节点、指令舱、电力耦合器、地面系绳、MKS 模块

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

## 20. MKS-'苔原'医疗舱（3.75m）

![MKS-'苔原'医疗舱（3.75m）](thumbs/Tundra_MedBay375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>21000</td></tr>
<tr><td>质量</td><td>15t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：当您的坎巴拉人遭遇不幸，或是思乡情切时，只需将他们送入医疗舱，您船上的科学家就能帮助他们重拾快乐与健康。此功能仅对舱内的坎巴拉人有效，且会消耗殖民地物资。该医疗舱可容纳12名坎巴拉人接受治疗（原文如此，但实测只能支持4人）。

### 功能
大型医疗舱，专门治疗游客：为舱内游客延长可居时长和返家时限；计时恢复后，因思乡变成游客的乘员会恢复原职业。

### 使用场景
中后期基地的疗养设施。乘员因思乡变成游客时，把他们送入舱内并开启治疗。

### 注意事项
仅对本舱内当前身份为游客的乘员生效，普通乘员不受影响；不补充补给，也不处理缺电或断粮引起的闹脾气。运行要持续耗电量和殖民地用品，医疗专家在场可提高效率，需装 USI-LS。

**包含模块**：结构节点、结构节点、结构节点、结构节点、ModuleScienceContainer、指令舱、电力耦合器、地面系绳、MKS 模块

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

## 21. MKS-'苔原'小型气闸

![MKS-'苔原'小型气闸](thumbs/Tundra_MiniAirlock.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>450</td></tr>
<tr><td>质量</td><td>0.15t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
</tbody>
</table>

**描述**：一个小型气闸模块，适用于 MKS 苔原(Tundra)系列基地建设。

### 功能
小型气闸，只能容纳1人，仅提供惯性阻尼，没有其他控制和存储功能。

### 使用场景
Tundra基地的小型出入通道，适合角落位置。

### 注意事项
纯通道件，不供电也不控制，需要接到有电源的模块上。

**包含模块**：地面系绳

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

## 22. MKS-小型桁架

![MKS-小型桁架](thumbs/Tundra_MiniTruss.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>500</td></tr>
<tr><td>质量</td><td>0.25t</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
</tbody>
</table>

**描述**：一种小型管状结构，可用于连接各种 MKS 模块。支持多种连接方式，包括游侠(Ranger)系列环形连接器、标准1.25m节点、以及适合桁架连接的平滑接口，也可以连接到更大的平面上。

### 功能
小型桁架段，带有多个结构节点，主要用来连接各个MKS基地模块。

### 使用场景
基地内部走线布局时的管状连接件，兼容Ranger环形连接器。

### 注意事项
纯结构件，不提供电力、控制或存储功能，只负责结构支撑。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、地面系绳、货物部件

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

## 23. MKS-'苔原'多功能枢纽

![MKS-'苔原'多功能枢纽](thumbs/Tundra_MultiHub.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1500</td></tr>
<tr><td>质量</td><td>0.6t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：多功能枢纽具有多个连接点，适用于 MKS 游侠(Ranger)和苔原(Tundra)系列模块（包括2.5m和3.75m型）。

### 功能
多功能枢纽，自带控制核心和多个结构节点，可容纳1名乘员驻留。

### 使用场景
多方向扩展基地的汇接点，兼容Ranger和2.5m、3.75m模块。

### 注意事项
提供控制但自身不发电，需要外接电源；也不能生产资源。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点
（另有 2 个）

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

## 24. MKS-大型桁架

![MKS-大型桁架](thumbs/Tundra_MultiTruss.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>500</td></tr>
<tr><td>质量</td><td>0.5t</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
</tbody>
</table>

**描述**：一种管状结构，可用于连接各种 MKS 模块。支持多种连接方式，包括游侠(Ranger)系列环形连接器、标准1.25m节点、以及适合桁架连接的平滑接口，也可以连接到更大的平面上。

### 功能
大型桁架段，带有多个结构节点，适合大跨度连接MKS基地模块。

### 使用场景
大型基地里用来做远距离、大跨度的模块连接。

### 注意事项
纯结构件，不提供电力、控制或存储功能，只负责结构支撑。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、地面系绳、货物部件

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

## 25. 节点辅助器

![节点辅助器](thumbs/NodeHelper.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.05t</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
</tbody>
</table>

**描述**：在使用具有动态节点的部件（例如 MKS 苔原(Tundra)模块）时，可以使用该节点来“屏蔽”在建造过程中可能被误选的节点。完成后可将其移除。

### 功能
节点辅助器，用来屏蔽或占住建造时容易误选的动态节点，没有其他功能。

### 使用场景
建造Tundra这类动态节点部件时临时占位，完工就能拆。

### 注意事项
属于临时工具，用完记得拆除；不提供资源、电力或控制。

---

## 26. MKS-'苔原'核燃料工厂

![MKS-'苔原'核燃料工厂](thumbs/Tundra_NukeProc.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>93600</td></tr>
<tr><td>质量</td><td>3.411t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(2000), 可回收废料(2000)</td></tr>
</tbody>
</table>

**描述**：核燃料生产和精炼加工厂。该工厂利用高速旋转的机器对铀矿进行离心处理，生产富集铀。同时，还可以利用USI增殖技术重新处理贫化燃料，榨取出其中剩余的每一丝富集铀。该工厂适用于星际作业、航天器、空间站以及地面基地（不含散热器）。请注意，离心机不适用于坎巴拉人的娱乐目的。

### 功能
核燃料工厂，把沥青铀矿浓缩成富集铀，也能用贫化燃料增殖富集铀。

### 使用场景
为核反应堆和电力模块就地供应燃料，形成核燃料循环。

### 注意事项
生产时产热，必须配散热器；技术员在场满效率，并持续消耗机械和电。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、ModuleScienceContainer、电力耦合器、回收桶、现场维修、地面系绳、MKS 模块、配方切换
（另有 4 个）

**可选配方**（2 种）：离心机、增殖反应堆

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

**现场维修** — 工程师出舱做例行维护：补耗材、清废料并补替换件。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>执行维护</td><td>按钮</td><td>工程师 EVA 靠近（默认 5m）点击：从仓库补满机器部件和浓缩铀，排走乏燃料与可回收物，并把材料包转为替换件补满；无修理技能则提示且不生效。</td></tr>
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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 27. MKS-'苔原'电力分配单元（2.5m）

![MKS-'苔原'电力分配单元（2.5m）](thumbs/Tundra_PDU.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>30000</td></tr>
<tr><td>质量</td><td>6.825t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(24000), 富铀(20), 核废料(20)</td></tr>
</tbody>
</table>

**描述**：该模块配备有长距离电力分配系统，包括大型电池储能装置和一座小型核电站。但不包括散热器。

### 功能
2.5m电力分配单元，用富集铀发电，配24000电量储能和电力分配。

### 使用场景
中期基地的主电源，负责整座基地的发电和配电。

### 注意事项
反应堆产热，需要散热器否则过热停机；还要补给富集铀并处理贫化燃料。

**包含模块**：结构节点、结构节点、指令舱、堆芯热量、电力耦合器、过热显示、电力分配器、地面系绳、MKS 模块、转换器

**可选配方**（1 种）：核反应堆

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

**电力分配器** — 由工程师看管，把电力分配给范围内已着陆的电力耦合器。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>PDU 范围</td><td>读数</td><td>飞行中只读显示本分配器的有效供电范围：有合格工程师时显示实际米数（默认 2000m），缺工程师则提示无工程师并停止分配。</td></tr>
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

## 28. MKS-'苔原'电力分配单元（3.75m）

![MKS-'苔原'电力分配单元（3.75m）](thumbs/Tundra_PDU_375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>101250</td></tr>
<tr><td>质量</td><td>23t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(81000), 富铀(68), 核废料(68)</td></tr>
</tbody>
</table>

**描述**：该模块配备有长距离电力分配系统，包括大型电池储能装置和一座小型核电站。但不包括散热器。

### 功能
3.75m电力分配单元，反应堆更大、储能81000，适合大规模基地。

### 使用场景
后期大型基地的主电源，支撑高耗电生产链。

### 注意事项
产热更大，需要更强的散热；还要补给富集铀并处理贫化燃料。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、堆芯热量、电力耦合器、过热显示、电力分配器、地面系绳、MKS 模块、转换器

**可选配方**（1 种）：核反应堆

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

**电力分配器** — 由工程师看管，把电力分配给范围内已着陆的电力耦合器。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>PDU 范围</td><td>读数</td><td>飞行中只读显示本分配器的有效供电范围：有合格工程师时显示实际米数（默认 2000m），缺工程师则提示无工程师并停止分配。</td></tr>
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

## 29. MKS-'苔原'先遣+物资补给模块（2.5m）

![MKS-'苔原'先遣+物资补给模块（2.5m）](thumbs/Tundra_PioneerLC.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>24000</td></tr>
<tr><td>质量</td><td>1.6t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(400), 可回收废料(400), TransportCredits(100000)</td></tr>
</tbody>
</table>

**描述**：作为长期殖民地的首批组建模块之一，先遣模块具备本地物资补给能力、基础训练设施、生命维持资源回收设施、KerbNet 接入功能，以及用于外星建造的勘测站功能。包含物资补给系统，使飞船（以及直接连接在其上的物资仓库）能够参与行星物资调配，从行星库存中取用或储存物资。

### 功能
先遣补给模块，集回收、物流传送、资源勘测和建造辅助于一体，可住2人。

### 使用场景
中期基地的开拓核心兼物流枢纽，一块模块解决补给和调配。

### 注意事项
回收功能依赖生命维持扩展；物流点要靠材料转换，且自身需要外部供电。

**包含模块**：结构节点、结构节点、指令舱、ModuleProbeControlPoint、电力耦合器、ModuleKerbNetAccess、ModuleExperienceManagement、建造工头、建造辅助、行星物流、ModuleResourceDistributor、殖民地奖励
（另有 5 个）

**可选配方**（1 种）：物流传送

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

**建造工头** — 召集附近乘员与建造助手，提高 EVA 建造可承载的质量上限。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>启用建造系统</td><td>按钮</td><td>需 EVA 点击（1000m 内）：按附近乘员数和建造助手点数提高 EVA 建造的重量上限（每点×25）；本舱无工程师则点数减半，并显示当前天体下的限重。</td></tr>
</tbody>
</table>

**殖民地奖励** — 一次性收取当前天体各殖民地已累积的科研、资金和声望。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>查看殖民地奖励</td><td>按钮</td><td>飞行中点击：把当前天体各殖民地累积的科研点、资金和声望发放到账户并清零这些累计值；单项不超过 1 的暂不发，可反复领取新奖励。</td></tr>
</tbody>
</table>

**资源勘测器** — 在非家园天体表面生成可开采的资源矿脉，有数量上限。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>扫描资源矿脉</td><td>按钮</td><td>在当前位置附近随机生成一处可开采矿脉，有数量上限（默认 5）。带可展开动画的型号须先展开；家园天体默认不生成，部分型号还有扫描高度限制。</td></tr>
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

**轨道物流** — 在同一天体的在轨与地面飞船间转运资源，消耗运输积分。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>可用传输积分</td><td>读数</td><td>只读数值，每秒刷新一次：显示本飞船当前可用作轨道物流运费的传输积分，每次转运会消耗它。</td></tr>
<tr><td>轨道物流</td><td>按钮</td><td>打开轨道物流窗口：可选同一天体上装有该模块且处于着陆、溅落、待发射或入轨状态的飞船，安排资源转运并支付积分。</td></tr>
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

## 30. MKS-'苔原'先遣+物资补给模块（3.75m）

![MKS-'苔原'先遣+物资补给模块（3.75m）](thumbs/Tundra_Pioneer_375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>81000</td></tr>
<tr><td>质量</td><td>5.4t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(1350), 可回收废料(1350), TransportCredits(337525)</td></tr>
</tbody>
</table>

**描述**：作为长期殖民地的首批组建模块之一，先遣模块具备本地物资补给能力、基础训练设施、生命维持资源回收设施、KerbNet 接入功能，以及用于外星建造的勘测站功能。包含物资补给系统，使飞船（以及直接连接在其上的物资仓库）能够参与行星物资调配，从行星库存中取用或储存物资。

### 功能
3.75m先遣补给模块，集回收、物流、勘测和建造辅助于一体，可住4人。

### 使用场景
后期大型基地的重要开拓核心，兼物流枢纽。

### 注意事项
回收依赖生命维持扩展，物流点需要材料转换，自身还要外部供电。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、ModuleProbeControlPoint、电力耦合器、ModuleKerbNetAccess、ModuleExperienceManagement、建造工头、建造辅助、行星物流
（另有 7 个）

**可选配方**（1 种）：物流传送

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

**建造工头** — 召集附近乘员与建造助手，提高 EVA 建造可承载的质量上限。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>启用建造系统</td><td>按钮</td><td>需 EVA 点击（1000m 内）：按附近乘员数和建造助手点数提高 EVA 建造的重量上限（每点×25）；本舱无工程师则点数减半，并显示当前天体下的限重。</td></tr>
</tbody>
</table>

**殖民地奖励** — 一次性收取当前天体各殖民地已累积的科研、资金和声望。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>查看殖民地奖励</td><td>按钮</td><td>飞行中点击：把当前天体各殖民地累积的科研点、资金和声望发放到账户并清零这些累计值；单项不超过 1 的暂不发，可反复领取新奖励。</td></tr>
</tbody>
</table>

**资源勘测器** — 在非家园天体表面生成可开采的资源矿脉，有数量上限。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>扫描资源矿脉</td><td>按钮</td><td>在当前位置附近随机生成一处可开采矿脉，有数量上限（默认 5）。带可展开动画的型号须先展开；家园天体默认不生成，部分型号还有扫描高度限制。</td></tr>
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

**轨道物流** — 在同一天体的在轨与地面飞船间转运资源，消耗运输积分。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>可用传输积分</td><td>读数</td><td>只读数值，每秒刷新一次：显示本飞船当前可用作轨道物流运费的传输积分，每次转运会消耗它。</td></tr>
<tr><td>轨道物流</td><td>按钮</td><td>打开轨道物流窗口：可选同一天体上装有该模块且处于着陆、溅落、待发射或入轨状态的飞船，安排资源转运并支付积分。</td></tr>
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

## 31. MKS-'苔原'回收再生模块

![MKS-'苔原'回收再生模块](thumbs/Tundra_RecyclingPlant.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>3.416t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(2000), 可回收废料(2000)</td></tr>
</tbody>
</table>

**描述**：一个大型移动式回收工厂，能够接收损坏的部件和其他可回收物，并回收其中一部分原材料。

### 功能
回收再生模块，能把各种回收物重新加工成金属、化学品和聚合物。

### 使用场景
处理损坏部件和废料，给基地补回一部分原材料。

### 注意事项
只做回收不做精炼，运行时还要持续消耗机械和电力补给。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、电力耦合器、ModuleScienceContainer、地面系绳、MKS 模块、转换器

**可选配方**（1 种）：回收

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

## 32. MKS-'苔原'精炼工厂

![MKS-'苔原'精炼工厂](thumbs/Tundra_Refinery.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>55620</td></tr>
<tr><td>质量</td><td>3.420t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(2000), 可回收废料(2000)</td></tr>
</tbody>
</table>

**描述**：一个旨在支持工业化规模外太空资源开采的大型精炼厂，配备三个可配置舱室，可将各种资源精炼成有用产品。

### 功能
精炼工厂，有三个可配置工位，能把矿产炼成金属、聚合物、化学品、硅和精炼奇异矿物。

### 使用场景
中期基地的原料精炼中心，给制造和建造供料。

### 注意事项
技术员在场满效率；持续消耗机械和电，不同配方要对应原料。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、ModuleScienceContainer、电力耦合器、地面系绳、MKS 模块、配方切换、可换装工位、可换装工位
（另有 4 个）

**可选配方**（5 种）：金属、聚合物、化学制品、硅、精炼奇异矿物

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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 33. MKS-'苔原'工业级表层筛分机

![MKS-'苔原'工业级表层筛分机](thumbs/Tundra_RegSifter.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>3.457t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(2000), 可回收废料(2000)</td></tr>
</tbody>
</table>

**描述**：这个工业级筛分机旨在接收大量泥土并提取其中的有用成分，重新定义了“资源开采”的含义。

### 功能
工业级表层筛分机，可大批量筛选各类污垢，也能处理各种资源矿脉。

### 使用场景
大规模筛土取料，给基地提供石头和回收物。

### 注意事项
只能筛含量高于1%的资源；耗电和机械消耗都大，有地质学家在场更好。

**包含模块**：结构节点、结构节点、结构节点、结构节点、指令舱、ModuleScienceContainer、电力耦合器、地面系绳、MKS 模块、配方切换、可换装工位、转换器

**可选配方**（2 种）：筛分器、矿石采集器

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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 34. MKS-'苔原'移动式车间（2.5m）

![MKS-'苔原'移动式车间（2.5m）](thumbs/Tundra_Workshop250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>26200</td></tr>
<tr><td>质量</td><td>1.410t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 材料套装(200), 机械(500), 可回收废料(500), 专业零件(200)</td></tr>
</tbody>
</table>

**描述**：这个车间模块适用于小规模制造。当与更大的MKS制造模块结合使用时，还可以帮助提高效率。

### 功能
移动式车间，可以生产材料套装和机械，还能自动修理损坏的部件。

### 使用场景
中期小规模制造与维修，给基地做日常补给。

### 注意事项
和更大的制造模块组合能提高效率；持续消耗机械和电，技术员在场更好。

**包含模块**：结构节点、结构节点、指令舱、电力耦合器、颜色调整、ModuleAutoRepairer、地面系绳、建造工头、建造辅助、回收桶、MKS 模块、配方切换
（另有 2 个）

**可选配方**（3 种）：材料套装、机械、[车间]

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

**建造工头** — 召集附近乘员与建造助手，提高 EVA 建造可承载的质量上限。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>启用建造系统</td><td>按钮</td><td>需 EVA 点击（1000m 内）：按附近乘员数和建造助手点数提高 EVA 建造的重量上限（每点×25）；本舱无工程师则点数减半，并显示当前天体下的限重。</td></tr>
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

**可换装工位** — 让工位在多种转换器配方间切换，同一舱室可改用不同生产方案。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>配方：</td><td>读数</td><td>显示当前实际安装的配方名，不是正在预览的目标配方；舱室停用、只有单一配方或设为固定配置时不显示。</td></tr>
<tr><td>B1：安装 [无]</td><td>按钮</td><td>把预览中的配方正式装入工位并替换旧配方，会消耗材料；它不是卸载或清空。编辑器里直接安装，飞行中按设置需有修理技能的工程师在场且材料足够，否则不生效。</td></tr>
<tr><td>B1：下一个配置</td><td>按钮</td><td>把预览光标移到下一个未安装的配方（循环），只改变显示与安装按钮上的目标，不会立即更换生产；至少有两个可换配方时才可用。</td></tr>
<tr><td>B1：上一个配置</td><td>按钮</td><td>把预览光标移到上一个未安装的配方（循环），不消耗材料也不立即切换生产；至少有两个可换配方时才可用。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

