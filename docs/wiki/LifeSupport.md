# USI-LS — 生命维持

> 本页由 cfg 自动生成，数值取自游戏内配置。

温室、回收器、储罐、低温舱。

**共 18 个部件**

---

## 01. CT-25 低温冷却剂储罐

![CT-25 低温冷却剂储罐](thumbs/USILS_CoolantTank.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>3800</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>甘油(250)</td></tr>
</tbody>
</table>

**描述**：用于储存额外低温冷却剂的径向储罐。

### 功能
径向低温冷却剂储罐，存 250 单位冷冻剂。

### 使用场景
配合 Kerbcicle-250 低温休眠舱，为长航程补足冷冻所需储备。

### 注意事项
本身无转换功能，只能与低温舱或其他可存冷冻剂的部件对接补给；低温舱每次冷冻耗 500。

---

## 02. Kerbcicle-250 低温休眠舱

![Kerbcicle-250 低温休眠舱](thumbs/USILS_CryoTank250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>50000</td></tr>
<tr><td>质量</td><td>5.0t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>甘油(500)</td></tr>
</tbody>
</table>

**描述**：为最多两名坎巴拉人提供长时间航行的安全与舒适。需要科学家操作坎巴拉人进出生命维持系统。支持反复冷冻。

### 功能
Kerbcicle-250 低温休眠舱，可冷冻 2 名乘员，冷冻与解冻都要科学家在船上。

### 使用场景
数月至数年的长航程省补给方案，把人冻起来绕开生命维持消耗。

### 注意事项
每次冷冻耗 500 冷冻剂，可反复使用。解冻有风险：冷冻不足 2 年几乎必成，到 10 年失败率升到约五成，失败者直接死亡。

**包含模块**：ModuleCryoResource、低温冷冻器

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

**低温冷冻器** — 把乘员冷冻休眠以长期保存生命，但解冻可能失败。

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:27%;" />
<col style="width:8%;" />
<col style="width:65%;" />
</colgroup>
<thead><tr><th align="left">项目</th><th align="left">类型</th><th align="left">作用</th></tr></thead>
<tbody>
<tr><td>低温舱已激活？</td><td>读数</td><td>只读状态：显示低温舱是否处于激活（冷冻）状态；激活后舱内乘员已休眠，不再计入船上可用乘员。</td></tr>
<tr><td>低温舱计时：</td><td>读数</td><td>只读：激活时显示乘员已被冷冻的时长（游戏时间）；未激活时显示 Not Active。</td></tr>
<tr><td>低温舱稳定性：</td><td>读数</td><td>只读：当前解冻成功的概率，以百分比显示。冷冻越久越低：默认超过 2 个 Kerbin 年才开始下降，10 年时降到 50% 后不再下降。</td></tr>
<tr><td>进入低温冷冻</td><td>按钮</td><td>点击开始冷冻：消耗本舱的低温资源，把舱内乘员转入休眠并开始计时；需舱内有人、船上别处有科学家。激活后按钮变“解冻坎巴拉人”，再点解冻，超期可能失败。</td></tr>
</tbody>
</table>

---

## 03. 肥料储罐（1.25）

![肥料储罐（1.25）](thumbs/Fert_Tank_125.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1500</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>肥料(500)</td></tr>
</tbody>
</table>

**描述**：装满超效肥料的储罐。这正是植物渴望的！

### 功能
1.25m 肥料储罐，存 500 单位肥料，可被殖民地共享。

### 使用场景
为小型温室供肥的起步储罐，适合早期站或前哨。

### 注意事项
肥料是温室的催化输入，用量约为护根的十分之一，用尽温室即停。

**包含模块**：USI 仓库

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

## 04. 肥料储罐（2.5）

![肥料储罐（2.5）](thumbs/Fert_Tank_250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>10000</td></tr>
<tr><td>质量</td><td>0.9t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>肥料(4500)</td></tr>
</tbody>
</table>

**描述**：装满超效肥料的储罐。这正是植物渴望的！

### 功能
2.5m 肥料储罐，存 4500 单位肥料，可被殖民地共享。

### 使用场景
中型温室基地的主肥料仓。

### 注意事项
肥料耗尽温室即停，需持续补给；本身只是储罐，无转换功能。

**包含模块**：USI 仓库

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

## 05. 肥料储罐（3.75）

![肥料储罐（3.75）](thumbs/Fert_Tank_375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>31500</td></tr>
<tr><td>质量</td><td>3.0t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>肥料(15000)</td></tr>
</tbody>
</table>

**描述**：装满超效肥料的储罐。这正是植物渴望的！

### 功能
3.75m 肥料储罐，存 15000 单位肥料，可被殖民地共享。

### 使用场景
大型殖民地或多台温室并联时的集中供肥。

### 注意事项
纯储罐无转换功能，体积大、占地多。

**包含模块**：USI 仓库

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

## 06. 自动料理机 25000

![自动料理机 25000](thumbs/USILS_Greenhouse_Cupola.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5000</td></tr>
<tr><td>质量</td><td>0.708t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>补给(100), 肥料(100), 护根(100), 电量(200)</td></tr>
</tbody>
</table>

**描述**：自动料理机采用最新的自动化园艺与食物生成技术。只需投入护根（不含！），即可收获平淡但略有营养的食物。

### 功能
中型温室，用护根和肥料在电力驱动下把废弃物转化成补给。

### 使用场景
中型载人基地的主力补给来源，把乘员产生的护根循环利用，减少地面补货。

### 注意事项
护根、肥料和电三样缺一不可，缺肥料即停。日产补给约够 1 至 2 名乘员，肥料需持续补。

**包含模块**：配方切换、可换装工位、转换器

**可选配方**（1 种）：空气种植

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 07. 自动料理机 25000-I

![自动料理机 25000-I](thumbs/USILS_Greenhouse_Inline.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5000</td></tr>
<tr><td>质量</td><td>1.52t</td></tr>
<tr><td>乘员容量</td><td>2</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>补给(300), 肥料(300), 护根(300), 电量(600)</td></tr>
</tbody>
</table>

**描述**：自动料理机采用最新的自动化园艺与食物生成技术。只需投入护根（不含！），即可收获平淡但略有营养的食物。

### 功能
直列温室，产能约为中型温室的两倍，自带 2 个乘员位。

### 使用场景
运力紧张的载人站或大型基地，用一件顶两台，节省发射次数。

### 注意事项
耗电较重，需稳定供电；同样要护根、肥料和电齐全才运转。

**包含模块**：配方切换、可换装工位、转换器

**可选配方**（1 种）：空气种植

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 08. 自动料理机 5000

![自动料理机 5000](thumbs/USILS_Greenhouse_MiniCupola.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>700</td></tr>
<tr><td>质量</td><td>0.154t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>补给(50), 肥料(50), 护根(50), 电量(100)</td></tr>
</tbody>
</table>

**描述**：自动料理机采用最新的自动化园艺与食物生成技术。只需投入护根（不含！），即可收获平淡但略有营养的食物。

### 功能
小型温室，产能约为中型温室的五分之一。

### 使用场景
早期小型站或单人居留舱的微量补给补充，也适合做载荷试验。

### 注意事项
产能很小，只能当补充，撑不起主力；仍需护根、肥料和电。

**包含模块**：配方切换、可换装工位、转换器

**可选配方**（1 种）：空气种植

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 09. RT-5000 回收模块

![RT-5000 回收模块](thumbs/USILS_LgRecycler.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>5000</td></tr>
<tr><td>质量</td><td>3.75t</td></tr>
<tr><td>乘员容量</td><td>3</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
</tbody>
</table>

**描述**：大型直列式回收器，使用多种机械与生物滤芯来降低生命维持负荷。

### 功能
RT-5000 大型回收器，能回收约八成补给消耗，最多服务 3 名乘员。

### 使用场景
3 人以内长期站的主力节水设备，把补给消耗压到约两成。

### 注意事项
耗电较大，需要稳定供电。超过 3 人时回收率按人数比例衰减；多台叠加封顶于单台最高值，不能相加。

**包含模块**：配方切换、可换装工位、转换器

**可选配方**（1 种）：生命维持

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 10. 生命维持迷你包（补给）

![生命维持迷你包（补给）](thumbs/LifeSupportMiniPack.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>350</td></tr>
<tr><td>质量</td><td>0.02t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>补给(100)</td></tr>
</tbody>
</table>

**描述**：虽然我们坚信补给永远不嫌多，但工程师和装载规划师不同意，于是提供了这个更小、更方便打包的版本。

### 功能
生命维持迷你包，径向安装，存 100 单位补给。

### 使用场景
出舱、临时任务或补货时随身携带的应急补给。

### 注意事项
只有 100 补给，仅够应急一用，别当常规储备。

**包含模块**：USI 仓库、货物部件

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

## 11. 生命维持迷你包（肥料）

![生命维持迷你包（肥料）](thumbs/FertilizerMiniPack.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>300</td></tr>
<tr><td>质量</td><td>0.02t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>肥料(100)</td></tr>
</tbody>
</table>

**描述**：为大型自动料理机提供一份初始肥料，可大幅延长生命维持能力。

### 功能
生命维持迷你包，径向安装，存 100 单位肥料。

### 使用场景
为大型温室随身带一份初始肥料，延长运转时间。

### 注意事项
100 肥料对温室而言很小，属补充用。

**包含模块**：USI 仓库、货物部件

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

## 12. 生命维持迷你包（护根）

![生命维持迷你包（护根）](thumbs/MulchMiniPack.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>100</td></tr>
<tr><td>质量</td><td>0.02t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>护根(100)</td></tr>
</tbody>
</table>

**描述**：当把东西直接扔出气闸根本不是一个选项时。

### 功能
生命维持迷你包，径向安装，最多存 100 单位护根。

### 使用场景
把乘员产生的护根收集起来留作温室再利用，而不是排掉。

### 注意事项
初始为空，只提供容器容量。

**包含模块**：USI 仓库、货物部件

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

## 13. RT-500 回收模块

![RT-500 回收模块](thumbs/USILS_Recycler.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>100</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
</tbody>
</table>

**描述**：有人说它通过配给能让乘员少消耗 60% 的补给。真假未知，目前尚未发现负面影响。

### 功能
RT-500 小型回收器，回收约六成补给消耗，仅供 1 名乘员。

### 使用场景
单人舱或早期任务的廉价回收器，明显减少补给压力。

### 注意事项
只对 1 人全额生效，人多了按比例衰减；多台叠加同样受单台最高值封顶。

**包含模块**：配方切换、可换装工位、转换器

**可选配方**（1 种）：生命维持

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 14. 观景舱

![观景舱](thumbs/USILS_SmCupola.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>100</td></tr>
<tr><td>质量</td><td>0.35t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
</tbody>
</table>

**描述**：望向星空的一扇小窗！

### 功能
观景舱，可居部件，能提升乘员舒适度、延长可居时间。

### 使用场景
给 1 名乘员改善居住感受，常与乘员舱搭配缓解长期在轨压力。

### 注意事项
只加舒适倍率、不加乘员月；耗电很小。超过 1 人时效果按人数比例衰减。

**包含模块**：配方切换、可换装工位、转换器

**可选配方**（1 种）：居住舱

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

## 15. 生命维持储罐（1.25）

![生命维持储罐（1.25）](thumbs/LS_Tank_125.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>1750</td></tr>
<tr><td>质量</td><td>0.1t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>补给(500), 护根(10)</td></tr>
</tbody>
</table>

**描述**：装满营养有机代餐（N.O.M.S.）的储罐。

### 功能
1.25m 生命维持储罐，存 500 单位补给和少量护根，可被殖民地共享。

### 使用场景
小型飞船或早期任务的补给仓。

### 注意事项
护根容量仅 10，远不够长期任务产生量，需更大储罐或回收器配合。

**包含模块**：USI 仓库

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

## 16. 生命维持储罐（2.5）

![生命维持储罐（2.5）](thumbs/LS_Tank_250.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>12250</td></tr>
<tr><td>质量</td><td>0.9t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>补给(4500), 护根(150)</td></tr>
</tbody>
</table>

**描述**：装满营养有机代餐（N.O.M.S.）的储罐。

### 功能
2.5m 生命维持储罐，存 4500 单位补给和 150 护根，可被殖民地共享。

### 使用场景
中型载人任务的补给储备。

### 注意事项
护根 150 仍偏少，长期站应配回收器或温室处理。

**包含模块**：USI 仓库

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

## 17. 生命维持储罐（3.75）

![生命维持储罐（3.75）](thumbs/LS_Tank_375.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>39000</td></tr>
<tr><td>质量</td><td>3.0t</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
<tr><td>可存储</td><td>补给(15000), 护根(300)</td></tr>
</tbody>
</table>

**描述**：装满营养有机代餐（N.O.M.S.）的储罐。

### 功能
3.75m 生命维持储罐，存 15000 单位补给和 300 护根，可被殖民地共享。

### 使用场景
大型站或殖民地的补给总仓。

### 注意事项
护根 300 相对补给仍是少量，需循环系统配合。

**包含模块**：USI 仓库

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

## 18. 观景舱

![观景舱](thumbs/USILS_ViewingCupola.png)

<table width="100%" style="width:100%;">
<colgroup>
<col style="width:20%;" />
<col style="width:80%;" />
</colgroup>
<thead><tr><th align="left">项</th><th align="left">值</th></tr></thead>
<tbody>
<tr><td>成本</td><td>100</td></tr>
<tr><td>质量</td><td>0.35t</td></tr>
<tr><td>乘员容量</td><td>1</td></tr>
<tr><td>制造商</td><td>USI-生命维持部门</td></tr>
</tbody>
</table>

**描述**：望向星空的一扇小窗！一次只限一名坎巴拉人。别问他们是怎么进去的……

### 功能
观景舱，带 1 个座位，作为可居部件提升乘员舒适度。

### 使用场景
单人舒适度提升兼观景，也可当作 1 人座位。

### 注意事项
舒适加成比小型观景舱低一档；超过 1 人时按比例衰减。耗电轻微。

**包含模块**：FlagDecal、配方切换、可换装工位、转换器

**可选配方**（1 种）：居住舱

### 右键菜单

> 飞行中右键部件弹出的 PAW 面板。`按钮` 点击后执行动作，`读数` 显示当前状态或数值；成对的启用/关闭按钮通常只显示当前可用的那个。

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

