# MKS — 通用部件

> 本页由 cfg 自动生成，数值取自游戏内配置。

MKS 全部部件（含 Duna/Tundra/Atlas/Ranger 各系列）。

**共 92 个部件**

---

## 01. 爆破装置

![爆破装置](thumbs/USI_DeomlitionBlock.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>100</td></tr>
<tr><td>质量</td><td>0.001t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：这种爆破装药可用来拆解并回收单个部件、清除已连接的部件，或者直接摧毁整艘飞行器。切勿食用。

### 功能
爆破装置，可在舱外把待拆部件炸成回收物或材料套装，用于基地改建时清理旧舱段。

### 使用场景
基地扩建后拆除旧舱段、清理冗余部件时使用，拆前要先在附近摆好能接收对应物资的回收仓。

### 注意事项
拆解不可逆，触发即爆炸并摧毁目标，动手前先存档；回收仓超过2000m接收不到的部分会白白损失，装置本身不耗电也不需技能。

**包含模块**：部件拆解、部件拆解、货物部件

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**部件拆解** — 让出舱殖民者把选定的部件、舱段或整船拆成可回收物。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>报废部件</td><td>按钮</td><td>需 EVA 在 5m 内。拆解本部件及其直接父部件，每件按约 80% 质量折算成可回收物；存入 2000m 内回收箱，装不下的部分丢失。</td></tr>
<tr><td>报废舱段</td><td>按钮</td><td>需 EVA 在 5m 内。从本部件的父部件起，把整条分支（父件及其所有下级子件）逐件拆解回收；若本部件是根部件，则只回收它自己。</td></tr>
<tr><td>报废飞行器</td><td>按钮</td><td>需 EVA 在 5m 内。把当前整艘飞船的全部部件逐件拆解为可回收物；每件按约 80% 质量折算，存入 2000m 内回收箱，未装下的部分丢失。</td></tr>
</tbody>
</table>

---

## 02. MKS-'杜纳'农业模块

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

## 03. MKS-'杜纳'坎巴拉太空家园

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

## 04. MKS-'杜纳'殖民模块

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

## 05. MKS-'杜纳'物资补给中心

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

## 06. MKS-'杜纳'医疗舱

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

## 07. MKS-'杜纳'能源调配模块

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

## 08. MKS-'杜纳'先遣模块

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

## 09. “向日葵”便携式照明套件

![“向日葵”便携式照明套件](thumbs/MKS_LightGlobe.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>500</td></tr>
<tr><td>质量</td><td>0.01t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：一款可完全展开的、便携式的照明套件。内置有太阳能板。当太阳能板电力不足时，也可以使用电力耦合装置供电。

### 功能
“向日葵”便携式照明套件，展开后当灯具用，自带小太阳能板给100电量电池充电，也能兼作无人指挥节点。

### 使用场景
早期行星前哨、临时营地和基地外侧的补光与应急电源，白天充电、夜里给作业面照明。

### 注意事项
照明和无人指挥都持续耗电，长期不见光要留意电量；实际取电要看附近配电节点的工作范围，别指望隔很远也能供电。

**包含模块**：ModuleDeployableSolarPanel、USI 动画、ModuleLight、电力耦合器、物流消耗器、指令舱、货物部件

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module

---

## 10. MEU-100 脉冲式钻机

![MEU-100 脉冲式钻机](thumbs/MKS_Drill_01.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1112</td></tr>
<tr><td>质量</td><td>0.2t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
</tbody>
</table>

**描述**：MEU-100 脉冲式钻机可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。

### 功能
MEU-100脉冲式钻机，紧凑型地表采矿机，可从多种矿物中选一种开采，是早期基地的矿石来源。

### 使用场景
早中期行星表面基地的紧凑采矿机，先采一种当地矿物供给产线，可装在小着陆器或基地边缘。

### 注意事项
钻探专家能提高效率；工作产热，需配散热器和供电，过热会自动停机。飞行中换配方要维修职业乘员出舱，消耗专业零件和材料套装。

**包含模块**：动画组、过热显示、堆芯热量、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 11. MEU-100A 脉冲式钻机

![MEU-100A 脉冲式钻机](thumbs/MKS_Drill_01A.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1223</td></tr>
<tr><td>质量</td><td>0.278t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
</tbody>
</table>

**描述**：这是MEU-100 脉冲式钻机的自动化型号，可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。

### 功能
MEU-100A自动化钻机，MEU-100的无人型号，不依赖钻探专家，仍可开采多种矿物。

### 使用场景
无人值守前哨或想把专家留给别处的早期采矿区，用较低效率换取自动化运行。

### 注意事项
不享受专家加成，但照样耗电产热，散热不能省；飞行中换配方仍需维修职业乘员出舱，消耗专业零件和材料套装。

**包含模块**：动画组、过热显示、堆芯热量、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 12. MEU-500 脉冲式钻机

![MEU-500 脉冲式钻机](thumbs/MKS_Drill_02.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>7997</td></tr>
<tr><td>质量</td><td>0.984t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
</tbody>
</table>

**描述**：MEU-500 脉冲式钻机可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。每个钻头的产热量、功率和产量都是独立的。

### 功能
MEU-500脉冲式钻机，中期工业级地表采矿机，产量比MEU-100更高，可从多种矿物中选一种开采。

### 使用场景
中期地表工业基地的采矿主力，配合加工机、大储罐和稳定发电散热，持续供应一种矿物。

### 注意事项
钻探专家能提高效率；工作产热强，要配足散热器，过热会自动停机。飞行中换配方需维修职业乘员出舱，消耗专业零件和材料套装。

**包含模块**：动画组、过热显示、堆芯热量、外观变体、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 13. MEU-500A 脉冲式钻机

![MEU-500A 脉冲式钻机](thumbs/MKS_Drill_02A.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>8796</td></tr>
<tr><td>质量</td><td>0.983t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
</tbody>
</table>

**描述**：这是MEU-500 脉冲式钻机的自动化型号，可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。每个钻头的产热量、功率和产量都是独立的。

### 功能
MEU-500A自动化钻机，MEU-500的无人型号，无需钻探专家也能稳定采矿。

### 使用场景
无人前哨的中型自动采矿区，用来接替MEU-100A上量，接入加工机和储罐组成的供矿线。

### 注意事项
效率比MEU-500低，耗电少些，但照样产热并会自动停机，散热不能省；换配方需维修职业乘员出舱，消耗专业零件和材料套装。

**包含模块**：动画组、过热显示、堆芯热量、外观变体、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 14. 工业条带采矿机

![工业条带采矿机](thumbs/MKS_Drill_03.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>6000</td></tr>
<tr><td>质量</td><td>8.332t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
</tbody>
</table>

**描述**：这款工业条带采矿机可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。每个钻头的产热量、功率和产量都是独立的。

### 功能
工业条带采矿机，大型地表采矿设备，可长时间连续开采一种矿物，产量远高于脉冲式钻机。

### 使用场景
中后期大型行星基地的工业供矿主力，给多台加工机和大储罐喂料，要配大功率发电和散热阵列。

### 注意事项
钻探专家能提高效率；设备产热很强，散热不足会降效甚至停机。换配方要维修职业乘员出舱，消耗专业零件和材料套装。

**包含模块**：动画组、过热显示、堆芯热量、外观变体、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 15. 自动化工业条带采矿机

![自动化工业条带采矿机](thumbs/MKS_Drill_03A.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>43993</td></tr>
<tr><td>质量</td><td>6.55t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
</tbody>
</table>

**描述**：这款自动化工业条带采矿机可用于从星球表面开采有价值的资源。由于其配备有各种型号的可更换钻头，该钻机可以专注于开采某一特定资源，也可以同时开采所有资源，后续再进行分类。每个钻头的产热量、功率和产量都是独立的。

### 功能
自动化工业条带采矿机，无需钻探专家的大型采矿设备，适合无人值守的规模化供矿。

### 使用场景
后期大型前哨的自动化采矿，配合多台加工设备和大型散热阵列，稳定供应大批量矿物。

### 注意事项
效率略低于工业条带采矿机，耗电也稍少，但产热依旧强，散热不能省；换配方仍需维修职业乘员出舱，消耗专业零件和材料套装。

**包含模块**：动画组、过热显示、堆芯热量、外观变体、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 16. MKS-坎巴拉轨道™柔性管道

![MKS-坎巴拉轨道™柔性管道](thumbs/MKS_FlexOTube.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.05t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：可扩展、可弯曲、可连接的管状通道，长度可达50m。需要KAS模组才能正常使用。

### 功能
MKS柔性管道，短管段结构件，可表面连接和堆叠，带可开关的发光装饰。

### 使用场景
基地或空间站的固定短管连接和装饰；当前环境按硬质结构管规划，别指望它自动伸缩。

### 注意事项
目前没有自动弯曲、抓钩对接或乘员通行功能，跨接间隙要用别的部件；别把它当可伸缩通道。

**包含模块**：颜色调整

---

## 17. 充气式燃料罐

![充气式燃料罐](thumbs/MKS_InflationTank.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>500</td></tr>
<tr><td>质量</td><td>0.25t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>液体燃料(315), 氧化剂(385)</td></tr>
</tbody>
</table>

**描述**：一个充气式液燃液氧储罐！

### 功能
充气式燃料罐，轻量油箱，装满时提供315L液体燃料和385L氧化剂，罐体随油量充气。

### 使用场景
给以液体燃料和氧化剂为推进剂的着陆器或上升级当油箱，适合空罐运输，到轨或落地后再加注。

### 注意事项
充气外观只是油量指示，不是手动展开，也不会凭空扩容；泄放燃料不可逆，着陆前先确认剩余油量。

**包含模块**：USIAnimatedFuelTank、ModuleFuelJettison

---

## 18. 着陆稳定器

![着陆稳定器](thumbs/MKS_LandingLeg.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>100</td></tr>
<tr><td>质量</td><td>0.053t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：一个大型稳定器，能确保你的载荷或基地组件安全着陆，非常适合在你找不到平坦地面降落时使用！

### 功能
着陆稳定器，可反复展开和收起，用来支撑着陆器或基地舱，并提供地面系留固定。

### 使用场景
行星着陆器、基地舱的着陆支承，尤其适合不平坦地表；落地后展开并开启地面系留防滑移。

### 注意事项
地面系留默认关闭，要在部件菜单或动作组里手动开启，切换会同步整船同类部件；它不带轮子、引擎或发电，只负责支撑稳定。

**包含模块**：通用动画、地面系绳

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

## 19. 着陆模块化轮组

![着陆模块化轮组](thumbs/MKS_LandingWheel.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>100</td></tr>
<tr><td>质量</td><td>0.05t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>电量</td></tr>
</tbody>
</table>

**描述**：一个小型车轮，用于移动基地组件。

### 功能
着陆模块化轮组，小型电动脚轮，带悬挂、转向、驱动和制动，可收放，用来在地面搬移基地模块。

### 使用场景
已着陆基地模块、小车或摆渡底座的短途移动，配合展开的支腿低速定位，不适合高速长途行驶。

### 注意事项
驱动耗电，脱离基地电网前先确认供电；它没有自带发电机和电量储备，收起和展开通过部件菜单切换。

**包含模块**：车轮底座、车轮悬挂、车轮转向、车轮电机、车轮刹车、车轮展开

---

## 20. 微波电能收发器

![微波电能收发器](thumbs/UKS_PowerAntenna.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：允许通过微波来传递电能。这项先进技术足够可靠，即使在没有技术人员留守的偏远基地也能正常运作。

### 功能
微波电能收发器，远距离配电节点，把富余电量送给附近已着陆的用电设备，本身不发电也不储电。

### 使用场景
行星表面分散基地之间的电力调度，跨基地给带耦合器的设备补电，适合搭配太阳能、反应堆和储能仓。

### 注意事项
只对已着陆的目标起作用，在轨或飞行中的设备送不了电；别把它当电池，实际供电范围取决于配电节点的工作范围。

**包含模块**：电力分配器、电力耦合器、物流消耗器

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 21. 电力耦合器

![电力耦合器](thumbs/UKS_PowerBox.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>0.05t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：允许通过物理电缆来传输电能。

### 功能
电力耦合器，短程配电节点，在同一基地或近距离设备之间调配电量，本身不发电也不储电。

### 使用场景
基地内部和相近地面设备之间的配电，500m内给带耦合器的部件供电；跨基地则用微波电能收发器。

### 注意事项
附近没有工程师时不会工作，并会提示缺少工程师；只在已着陆时供电，别把它当电池。

**包含模块**：电力分配器、电力耦合器、物流消耗器

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 22. 材料加工设备（1.25m）

![材料加工设备（1.25m）](thumbs/MKS_Processor125.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>10000</td></tr>
<tr><td>质量</td><td>0.031t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>机械(90), 可回收废料(90)</td></tr>
</tbody>
</table>

**描述**：材料加工设备（ MPU ）使您能够快速将星球资源加工成有用的产品。它既可独立使用，也可用于提高苔原(Tundra)系列精炼机的生产效率。MPU还具备先进的自动化控制功能，可在无需人员在场的情况下高效运行。

### 功能
1.25m材料加工设备，小型加工机，能把当地矿石加工成推进剂、金属、聚合物和肥料等多种产物。

### 使用场景
小型前哨或早期基地的入门加工设备，就地取材供油供建材；后期可切换破碎机或熔炼炉模式做效率助推。

### 注意事项
工作时产热，且本机不会自动停机，必须自备散热和稳定供电；换配方要维修职业乘员出舱，消耗专业零件、材料套装和电量。

**包含模块**：过热显示、堆芯热量、地面系绳、行星物流、MKS 模块、配方切换、可换装工位、转换器

**可选配方**（11 种）：液体燃料/氧化剂、液体燃料、单组元推进剂、化学制品、金属、聚合物、肥料(石膏)、肥料(矿产Mineral)、硅、[破碎机]
…共 11 种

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

## 23. 材料加工设备（2.5m）

![材料加工设备（2.5m）](thumbs/MKS_Processor250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>20000</td></tr>
<tr><td>质量</td><td>0.887t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>机械(650), 可回收废料(650)</td></tr>
</tbody>
</table>

**描述**：材料加工设备（ MPU ）使您能够快速将星球资源加工成有用的产品。它既可独立使用，也可用于提高苔原(Tundra)系列精炼机的生产效率。MPU还具备先进的自动化控制功能，可在无需人员在场的情况下高效运行。

### 功能
2.5m材料加工设备，中型加工机，双转换器可并行出料，把矿石加工成推进剂、金属、聚合物和肥料等产物。

### 使用场景
中等规模殖民地的主加工设备，适合已有采矿和电力散热基础的中期基地，两路可分别选不同配方。

### 注意事项
首个转换器不会自动停机，第二个仍会停机，散热别只盯一处；换配方要维修职业乘员出舱，消耗专业零件、材料套装和电量。

**包含模块**：过热显示、堆芯热量、地面系绳、行星物流、MKS 模块、配方切换、可换装工位、可换装工位、转换器、转换器

**可选配方**（11 种）：液体燃料/氧化剂、液体燃料、单组元推进剂、化学制品、金属、聚合物、肥料(石膏)、肥料(矿产Mineral)、硅、[破碎机]
…共 11 种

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

## 24. 材料加工设备（3.75m）

![材料加工设备（3.75m）](thumbs/MKS_Processor375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>50000</td></tr>
<tr><td>质量</td><td>2.901t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>机械(2000), 可回收废料(2000)</td></tr>
</tbody>
</table>

**描述**：材料加工设备（ MPU ）使您能够快速将星球资源加工成有用的产品。它既可独立使用，也可用于提高苔原(Tundra)系列精炼机的生产效率。MPU还具备先进的自动化控制功能，可在无需人员在场的情况下高效运行。

### 功能
3.75m材料加工设备，大型加工机，三台转换器可各自选配方并行出料，是后期加工中心主力。

### 使用场景
大规模工业殖民地或大型加工中心，适合电力、散热和原料储备充足的后基地；也能分出槽位做破碎或熔炼助推。

### 注意事项
三台转换器中只有第一台不会自动停机，另外两台过热会停；换配方要维修职业乘员出舱，消耗专业零件、材料套装和电量。

**包含模块**：过热显示、堆芯热量、地面系绳、行星物流、MKS 模块、配方切换、可换装工位、可换装工位、可换装工位、转换器、转换器、转换器

**可选配方**（11 种）：液体燃料/氧化剂、液体燃料、单组元推进剂、化学制品、金属、聚合物、肥料(石膏)、肥料(矿产Mineral)、硅、[破碎机]
…共 11 种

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

## 25. 空中吊车

![空中吊车](thumbs/MKS_SkyCrane.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>800</td></tr>
<tr><td>质量</td><td>0.65t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：一台空中吊车，配备有4个可展开的引擎。

### 功能
空中吊车，可展开引擎的反推吊装设备，用来在行星表面吊装、空投或原位放置基地模块。

### 使用场景
基地模块的吊装和空投，用反推和姿控低速定位；配合施工链，或给带施工指挥舱的飞船贡献施工点。

### 注意事项
先展开引擎再点火；引擎自耗液体燃料和氧化剂，自带电量只够姿控，不是燃料。工作时产热大，尾焰还会损伤周围部件。

**包含模块**：通用动画、ModuleEngines、ModuleReactionWheel、建造辅助

---

## 26. 大跨度着陆器

![大跨度着陆器](thumbs/WideLeg.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.05t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：内置旋转功能的大跨度着陆器，适用于紧凑型载荷。

### 功能
大跨度着陆器，宽支腿支撑部件，支腿可两向旋转对准落点，再展开稳定器固定。

### 使用场景
紧凑型着陆载荷、基座或需要从不同方向放下宽支腿的地面基地，落地后配合地面系留防漂移。

### 注意事项
旋转和展开是独立动作，按地形选方向避免穿模；地面系留默认关闭，需手动开启。结构强度不高，别当重型硬着陆缓冲。

**包含模块**：通用动画、通用动画、通用动画、地面系绳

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

## 27. MKS-'游侠'农业模块

![MKS-'游侠'农业模块](thumbs/Ranger_AgModule.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>12725</td></tr>
<tr><td>质量</td><td>1.251t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>补给(250), 肥料(100), 护根(100), 机械(500), 可回收废料(500), Construction(1000)</td></tr>
</tbody>
</table>

**描述**：一种可展开和收回的温室，可以配置为基于藻类的农场和生物过滤器，利用回收废料（呕！）或本地资源（如基质或土壤，加上水）维持运行。需要消耗化肥，并可用来辅助更大型的温室模块。为了达到最佳效率，请确保有经验丰富的科学家参与。

### 功能
可展开温室，用废料或基质加水生产食物补给，自带温室效率增幅。

### 使用场景
Ranger小基地的食物生产单元，配合储罐和回收模块维持补给。

### 注意事项
持续消耗肥料，有生物学家在场效率更高；可展开，Ranger系列通常要工程师出舱部署。

**包含模块**：颜色调整、USI 动画、可分配重量货物、地面系绳、MKS 模块、配方切换、可换装工位、转换器、货物部件

**可选配方**（4 种）：空气种植、耕种(基质)、耕种(污垢)、[温室]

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

## 28. MKS-'游侠'气闸

![MKS-'游侠'气闸](thumbs/Ranger_Airlock.png)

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

**描述**：一个小型气闸，适用于 MKS 游侠(Ranger)或'Duna'系列模块

### 功能
小型气闸通道，用来连接基地模块并提供出舱口，本身没有其他功能。

### 使用场景
连接Ranger与Duna模块、给基地加一个EVA出入口的过渡件。

### 注意事项
不提供指挥控制和电力，必须接到带控制核心的模块上才能用。

**包含模块**：可分配重量货物、地面系绳、货物部件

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

## 29. MKS-'游侠'锚定枢纽

![MKS-'游侠'锚定枢纽](thumbs/Ranger_AnchorHub.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>500</td></tr>
<tr><td>质量</td><td>0.35t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量</td></tr>
</tbody>
</table>

**描述**：一个小型的充气式枢纽，用于连接管道——此版本配备了着陆支架，并内置一个小型探测器核心，非常适合作为基地的起始点。

### 功能
充气式锚定枢纽，自带小型探测核心和着陆支架，是基地扎根地面的起点。

### 使用场景
基地起始锚点，先落稳再向外扩展管道与模块。

### 注意事项
自带控制核心但需要电力和天线；落地后还得补电源和生产模块。

**包含模块**：指令舱、颜色调整、重量分配器、地面系绳、货物部件

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 30. MKS-'游侠'辅助控制模块

![MKS-'游侠'辅助控制模块](thumbs/Ranger_AuxCon.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1500</td></tr>
<tr><td>质量</td><td>0.75t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(500)</td></tr>
</tbody>
</table>

**描述**：当你没有空间容纳完整的指挥舱时，这个辅助控制模块提供了单人使用的基础飞行控制和仪表功能。

### 功能
小型辅助控制舱，提供基础飞行控制与电力分配，可容纳1名乘员。

### 使用场景
没有完整指挥舱时的低成本控制点，给小基地提供指令与配电。

### 注意事项
只提供基础控制，功能有限，而且自身不发电，需要外部供电。

**包含模块**：ModuleScienceContainer、指令舱、电力分配器、电力耦合器、MKS 模块、可分配重量货物、地面系绳、货物部件

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 31. MKS-'游侠'球形枢纽

![MKS-'游侠'球形枢纽](thumbs/Ranger_BallHub.png)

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

**描述**：一个小型充气式枢纽，用于连接管道。

### 功能
充气式球形枢纽，用来汇接多条管道，本身没有任何控制和存储功能。

### 使用场景
多方向扩展基地时的连接节点，适合做管道分叉。

### 注意事项
纯结构件，不供电也不控制，必须连到有电源和控制模块的一侧。

**包含模块**：地面系绳、颜色调整、货物部件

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

## 32. MKS-'游侠'电池组

![MKS-'游侠'电池组](thumbs/Ranger_BatPak.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1000</td></tr>
<tr><td>质量</td><td>0.3t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>电量(6000)</td></tr>
</tbody>
</table>

**描述**：为您耗电量巨大的殖民地运营准备的外置电池组！

### 功能
外置电池组，可储电6000，专门给耗电较大的Ranger小基地做缓冲。

### 使用场景
Ranger小基地的储能单元，用来削峰填谷。

### 注意事项
只储电不发电，必须接在发电或供电模块上持续充电才行。

**包含模块**：可分配重量货物、地面系绳、货物部件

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

## 33. MKS-'游侠'通信实验室

![MKS-'游侠'通信实验室](thumbs/Ranger_CommPak.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1500</td></tr>
<tr><td>质量</td><td>0.75t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(500)</td></tr>
</tbody>
</table>

**描述**：一个小型实验室，集成了通信功能，适合用于行星早期探索和持续研究。尽管其性能不如 MPL ，但鉴于其设计紧凑、质量较低，仍然不失为一个有吸引力的选择。

### 功能
小型通信实验室，可容纳1名科研人员做实验，并把研究成果持续回传。

### 使用场景
Ranger早期科研点，适合行星初期边探索边攒科技。

### 注意事项
性能不如大型实验室，需要科学家驻留提升研究速度，还要电力和通信链路。

**包含模块**：ModuleScienceContainer、通用动画、科学实验室、科学研究、数据发射器、MKS 模块、可分配重量货物、地面系绳、货物部件

**可选配方**（1 种）：科研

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

## 34. MKS-'游侠'“碎岩小能手”便携式采矿机

![MKS-'游侠'“碎岩小能手”便携式采矿机](thumbs/Ranger_Crusher.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1684</td></tr>
<tr><td>质量</td><td>0.08t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>机械(30), 可回收废料(30)</td></tr>
</tbody>
</table>

**描述**：一种轻便的多资源提取器，适用于农业用途。可设置为将石膏或原矿转化为化肥。为保证最佳效率，请安排经验丰富的工程师在场操作。

### 功能
便携式粉碎机，能把石膏或矿产就地磨成肥料，直接供给温室使用。

### 使用场景
早期肥料来源，配合温室解决偏远基地的肥料补给。

### 注意事项
效率偏低，有工程师在场更好；持续消耗机械和电，只能产肥料。

**包含模块**：可分配重量货物、地面系绳、MKS 模块、配方切换、可换装工位、转换器、货物部件

**可选配方**（3 种）：肥料(石膏)、肥料(矿产Mineral)、[破碎机]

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

## 35. MKS-'游侠'居住模块

![MKS-'游侠'居住模块](thumbs/Ranger_HabModule.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3110</td></tr>
<tr><td>质量</td><td>1.9t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>补给(200), 护根(200), 机械(200), 可回收废料(200), Construction(8000)</td></tr>
</tbody>
</table>

**描述**：灵活便捷，扩展性强，带给你家一般的舒适。可配置为私人生活空间，或改装为共享生活空间。

### 功能
可展开的居住舱，提供群居加成和私人舱位两种模式，展开后可住4人。

### 使用场景
Ranger基地的主力住人单元，兼顾居住加成和长期驻留。

### 注意事项
居住功能依赖生命维持扩展；可展开，需要出舱部署，并持续消耗机械和电。

**包含模块**：USI 动画、颜色调整、可分配重量货物、地面系绳、MKS 模块、货物部件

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module；地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 36. MKS-'游侠'热控系统

![MKS-'游侠'热控系统](thumbs/Ranger_HeatPump.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>0.15t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>电量</td></tr>
</tbody>
</table>

**描述**：该模块利用地热井来转移热量，将多余的热量储存在行星表面。在寒冷的环境或夜间，该模块可发挥出更佳的效果。

### 功能
地热热泵，用来把模块产生的多余热量持续排到地表，本身不发电。

### 使用场景
给反应堆、钻机等产热模块散热，寒冷环境或夜间效果更好。

### 注意事项
需要电力驱动，只转移热量不产电；着陆器贴地时散热效果更好。

**包含模块**：热泵、可分配重量货物、地面系绳、货物部件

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

## 37. MKS-'游侠'充气式储存模块

![MKS-'游侠'充气式储存模块](thumbs/Ranger_ISM.png)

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

**描述**：MKS ILM 的小型版本，适合存储少量材料。

### 功能
小型充气式储存模块，展开后可按需存放多种资源，还带一个回收桶。

### 使用场景
Ranger基地的弹性仓储，随任务需要切换存储内容。

### 注意事项
要先展开，存储的资源类型也要提前设定；本身不生产任何东西。

**包含模块**：USI 动画、贴图切换、燃料切换、USI 仓库、回收桶、颜色调整、可分配重量货物、地面系绳、货物部件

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

## 38. MKS-'游侠'小型居住模块

![MKS-'游侠'小型居住模块](thumbs/Ranger_MiniHab.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>500</td></tr>
<tr><td>质量</td><td>1.45t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
</tbody>
</table>

**描述**：游侠(Ranger)系列居住模块的小型版本，适合短期居住或紧急使用。在满员情况下可提供10个月的可居时间。

### 功能
小型居住舱，展开后内部可容纳2人，提供约10个月的可居时间。

### 使用场景
短期居住或紧急住宿，适合过渡期的小队使用。

### 注意事项
可居时间只有10个月，长期驻留要换更大的居住模块；依赖生命维持扩展，展开需出舱。

**包含模块**：USI 动画、颜色调整、可分配重量货物、地面系绳、MKS 模块、货物部件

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：USI 动画：Deploy Module、Retract Module、Toggle Module；地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 39. MKS-'游侠'连接口

![MKS-'游侠'连接口](thumbs/Ranger_MountPoint.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>150</td></tr>
<tr><td>质量</td><td>0.15t</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：一个方便的连接口，适用于 MKS 游侠(Ranger)系列部件。可轻松定位舱外安装的小型模块（如科学设备等）。还附带额外的电池电量补给。

### 功能
舱外安装接口，自带1000电量储备，用来外挂科学仪器等小型设备。

### 使用场景
在Ranger环上挂载仪器或小型模块的安装点。

### 注意事项
只提供安装位置和电量储备，不提供任何控制或生产功能。

**包含模块**：可分配重量货物、地面系绳、货物部件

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

## 40. MKS-'游侠'侦-200电池组

![MKS-'游侠'侦-200电池组](thumbs/Ranger_PowerPack.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>83500</td></tr>
<tr><td>质量</td><td>0.75t</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>Plutonium-238(20), 电量(1000)</td></tr>
</tbody>
</table>

**描述**：这个独立的电力模块采用实验性技术，可以为你的殖民地提供数年的稳定电力供应，但其电力输出会随时间逐渐减少。不可添加燃料。如果有工程师在场，还可搭配延长线以为附近的其他模块供电。

### 功能
独立核电池模块，用钚-238发电，适合给偏远基地提供长期电力。

### 使用场景
偏远Ranger小基地的电源，一装能用好几年。

### 注意事项
输出会随时间衰减且无法补充燃料；有工程师在场可拉延长线给邻近模块供电。

**包含模块**：电力分配器、电力耦合器、可分配重量货物、地面系绳、MKS 模块、转换器、货物部件

**可选配方**（1 种）：发电机

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 41. MKS-'游侠'表层筛分器

![MKS-'游侠'表层筛分器](thumbs/Ranger_Sifter.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2200</td></tr>
<tr><td>质量</td><td>0.09t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>机械(50), 可回收废料(50)</td></tr>
</tbody>
</table>

**描述**：铲一把土，晃动把手，筛出有用的东西。由于重量较轻，在初步探索时非常有用。但仅限于筛选含量超过1%的星球资源。

### 功能
表层筛分器，能就地把污垢筛成石头和回收物，也能处理资源矿脉。

### 使用场景
早期轻量勘探时就地筛土，顺手攒点石头和回收物。

### 注意事项
只能筛含量高于1%的星球资源；批量转换耗电和机械，有地质学家在场更好。

**包含模块**：动画组、可分配重量货物、地面系绳、MKS 模块、配方切换、可换装工位、转换器、货物部件

**可选配方**（2 种）：筛分器、矿石采集器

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

## 42. MKS-'游侠'“炼钢小能手”便携式冶炼炉

![MKS-'游侠'“炼钢小能手”便携式冶炼炉](thumbs/Ranger_Smelter.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1684</td></tr>
<tr><td>质量</td><td>0.08t</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>机械(30), 可回收废料(30)</td></tr>
</tbody>
</table>

**描述**：一款为工业用途设计的轻便型多功能冶炼炉。能够将矿产、金属矿石和基质转化为有用的产品。为保证最佳效率，请安排经验丰富的工程师在场操作。

### 功能
便携冶炼炉，把矿产、金属矿或基质就地炼成化学品、金属和聚合物。

### 使用场景
早期就地精炼，给建造和制造模块提供基础材料。

### 注意事项
效率偏低，有工程师在场更好；持续消耗机械和电，只能做初级精炼。

**包含模块**：可分配重量货物、地面系绳、MKS 模块、配方切换、可换装工位、转换器、货物部件

**可选配方**（4 种）：化学制品、金属、聚合物、[熔炼炉]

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

## 43. MKS-'游侠'垂直转接器（2.5m）

![MKS-'游侠'垂直转接器（2.5m）](thumbs/Ranger_VBracket.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.25t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：将较小的环连接到MKS游侠(Ranger)球形枢纽或锚定枢纽的顶部。这样，您就可以在苔原(Tundra)大型桁架上构建一个与之垂直的 MKS 基地，同时仍然能够与2.5m部件连接，并且不会浪费锚定/球形枢纽上的后部连接节点。

### 功能
垂直转接器，带分离器和交叉供油开关，用来把基地模块竖向叠起来。

### 使用场景
把小环接到球形或锚定枢纽顶部，搭建垂直基地。

### 注意事项
属于结构件，分离后无法恢复原状；不供电也不提供控制。

**包含模块**：分离器、ModuleToggleCrossfeed、货物部件

---

## 44. MKS-'游侠'充气式车间

![MKS-'游侠'充气式车间](thumbs/Ranger_Workshop.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>90870</td></tr>
<tr><td>质量</td><td>1.832t</td></tr>
<tr><td>乘员容量</td><td>0</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>材料套装(200), 专业零件(200), 机械(2500), 可回收废料(2500), Construction(2000)</td></tr>
</tbody>
</table>

**描述**：一个充气式车间，适用于小规模加工生产。当与更大的 MKS 加工模块组合使用时，可进一步提高效率。

### 功能
充气式车间，可以生产材料套装和机械，还能自动修理损坏的部件。

### 使用场景
Ranger小基地的制造与维修点，支撑基地自我维持。

### 注意事项
和更大的制造模块组合能提高效率；持续消耗机械和电，展开需要出舱。

**包含模块**：USI 动画、回收桶、颜色调整、ModuleAutoRepairer、货物部件、建造工头、建造辅助、可分配重量货物、地面系绳、MKS 模块、配方切换、可换装工位
（另有 1 个）

**可选配方**（3 种）：材料套装、机械、[车间]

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

## 45. 探索岩石

![探索岩石](thumbs/UsiExplorationRock.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>25</td></tr>
<tr><td>质量</td><td>0.01t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>ResourceLode(5000)</td></tr>
</tbody>
</table>

**描述**：一块易于开采的资源矿脉

### 功能
探索岩石，小型矿脉物件，自带5000点矿脉储量，可作为勘探和采矿点位。

### 使用场景
小型矿脉采集点，配合筛分器的矿脉采集模式使用；同系列还有储量四百万的大型版本。

### 注意事项
储量低于10会自爆，别把矿源抽空；它不在常规科技和编辑目录里，正常游戏如何取得尚未核实。

**包含模块**：ModuleResourceLode

---

## 46. 探索岩石（大）

![探索岩石（大）](thumbs/UsiExplorationRock2.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>25</td></tr>
<tr><td>质量</td><td>0.01t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>ResourceLode(4e+06)</td></tr>
</tbody>
</table>

**描述**：一块易于开采的资源矿脉

### 功能
探索岩石（大），大型矿脉物件，自带四百万点矿脉储量，是长周期开采的矿源。

### 使用场景
大型工业殖民地的矿脉采集产线，适合长期消耗，配合筛分器的矿脉采集模式。

### 注意事项
储量耗尽到低于10同样会自爆，别为最后一点矿炸掉矿源；获取方式与普通岩石一样不在常规目录，尚未核实。

**包含模块**：ModuleResourceLode

---

## 47. “火蜥蜴”指挥舱

![“火蜥蜴”指挥舱](thumbs/SalamanderPod.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2500</td></tr>
<tr><td>质量</td><td>2.0t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>电量(150)</td></tr>
</tbody>
</table>

**描述**：一个加固型双人舱，配备有集成式航天电子系统和基本的维生循环系统，非常适合殖民运输舰使用。

### 功能
“火蜥蜴”双人指挥舱，可载两人，带姿控、天线和施工指挥功能，装维生扩展后还能节省维生消耗。

### 使用场景
小型殖民运输舰、前哨指挥舱或双人往返舱，适合短中途载人运输，也能当施工现场指挥节点。

### 注意事项
至少留一名乘员才能指挥；没有工程师时施工点数减半；反应轮、天线和维生回收都耗电，长期值守要外接供电。

**包含模块**：指令舱、数据发射器、ModuleSAS、ModuleReactionWheel、ModuleJettison、ModuleScienceExperiment、ModuleScienceContainer、建造工头、建造辅助、电力耦合器、地面系绳、MKS 模块
（另有 1 个）

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 48. “侦查”Mk2着陆模块

![“侦查”Mk2着陆模块](thumbs/ScoutLanderMk2.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>1.5t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
<tr><td>可存储</td><td>电量(4000)</td></tr>
</tbody>
</table>

**描述**：“侦查”着陆模块轻便且着陆支架宽大，是首批殖民模块着陆的理想选择，即使在崎岖地形上也能稳稳着陆。

### 功能
“侦查”Mk2着陆模块，宽大着陆底座，带可展开稳定器、地面系留和货舱，本身没有引擎和指挥能力。

### 使用场景
早期殖民舱或轻量载荷的着陆底座，稳定后可当货舱和货架，配合载人舱、空中吊车投放和模块化货运。

### 注意事项
它不发电也不指挥，4000电量只是储能，持续任务要靠外部供电；配重功能默认关闭，开启后只影响直接相连货物的重心。

**包含模块**：通用动画、重量分配器、地面系绳、库存格

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

> 动作组（用于自定义动作组绑定，不是右键菜单）：地面系绳：关闭地面系绳、启用地面系绳、切换地面系绳

---

## 49. MKS-'苔原'转接器（2.5m）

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

## 50. MKS-'苔原'可扩展居住舱（2.75m）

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

## 51. MKS-'苔原'转接器（3.75m）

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

## 52. MKS-'苔原'可扩展居住舱（4.25m）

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

## 53. MKS-'苔原'农业支持模块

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

## 54. MKS-'苔原'农业模块（2.5m）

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

## 55. MKS-'苔原'农业模块（3.75m）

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

## 56. MKS-'苔原'气闸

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

## 57. MKS-'苔原'培训基地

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

## 58. MKS-'苔原'装配工厂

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

## 59. MKS-'苔原'环形居住舱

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

## 60. MKS-'苔原'枢纽（2.5m）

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

## 61. MKS-'苔原'短枢纽（2.5m）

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

## 62. MKS-'苔原'充气式储存模块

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

## 63. MKS-'苔原'坎巴拉太空家园（2.5m）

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

## 64. MKS-'苔原'坎巴拉太空家园（3.75m）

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

## 65. MKS-'苔原'殖民模块（2.5m）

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

## 66. MKS-'苔原'殖民模块（3.75m）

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

## 67. MKS-'苔原'医疗舱（2.5m）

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

## 68. MKS-'苔原'医疗舱（3.75m）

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

## 69. MKS-'苔原'小型气闸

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

## 70. MKS-小型桁架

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

## 71. MKS-'苔原'多功能枢纽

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

## 72. MKS-大型桁架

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

## 73. 节点辅助器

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

## 74. MKS-'苔原'核燃料工厂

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

## 75. MKS-'苔原'电力分配单元（2.5m）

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

## 76. MKS-'苔原'电力分配单元（3.75m）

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

## 77. MKS-'苔原'先遣+物资补给模块（2.5m）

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

## 78. MKS-'苔原'先遣+物资补给模块（3.75m）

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

## 79. MKS-'苔原'回收再生模块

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

## 80. MKS-'苔原'精炼工厂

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

## 81. MKS-'苔原'工业级表层筛分机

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

## 82. MKS-'苔原'移动式车间（2.5m）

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

## 83. '擎天神'载人大型采矿机

!['擎天神'载人大型采矿机](thumbs/ATLAS_Harvester_Lg.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>354000</td></tr>
<tr><td>质量</td><td>131t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：自动化行星资源开采的终极解决方案。擎天神(Atlas)采矿机配备旋转铲斗和粉碎机，可以大量开采资源，满足您最宏大的建设项目的材料需求。

### 功能
载人大型采矿机，支持15种资源切换，整体产量比小型版高出不少。

### 使用场景
后期大规模资源开采的主力，给巨型基地供料。

### 注意事项
需要工程师在场才有加成；产热大，要配强散热；体量太重，运输很困难。

**包含模块**：动画组、过热显示、堆芯热量、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 84. '擎天神'自动化大型采矿机

!['擎天神'自动化大型采矿机](thumbs/ATLAS_Harvester_Lg_a.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>354000</td></tr>
<tr><td>质量</td><td>131t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：自动化行星资源开采的终极解决方案。擎天神(Atlas)采矿机配备旋转铲斗和粉碎机，可以大量开采资源，满足您最宏大的建设项目的材料需求。

### 功能
自动化大型采矿机，支持15种资源切换，能够长期无人值守运行。

### 使用场景
大规模无人采矿，适合长期驻守的偏远矿点。

### 注意事项
没有工程师加成，产量低于载人版；产热大要散热，体量重运输困难。

**包含模块**：动画组、过热显示、堆芯热量、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 85. '擎天神'载人小型采矿机

!['擎天神'载人小型采矿机](thumbs/ATLAS_Harvester_Sm.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>45040</td></tr>
<tr><td>质量</td><td>32.75t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：自动化行星资源开采的终极解决方案。擎天神(Atlas)采矿机配备旋转铲斗和粉碎机，可以大量开采资源，满足您最宏大的建设项目的材料需求。

### 功能
载人小型采矿机，能在15种行星资源间切换开采，适合就地取材。

### 使用场景
中期基地的矿石来源，配合精炼厂和储罐组成生产链。

### 注意事项
需要工程师在场才有专业加成；开采时产热，要配散热；体积大，运输不方便。

**包含模块**：动画组、过热显示、堆芯热量、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 86. '擎天神'自动化小型采矿机

!['擎天神'自动化小型采矿机](thumbs/ATLAS_Harvester_Sm_a.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>45040</td></tr>
<tr><td>质量</td><td>32.75t</td></tr>
<tr><td>制造商</td><td>暗影太空工业（USI）</td></tr>
</tbody>
</table>

**描述**：自动化行星资源开采的终极解决方案。擎天神(Atlas)采矿机配备旋转铲斗和粉碎机，可以大量开采资源，满足您最宏大的建设项目的材料需求。

### 功能
自动化小型采矿机，同样支持15种资源切换，可长期无人值守运行。

### 使用场景
偏远矿点的无人采矿站，省下不少工程师人手。

### 注意事项
没有工程师加成，产量低于载人版；开采产热需要散热，运输也不轻松。

**包含模块**：动画组、过热显示、堆芯热量、MKS 模块、配方切换、可换装工位、采掘器

**可选配方**（13 种）：污垢、石膏、矿产、基质、金属矿物、水、水合物、沥青铀矿、稀有金属、奇异矿物
…共 13 种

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

---

## 87. MKS-'擎天神'工厂（10m）

![MKS-'擎天神'工厂（10m）](thumbs/Atlas_Factory_10m.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>227440</td></tr>
<tr><td>质量</td><td>52.0t</td></tr>
<tr><td>乘员容量</td><td>12</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>电量(12000), 机械(8000), 可回收废料(8000), TransportCredits(100000)</td></tr>
</tbody>
</table>

**描述**：一个外太空制造工厂，能够生产各种成品。

### 功能
10m巨型工厂，有6个可切换工位，能生产殖民地用品、燃料、电子等19类产品。

### 使用场景
后期巨型殖民地的成品制造中心，几乎能产全部高级货。

### 注意事项
体量巨大，需要重型发射或轨道建造；不可展开；技术员在场满效率，并持续消耗机械和电。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、指令舱、ModuleProbeControlPoint
（另有 25 个）

**可选配方**（13 种）：殖民地用品、肥料(石膏)、肥料(矿产Mineral)、液体燃料/氧化剂、液体燃料、机械、材料套装、单组元推进剂、回收、专业零件
…共 13 种

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 88. MKS-'擎天神'工厂（20m）

![MKS-'擎天神'工厂（20m）](thumbs/Atlas_Factory_20m.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1722000</td></tr>
<tr><td>质量</td><td>421.5t</td></tr>
<tr><td>乘员容量</td><td>96</td></tr>
<tr><td>制造商</td><td>USI-生产部门</td></tr>
<tr><td>可存储</td><td>电量(96000), 机械(60000), 可回收废料(60000), TransportCredits(1e+06)</td></tr>
</tbody>
</table>

**描述**：一个外太空制造工厂，能够生产各种成品。

### 功能
20m巨型工厂，配方与10m版完全相同，靠更大规模把产能拉满。

### 使用场景
后期超大型殖民地的制造枢纽，负责全基地的高级产品。

### 注意事项
体量极大，只能轨道建造；不可展开；技术员满效率，并持续消耗机械和电。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、指令舱、ModuleProbeControlPoint
（另有 25 个）

**可选配方**（13 种）：殖民地用品、肥料(石膏)、肥料(矿产Mineral)、液体燃料/氧化剂、液体燃料、机械、材料套装、单组元推进剂、回收、专业零件
…共 13 种

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 89. MKS-'擎天神'农业模块（10m）

![MKS-'擎天神'农业模块（10m）](thumbs/Atlas_Farm_10m.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>80815</td></tr>
<tr><td>质量</td><td>24.223t</td></tr>
<tr><td>乘员容量</td><td>12</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(12000), 机械(2000), 有机物(100), 可回收废料(2000)</td></tr>
</tbody>
</table>

**描述**：此模块为您的殖民地带来了更先进的农业技术。

### 功能
10m巨型农场，用五种农业配方大规模生产各类食物补给和有机物。

### 使用场景
后期巨型殖民地的粮食生产中心，支撑大规模人口。

### 注意事项
生物学家或农业专家在场满效率；持续消耗肥料、水和机械；不可展开。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、指令舱、ModuleProbeControlPoint
（另有 24 个）

**可选配方**（5 种）：有机农业(污垢)、有机农业(基质)、空气种植、耕种(污垢)、耕种(基质)

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 90. MKS-'擎天神'农业模块（20m）

![MKS-'擎天神'农业模块（20m）](thumbs/Atlas_Farm_20m.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>503055</td></tr>
<tr><td>质量</td><td>155.915t</td></tr>
<tr><td>乘员容量</td><td>96</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(96000), 机械(10000), 有机物(100), 可回收废料(10000)</td></tr>
</tbody>
</table>

**描述**：此模块为您的殖民地带来了更先进的农业技术。

### 功能
20m巨型农场，配方同10m版，产能更高，适合超大型殖民地。

### 使用场景
后期超大型殖民地的核心农业生产中心之一。

### 注意事项
生物学家或农业专家在场满效率；耗料耗电都很大；不可展开。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、指令舱、ModuleProbeControlPoint
（另有 24 个）

**可选配方**（5 种）：有机农业(污垢)、有机农业(基质)、空气种植、耕种(污垢)、耕种(基质)

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 91. MKS-'擎天神'坎巴拉太空家园（10m）

![MKS-'擎天神'坎巴拉太空家园（10m）](thumbs/Atlas_Kerbitat_10m.png)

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
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(12000)</td></tr>
</tbody>
</table>

**描述**：MKS 坎巴拉太空家园作为乘员支持模块，可以配置为维生循环系统、乘员宿舍，也可以配备娱乐和锻炼功能，让您的坎巴拉人居住环境更加舒适。

### 功能
10m巨型太空家园，集居住、再循环、水净化、医疗和殖民地生育于一体，可住12人。

### 使用场景
后期巨型殖民地的居住核心，承担主要生命维持。

### 注意事项
不可展开，体量巨大需要重型发射；依赖生命维持扩展，并持续消耗机械、水和殖民地用品。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、指令舱、ModuleProbeControlPoint
（另有 11 个）

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 92. MKS-'擎天神'坎巴拉太空家园（20m）

![MKS-'擎天神'坎巴拉太空家园（20m）](thumbs/Atlas_Kerbitat_20m.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>275005</td></tr>
<tr><td>质量</td><td>155.915t</td></tr>
<tr><td>乘员容量</td><td>96</td></tr>
<tr><td>制造商</td><td>USI-殖民部门</td></tr>
<tr><td>可存储</td><td>电量(96000)</td></tr>
</tbody>
</table>

**描述**：MKS 坎巴拉太空家园作为乘员支持模块，可以配置为维生循环系统、乘员宿舍，也可以配备娱乐和锻炼功能，让您的坎巴拉人居住环境更加舒适。

### 功能
20m巨型太空家园，可住96人，居住加成和可居时间都比10m版更强。

### 使用场景
超大型殖民地的核心居住模块，承担长期定居。

### 注意事项
不可展开，只能重型发射或轨道建造；依赖生命维持扩展，持续消耗机械、水和殖民地用品。

**包含模块**：结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、结构节点、指令舱、ModuleProbeControlPoint
（另有 11 个）

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

