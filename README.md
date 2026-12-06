# PressurizationStationPro 加压站监控系统

PressurizationStationPro 是一个基于 C#、Windows Forms 和 .NET Framework 4.8 的加压站上位机学习项目。程序通过西门子 S7 通信读取 PLC 数据，在工艺流程界面上显示设备状态和过程参数，并将采集数据写入 SQLite，供历史查询和报表使用。

## 主要功能

- **实时监控**：显示进出口压力、温度、罐体压力与液位，以及泵、阀门、PLC 连接和系统报警状态。
- **设备操作**：在主界面操作进水泵和循环泵，通过阀门窗口发送开关命令。
- **历史与报表**：按时间查询历史数据，按选定测点生成报表，支持导出 XLSX、CSV 和打印。
- **用户与配置**：支持用户登录、注销和账号维护。参数设置、历史查询和报表要求工程师或管理员权限，账号维护要求管理员权限。系统参数包含摄像头、锁屏与自动注销设置。
- **摄像头预览**：通过 AForge DirectShow 在主界面预览本机选定的视频采集设备。

## 项目结构

| 项目或目录 | 用途 |
| --- | --- |
| `PressurizationStationPro.sln` | Visual Studio 解决方案 |
| `PressurizationStationPro/` | WinForms 主程序，包含界面层、数据层、通信层、实体库和工具库 |
| `PressurizationStationPro/Resources/` | 主界面使用的图片资源 |
| `PressurizationStationPro/lib/` | AForge、MiniExcel、System.Data.SQLite 及 SQLite 本机依赖 |
| `xbd.ControlLib/` | 泵、阀门、仪表、液位等自定义 WinForms 控件 |
| `xbd.s7netplus/` | S7 通信及 PLC 数据类型读写 |
| `xbd.DataConvertLib/` | 字节、位和数值类型转换 |

## 构建与运行

1. 在 Windows 上安装 Visual Studio 2022，选择 **.NET 桌面开发** 工作负载，并安装 **.NET Framework 4.8 开发工具包**。
2. 打开 `PressurizationStationPro.sln`，将 `PressurizationStationPro` 设为启动项目，生成解决方案。选择 Debug 时，输出目录为 `PressurizationStationPro/bin/Debug/`。
3. 在程序输出目录下新建 `DataBase` 文件夹，用 SQLite 工具创建名为 `PressurationStationDB` 的数据库文件，并执行下面的建表 SQL。首次登录使用自己在本地创建的测试账号。
4. 启动程序。没有 `Sysinfo.ini` 时，PLC 地址默认使用 `127.0.0.1`，可先浏览主界面。首次连接测试 PLC 前，在 **参数设置** 中确认实际的 PLC 地址、CPU 类型、机架号、插槽号和程序中使用的测点映射。

也可在 Visual Studio 开发者命令提示符中构建。

```powershell
msbuild PressurizationStationPro.sln /t:Build /p:Configuration=Debug
```

### 初始化本地数据库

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

用 SQLite 工具在本地向 `SysAdmin` 添加第一条记录。填写自选的 `LoginName` 和专用测试密码 `LoginPwd`，并将 `RoleName` 设为 `管理员`，即可从程序的 **用户登录** 入口登录。现有登录实现直接比对数据库中的密码字段，请只使用专用测试密码。

## 学习参考

项目参考《C# 上位机之加压站项目实战》视频课程，结合练习完成上位机界面、PLC 通信、数据存储与查询。
