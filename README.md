# 幻武手记 · Phantom Journal

面向《最终幻想 XIV》国服玩家的 Windows 桌面进度手记。覆盖幻境武器从半影（745）到秘影（795）的五个阶段。

**本项目是玩家独立制作的非官方、非营利工具，与 SQUARE ENIX、游戏运营方及 ACT 开发者无隶属关系，未经其官方认证或背书。**

[下载最新版本](../../releases/latest) · [反馈问题](../../issues) · [素材与版权](#素材与版权)

![强化素材与市场查价](docs/preview.png)

## v1.18.1 战斗记录与小窗目标

战斗记录新增分组进度和未完成筛选。置顶小窗可跟随地图与副本，支持固定目标组。ACT 识别到本人击杀时自动勾选，附近击杀和金牌 FATE 需手动确认。分类名称更新为「顶级迷宫」和「大型任务」。升级时请禁用旧版桥接并加载包内的 PhantomBridge.dll。

## v1.17.0 鼠标穿透

置顶小窗新增鼠标穿透，默认按 Ctrl + Alt + P 切换。可在小窗设置中改键并应用。每次进入小窗默认可点击，快捷键冲突时请换键。

## v1.16.1 北征提醒与战斗记录

北征 13 场 FATE 和 15 场 CE 已按消幻晶类型分类，可按需开启提醒。水晶混合黏土页可推荐野外 FATE，剩余时间为估算值。战斗记录页支持 ACT 通关识别和近 7 天副本核对。矿石兑换页可联动另行安装的数理笔记，压缩包不含数理笔记。升级时请禁用旧版桥接并加载包内的 PhantomBridge.dll。

## v1.15.0 语音提醒

启用同版 ACT 桥接后，半魂晶页可播报当前地图缺少的活动名称与颜色，魔球盘页可播报满色。顶部可关闭语音或重新开启试播。升级时请先禁用旧版桥接。

## 开始使用

1. 在 Releases 中下载 PhantomJournal-v1.18.1.zip，解压后运行「幻武手记.exe」。下载源码压缩包需要自行编译。
2. 推荐 Windows 10 / 11 和 .NET Framework 4.8。手动记录只需要 EXE。无需卫月，也无需安装 ACT。
3. 顶部选择阶段。制作后续武器时取消勾选「第一件幻武」，手记会跳过首件任务并保留历史。切换职业前可导出备份。

| 阶段 | 首件专属 | 每件都要做 |
| --- | --- | --- |
| 745 半影 | 18 个半魂晶 | 3 个新月矿石 |
| 760 本影 | 五种素材、魔球盘充能 | 3 个上弦月矿石 |
| 775 黯影 | 四种素材、四轮水晶混合黏土 | 3 个下弦月矿石 |
| 790 蚀影 | 菜刀素材、三种消幻晶 | 3 个朔月矿石 |
| 795 秘影 | 野外及副本战斗记录 | 携带蚀影武器完成强化 |

## 记录与查价

- 半魂晶图鉴支持按颜色、区域、FATE 和 CE 筛选。置顶小窗可调整透明度。
- 魔球盘支持手动补录、校准及中文 ACT 日志。每日按北京时间 23 时切换，剩余次数按各类最低基础光估算。
- 数理余额、黏土、消幻晶和最终战斗记录由玩家填写。素材页可查全国服市场价，价格取决于 Universalis 玩家上传时间。
- 可选地图桥接见 [ACT 安装说明](src/安装说明.txt)。使用第三方工具前请了解所在区服的服务条款和风险。

![魔球盘充能示例](docs/light.png)

## 自动定位 ACT 日志

首次使用默认自动定位，无需先选文件。新版 PhantomBridge.dll 通过本机共享内存报告 ACT 正在使用的 Network 日志路径，手记读取同目录的历史和新增结算。旧版插件仍可传递地图信息。要启用路径上报，请移除旧插件、关闭 ACT，替换 DLL 后重新加载。

有效的手动目录优先，其次为插件上报、运行中 ACT 附近的活跃日志和常规目录。插件只上报本机盘符下的 Network 日志。进入「760 → 魔球盘充能 → 日志设置」可查看来源、更新时间、结算统计和角色分组，也能恢复自动查找。没有系统结算消息时，可手动补录。

## 数据与隐私

进度保存在 %LOCALAPPDATA%\幻武手记\progress.json。ACT 日志在本机解析，查价会向 Universalis 请求物品价格。点击攻略及求解器会打开外部网站。反馈问题时请遮盖角色信息、日志和个人目录。

## 从源码构建

在 Windows PowerShell 中进入 src，运行 ./build.ps1 构建主程序。可选桥接使用 ./bridge.ps1 -Act "ACT 安装目录\Advanced Combat Tracker.dll" 编译，仓库不包含 ACT 本体。运行幻武手记.exe --test 会在工作目录生成测试截图，建议使用空目录。

## 素材与版权

© SQUARE ENIX

FINAL FANTASY XIV、相关商标、游戏图标、宣传图和游戏数据归各自权利人所有。非营利声明不构成官方授权。本仓库不授予对第三方素材的再许可。使用或转载前请核对所在地区的适用规则。可参考 [Square Enix 北美素材使用政策](https://sqex.to/FFXIVMU)，该政策有地区范围限制。权利人可通过 Issues 联系维护者处理相关内容。

素材与资料来自 [官方专题 7.3](https://na.finalfantasyxiv.com/dawntrail/patch_7_3)、[7.4](https://na.finalfantasyxiv.com/dawntrail/patch_7_4)、[7.5](https://na.finalfantasyxiv.com/dawntrail/patch_7_5)、[XIVAPI](https://xivapi.com/)、[国服数据表](https://github.com/thewakingsands/ffxiv-datamining-cn)、[灰机 Wiki](https://ff14.huijiwiki.com/wiki/幻境武器) 和 [FFXIV Online Wiki](https://ffxiv.consolegameswiki.com/wiki/Phantom_Weapons)。市场数据由 [Universalis](https://universalis.app/) 提供，制作模拟链接至 [生产模拟器](https://tnze.yyyy.games/)。

