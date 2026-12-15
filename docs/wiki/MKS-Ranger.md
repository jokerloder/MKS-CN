# MKS — Ranger 系列（轻型）

> 本页由 cfg 自动生成，数值取自游戏内配置。

Ranger 系列是轻型膨胀式模块，适合早期基地。

**共 18 个部件**

---

## 01. MKS-'游侠'农业模块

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

## 02. MKS-'游侠'气闸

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

## 03. MKS-'游侠'锚定枢纽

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

## 04. MKS-'游侠'辅助控制模块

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

## 05. MKS-'游侠'球形枢纽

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

## 06. MKS-'游侠'电池组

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

## 07. MKS-'游侠'通信实验室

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

## 08. MKS-'游侠'“碎岩小能手”便携式采矿机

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

## 09. MKS-'游侠'居住模块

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

## 10. MKS-'游侠'热控系统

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

## 11. MKS-'游侠'充气式储存模块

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

## 12. MKS-'游侠'小型居住模块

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

## 13. MKS-'游侠'连接口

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

## 14. MKS-'游侠'侦-200电池组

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

## 15. MKS-'游侠'表层筛分器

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

## 16. MKS-'游侠'“炼钢小能手”便携式冶炼炉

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

## 17. MKS-'游侠'垂直转接器（2.5m）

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

## 18. MKS-'游侠'充气式车间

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

