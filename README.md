# PressurizationStationPro 加压站监控系统

PressurizationStationPro 是一个基于 C#、Windows Forms 和 .NET Framework 4.8 的加压站监控与数据管理软件。主界面以工艺流程图呈现进水、储水、循环和出水环节，通过西门子 S7 通信获取 PLC 状态和测量值，并为泵、阀门提供操作入口。采集数据保存在本地 SQLite 数据库，可按时间回查、生成统计报表、导出或打印。

## 功能与操作

### 实时监控和设备操作

| 主界面区域 | 内容 |
| --- | --- |
| 工艺流程 | 在流程图上观察两台进水泵、两台循环泵、进出水阀和两座水箱的状态。水箱使用液位控件显示液位变化。 |
| 测点仪表 | 查看进出水压力、两路进水温度、出水温度、两座水箱的压力和液位，以及水箱出水管压力。压力、温度和液位的界面单位分别为 bar、℃ 和 m。 |
| 系统状态 | 查看 PLC 连接、系统运行、系统报警指示，以及当前时间和登录用户。 |
| 摄像头预览 | 显示通过 AForge DirectShow 枚举到的本机摄像头画面，可在 **参数设置** 中选择设备。 |

连接测试 PLC 并核对界面反馈后，可通过进水泵开关和循环泵的 **启动 / 停止** 按钮操作设备。双击 **进水阀** 或 **出水阀** 可打开确认窗口。操作后以主界面从 PLC 读回的状态确认结果。

### 历史记录和报表

| 功能 | 操作方式 | 输出 |
| --- | --- | --- |
| 历史记录 | 打开 **历史记录**，设置开始和结束时间，再点 **查询记录**。默认时间范围为最近两小时。 | 逐条显示采集时间及当时的压力、温度和液位。 |
| 小时报表 | 打开 **数据报表**，选择 **小时报表**、目标小时及统计方式。 | 每分钟汇总一行，一小时分 60 个区间。 |
| 日报表 | 在 **数据报表** 中选择 **日报表**、目标日期及统计方式。 | 每小时汇总一行，一天分 24 个区间。 |

报表可选择 **最大值、最小值或平均值**，对各测点按时间区间汇总。没有样本的区间显示为 `---`。查询出结果后，可通过 **导出记录** 保存为 XLSX 或 CSV，也可使用窗口内的打印功能。

### 登录与参数设置

在主界面点击 **用户登录**，选择账号并输入密码。登录后，可点击用户名并确认注销。以下是界面按角色检查的入口。

| 角色 | 参数设置、历史记录、数据报表 | 用户管理 |
| --- | --- | --- |
| 操作员 | — | — |
| 工程师 | 可用 | — |
| 管理员 | 可用 | 可新增、修改和删除账号 |

**参数设置** 分为通信参数和系统参数。通信参数包括 PLC 地址、CPU 类型、机架号和插槽号。系统参数包括开机启动、熄屏时间、注销时间和摄像头选择。熄屏和注销的计时单位均为秒，设为 `0` 时停用对应功能。熄屏触发 Windows 锁屏，自动注销按本次登录后的经过时间计算。开机启动开关使用当前 Windows 用户的启动项。

## 系统结构与数据流

```mermaid
flowchart LR
    PLC["西门子 PLC"] -->|S7 采集| Service["通信与数据解析"]
    Service -->|状态和测量值| UI["WinForms 监控界面"]
    UI -->|设备操作| Service
    Service -->|S7 写入| PLC
    Service -->|历史采样| DB[("SQLite")]
    DB -->|查询和统计| Report["历史记录与数据报表"]
    Report --> Output["XLSX、CSV 或打印"]
```

- **采集与重连**。主窗体启动后台通信任务。连接成功后，从 PLC 的 `DB1` 批量读取 44 字节，并解析为设备状态位和 10 项浮点测点。一次连接状态下的采集结束后，循环等待约 300 毫秒。进入重连流程时，等待约 3 秒再发起连接。
- **实时显示与存储**。成功采集的数据通过 WinForms 界面线程更新控件。历史写入按本机时钟的秒变化触发，采集时间精确到秒，测量值以两位小数保存到 `HistoryData`。
- **本地查询**。历史查询读取原始采样，报表在 SQLite 中分段计算汇总值。用户账号及角色存放在同一数据库的 `SysAdmin` 表中。

| 项目或目录 | 职责 |
| --- | --- |
| `PressurizationStationPro.sln` | Visual Studio 解决方案，包含主程序和三个类库。 |
| `PressurizationStationPro/1.界面层/` | 主画面、登录、用户管理、参数、历史查询、报表和打印窗体。 |
| `PressurizationStationPro/2.数据层/` | PLC 数据映射、历史数据读写、账号和系统配置服务。 |
| `PressurizationStationPro/3.通信层/` | 封装 PLC 连接、读取、写入及通信结果。 |
| `PressurizationStationPro/4.实体库/`、`5.工具库/` | PLC 测点、历史记录和用户模型，以及 SQLite、INI、摄像头和打印辅助代码。 |
| `PressurizationStationPro/Resources/`、`lib/` | 界面图片，以及 AForge、MiniExcel、System.Data.SQLite 和 SQLite 本机依赖。 |
| `xbd.ControlLib/` | 泵、阀门、仪表、液位等自定义控件。 |
| `xbd.s7netplus/` | S7 协议和 PLC 数据类型读写。 |
| `xbd.DataConvertLib/` | 字节序、位和数值类型转换。 |

## 构建与首次启动

### 1. 生成解决方案

在 Windows 上使用 Visual Studio 2022，确保安装 **.NET 桌面开发** 工作负载和 **.NET Framework 4.8 开发工具包**。打开 `PressurizationStationPro.sln`，将 `PressurizationStationPro` 设为启动项目，生成解决方案。用 Visual Studio 开发者命令提示符也可以构建。

```powershell
msbuild PressurizationStationPro.sln /t:Build /p:Configuration=Debug
```

Debug 输出位于 `PressurizationStationPro/bin/Debug/`，Release 输出位于 `PressurizationStationPro/bin/Release/`。以下配置和数据库都应放在本次运行的输出目录内，与 `PressurizationStationPro.exe` 对应。

### 2. 创建本地配置

在输出目录创建 `Sysinfo.ini`，可用 Windows 记事本保存为 **UTF-16 LE**。下面的配置使用本机回环地址，并停用摄像头、熄屏和自动注销，适合首次检查界面。启动时缺少文件会显示 **系统配置加载失败**。

```ini
[通信参数]
IP地址=127.0.0.1
CPU类型=S7200Smart
机架号=0
插槽号=0

[系统参数]
开机启动=0
熄屏时间=0
注销时间=0
摄像头序号=-1
```

接入测试 PLC 时，将通信参数改为测试设备的实际设置，并核对 `PlcDataService.cs` 中的数据块、状态位和测点映射。应用在主窗体加载时读取此文件，修改后重启可重新初始化 PLC 连接和摄像头。摄像头使用本机枚举顺序，从 `0` 开始编号。

### 3. 初始化 SQLite 数据库

在输出目录新建 `DataBase` 文件夹。用 SQLite 工具创建 `DataBase/PressurationStationDB`，文件名无扩展名。在新建的数据库中执行以下 SQL。

```sql
CREATE TABLE IF NOT EXISTS SysAdmin (
    LoginId INTEGER PRIMARY KEY AUTOINCREMENT,
    LoginName VARCHAR(20) NOT NULL,
    LoginPwd VARCHAR(100) NOT NULL,
    RoleName VARCHAR(20) NOT NULL
);

CREATE TABLE IF NOT EXISTS HistoryData (
    InsertTime DATETIME PRIMARY KEY,
    PressureIn VARCHAR(20) NOT NULL,
    PressureOut VARCHAR(20) NOT NULL,
    TempIn1 VARCHAR(20) NOT NULL,
    TempIn2 VARCHAR(20) NOT NULL,
    TempOut VARCHAR(20) NOT NULL,
    PressureTank1 VARCHAR(20) NOT NULL,
    PressureTank2 VARCHAR(20) NOT NULL,
    LevelTank1 VARCHAR(20) NOT NULL,
    LevelTank2 VARCHAR(20) NOT NULL,
    PressureTankOut VARCHAR(20) NOT NULL
);
```

向 `SysAdmin` 添加首个本地账号。下例中的用户名和密码是占位符，执行前替换为自选用户名和专用测试密码。`RoleName` 使用程序定义的中文角色名。当前登录直接比对数据库中的密码字段。

```sql
INSERT INTO SysAdmin (LoginName, LoginPwd, RoleName)
VALUES ('本地测试用户名', '替换成专用测试密码', '管理员');
```

### 4. 登录并核对数据

1. 运行 `PressurizationStationPro.exe`，确认主界面正常显示。
2. 点击 **用户登录**，用上一步创建的账号登录。
3. 连接测试 PLC 后，先核对 **PLC 连接状态**、仪表数值和设备反馈，再操作对应的测试设备。
4. 产生采样后，在 **历史记录** 中选择包含采集时间的范围查询。再打开 **数据报表**，核对汇总和导出结果。

## 常见问题

| 现象 | 排查方式 |
| --- | --- |
| 提示 **系统配置加载失败** | 检查 `Sysinfo.ini` 是否与当前运行的 EXE 在同一目录，CPU 类型是否与枚举值一致，机架号、插槽号和计时设置是否为整数。 |
| PLC 连接成功但数值异常 | 核对 PLC 数据块与上位机中的状态位、测点偏移及数据类型。界面只有在读取和解析成功后才会更新测点。 |
| 摄像头或计时设置重启后恢复 | 当前参数窗口会将系统设置写入 `[通信参数]`，启动时从 `[系统参数]` 读取这些值。需要持久生效时，在 `[系统参数]` 下直接更新对应键值，再重启程序。 |
| 登录窗口为空、数据库打开失败 | 核对 `DataBase/PressurationStationDB` 的文件名和位置，确认 `SysAdmin` 已建立且至少有一个账号，并检查输出目录中的 `x86/SQLite.Interop.dll` 与 `x64/SQLite.Interop.dll`。 |
| 历史记录查不到，或报表显示 `---` | 确认查询时间覆盖实际采集时间，PLC 已成功提供数据，并检查本次运行使用的 `HistoryData` 表是否有记录。 |
| 报表极值与按数值手算的结果不同 | 历史测量值使用文本列存储，当前报表直接对这些列执行 SQLite 的 `MAX` 和 `MIN`，极值可能按文本顺序比较。 |
