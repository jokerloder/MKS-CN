# KSP 模组汉化通用手册

> 这份手册从 MKS 系列汉化项目（v1.0 → v1.1）中提炼，面向**任意 KSP 模组**的汉化工作。
> 与 [`汉化问题与规范.md`](汉化问题与规范.md) 的分工：那份记录 MKS 专属的具体问题与译文规范，这份讲通用方法与决策依据。
> 目标：下次汉化别的模组时，照着走能少踩坑。

---

## 零、先做判断：这个模组该怎么汉化

拿到一个模组，**不要直接开始改代码**。先花半小时判断它的汉化路径，这一步决定后面 80% 的工作量。

### 判断流程

```
打开 GameData/<模组>/
│
├─ 有没有 Localization/zh-cn.cfg 或 en-us.cfg？
│   │
│   ├─ 有 → 模组已接入 KSP 本地化
│   │   └─ 检查 cfg 里的 title/description 是不是 #LOC_ 开头
│   │       ├─ 是 → 【路线 A】只写词典，工作量最小
│   │       └─ 否 → 【路线 B】改 cfg + 写词典
│   │
│   └─ 没有 → 检查 .cs 源码里的字符串
│       ├─ 有 Localizer.Format / #LOC → 上游部分支持，写词典补齐
│       └─ 全是硬编码字面量 → 【路线 C】改源码 + 写词典，工作量最大
```

### 三条路线的成本对比

| 路线 | 适用情况 | 典型工作量 | 需要工具 |
|---|---|---|---|
| **A. 纯词典** | 模组已完整接入 `#LOC` | 数小时 | 文本编辑器 |
| **B. cfg + 词典** | 代码支持 `#LOC`，但 cfg 里还是英文 | 数天 | 文本编辑器 + 校验脚本 |
| **C. 改源码** | 界面文本硬编码在 C# 里 | 数周 | 反编译 + 编译环境 + 大量测试 |

**关键判断点**：用 `strings` 或反编译器看一眼 DLL，如果大量界面文本直接是英文句子（不是 `#LOC_` 键），就是路线 C。

### 路线 C 的现实门槛

改源码意味着你要：

1. 拿到**对应版本**的上游源码（版本不对编译出来的 DLL 会崩）
2. 搭建能引用 `Assembly-CSharp.dll` 的编译环境
3. 每改一处都要进游戏验证（编译通过 ≠ 运行正确）

如果只是想让界面变中文，而模组规模又很大，**先评估有没有官方或社区已有的中文支持**，或者考虑只汉化 cfg 层（部件名、描述），放弃界面层。

---

## 一、路线 A：纯词典汉化

最理想的情况。模组已经把文本抽成 `#LOC_` 键，你只需要提供 `zh-cn.cfg`。

### 词典文件放哪

```
GameData/<模组>/Localization/zh-cn.cfg
```

KSP 按语言代码加载。文件名必须是 `zh-cn.cfg`（简体中文），放在模组自带的 `Localization/` 目录下。

### 词典格式

```ini
Localization
{
	zh-cn
	{
		#LOC_MYMOD_Part_Title = 部件名称
		#LOC_MYMOD_Part_Desc = 部件描述文字。
	}
}
```

### 三条硬规则

**1. 键名必须与源码/cfg 完全一致**

包括大小写。`#LOC_MyMod_Title` 和 `#LOC_MYMOD_Title` 是两个键，写错不会报错，只是不生效——界面上会显示原始键名。

**2. 不要在词典里用 `{0}` 占位符**

这是最容易踩的坑。KSP 的 `Localizer.Format` 对占位符处理有版本差异，MKS 项目里试过三种写法：

| 写法 | 结果 |
|---|---|
| 词典写 `已用 {0}` + `Localizer.Format(key, arg)` | 本机不生效，显示空白 |
| 词典写 `已用 <<1>>` + `Localizer.Format(key, arg)` | 同上 |
| **词典写半句 + 代码字符串拼接** | **稳定可行** |

结论：**能拆成纯文本就拆**，把数字/单位交给代码拼接。

**3. 中文之间不加空格**

`放下腿 0` ✅　`放下 腿 0` ❌

### 验证词典是否生效

改完进游戏看界面。如果显示的是 `#LOC_XXX` 原文，说明键名不匹配；如果显示空白，说明该键被别处覆盖或占位符出错。

---

## 二、路线 B：cfg + 词典

模组代码支持 `#LOC`，但 `Parts/*.cfg` 里还写着英文。这是**性价比最高**的一类汉化。

### 改什么

部件 cfg 里三个字段：

```ini
PART
{
	name = MyPart
	title = #LOC_MYMOD_MyPart_Title          // 改这里
	description = #LOC_MYMOD_MyPart_Desc      // 改这里
	manufacturer = #LOC_MYMOD_Manufacturer    // 改这里
}
```

### 注意：有些字段改了不生效

不是所有看起来像文本的字段都会解析 `#LOC`。踩过的坑：

| 字段 | 是否解析 `#LOC` | 说明 |
|---|---|---|
| `title` | ✅ | 正常 |
| `description` | ✅ | 正常 |
| `manufacturer` | ✅ | 正常 |
| `tags` | ❌ | 搜索用，不要汉化（会破坏英文搜索） |
| `RESOURCE_DEFINITION` 的 `displayName` | ⚠️ | **加载时固化**，词典覆盖无效，必须改源 cfg |

### `RESOURCE_DEFINITION` 的特殊处理

资源定义在 `GameDatabase.CreateDatabase()` 阶段就被解析成最终字符串，**早于 ModuleManager 应用补丁**。这意味着：

- 在别的模组词典里覆盖 → 无效
- 用 MM 的 `@RESOURCE_DEFINITION` 补丁 → 来不及
- **只能直接改定义它的源 cfg**

### 致命坑：`abbreviation` 缺失导致崩溃

**现象**：游戏卡在加载界面，CPU 在跑但无响应，`KSP.log` 停在 `CodeAssetLoader: Compiling all code assets`。

**真因**（`Player.log` 里才有）：

```
ArgumentOutOfRangeException: Index and length must refer to a location within the string.
  at PartResourceDefinition.GetShortName (Int32 length)
```

KSP 用 `displayName` 派生出 3 字符缩写并做 `Substring`。英文名 `Recyclables` 能截出 `Rec`，中文名「可回收废料」改成短的「铅」（1 字）就**直接越界崩溃**。

**解决**：给所有 `RESOURCE_DEFINITION` 补 `abbreviation`：

```ini
RESOURCE_DEFINITION
{
	name = Recyclables
	displayName = #LOC_CRP_Recyclables_DisplayName
	abbreviation = Rec        // ← 必须补，英文 3 字符
}
```

**这条务必记牢**：汉化资源名之前，先把 `abbreviation` 全部补齐。

### 大规模改 cfg 的自动化

几百个部件手工改不现实。写脚本批量处理：

```python
import re, os

for f in os.listdir('Parts'):
    if not f.endswith('.cfg'): continue
    path = os.path.join('Parts', f)
    text = open(path, encoding='utf-8').read()
    # 提取 name 用于生成键
    m = re.search(r'^\s*name\s*=\s*(\S+)', text, re.M)
    if not m: continue
    part = m.group(1)
    text = re.sub(r'^(\s*title\s*=\s*).+$',
                  rf'\1#LOC_MYMOD_{part}_Title', text, flags=re.M)
    text = re.sub(r'^(\s*description\s*=\s*).+$',
                  rf'\1#LOC_MYMOD_{part}_Desc', text, flags=re.M)
    open(path, 'w', encoding='utf-8', newline='\n').write(text)
```

**改完必须做引用校验**（见第四节），确认每个 `#LOC` 键都有对应词典条目。

---

## 三、路线 C：改源码

工作量最大，坑也最多。这里只讲**决策与关键陷阱**，具体 MKS 案例见 [`汉化问题与规范.md`](汉化问题与规范.md)。

### 前置条件

| 项目 | 要求 |
|---|---|
| 源码版本 | **必须与游戏内 DLL 版本完全一致**，差一个 patch 都可能崩 |
| 编译环境 | 能引用 `KSP_x64_Data/Managed/` 下的 `Assembly-CSharp.dll`、`UnityEngine*.dll` |
| 测试环境 | 独立 KSP 安装，坏了能重装 |
| 时间预期 | 单个程序集 100+ 处改动，按周计 |

### 硬编码文本的识别

**不要只搜双引号字符串**。会漏掉：

1. **字符串拼接**：`"Next " + name` —— 搜 `"Next "` 才能找到
2. **`string.Format` 里的模板**：`string.Format("Used {0}", x)`
3. **`[KSPField(guiName = "...")]` 特性参数** —— 反编译器可能显示为 attribute 参数而非普通字符串
4. **`[KSPModule("...")]`** —— 缺失会导致 PAW 里显示类名

### `#LOC` 在 DLL 里的存储位置

**这个坑差点让 MKS 项目误判改造失败**：

| 用法 | 编译后存储 | 验证时搜什么 |
|---|---|---|
| `[KSPField(guiName = "#LOC_...")]` | `#Blob` 堆（UTF-8） | UTF-8 字节 |
| `[KSPEvent(guiName = "#LOC_...")]` | `#Blob`（UTF-8） | UTF-8 |
| `[KSPModule("#LOC_...")]` | `#Blob`（UTF-8） | UTF-8 |
| `Localizer.Format("#LOC_...")` | `#US` 堆（UTF-16） | UTF-16 字节 |
| `Events["x"].guiName = "#LOC_..."` | `#US`（UTF-16） | UTF-16 |

**验证 DLL 时两种编码都要查**，否则会以为改失败了。

### 必须显式 Format 的字段

KSP 只对**部分**字段自动解析 `#LOC`。以下字段是普通 `string`，**不会自动 Format**：

```csharp
converter.ConverterName = Localizer.Format(ConverterName);   // 必须手动
```

同类：`bayName`、`typeName`、`StartActionName`、`StopActionName`。

### 特性不继承

```csharp
[KSPModule("基类名")]
public class BaseModule : PartModule { }

// 派生类必须自己加，否则 PAW 显示类名
[KSPModule("派生类名")]
public class DerivedModule : BaseModule { }
```

MKS 项目首次扫描发现 **60 个类**缺 `KSPModule`。

### 字符串拼接要逐段 Format

```csharp
// 错误：整体不解析
Events["Next"].guiName = (bayName + " Next " + typeName).Trim();

// 正确：每段单独处理
Events["Next"].guiName = Localizer.Format(bayName) + Localizer.Format("#LOC_..._Next") + Localizer.Format(typeName);
```

### 编译验证

```bash
dotnet msbuild Project.csproj /p:Configuration=Release /p:KspDir="<KSP 路径>" /v:minimal
```

编译通过只代表语法正确，**必须进游戏验证**。常见「编译过了但运行崩」：

- 引用了不存在的 `#LOC` 键 → 界面显示键名，不崩
- 词典格式错误 → 整个词典不加载，界面全英文
- `abbreviation` 缺失 → 加载阶段崩溃（见路线 B）

---

## 四、通用验证清单

每批改动落地后，按顺序过一遍。**跳过任何一步都可能把问题带到发布版**。

### 1. 键引用完整性

cfg 里引用的每个 `#LOC` 键，必须在某个词典里有定义。

```bash
# 提取 cfg 引用的键
grep -rhoE '#LOC_[A-Za-z0-9_]+' GameData --include='*.cfg' | sort -u > used.txt

# 提取词典定义的键
grep -rhoE '^\s*#LOC_[A-Za-z0-9_]+' GameData --include='zh-cn.cfg' | tr -d ' \t' | sort -u > defined.txt

# 差集：有引用无定义 = 会显示键名
comm -23 used.txt defined.txt
```

**结果必须为空**。

> **注意扫描范围**：如果模组依赖第三方资源库（如 CommunityResourcePack 提供 `#LOC_CRP_*` 键），而该库的词典不在你的仓库里，校验会报出一批「引用但未定义」。这通常是正常的——那些键定义在依赖模组自己的 `Localization/` 下。校验时要把依赖模组的词典目录一并纳入扫描，或把这些键列入白名单。

### 2. 跨词典重复键

同一个键在多个词典里定义，加载顺序决定哪个生效，容易出诡异问题。

```bash
grep -rhoE '^\s*#LOC_[A-Za-z0-9_]+' GameData --include='zh-cn.cfg' | tr -d ' \t' | sort | uniq -d
```

有输出就要确认这些重复是不是故意的。

### 3. DLL 内键检查（路线 C）

UTF-8 和 UTF-16 都查：

```bash
strings -e S MyMod.dll | grep '#LOC_'   # 单字节 UTF-8
strings -e L MyMod.dll | grep '#LOC_'   # 双字节 UTF-16
```

### 4. 旧英文残留检查

确认要汉化的位置没有漏掉：

```bash
strings MyMod.dll | grep -E '^[A-Z][a-z]+ [a-z]+'   # 疑似英文句子
```

### 5. 游戏内实测

**必须做，不能省**。检查点：

- 部件列表里名称、描述是中文
- 右键菜单（PAW）各项是中文
- 资源名、单位是中文
- 没有显示 `#LOC_` 原文的地方
- 没有显示类名的地方
- 加载过程不卡死

---

## 五、发布与文档

### 发布包该放什么

**只放安装内容**，不要把文档、wiki、源码塞进去。

MKS 项目的教训：v1.1 最初把 262 个文档文件（含 232 张缩略图）打进包，8.09 MB；移除后只剩 **0.5 MB**，玩家下载快 16 倍。

```
<模组>-CN-v1.0/
├── GameData/           ← 只有这个会被复制到游戏
├── README.md
├── VERSION.txt
└── LICENSE*
```

### 卸载说明必须写清楚

**不要写「删除补丁文件即可卸载」**。这会误导玩家删掉原模组同名文件，导致模组残缺。

正确写法：

1. 用安装前的备份恢复被覆盖的文件
2. 删除补丁**独有**的目录（如 `GameData/MyMod-CN/`）
3. 明确警告：不要直接删被覆盖的同名文件

### 版权处理

如果上游是 GPL 且 Assets 为 All Rights Reserved（USI 系列就是这样）：

| 项 | 做法 |
|---|---|
| 代码/cfg | 按 GPL 分发，附完整许可证 |
| 模型/贴图/音效 | **不打包**，让玩家装原版 |
| 项目命名 | 不用原作者商标全称，说明「适用于 X 模组」而非「X 的官方中文」 |

### 文档结构建议

```
docs/
├── 汉化问题与规范.md      ← 项目专属的坑与译文规范
├── 键名规范.md            ← #LOC 键命名约定
├── 改动清单.md            ← 逐文件改动记录
└── 版本发布-vX.Y.md       ← 每个版本改了什么
```

**改动清单很重要**：GPL 要求标明修改，也是后续维护的依据。

---

## 六、工具链

### 反编译

- **dnSpy** / **ILSpy**：看 DLL 里的字符串、特性、方法
- 只做路线 B 时不需要，`strings` 够用

### 编译（路线 C）

```bash
# 需要 .NET SDK 或 MSBuild
dotnet msbuild Project.csproj /p:Configuration=Release /p:KspDir="<KSP 路径>"
```

工程文件要引用：

```xml
<Reference Include="Assembly-CSharp">
  <HintPath>$(KspDir)\KSP_x64_Data\Managed\Assembly-CSharp.dll</HintPath>
  <Private>False</Private>   <!-- 关键：不要把游戏 DLL 复制进输出 -->
</Reference>
```

`<Private>False</Private>` 必须加，否则会把游戏的 DLL 一起打包，分发出去是侵权。

### 批量文本处理

Python 处理 cfg 和词典最方便。关键点：

- 读写都用 `encoding='utf-8'`
- 写文件加 `newline='\n'`，避免 Windows 换行污染
- 处理前先 `git commit`，出错能回滚

### 校验脚本

把第四节的检查写成脚本，每次改完跑一遍。MKS 项目里这类脚本发现了多次键名不匹配。

---

## 七、经验条目速查

按「踩坑概率 × 后果严重度」排序：

| # | 坑 | 后果 | 预防 |
|---|---|---|---|
| 1 | `abbreviation` 缺失 | **加载崩溃** | 汉化资源名前先补齐 |
| 2 | `RESOURCE_DEFINITION` 用词典覆盖 | 无效，白费功夫 | 直接改源 cfg |
| 3 | 只搜一种编码验证 DLL | 误判改造失败 | UTF-8 + UTF-16 都查 |
| 4 | 词典键名大小写不匹配 | 界面显示键名 | 脚本做引用校验 |
| 5 | `#LOC` 键在 cfg 与词典不一致 | 界面显示键名 | 同上 |
| 6 | `KSPModule` 特性不继承 | PAW 显示类名 | 派生类逐个补 |
| 7 | 拼接字符串未逐段 Format | 部分显示原文 | 拆开逐段处理 |
| 8 | 占位符 `{0}` 处理不一致 | 显示空白 | 改字符串拼接 |
| 9 | 源码版本与游戏不一致 | 运行崩溃 | 严格对齐版本 |
| 10 | 发布包含文档/美术资源 | 包体臃肿、侵权风险 | 只放 GameData |
| 11 | 卸载说明写「删除即可」 | 玩家删坏原模组 | 写清备份与独有目录 |
| 12 | 全量渲染时遍历所有部件 | 进程崩溃 | 只渲染需要的清单 |

---

## 八、工作量估算参考

MKS 系列（4 套程序集、207 个部件 cfg、1448 条词典）的实际投入：

| 阶段 | 内容 | 相对占比 |
|---|---|---|
| 摸底 | 统计硬编码量、判断路线 | 5% |
| 源码改造 | 4 套程序集、约 500 处改动 | 40% |
| 词典编写 | 1448 条键值 | 25% |
| 调试 | 加载崩溃、显示异常、格式问题 | 20% |
| 文档/wiki | 301 个部件章节 | 10% |

**调试占比 20%** 是常态，不要按「改完就完事」估工期。大部分时间花在「为什么这里还是英文」「为什么加载卡住」上。

---

## 九、给下次的清单

开始一个新模组汉化时，按这个顺序做：

- [ ] 用 `strings` / 反编译器判断走哪条路线
- [ ] 确认上游源码版本与游戏内 DLL 一致
- [ ] 备份原始 `GameData`（能回滚才有底气改）
- [ ] 先做一个小部件试点，走通全流程
- [ ] 汉化资源名前，先补齐所有 `abbreviation`
- [ ] 建立键引用校验脚本，每批改动后跑
- [ ] 每个阶段进游戏实测，不要攒到最后
- [ ] 发布前检查包内是否有不该有的文件
- [ ] 写清卸载方式，警告不要直接删文件

---

> 本文基于 MKS 系列汉化 v1.0 → v1.1 的实践整理。具体案例与逐条根因见 [`汉化问题与规范.md`](汉化问题与规范.md)。
