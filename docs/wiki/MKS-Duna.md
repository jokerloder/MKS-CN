# MKS — Duna 系列（中型）

> 本页由 cfg 自动生成，数值取自游戏内配置。

Duna 系列是中型模块，用 Ranger 模块增强。

**共 7 个部件**

---

## 01. MKS-'杜纳'农业模块

![MKS-'杜纳'农业模块](thumbs/Duna_Agriculture.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5000</td></tr>
<tr><td>质量</td><td>0.663t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(100), 可回收废料(100), 有机物(100)</td></tr>
</tbody>
</table>

**描述**：这个模块为您的殖民地带来了更先进的农业技术。虽然它自身的空间有限，但它可以利用其他更具拓展性的模块，通过各种农业途径来帮助您补充物资。

### 功能
可展开的农业模块，把回收废料、本地基质和污垢加工成食物补给与有机物。

### 使用场景
早期前哨的食物生产核心，配合回收模块和储罐组成闭合补给链。

### 注意事项
主要配方需要生物学家或农业专家在场才满效率，并持续消耗肥料、水和机械。可展开，落地后要先部署。

**包含模块**：指令舱、电力耦合器、地面系绳、MKS 模块、配方切换、可换装工位、转换器、ModuleScienceContainer、通用动画、USI 动画、重量分配器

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳；USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 02. MKS-'杜纳'坎巴拉太空家园

![MKS-'杜纳'坎巴拉太空家园](thumbs/Duna_Kerbitat.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5000</td></tr>
<tr><td>质量</td><td>4.45t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：坎巴拉太空家园为您带来家一般的舒适体验，而且我们保证，与竞争对手相比，其爆炸性减压的可能性至少降低了30%。它可以设置为生命维持资源回收器（独立式或行星水过滤系统），或者作为您的坎巴拉人的共享生活空间。

### 功能
可展开的居住模块，提供再循环、水净化和居住三种模式，可住4人并提升居住舒适度。

### 使用场景
早期基地的住人核心，配合农业和医疗模块维持长期驻留。

### 注意事项
居住和回收功能要装生命维持扩展才生效；居住加成只是乘数，长期驻留还得靠更多生活空间。

**包含模块**：指令舱、电力耦合器、地面系绳、MKS 模块、ModuleScienceContainer、通用动画、USI 动画、重量分配器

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳；USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 03. MKS-'杜纳'殖民模块

![MKS-'杜纳'殖民模块](thumbs/Duna_Kolonist.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3500</td></tr>
<tr><td>质量</td><td>2t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：这个先进的殖民模块专为长期定居设计，提供了充足的空间和生活设施以供长期居住。可支持一名坎巴拉人生活。

### 功能
小型单人殖民舱，能容纳1名坎巴拉人，并提供基本的生活维持扩展。

### 使用场景
早期最小的居住单元，用来安置第一名驻守队员。

### 注意事项
只提供生活维持，没有生育和殖民增长功能；需要殖民地用品补给，并依赖生命维持扩展。

**包含模块**：指令舱、地面系绳、电力耦合器、MKS 模块、ModuleScienceContainer、通用动画、USI 动画、重量分配器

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳；USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 04. MKS-'杜纳'物资补给中心

![MKS-'杜纳'物资补给中心](thumbs/Duna_LogCenter.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5000</td></tr>
<tr><td>质量</td><td>2.2t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), TransportCredits(100000)</td></tr>
</tbody>
</table>

**描述**：物资补给中心使飞船（以及直接连接在其上的物资仓库）能够参与行星物资调配，从行星库存中取用或储存物资。

### 功能
基地物流中心，把材料和燃料转换成物流点，并参与行星与轨道间的物资调配。

### 使用场景
基地扩张期的物流枢纽，把本地产出转运到其他基地或轨道站。

### 注意事项
物流转换没有专业技能加成，但要持续供给材料和电，物流点还要与殖民地库存联动才能用。

**包含模块**：指令舱、ModuleProbeControlPoint、电力耦合器、ModuleResourceDistributor、行星物流、地面系绳、轨道物流、MKS 模块、转换器、ModuleScienceContainer、通用动画、USI 动画
（另有 1 个）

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳；USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 05. MKS-'杜纳'医疗舱

![MKS-'杜纳'医疗舱](thumbs/Duna_MedBay.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3500</td></tr>
<tr><td>质量</td><td>2.5t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：当您的坎巴拉人遭遇不幸，或是思乡情切时，只需将他们送入医疗舱，您船上的科学家就能帮助他们重拾快乐与健康。此功能仅对舱内的坎巴拉人有效，且会消耗殖民地物资。该医疗舱可容纳2名坎巴拉人接受治疗。

### 功能
小型医疗舱，专门治疗游客：为舱内游客延长可居时长和返家时限；计时恢复后，因思乡变成游客的乘员会恢复原职业。

### 使用场景
早期基地的疗养设施。乘员因思乡变成游客时，把他们送入舱内并开启治疗。

### 注意事项
仅对本舱内当前身份为游客的乘员生效，普通乘员不受影响；不补充补给，也不处理缺电或断粮引起的闹脾气。运行要持续耗电量和殖民地用品，医疗专家在场可提高效率，需装 USI-LS。

**包含模块**：指令舱、地面系绳、电力耦合器、MKS 模块、ModuleScienceContainer、通用动画、USI 动画、重量分配器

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳；USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 06. MKS-'杜纳'能源调配模块

![MKS-'杜纳'能源调配模块](thumbs/Duna_PDU.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>10000</td></tr>
<tr><td>质量</td><td>4.325t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(15000), 富铀(10), 核废料(10)</td></tr>
</tbody>
</table>

**描述**：该模块配备有远程电力分配系统，包括大容量蓄电池组和小型核电站。但不包含散热器。

### 功能
核电调配模块，用富集铀发电，附带氙气副产物和15000电量储能。

### 使用场景
早期前哨的电源中心，可为整座基地供电并副产氙气。

### 注意事项
反应堆产热，必须外接散热器，否则会过热停机；还要定期补给富集铀并处理贫化燃料。

**包含模块**：指令舱、过热显示、堆芯热量、地面系绳、电力耦合器、电力分配器、MKS 模块、转换器、ModuleScienceContainer、通用动画、USI 动画、重量分配器

**可选配方**（1 种）：核反应堆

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳；USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 07. MKS-'杜纳'先遣模块

![MKS-'杜纳'先遣模块](thumbs/Duna_Pioneer.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5000</td></tr>
<tr><td>质量</td><td>0.8t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000), 机械(400), 可回收废料(400)</td></tr>
</tbody>
</table>

**描述**：作为长期殖民地的首批组建模块之一，先遣模块具备本地物资补给能力、基础训练设施、生命维持资源回收设施、KerbNet 接入功能，以及用于外星建造的勘测站功能。

### 功能
可展开的先遣模块，集补给回收、建造辅助、资源勘测和殖民奖励于一身，是基地的起点。

### 使用场景
首批着陆时的开拓核心，适合作为基地的第一块拼图。

### 注意事项
自身不发电，需要外部供电；不带行星物流，物流要另配补给中心；回收功能依赖生命维持扩展。

**包含模块**：指令舱、ModuleProbeControlPoint、电力耦合器、ModuleKerbNetAccess、ModuleExperienceManagement、建造工头、建造辅助、ModuleResourceDistributor、殖民地奖励、资源勘测器、地面系绳、MKS 模块
（另有 4 个）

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳；USI 动画：Deploy Module、Retract Module、Toggle Module

---

