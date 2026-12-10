## DayList 1.3.2

这一版把 1.3.1 遗留的两件事收尾：换外观后还有一小部分颜色不跟主题走，以及从托盘退出会把最小化尺寸记成窗口尺寸。

### 外观

- 暂停计时徽标、底部分类下拉框不再停在启动时的燕麦色，四套主题下都会跟着重绘
- 新增由主题混合出的「提醒色」：逾期面板、AI 计划模式徽标、专注预设 chip、日历里有记录的日子、警告 InfoBar、灵感流小字统一使用
- 文本框选区高亮、拖拽行高亮从 Windows 蓝改为主题色
- 完成任务的扫光动画、侧栏 logo、卡片阴影、未分类色点改为跟随主题
- 分类彩色、错误红、成功绿仍保持固定语义色，不跟主题走

### 修复

- 换外观后下拉框和对话框保留旧颜色：之前把颜色复制成新 Brush 塞进控件自己的资源字典，副本不会随主题更新，现改为共享调色板实例
- 从托盘菜单退出时窗口尺寸被存成最小化尺寸（160×28），下次启动会变成最小窗口；这条 1.3.1 的说明里写了，但没进 1.3.1 的安装包，这次补上

### 打包

- 打包脚本改为只接受真正带 SDK 的 dotnet，避免命中机器上只有运行时的 host 直接失败

### 说明

**Since 1.3.1:** the theme leftovers are gone — the paused timer badge, the category ComboBox and dialogs no longer keep the oat colour they were created with; a mixed "alert" tone now drives the overdue panel, AI plan badge, focus chips, calendar marks and the warning bar; text selection and drag highlights follow the theme instead of Windows blue; and the tray-exit window-size fix that was listed under 1.3.1 now actually ships in the build.

**Upgrade:** install over the old version; your notes and settings stay in place.

**Installer:** `DayList-Setup-1.3.2.exe` (self-contained win-x64)
