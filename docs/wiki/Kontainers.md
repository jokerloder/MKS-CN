# Kontainers — 集装箱与储罐

> 本页由 cfg 自动生成，数值取自游戏内配置。

集装箱、储罐、专用容器。

**共 38 个部件**

---

## 01. 核废料储罐

![核废料储罐](thumbs/C3_DepletedFuelTank.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
<tr><td>可存储</td><td>核废料(300)</td></tr>
</tbody>
</table>

**描述**：用于储存核废料的专用储罐。

### 功能
核废料储罐，专门存放核反应堆和核引擎排出的废料，并能回收处理。

### 使用场景
核动力设备的废料暂存与回收。

### 注意事项
只装核废料，资源类型固定；带回收桶属性，可处理废料。

**包含模块**：USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 02. 核废料储罐（大型）

![核废料储罐（大型）](thumbs/C3_DepletedFuelTank_Lg.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>30400</td></tr>
<tr><td>质量</td><td>0.8t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
<tr><td>可存储</td><td>核废料(2400)</td></tr>
</tbody>
</table>

**描述**：用于储存核废料的大型专用储罐。

### 功能
大型核废料储罐，大容量存放核反应堆和核引擎排出的废料。

### 使用场景
大型核动力基地的废料集中暂存。

### 注意事项
只装核废料，资源类型固定；体积大、自重大。

**包含模块**：USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 03. 集装箱储罐 - 集束型（1.25m）

![集装箱储罐 - 集束型（1.25m）](thumbs/C3_FlatRnd_01.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>0.075t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
扁平燃料货罐，可在多种燃料和工质间切换，能贴舱壁安装省空间。

### 使用场景
储备和运输推进剂与工质，扁平外形适合贴舱壁。

### 注意事项
只能装燃料类资源，装不了矿石和建造材料；资源类型可切换。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 04. 集装箱储罐 - 集束型（2.5m）

![集装箱储罐 - 集束型（2.5m）](thumbs/C3_FlatRnd_02.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>0.5625t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
中容量扁平燃料货罐，可在多种燃料和工质间切换，能贴舱壁安装。

### 使用场景
储备和运输推进剂与工质，扁平外形适合贴舱壁。

### 注意事项
只能装燃料类资源，装不了矿石和建造材料；资源类型可切换。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 05. 集装箱储罐 - 集束型（3.75m）

![集装箱储罐 - 集束型（3.75m）](thumbs/C3_FlatRnd_03.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>1.8750t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
大容量扁平燃料货罐，可在多种燃料和工质间切换，能贴舱壁安装。

### 使用场景
储备和运输推进剂与工质，扁平外形适合贴舱壁。

### 注意事项
只能装燃料类资源，装不了矿石和建造材料；资源类型可切换。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 06. 集装箱储罐 - 集束型（5m）

![集装箱储罐 - 集束型（5m）](thumbs/C3_FlatRnd_04.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>4.6875t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
超大容量扁平燃料货罐，可在多种燃料和工质间切换，能贴舱壁安装。

### 使用场景
储备和运输推进剂与工质，扁平外形适合贴舱壁。

### 注意事项
只能装燃料类资源，装不了矿石和建造材料；资源类型可切换。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 07. 集装箱储罐 - 扁平型（1.25m）

![集装箱储罐 - 扁平型（1.25m）](thumbs/C3_FlatTank_01.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>.075t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
小型扁平货柜，可在矿石、金属、建造材料和补给等多种资源间切换，扁平外形贴舱壁。

### 使用场景
基地建造材料和补给的就近储运。

### 注意事项
可切换资源类型，换装前要先清空；装满后自重大。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 08. 集装箱储罐 - 扁平型（2.5m）

![集装箱储罐 - 扁平型（2.5m）](thumbs/C3_FlatTank_02.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>0.5625t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
中容量扁平货柜，可在矿石、金属、建造材料和补给等多种资源间切换，扁平外形贴舱壁。

### 使用场景
基地建造材料和补给的就近储运。

### 注意事项
可切换资源类型，换装前要先清空；装满后自重大。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 09. 集装箱储罐 - 扁平型（3.75m）

![集装箱储罐 - 扁平型（3.75m）](thumbs/C3_FlatTank_03.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>1.875t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
大容量扁平货柜，可在矿石、金属、建造材料和补给等多种资源间切换，扁平外形贴舱壁。

### 使用场景
基地建造材料和补给的就近储运。

### 注意事项
可切换资源类型，换装前要先清空；装满后自重大。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 10. 集装箱储罐 - 扁平型（5m）

![集装箱储罐 - 扁平型（5m）](thumbs/C3_FlatTank_04.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>4.6875t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
超大容量扁平货柜，可在矿石、金属、建造材料和补给等多种资源间切换，扁平外形贴舱壁。

### 使用场景
基地建造材料和补给的就近储运。

### 注意事项
可切换资源类型，换装前要先清空；装满后自重大。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 11. 货物集装箱（1.25m）

![货物集装箱（1.25m）](thumbs/C3_Kontainer_01.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>490</td></tr>
<tr><td>质量</td><td>0.25t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类资源货物的集装箱，可切换所装资源类型。

### 功能
标准货物集装箱，可在多种资源间切换，是补给车队和基地的主力储运容器。

### 使用场景
补给车队与基地的主储运容器。

### 注意事项
可切换资源类型，容量大但自重大，注意重心与推力。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 12. 货物集装箱（2.5m）

![货物集装箱（2.5m）](thumbs/C3_Kontainer_02.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>8000</td></tr>
<tr><td>质量</td><td>2t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类资源货物的集装箱，可切换所装资源类型。

### 功能
中容量货物集装箱，可在多种资源间切换，是补给车队和基地的储运容器。

### 使用场景
补给车队与基地的主储运容器。

### 注意事项
可切换资源类型，容量大但自重大，注意重心与推力。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 13. 货物集装箱（3.75m）

![货物集装箱（3.75m）](thumbs/C3_Kontainer_03.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>25740</td></tr>
<tr><td>质量</td><td>6.75t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类资源货物的集装箱，可切换所装资源类型。

### 功能
大容量货物集装箱，可在多种资源间切换，是补给车队和基地的主力储运容器。

### 使用场景
补给车队与基地的主储运容器。

### 注意事项
可切换资源类型，容量大但自重大，注意重心与推力。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 14. 货物集装箱（5m）

![货物集装箱（5m）](thumbs/C3_Kontainer_04.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>63360</td></tr>
<tr><td>质量</td><td>16t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类资源货物的集装箱，可切换所装资源类型。

### 功能
超大容量货物集装箱，可在多种资源间切换，是补给车队和基地的主力储运容器。

### 使用场景
补给车队与基地的主储运容器。

### 注意事项
可切换资源类型，容量大但自重大，注意重心与推力。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 15. 物品集装箱（1.25m）

![物品集装箱（1.25m）](thumbs/C3_Kontainer_INV_01.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>0.32t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于存放物品部件的集装箱。

### 功能
小型物品集装箱，提供若干库存格存放工具、部件和科学样本，供出舱取用。

### 使用场景
存放建造备件、工具和样本。

### 注意事项
存的是物品而非资源，格数有限，超出格数或体积放不进。

**包含模块**：库存格

---

## 16. 物品集装箱（2.5m）

![物品集装箱（2.5m）](thumbs/C3_Kontainer_INV_02.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>2.56t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于存放物品部件的集装箱。

### 功能
中容量物品集装箱，提供较多库存格存放工具、部件和科学样本，供出舱取用。

### 使用场景
存放建造备件、工具和样本。

### 注意事项
存的是物品而非资源，格数有限，超出格数或体积放不进。

**包含模块**：库存格

---

## 17. 物品集装箱（3.75m）

![物品集装箱（3.75m）](thumbs/C3_Kontainer_INV_03.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>8.64t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于存放物品部件的集装箱。

### 功能
大容量物品集装箱，提供大量库存格存放工具、部件和科学样本，供出舱取用。

### 使用场景
存放建造备件、工具和样本。

### 注意事项
存的是物品而非资源，格数有限，超出格数或体积放不进。

**包含模块**：库存格

---

## 18. 物品集装箱（5m）

![物品集装箱（5m）](thumbs/C3_Kontainer_INV_04.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>20.48t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于存放物品部件的集装箱。

### 功能
超大容量物品集装箱，提供极多库存格存放工具、部件和科学样本，供出舱取用。

### 使用场景
存放建造备件、工具和样本。

### 注意事项
存的是物品而非资源，格数有限，超出格数或体积放不进。

**包含模块**：库存格

---

## 19. 物品集装箱（收纳包）

![物品集装箱（收纳包）](thumbs/C3_Kontainer_INV_M.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>0.08t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于存放物品部件的径向收纳包。

### 功能
径向物品收纳包，库存格很少，可贴外壳收纳零散小件。

### 使用场景
随身或贴壳的小型零件包，方便出舱时随手取用。

### 注意事项
格数少，只适合装零散小件；超出格数或体积就放不进。

**包含模块**：库存格

---

## 20. 集装箱储罐 - 四联圆桶（1.8m x 7.5m）

![集装箱储罐 - 四联圆桶（1.8m x 7.5m）](thumbs/C3_LqdTrussTank.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>405</td></tr>
<tr><td>质量</td><td>1.75t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
四联圆桶燃料罐，可在多种燃料资源间切换，适合桁架式储运。

### 使用场景
桁架结构上的燃料和工质储运。

### 注意事项
只能装燃料类资源，装不了矿石和建造材料。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 21. SK-62L 补给罐

![SK-62L 补给罐](thumbs/MountableLqdTank.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>198</td></tr>
<tr><td>质量</td><td>0.06875t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：一个能塞进狭缝的鼓形补给罐——空间不够时，工程师们总能在机翼根部找到地方。

### 功能
鼓形补给罐，可在多种燃料和推进剂间切换，适合贴缝安装、塞进狭窄缝隙。

### 使用场景
装进机翼根部等狭缝的应急补给罐。

### 注意事项
容量很小，只适合少量补给，资源类型可切换。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 22. SK-62 补给集装箱

![SK-62 补给集装箱](thumbs/MountableSupPack.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>770</td></tr>
<tr><td>质量</td><td>0.06875t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：扁平化的补给包，贴在船壳上几乎不占空间。坎巴拉人的原则：只要还能外挂，就不算超重。

### 功能
扁平补给集装箱，可在多种资源间切换，贴壳安装几乎不占空间。

### 使用场景
贴壳的小型补给包，适合临时补缺、应急用。

### 注意事项
可切换资源类型，容量小，不占存货空间。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 23. 核燃料储罐

![核燃料储罐](thumbs/C3_NukeFuelTank.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>269500</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
<tr><td>可存储</td><td>富铀(300)</td></tr>
</tbody>
</table>

**描述**：用于储存核燃料的专用储罐。

### 功能
核燃料储罐，专门存放浓缩铀，为核反应堆和核热引擎供料。

### 使用场景
核反应堆和核热引擎的燃料供给，按需补料。

### 注意事项
只装浓缩铀，资源类型固定，用途单一。

**包含模块**：USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 24. 核燃料储罐（大型）

![核燃料储罐（大型）](thumbs/C3_NukeFuelTank_Lg.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2156000</td></tr>
<tr><td>质量</td><td>0.8t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
<tr><td>可存储</td><td>富铀(2400)</td></tr>
</tbody>
</table>

**描述**：用于储存核燃料的大型专用储罐。

### 功能
大型核燃料储罐，大容量存放浓缩铀，供大型核动力设备使用。

### 使用场景
大型核动力基地和舰队的燃料库。

### 注意事项
只装浓缩铀，资源类型固定；体积大、自重大。

**包含模块**：USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 25. MK-V 鞍式储罐

![MK-V 鞍式储罐](thumbs/RadialLqdTank.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>450</td></tr>
<tr><td>质量</td><td>0.15625t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：当你只需要少量补给、又懒得改动主结构时，这东西就是救急用的。价格便宜到可以随便扔。

### 功能
鞍式储罐，可在多种燃料和推进剂间切换，径向贴壳安装不占轴向节点。

### 使用场景
只需少量补给、不想改动主结构的应急油罐。

### 注意事项
容量小，可切换资源；径向安装。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶、可分配重量货物、货物部件

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 26. MK-V 补给便携包

![MK-V 补给便携包](thumbs/RadialSupPack.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1750</td></tr>
<tr><td>质量</td><td>0.15625t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：给短途任务准备的应急口粮包。设计初衷：让那些"再飞五分钟"的飞行员不至于饿着回来。

### 功能
径向补给便携包，可在多种资源间切换，还能被 KIS 收纳随身携带。

### 使用场景
短途任务的应急口粮和补给。

### 注意事项
可切换资源类型；带货运属性，可装进库存随身带。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶、可分配重量货物、货物部件

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 27. 集装箱储罐 - 圆形（0.313m）

![集装箱储罐 - 圆形（0.313m）](thumbs/C3_RTank_00.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>0.05625t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
小型圆形燃料罐，可在多种燃料资源间切换，是拖船和着陆器的储罐。

### 使用场景
轨道拖船、着陆器和深空加油站的储运。

### 注意事项
只能装燃料类资源；罐越大自重越高。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 28. 集装箱储罐 - 圆形（1.8m）

![集装箱储罐 - 圆形（1.8m）](thumbs/C3_RTank_01.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>405</td></tr>
<tr><td>质量</td><td>0.4375t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
中型圆形燃料罐，可在多种燃料资源间切换，是拖船和着陆器的储罐。

### 使用场景
轨道拖船、着陆器和深空加油站的储运。

### 注意事项
只能装燃料类资源；罐越大自重越高。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 29. 集装箱储罐 - 圆形（3.75m）

![集装箱储罐 - 圆形（3.75m）](thumbs/C3_RTank_02.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>2640</td></tr>
<tr><td>质量</td><td>3.75t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
大容量圆形燃料罐，可在多种燃料资源间切换，是小飞船的主储罐。

### 使用场景
轨道拖船、着陆器和深空加油站的储运。

### 注意事项
只能装燃料类资源；罐越大自重越高。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 30. 集装箱储罐 - 圆形（5.6m）

![集装箱储罐 - 圆形（5.6m）](thumbs/C3_RTank_03.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>8875</td></tr>
<tr><td>质量</td><td>12.5t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
大型圆形燃料罐，可在多种燃料资源间切换，供较大飞船使用。

### 使用场景
轨道拖船、着陆器和深空加油站的储运。

### 注意事项
只能装燃料类资源；罐越大自重越高。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 31. 集装箱储罐 - 圆形（7.5m）

![集装箱储罐 - 圆形（7.5m）](thumbs/C3_RTank_04.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>20400</td></tr>
<tr><td>质量</td><td>28.75t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
大型圆形燃料罐，可在多种燃料资源间切换，适合轨道补给站。

### 使用场景
轨道拖船、着陆器和深空加油站的储运。

### 注意事项
只能装燃料类资源；罐越大自重越高。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 32. 集装箱储罐 - 圆形（11m）

![集装箱储罐 - 圆形（11m）](thumbs/C3_RTank_06.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>66600</td></tr>
<tr><td>质量</td><td>93.75t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
超大型圆形燃料罐，可在多种燃料资源间切换，适合深空任务储运。

### 使用场景
轨道拖船、着陆器和深空加油站的储运。

### 注意事项
只能装燃料类资源；罐越大自重越高。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 33. 集装箱储罐 - 圆形（15m）

![集装箱储罐 - 圆形（15m）](thumbs/C3_RTank_08.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>159750</td></tr>
<tr><td>质量</td><td>225t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
巨型圆形燃料罐，可在多种燃料资源间切换，是深空燃料库的储罐。

### 使用场景
轨道拖船、着陆器和深空加油站的储运。

### 注意事项
只能装燃料类资源；罐越大自重越高。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 34. 集装箱收纳包

![集装箱收纳包](thumbs/StowPakSup.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>95</td></tr>
<tr><td>质量</td><td>0.05625t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的径向收纳包。

### 功能
集装箱收纳包，可在多种资源间切换，是贴壳的小件储运包。

### 使用场景
贴壳的小件储运，适合临时放少量物资。

### 注意事项
容量小，可切换资源类型，几乎不占空间。

**包含模块**：贴图切换、燃料切换、USI 仓库、回收桶、可分配重量货物

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 35. 集装箱储罐（1.25m）

![集装箱储罐（1.25m）](thumbs/C3_Tank_01.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>345</td></tr>
<tr><td>质量</td><td>0.3125t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
标准圆筒燃料罐，可在多种燃料资源间切换，是着陆器和地面站的主油箱。

### 使用场景
着陆器、地面站的主油箱。

### 注意事项
只能装燃料类资源；罐大自重大，注意发射和着陆质量。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 36. 集装箱储罐（2.5m）

![集装箱储罐（2.5m）](thumbs/C3_Tank_02.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1770</td></tr>
<tr><td>质量</td><td>2.5t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
中容量圆筒燃料罐，可在多种燃料资源间切换，是着陆器和地面站的主油箱。

### 使用场景
着陆器、地面站的主油箱。

### 注意事项
只能装燃料类资源；罐大自重大，注意发射和着陆质量。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 37. 集装箱储罐（3.75m）

![集装箱储罐（3.75m）](thumbs/C3_Tank_03.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5770</td></tr>
<tr><td>质量</td><td>8.125t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
大容量圆筒燃料罐，可在多种燃料资源间切换，是着陆器和地面站的主油箱。

### 使用场景
着陆器、地面站的主油箱。

### 注意事项
只能装燃料类资源；罐大自重大，注意发射和着陆质量。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

## 38. 集装箱储罐（5m）

![集装箱储罐（5m）](thumbs/C3_Tank_04.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>14200</td></tr>
<tr><td>质量</td><td>20t</td></tr>
<tr><td>制造商</td><td>USI-后勤部门</td></tr>
</tbody>
</table>

**描述**：用于运输各类货物的货运集装箱。

### 功能
超大容量圆筒燃料罐，可在多种燃料资源间切换，是大型地面站的主油箱。

### 使用场景
着陆器、地面站的主油箱。

### 注意事项
只能装燃料类资源；罐大自重大，注意发射和着陆质量。

**包含模块**：燃料切换、贴图切换、贴图切换、USI 仓库

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

---

