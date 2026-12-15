# Konstruction — 建造部件

> 本页由 cfg 自动生成，数值取自游戏内配置。

建造系统：船厂、建造机、PAL 机械、焊接端口。

**共 24 个部件**

---

## 01. KS-250-O建造者-轨道造船厂

![KS-250-O建造者-轨道造船厂](thumbs/Konstruction_Orbital_Shipyard_250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>8t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：用于在轨道上建造中小型飞船的轨道造船厂。

### 功能
轨道造船厂，能在轨道上现场建造中小型飞船和部件，是空间站总装的核心设备。

### 使用场景
空间站或轨道船坞的总装阶段，先用货运把材料送上轨道，再配合材料仓库和物流消耗器补料。

### 注意事项
必须处于轨道状态，200m 内不要有其他飞船。建造需要工程师，材料不足或库存槽不够会报错。

**包含模块**：OrbitalKonstructorModule、建造机、库存格、拆解器、建造工头、建造辅助、USI_BasicDeployableModule、USI_DeployableMeshModule、USI_DeployableMeshModule、USI_DeployableMeshModule、USI_DeployableMeshModule、USI_DeployableMeshModule

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**建造机** — 用船上的材料现场加工货物部件，并存进本部件的库存槽。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>建造机</td><td>按钮</td><td>打开控制面板选择部件打印：需船上有工程师、材料充足、部件的质量与体积都在设备产能内，且本部件库存有能放下的空位；扣料后把成品存入空槽。</td></tr>
</tbody>
</table>

**拆解器** — 把本部件库存中的货物部件按比例拆回可用资源。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>拆解回收</td><td>按钮</td><td>打开面板列出本部件库存中的货物；本部件资源空间足够时，点击“拆解部件”会清空这些库存，并按约 25%（向下取整）的材料成本返还资源。</td></tr>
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

---

## 02. KS-500-O建造者-轨道造船厂

![KS-500-O建造者-轨道造船厂](thumbs/Konstruction_Orbital_Shipyard_500.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>56410</td></tr>
<tr><td>质量</td><td>53t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：可建造任意尺寸飞船的大型轨道造船厂。

### 功能
大型轨道造船厂，能建造尺寸更大的飞船和部件，是后期轨道船坞的主力总装设备。

### 使用场景
后期大型轨道船坞与殖民舰队的总装，配合大型材料仓库和物流网使用。

### 注意事项
部署要消耗大量材料，需提前囤积。同样要求处于轨道、200m 内净空，并由工程师建造。

**包含模块**：OrbitalKonstructorModule、建造机、库存格、拆解器、建造工头、建造辅助、USI_BasicDeployableModule、USI_DeployableMeshModule、USI_DeployableMeshModule、USI_DeployableMeshModule、USI_DeployableMeshModule、USI_DeployableMeshModule
（另有 6 个）

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**建造机** — 用船上的材料现场加工货物部件，并存进本部件的库存槽。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>建造机</td><td>按钮</td><td>打开控制面板选择部件打印：需船上有工程师、材料充足、部件的质量与体积都在设备产能内，且本部件库存有能放下的空位；扣料后把成品存入空槽。</td></tr>
</tbody>
</table>

**拆解器** — 把本部件库存中的货物部件按比例拆回可用资源。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>拆解回收</td><td>按钮</td><td>打开面板列出本部件库存中的货物；本部件资源空间足够时，点击“拆解部件”会清空这些库存，并按约 25%（向下取整）的材料成本返还资源。</td></tr>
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

---

## 03. KF-250 船厂制造机

![KF-250 船厂制造机](thumbs/Kosntruction_Workshop_250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5000</td></tr>
<tr><td>质量</td><td>2.75t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量(600), 材料套装(200), 专业零件(200)</td></tr>
</tbody>
</table>

**描述**：建造机的制造单元，可将材料套装加工成各类建造部件。

### 功能
地面工作坊，能就地建造飞船和部件，也能把矿石炼成建造材料，是着陆基地的建造站。

### 使用场景
地面基地的就地建造与自给，一边炼材料一边造件，适合着陆型基地。

### 注意事项
建造需工程师，炼材料要供电和矿石；库存槽或材料不足会受限，实机不强制着陆状态。

**包含模块**：建造机、拆解器、建造工头、建造辅助、库存格、资源转换器

**可选配方**（1 种）：乐高式组装

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**建造机** — 用船上的材料现场加工货物部件，并存进本部件的库存槽。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>建造机</td><td>按钮</td><td>打开控制面板选择部件打印：需船上有工程师、材料充足、部件的质量与体积都在设备产能内，且本部件库存有能放下的空位；扣料后把成品存入空槽。</td></tr>
</tbody>
</table>

**拆解器** — 把本部件库存中的货物部件按比例拆回可用资源。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>拆解回收</td><td>按钮</td><td>打开面板列出本部件库存中的货物；本部件资源空间足够时，点击“拆解部件”会清空这些库存，并按约 25%（向下取整）的材料成本返还资源。</td></tr>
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

---

## 04. PAL 机械爪

![PAL 机械爪](thumbs/PAL_Claw.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：全关节机械臂，可抓取、搬运部件，或把部件固定到位。不可用于营救坎巴拉人。

### 功能
全关节机械爪，由多组伺服关节组成肩、臂、肘、腕和夹钳，可抓取、搬运并固定部件。

### 使用场景
装在 PAL 建造车上抓取摆放部件，或把部件压紧固定到位。

### 注意事项
专用于建造，不适用于营救坎巴拉人；关节靠伺服驱动，需要电力。

**包含模块**：伺服配置、伺服配置、伺服配置、伺服配置、伺服、伺服、伺服、伺服、伺服、伺服、伺服、伺服
（另有 2 个）

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**伺服配置** — 一键把本部件的一组舵机切到预设姿态（如折叠、抓取）。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>设置配置</td><td>按钮</td><td>按钮名来自姿态预设。点击后先把本部件所有舵机目标复位到 0°，再让预设里的舵机按各自指定速度转到设定角度；飞行和编辑器可用，无需材料。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：伺服配置：Set Config；伺服：Increase Speed、Decrease Speed

---

## 05. PAL 配重

![PAL 配重](thumbs/PAL_Counterweight.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.75t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量(100), 石头(1000)</td></tr>
</tbody>
</table>

**描述**：用于建造载具的内置式配重。可在原地用本地材料（也就是太空石头和太空泥土！）装载与卸载。

### 功能
内置配重块，可原地装载和卸载岩石作压舱物，帮助平衡 PAL 车身。

### 使用场景
给 PAL 建造车提供轴向配重，防止吊装重物时前后倾翻。

### 注意事项
装的是本地岩石类资源，通过右键装载或卸载，不占库存格。

**包含模块**：指令舱、配重、建造辅助

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**配重** — 给配重部件瞬间装满或排空第一项压载资源，快速改变重量。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>装载压舱物</td><td>按钮</td><td>把本部件的第一项资源瞬间填充到上限以增加配重，不额外消耗其他资源；仅空载时可点，装载后按钮换成“卸载压舱物”。</td></tr>
<tr><td>卸载压舱物</td><td>按钮</td><td>把本部件的第一项压载资源瞬间排空到 0 以减轻重量；仅装载状态下可点，卸载后按钮换成“装载压舱物”。</td></tr>
</tbody>
</table>

---

## 06. 托架（2.5m）

![托架（2.5m）](thumbs/PAL_Cradle250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.5t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：适合水平部署 2.5m模块的平台，配有可独立调节的稳定器。

### 功能
2.5m 水平部署托架，带四条可独立调节的稳定支腿，是水平组装模块的支撑平台。

### 使用场景
水平放置、组装 2.5m 模块时的支撑台。

### 注意事项
支腿要逐条展开调平，消耗电力；无人也能操作。

**包含模块**：通用动画、通用动画、通用动画、通用动画、指令舱、地面系绳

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

## 07. 托架（3.75m）

![托架（3.75m）](thumbs/PAL_Cradle375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>1.5t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：适合水平部署 3.75m模块的平台，配有可独立调节的稳定器。

### 功能
3.75m 水平部署托架，带四条可独立调节的稳定支腿，是大模块的水平支撑平台。

### 使用场景
水平部署 3.75m 大模块的支撑台。

### 注意事项
和小号托架一样，要耗电逐条调平，支腿到位后再放模块。

**包含模块**：通用动画、通用动画、通用动画、通用动画、指令舱、地面系绳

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

## 08. PAL 起重机

![PAL 起重机](thumbs/PAL_Crane.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：带一体式磁铁的移动起重机，专门把东西从这里搬到那里！

### 功能
移动式起重机，用伺服关节控制转台和吊臂伸缩、俯仰，末端电磁铁吊运部件。

### 使用场景
装在 PAL 车上，把大型部件从一处吊到另一处。

### 注意事项
电磁铁持续耗电，需充足供电；要对准目标磁力垫才能抓取。

**包含模块**：伺服、伺服、伺服、伺服、磁力节点、建造辅助

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**磁力节点** — 耗电的可调磁铁，把前方部件吸向自己，便于抓取和搬运。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>磁力强度</td><td>读数</td><td>滑块 0–100%，步长 1%，默认 0；越大吸附力越强、耗电也越多。仅飞行中可调，且要先开启磁铁才会施力。</td></tr>
<tr><td>启用磁铁</td><td>按钮</td><td>开启磁铁并开始按强度耗电，在前方吸附范围内把部件拉向磁极；电量不足会自动关闭。启用状态下此按钮隐藏。</td></tr>
<tr><td>停用磁铁</td><td>按钮</td><td>关闭磁铁，立即停止吸附与耗电；再次使用需点“启用磁铁”。只在磁铁开启时显示。</td></tr>
<tr><td>启用瞄准</td><td>按钮</td><td>开启目标筛选：只吸引指定型号的对接部件（默认磁力垫），其他部件不吸；与磁铁总开关相互独立。</td></tr>
<tr><td>停用瞄准</td><td>按钮</td><td>关闭目标筛选，对前方能被吸住的部件都施加磁力；仍受磁铁开关、强度与电力限制。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：伺服：Increase Speed、Decrease Speed；磁力节点：Increase Power、Decrease Power、Toggle Magnets

---

## 09. PAL 叉车

![PAL 叉车](thumbs/PAL_Forklift.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：铰接式叉车，用于搬运大型部件。

### 功能
铰接式叉车，多个伺服关节驱动可伸缩叉臂，用来搬运大型部件。

### 使用场景
地面搬运大型部件与集装箱，适合场地内的短距转运。

### 注意事项
叉臂动作靠伺服驱动，需要电力。

**包含模块**：伺服配置、伺服配置、伺服、伺服、伺服、伺服、建造辅助

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**伺服配置** — 一键把本部件的一组舵机切到预设姿态（如折叠、抓取）。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>设置配置</td><td>按钮</td><td>按钮名来自姿态预设。点击后先把本部件所有舵机目标复位到 0°，再让预设里的舵机按各自指定速度转到设定角度；飞行和编辑器可用，无需材料。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：伺服配置：Set Config；伺服：Increase Speed、Decrease Speed

---

## 10. PAL 磁力机械臂

![PAL 磁力机械臂](thumbs/PAL_Gripper.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：全关节多节机械臂，末端装有一组磁力垫。非常适合把部件摆到正确位置。

### 功能
全关节磁力机械臂，多节伺服加末端磁力垫，能把部件精确摆到位。

### 使用场景
把部件精细对位到对接口或安装点，适合安装精度要求高的活。

### 注意事项
磁力吸附耗电，需要持续供电。

**包含模块**：伺服配置、伺服配置、伺服配置、伺服配置、伺服、伺服、伺服、伺服、伺服、伺服、伺服、伺服
（另有 2 个）

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**伺服配置** — 一键把本部件的一组舵机切到预设姿态（如折叠、抓取）。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>设置配置</td><td>按钮</td><td>按钮名来自姿态预设。点击后先把本部件所有舵机目标复位到 0°，再让预设里的舵机按各自指定速度转到设定角度；飞行和编辑器可用，无需材料。</td></tr>
</tbody>
</table>

**磁力节点** — 耗电的可调磁铁，把前方部件吸向自己，便于抓取和搬运。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>磁力强度</td><td>读数</td><td>滑块 0–100%，步长 1%，默认 0；越大吸附力越强、耗电也越多。仅飞行中可调，且要先开启磁铁才会施力。</td></tr>
<tr><td>启用磁铁</td><td>按钮</td><td>开启磁铁并开始按强度耗电，在前方吸附范围内把部件拉向磁极；电量不足会自动关闭。启用状态下此按钮隐藏。</td></tr>
<tr><td>停用磁铁</td><td>按钮</td><td>关闭磁铁，立即停止吸附与耗电；再次使用需点“启用磁铁”。只在磁铁开启时显示。</td></tr>
<tr><td>启用瞄准</td><td>按钮</td><td>开启目标筛选：只吸引指定型号的对接部件（默认磁力垫），其他部件不吸；与磁铁总开关相互独立。</td></tr>
<tr><td>停用瞄准</td><td>按钮</td><td>关闭目标筛选，对前方能被吸住的部件都施加磁力；仍受磁铁开关、强度与电力限制。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：伺服配置：Set Config；伺服：Increase Speed、Decrease Speed；磁力节点：Increase Power、Decrease Power、Toggle Magnets

---

## 11. PAL 驼峰桁架

![PAL 驼峰桁架](thumbs/PAL_Humpback.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.5t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：开放式短桁架段，可为绞盘、耦合器等提供更高的安装点。

### 功能
PAL 驼峰式开放式高架短桁架，为绞盘、耦合器等提供较高的安装点。

### 使用场景
装在 PAL 建造车上的结构件，用来抬高安装位，方便挂接设备。

### 注意事项
属于结构桁架，不带动力，只提供少量建造点数。

**包含模块**：建造辅助

---

## 12. PAL 梯子

![PAL 梯子](thumbs/PAL_Ladder.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>0.05t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：超长梯子，便于爬上基于 PAL 的建造载具。

### 功能
超长可展开梯子，便于乘员攀爬 PAL 建造车，是车辆进出配件。

### 使用场景
乘员和工程师上下 PAL 建造车时使用。

### 注意事项
纯结构和动画件，不需要供电和其他消耗。

**包含模块**：通用动画

---

## 13. PAL 磁力垫

![PAL 磁力垫](thumbs/PAL_MagPad.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：专用垫片，让磁铁瞄准飞行器上的特定点位。

### 功能
磁铁瞄准板，为磁力节点提供飞行器上的专用瞄准点，是配合电磁铁使用的被动件。

### 使用场景
贴在被吊部件上，作为磁吸的定位目标。

### 注意事项
被动结构件，不带模块，也不耗电。

---

## 14. PAL 磁力耦合器

![PAL 磁力耦合器](thumbs/PAL_Magnet.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>1.0t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量(1000)</td></tr>
</tbody>
</table>

**描述**：该模块底部装有强力电磁铁，可固定并搬运大型或笨重的部件。

### 功能
磁力耦合器，底盘装有强力电磁铁，可固定并搬运大型笨重部件。

### 使用场景
固定或吊运大型、笨重的部件。

### 注意事项
电磁铁耗电，要保证电量充足，抓取时对准目标。

**包含模块**：指令舱、磁力节点、建造辅助

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**磁力节点** — 耗电的可调磁铁，把前方部件吸向自己，便于抓取和搬运。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>磁力强度</td><td>读数</td><td>滑块 0–100%，步长 1%，默认 0；越大吸附力越强、耗电也越多。仅飞行中可调，且要先开启磁铁才会施力。</td></tr>
<tr><td>启用磁铁</td><td>按钮</td><td>开启磁铁并开始按强度耗电，在前方吸附范围内把部件拉向磁极；电量不足会自动关闭。启用状态下此按钮隐藏。</td></tr>
<tr><td>停用磁铁</td><td>按钮</td><td>关闭磁铁，立即停止吸附与耗电；再次使用需点“启用磁铁”。只在磁铁开启时显示。</td></tr>
<tr><td>启用瞄准</td><td>按钮</td><td>开启目标筛选：只吸引指定型号的对接部件（默认磁力垫），其他部件不吸；与磁铁总开关相互独立。</td></tr>
<tr><td>停用瞄准</td><td>按钮</td><td>关闭目标筛选，对前方能被吸住的部件都施加磁力；仍受磁铁开关、强度与电力限制。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：磁力节点：Increase Power、Decrease Power、Toggle Magnets

---

## 15. PAL 小型车轮

![PAL 小型车轮](thumbs/PAL_MiniWheel.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>0.5t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量</td></tr>
</tbody>
</table>

**描述**：PAL 强化全地形车轮的小型版本。

### 功能
小型全地形车轮，带悬架、转向、电机和刹车，是 PAL 车的小号行走轮。

### 使用场景
用作 PAL 建造车的小型行走轮，适合较轻的车体。

### 注意事项
电机驱动需要电力，不适合重载。

**包含模块**：车轮底座、车轮悬挂、车轮转向、车轮电机、车轮刹车、建造辅助

---

## 16. PAL 多安装点桁架段

![PAL 多安装点桁架段](thumbs/PAL_MultiMount.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.3t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：短桁架段，上下两侧都带安装点，建造更好用！

### 功能
PAL 多安装点短桁架段，上下两侧都有安装点，可转接各类建造部件。

### 使用场景
装在 PAL 车上转接和挂载各类建造部件的节点段。

### 注意事项
结构件，提供少量建造点数，本身不耗电。

**包含模块**：建造辅助

---

## 17. PAL 稳定器

![PAL 稳定器](thumbs/PAL_Stabilizer.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：可展开的稳定器，能升降，也能伸出以提供水平稳定性。

### 功能
可展开稳定器，多组伺服能升降伸出，帮助保持车身水平稳定。

### 使用场景
支撑、调平 PAL 建造车，防止作业时晃动。

### 注意事项
伺服驱动需要电力，调平后再开始吊装。

**包含模块**：伺服配置、伺服配置、伺服、伺服、伺服、伺服、伺服组、建造辅助

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**伺服配置** — 一键把本部件的一组舵机切到预设姿态（如折叠、抓取）。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>设置配置</td><td>按钮</td><td>按钮名来自姿态预设。点击后先把本部件所有舵机目标复位到 0°，再让预设里的舵机按各自指定速度转到设定角度；飞行和编辑器可用，无需材料。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：伺服配置：Set Config；伺服：Increase Speed、Decrease Speed

---

## 18. PAL 桁架

![PAL 桁架](thumbs/PAL_Truss.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>200</td></tr>
<tr><td>质量</td><td>0.6t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量(100)</td></tr>
</tbody>
</table>

**描述**：大型结构桁架，可用来安装各种建造部件。

### 功能
大型结构桁架，用于连接各种建造部件，是 PAL 车的骨架件。

### 使用场景
用作 PAL 车或基地的骨架结构，承担连接与承力。

### 注意事项
纯结构件，不提供建造点数，也不耗电。

---

## 19. PAL 车轮

![PAL 车轮](thumbs/PAL_Wheel.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量</td></tr>
</tbody>
</table>

**描述**：强化全地形车轮，不用时可收起。

### 功能
加固全地形车轮，带悬架、转向、电机和刹车，不用时可以收起。

### 使用场景
用作 PAL 建造车的主行走轮。

### 注意事项
电机驱动需要电力；可收放，行驶前记得放下。

**包含模块**：车轮底座、车轮悬挂、车轮转向、车轮电机、车轮刹车、车轮展开

---

## 20. PAL 可调车轮（横向）

![PAL 可调车轮（横向）](thumbs/PAL_Wheel_2.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量</td></tr>
</tbody>
</table>

**描述**：强化全地形车轮，不用时可收起。

### 功能
PAL 可调节车轮，在车轮上加伺服关节，能调整轮子的横向姿态。

### 使用场景
用在需要调节轮距或横向角度的 PAL 车上。

### 注意事项
伺服调节需要电力，姿态调好后再行驶。

**包含模块**：车轮底座、车轮悬挂、车轮转向、车轮电机、车轮刹车、伺服配置、伺服配置、伺服配置、伺服、伺服、伺服、伺服组

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**伺服配置** — 一键把本部件的一组舵机切到预设姿态（如折叠、抓取）。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>设置配置</td><td>按钮</td><td>按钮名来自姿态预设。点击后先把本部件所有舵机目标复位到 0°，再让预设里的舵机按各自指定速度转到设定角度；飞行和编辑器可用，无需材料。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：伺服配置：Set Config；伺服：Increase Speed、Decrease Speed

---

## 21. PAL 可调车轮（纵向）

![PAL 可调车轮（纵向）](thumbs/PAL_Wheel_3.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>750</td></tr>
<tr><td>质量</td><td>1.25t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
<tr><td>可存储</td><td>电量</td></tr>
</tbody>
</table>

**描述**：强化全地形车轮，不用时可收起。

### 功能
PAL 可调节车轮，在车轮上加伺服关节，能沿轴向调整轮子姿态。

### 使用场景
用在需要纵向调节轮子姿态的 PAL 车上。

### 注意事项
伺服调节需要电力，姿态调好后再行驶。

**包含模块**：车轮底座、车轮悬挂、车轮转向、车轮电机、车轮刹车、伺服配置、伺服、伺服、伺服组

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**伺服配置** — 一键把本部件的一组舵机切到预设姿态（如折叠、抓取）。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>设置配置</td><td>按钮</td><td>按钮名来自姿态预设。点击后先把本部件所有舵机目标复位到 0°，再让预设里的舵机按各自指定速度转到设定角度；飞行和编辑器可用，无需材料。</td></tr>
</tbody>
</table>

> 动作组（用于自定义动作组绑定，不是右键菜单）：伺服配置：Set Config；伺服：Increase Speed、Decrease Speed

---

## 22. Clamp-O-Tron 建造对接口 Jr.

![Clamp-O-Tron 建造对接口 Jr.](thumbs/ConstructionPort0.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>800</td></tr>
<tr><td>质量</td><td>0.02t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：经典 Clamp-O-Tron 对接口的变体，可压缩以便建造，并支持角度吸附。

### 功能
小型建筑对接口，可把两个端口压紧焊成永久连接，并支持角度吸附。

### 使用场景
在轨道或地面把两个部件焊成刚性一体，消除对接晃动。

### 注意事项
由出舱操作，10m 内可用。两侧都要是可焊接端口并各连到别的部件，根部件焊不了，飞船至少 4 个部件。

**包含模块**：对接口、可焊接端口

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**可焊接端口** — 可调吸附的对接端口，能把已对接的两端焊成永久硬连接。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>压缩部件</td><td>按钮</td><td>把本端口与相邻可焊接端口所连的两侧部件焊成硬连接，推近补偿两端口厚度后移除这两个端口。需两个端口已对接且都不是根部件。</td></tr>
<tr><td>压缩部件（旋转）</td><td>按钮</td><td>与压缩焊接相同，但焊接前先按两端口相对朝向旋转一侧，使两侧部件对齐后再压紧并移除两个端口；需两端口已对接。</td></tr>
<tr><td>重置获取</td><td>按钮</td><td>清除本端口与对方端口之间已记录的“获取”配对关系，让它们可以重新选择吸附目标；不会解除已经完成的对接。</td></tr>
<tr><td>多重焊接</td><td>按钮</td><td>自动找出全船成对且已对接的可焊接端口，逐个执行压缩焊接，一次把多组接口并成硬连接；未对接的端口会被跳过。</td></tr>
<tr><td>端口力度</td><td>读数</td><td>对接端口捕获目标的吸引力，0–20，步长 0.5，默认 2；越大越容易把附近对接口拉过来。仅飞行中可调。</td></tr>
<tr><td>端口扭矩</td><td>读数</td><td>对接端口用于转正对齐的扭矩，0–20，步长 0.5，默认 2；越大越能克服偏斜把接口扭正。仅飞行中可调。</td></tr>
<tr><td>端口滚转</td><td>读数</td><td>对接端口绕自身滚转轴的扭矩，0–20，步长 0.5，默认 0；用于让接口沿周向对齐。仅飞行中可调。</td></tr>
<tr><td>端口范围</td><td>读数</td><td>对接端口的吸附与捕获距离，0–5m，步长 0.1m，默认 0.5m；范围越大越早开始捕捉。仅飞行中可调。</td></tr>
<tr><td>角度</td><td>读数</td><td>吸附对齐时使用的角度偏移，0–180°，步长 15°，默认 0°；用于补偿接口的安装朝向。仅飞行中可调。</td></tr>
<tr><td>吸附</td><td>读数</td><td>开/关，默认开。开启时吸附会强制转正且要求滚转几乎完全对齐；关闭后放宽滚转限制，也不自动转正。仅飞行中可调。</td></tr>
</tbody>
</table>

---

## 23. Clamp-O-Tron 建造对接口

![Clamp-O-Tron 建造对接口](thumbs/ConstructionPort1.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>280</td></tr>
<tr><td>质量</td><td>0.05t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：经典 Clamp-O-Tron 对接口的变体，可压缩以便建造，并支持角度吸附。

### 功能
标准建筑对接口，可把两个端口压紧永久焊接，并支持角度吸附。

### 使用场景
把中型部件焊成刚性一体，适合中等模块对接。

### 注意事项
由出舱操作，10m 内可用。需两侧端口相连、非根部件，飞船至少 4 个部件。

**包含模块**：对接口、可焊接端口

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**可焊接端口** — 可调吸附的对接端口，能把已对接的两端焊成永久硬连接。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>压缩部件</td><td>按钮</td><td>把本端口与相邻可焊接端口所连的两侧部件焊成硬连接，推近补偿两端口厚度后移除这两个端口。需两个端口已对接且都不是根部件。</td></tr>
<tr><td>压缩部件（旋转）</td><td>按钮</td><td>与压缩焊接相同，但焊接前先按两端口相对朝向旋转一侧，使两侧部件对齐后再压紧并移除两个端口；需两端口已对接。</td></tr>
<tr><td>重置获取</td><td>按钮</td><td>清除本端口与对方端口之间已记录的“获取”配对关系，让它们可以重新选择吸附目标；不会解除已经完成的对接。</td></tr>
<tr><td>多重焊接</td><td>按钮</td><td>自动找出全船成对且已对接的可焊接端口，逐个执行压缩焊接，一次把多组接口并成硬连接；未对接的端口会被跳过。</td></tr>
<tr><td>端口力度</td><td>读数</td><td>对接端口捕获目标的吸引力，0–20，步长 0.5，默认 2；越大越容易把附近对接口拉过来。仅飞行中可调。</td></tr>
<tr><td>端口扭矩</td><td>读数</td><td>对接端口用于转正对齐的扭矩，0–20，步长 0.5，默认 2；越大越能克服偏斜把接口扭正。仅飞行中可调。</td></tr>
<tr><td>端口滚转</td><td>读数</td><td>对接端口绕自身滚转轴的扭矩，0–20，步长 0.5，默认 0；用于让接口沿周向对齐。仅飞行中可调。</td></tr>
<tr><td>端口范围</td><td>读数</td><td>对接端口的吸附与捕获距离，0–5m，步长 0.1m，默认 0.5m；范围越大越早开始捕捉。仅飞行中可调。</td></tr>
<tr><td>角度</td><td>读数</td><td>吸附对齐时使用的角度偏移，0–180°，步长 15°，默认 0°；用于补偿接口的安装朝向。仅飞行中可调。</td></tr>
<tr><td>吸附</td><td>读数</td><td>开/关，默认开。开启时吸附会强制转正且要求滚转几乎完全对齐；关闭后放宽滚转限制，也不自动转正。仅飞行中可调。</td></tr>
</tbody>
</table>

---

## 24. Clamp-O-Tron 建造对接口 Sr.

![Clamp-O-Tron 建造对接口 Sr.](thumbs/ConstructionPort2.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>980</td></tr>
<tr><td>质量</td><td>0.2t</td></tr>
<tr><td>制造商</td><td>USI-建造部门</td></tr>
</tbody>
</table>

**描述**：经典 Clamp-O-Tron 对接口的变体，可压缩以便建造，并支持角度吸附。

### 功能
大型建筑对接口，可把两个端口压紧永久焊接，并支持角度吸附。

### 使用场景
把大型部件焊成刚性整体。

### 注意事项
由出舱操作，10m 内可用。需两侧端口相连、非根部件，飞船至少 4 个部件。

**包含模块**：对接口、可焊接端口

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**可焊接端口** — 可调吸附的对接端口，能把已对接的两端焊成永久硬连接。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>压缩部件</td><td>按钮</td><td>把本端口与相邻可焊接端口所连的两侧部件焊成硬连接，推近补偿两端口厚度后移除这两个端口。需两个端口已对接且都不是根部件。</td></tr>
<tr><td>压缩部件（旋转）</td><td>按钮</td><td>与压缩焊接相同，但焊接前先按两端口相对朝向旋转一侧，使两侧部件对齐后再压紧并移除两个端口；需两端口已对接。</td></tr>
<tr><td>重置获取</td><td>按钮</td><td>清除本端口与对方端口之间已记录的“获取”配对关系，让它们可以重新选择吸附目标；不会解除已经完成的对接。</td></tr>
<tr><td>多重焊接</td><td>按钮</td><td>自动找出全船成对且已对接的可焊接端口，逐个执行压缩焊接，一次把多组接口并成硬连接；未对接的端口会被跳过。</td></tr>
<tr><td>端口力度</td><td>读数</td><td>对接端口捕获目标的吸引力，0–20，步长 0.5，默认 2；越大越容易把附近对接口拉过来。仅飞行中可调。</td></tr>
<tr><td>端口扭矩</td><td>读数</td><td>对接端口用于转正对齐的扭矩，0–20，步长 0.5，默认 2；越大越能克服偏斜把接口扭正。仅飞行中可调。</td></tr>
<tr><td>端口滚转</td><td>读数</td><td>对接端口绕自身滚转轴的扭矩，0–20，步长 0.5，默认 0；用于让接口沿周向对齐。仅飞行中可调。</td></tr>
<tr><td>端口范围</td><td>读数</td><td>对接端口的吸附与捕获距离，0–5m，步长 0.1m，默认 0.5m；范围越大越早开始捕捉。仅飞行中可调。</td></tr>
<tr><td>角度</td><td>读数</td><td>吸附对齐时使用的角度偏移，0–180°，步长 15°，默认 0°；用于补偿接口的安装朝向。仅飞行中可调。</td></tr>
<tr><td>吸附</td><td>读数</td><td>开/关，默认开。开启时吸附会强制转正且要求滚转几乎完全对齐；关闭后放宽滚转限制，也不自动转正。仅飞行中可调。</td></tr>
</tbody>
</table>

---

