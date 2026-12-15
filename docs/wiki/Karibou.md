# Karibou — 远征漫游车

> 本页由 cfg 自动生成，数值取自游戏内配置。

Karibou 系列是双人/四人级远征漫游车模块。

**共 18 个部件**

---

## 01. Karibou 转接板

![Karibou 转接板](thumbs/KER_Adapter.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2000</td></tr>
<tr><td>质量</td><td>0.5t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
</tbody>
</table>

**描述**：用于驯鹿(Karibou)远征漫游车的 2.5m 转接板，带一体化着陆支柱和少量存储空间。

### 功能
Karibou 2.5m 转接板，带可展开着陆支柱，内置燃料切换，默认装液氧燃料。

### 使用场景
把 Karibou 漫游车与 2.5m 标准部件对接的过渡件，兼作小型储罐。

### 注意事项
默认装液氧燃料，可切到水、化学品、护根、补给等多种资源；储量在该级别里属最小档。

**包含模块**：USI 动画、贴图切换、燃料切换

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 02. Karibou 货舱

![Karibou 货舱](thumbs/KER_CargoBay.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>4000</td></tr>
<tr><td>质量</td><td>2.5t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
</tbody>
</table>

**描述**：为驯鹿(Karibou)远征漫游车设计的大型货舱。配有可展开坡道和充足的安装点。

### 功能
Karibou 大型货舱，带可展开坡道和多个内部、顶部安装点。

### 使用场景
运输大件载荷的漫游车货舱，坡道便于装卸。

### 注意事项
本身不储资源，要另装货箱或储罐；坡道展开前不便上下货。

**包含模块**：USI 动画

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 03. Karibou 货箱

![Karibou 货箱](thumbs/KER_Crate.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1000</td></tr>
<tr><td>质量</td><td>0.4t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
</tbody>
</table>

**描述**：为驯鹿(Karibou)远征漫游车设计的扁平储物箱，也可作为低矮的径向载荷使用。

### 功能
Karibou 扁平储物箱，可切换 28 种资源，每种上限 2500。

### 使用场景
漫游车或前哨的通用小储箱，可作低矮径向载荷。

### 注意事项
单资源固定上限 2500，初始为空；切换资源前先处理好存量。

**包含模块**：贴图切换、燃料切换

---

## 04. Karibou 乘员舱

![Karibou 乘员舱](thumbs/KER_CrewCab.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2500</td></tr>
<tr><td>质量</td><td>3t</td></tr>
<tr><td>乘员容量</td><td>4</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>补给(500), 护根(500), 电量(150)</td></tr>
</tbody>
</table>

**描述**：这个强化乘员舱能让四名坎巴拉人还算舒适地待着。

### 功能
Karibou 强化乘员舱，可容纳 4 人，自带较长可居时间，并带乘员报告实验。

### 使用场景
4 人远征漫游车或移动基地的居住核心。

### 注意事项
可居时间按 4 人分摊，超 4 人递减；需供电维持可居部件运转。

**包含模块**：ModuleScienceExperiment、ModuleScienceContainer、USI 动画、颜色调整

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 05. Karibou 平板轮舱

![Karibou 平板轮舱](thumbs/KER_FlatBed.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2500</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
</tbody>
</table>

**描述**：驯鹿(Karibou)大型轮舱的平板版本，尤其适合安装不规则或笨重的部件以便运输。

### 功能
Karibou 平板轮舱，带 10 个货物安装节点和左右轮节点。

### 使用场景
作为底盘承载不规则或笨重部件，适合运输大型设备、货箱。

### 注意事项
纯结构件，要自行加装轮子、储罐或设备。

**包含模块**：USI 动画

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 06. Karibou UKS 多向枢纽

![Karibou UKS 多向枢纽](thumbs/KER_Hub.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>11650</td></tr>
<tr><td>质量</td><td>1.5t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>电量(400), 机械(500), 补给(500), 护根(500)</td></tr>
</tbody>
</table>

**描述**：用于驯鹿(Karibou)远征漫游车的模块，可安装标准 MKS Mark-V 模块，也可用于空间站。

### 功能
Karibou 多向枢纽，可安装 MKS Mark-V 标准部件，并储有电、机械件、补给和护根。

### 使用场景
把漫游车扩展成能对接 MKS 部件的移动基地核心或空间站节点。

### 注意事项
机械件用于 MKS 设备维护；多向节点多，装配时注意朝向。

**包含模块**：USI 动画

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 07. Karibou 储物箱

![Karibou 储物箱](thumbs/KER_INVCrate.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1000</td></tr>
<tr><td>质量</td><td>0.4t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
</tbody>
</table>

**描述**：为驯鹿(Karibou)远征漫游车设计的扁平储物箱，也可作为低矮的径向载荷使用。

### 功能
Karibou 储物箱，提供 24 个库存槽位，用来放可搬物件。

### 使用场景
存放工具、部件等随身物件的仓库。

### 注意事项
只存库存物件、不存资源，和资源箱用途不同。

**包含模块**：库存格

---

## 08. Karibou 客舱

![Karibou 客舱](thumbs/KER_PassengerCab.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2500</td></tr>
<tr><td>质量</td><td>3t</td></tr>
<tr><td>乘员容量</td><td>10</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>电量(150), 补给(500), 护根(500)</td></tr>
</tbody>
</table>

**描述**：一些会计在核算登月任务的数字时，纳闷为什么短途飞行需要那么多电视。于是比尔拆掉了一台，装上了座椅。现在它能装“宰”更多坎巴拉人，尽管有人抱怨这简直是“沙丁鱼罐头”。

### 功能
Karibou 客舱，可容纳 10 人，但本身没有可居部件。

### 使用场景
大批人员短途转运，比如从着陆点到基地。

### 注意事项
10 人挤一舱、长住舒适度差，且无可居加成，需另配居住舱。

**包含模块**：USI 动画、颜色调整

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 09. Karibou 控制模块

![Karibou 控制模块](thumbs/KER_RCSBlock.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2000</td></tr>
<tr><td>质量</td><td>0.8t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 单组元推进剂(500)</td></tr>
</tbody>
</table>

**描述**：2.5m 直列式控制模块，配有反作用轮和高推力 RCS 模块。

### 功能
Karibou 2.5m 直列控制部件，带强反应轮和单组元 RCS 推力。

### 使用场景
给大型漫游车或垂直起降机提供强姿态控制和横向平移。

### 注意事项
RCS 耗单组元燃料，需备足；反应轮持续耗电。

**包含模块**：ModuleReactionWheel、ModuleRCS

---

## 10. Karibou 径向探针

![Karibou 径向探针](thumbs/KER_RadialProbe.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1500</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>电量(10)</td></tr>
</tbody>
</table>

**描述**：专门用于辅助对准 VTOL 飞行器（例如驯鹿(Karibou)漫游车）的小型径向探针。

### 功能
Karibou 径向探针，带无人控制、小型反应轮、SAS 和天线。

### 使用场景
为垂直起降机或漫游车提供无人控制和姿态辅助对正。

### 注意事项
储电仅 10，长时间无人操控需外部供电；控制力矩小，主要作辅助。

**包含模块**：指令舱、ModuleReactionWheel、数据发射器

---

## 11. Karibou 远征漫游车

![Karibou 远征漫游车](thumbs/KER_RoverCab.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>4500</td></tr>
<tr><td>质量</td><td>3t</td></tr>
<tr><td>乘员容量</td><td>3</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>电量(500), 补给(500), 护根(500)</td></tr>
</tbody>
</table>

**描述**：驯鹿(Karibou)远征漫游车是一款强化、长程漫游车，能运货、探索并执行常规建造任务。

### 功能
Karibou 远征漫游车驾驶舱，可容纳 3 人，集操控、科研、通信与基础居住。

### 使用场景
漫游车中枢驾驶舱，是全车的控制核心。

### 注意事项
需至少 1 名驾驶员；可居仅够 1 乘员月，长住仍需专门居住部件。

**包含模块**：指令舱、ModuleReactionWheel、ModuleScienceExperiment、ModuleScienceContainer、USI 动画、颜色调整、FlagDecal、FlagDecal、数据发射器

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 12. Karibou S.A.B.R.E. 引擎

![Karibou S.A.B.R.E. 引擎](thumbs/KER_SABRE.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>6000</td></tr>
<tr><td>质量</td><td>3t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>进气(2)</td></tr>
</tbody>
</table>

**描述**：可径向安装的 S.A.B.R.E. 引擎。

### 功能
Karibou 可径向安装的 S.A.B.R.E. 引擎，有吸气与闭循环两种模式。

### 使用场景
给漫游车或飞行器提供大气内喷气加真空火箭的两用动力，节省氧化剂。

### 注意事项
吸气模式需大气含氧，高空或真空要切闭循环、消耗氧化剂；产热高，注意散热。

**包含模块**：MultiModeEngine、ModuleEnginesFX、ModuleEnginesFX、ModuleGimbal、ModuleSurfaceFX、ModuleSurfaceFX、ModuleResourceIntake

---

## 13. 可展开应急庇护所

![可展开应急庇护所](thumbs/KER_Shelter.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2500</td></tr>
<tr><td>质量</td><td>.24t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
</tbody>
</table>

**描述**：这个应急庇护所可为两名坎巴拉人提供充足空间，适合短期任务或行星表面的应急居住。

### 功能
可展开应急庇护所，充气后可容纳 2 人。

### 使用场景
行星表面短期任务或应急居住，也能给漫游车临时加 2 个床位。

### 注意事项
必须完全充气才提供乘员位和可居加成；未充气时没有乘员位。

**包含模块**：颜色调整、USI 动画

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 14. Karibou 货罐

![Karibou 货罐](thumbs/KER_Tank.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1000</td></tr>
<tr><td>质量</td><td>0.4t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
</tbody>
</table>

**描述**：为驯鹿(Karibou)远征漫游车设计的扁平储罐，也可作为低矮的径向载荷使用。

### 功能
Karibou 扁平货罐，可切换 8 种燃料或资源。

### 使用场景
漫游车的通用燃料与资源储罐，可作低矮径向载荷。

### 注意事项
只有 8 种资源可选，容量随资源差别很大，初始为空。

**包含模块**：贴图切换、燃料切换

---

## 15. Karibou VTOL 引擎

![Karibou VTOL 引擎](thumbs/KER_VTOL.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2500</td></tr>
<tr><td>质量</td><td>3t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>液体燃料(180), 氧化剂(220), 电量, 单组元推进剂</td></tr>
</tbody>
</table>

**描述**：重型双联 VTOL 引擎，用于辅助驯鹿(Karibou)远征漫游车着陆。一体化设计。

### 功能
Karibou 重型双联垂直起降引擎，单台 250kN，双喷管各 20° 矢量。

### 使用场景
辅助 Karibou 漫游车垂直着陆和短距起降。

### 注意事项
大气效率随高度变化、消耗较大；运转时还能发电和产单组元，可作应急电源。

**包含模块**：ModuleAlternator、ModuleAlternator、ModuleEngines、ModuleGimbal、ModuleGimbal

---

## 16. Karibou 轮式储物柜

![Karibou 轮式储物柜](thumbs/KER_WheelBay.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2500</td></tr>
<tr><td>质量</td><td>2t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：这个轮舱有插槽，可以为你的驯鹿(Karibou)漫游车添加轮子，大型电池组，以及存储资源和其他物品的空间。

### 功能
Karibou 轮式储物柜，既是挂轮子的轮舱，又是大容量储箱。

### 使用场景
远征漫游车底盘，兼顾载轮和囤补给。

### 注意事项
默认初始装 10000 补给，切换资源会占用容量；轮节点需另装轮胎。

**包含模块**：USI 动画、贴图切换、燃料切换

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 17. Karibou 轮式储物舱（short）

![Karibou 轮式储物舱（short）](thumbs/KER_WheelBay_Short.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2000</td></tr>
<tr><td>质量</td><td>1t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：这个轮舱有插槽，可以为你的驯鹿(Karibou)漫游车添加轮子，大型电池组，以及存储资源和其他物品的空间。

### 功能
Karibou 轮式储物舱短款，带轮节点，也是储箱。

### 使用场景
短轴距或紧凑漫游车的轮舱兼储箱。

### 注意事项
默认初始装 5000 补给，容量约为长款一半；同样需另装轮子。

**包含模块**：贴图切换、燃料切换

---

## 18. Karibou 模块化轮胎

![Karibou 模块化轮胎](thumbs/KER_Wheel_01.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>500</td></tr>
<tr><td>质量</td><td>0.05t</td></tr>
<tr><td>制造商</td><td>USI-载具部门</td></tr>
<tr><td>可存储</td><td>电量</td></tr>
</tbody>
</table>

**描述**：一个可折叠的轮子，设计与驯鹿(Karibou)探险漫游者集成。

### 功能
Karibou 模块化可折叠轮胎，最高时速 37m/s，带转向与刹车。

### 使用场景
Karibou 漫游车的标准驱动轮，装在轮舱或车架轮节点上。

### 注意事项
电机耗电 3.5/秒，需电池或发电支持；收放也费电。

**包含模块**：车轮底座、车轮悬挂、车轮转向、车轮电机、车轮刹车、FXModuleLookAtConstraint、车轮展开

---

