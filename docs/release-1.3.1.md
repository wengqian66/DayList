## DayList 1.3.1

这一版合入了 PR #28（莫兰迪外观主题、交互动效与性能优化）。

### 外观

- 新增四套莫兰迪配色：**燕麦 / 鼠尾草 / 雾蓝 / 干玫瑰**，在设置页切换，标题栏颜色跟随主题
- 配色仍保持浅色暖调，没有引入深色模式

### 交互动效

- 新增 InteractionMotion：页面切换、任务完成时的扫光、时间选择器入场
- 统一尊重系统「减少动画」设置，关掉动画的应用不会再有动效

### 设置页

- 复选框改成 ToggleSwitch，点击区域更大
- 测试连接加进度环，结果区域支持无障碍实时播报

### 性能与稳定性

- 任务行解析由正则改为手写扫描
- 跨天待办与完成回收改用索引查表
- 附件解析增加无 `[` 的快路径
- 修正日期范围的边界问题
- 修复：从托盘菜单退出时，窗口尺寸被存成最小化尺寸（160×28），下次启动会变成最小窗口；现在会保留上一次正常尺寸

### 说明

**Since 1.2.17:** Morandi palettes (oat / sage / mist blue / dusty rose) with a matching title bar; interaction motion for page switches, task-complete sweep and the time picker, all respecting "reduce motion"; ToggleSwitch settings rows with a progress ring and screen-reader announcement for connection tests; faster task-line parsing, indexed cross-day lookups and an attachment fast path; date-range edge fixes.

**Upgrade:** install over the old version; your notes and settings stay in place.

**Installer:** `DayList-Setup-1.3.1.exe` (self-contained win-x64)
