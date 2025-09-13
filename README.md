# Readme

一個簡單的 Windows 應用程式，用來限制電腦使用時間，時間到自動鎖定電腦。適合家長管理小朋友電腦的使用時間。

![image-20250914010847426](./pic/README/image-20250914010847426.png)



🕒 **設定登出時間**：使用 `DateTimePicker` 選擇時間（時、分、秒）。

🔒 **時間到自動鎖定**：到達設定時間自動執行 **Win + L** 鎖定。

🖥 **系統匣常駐**：最小化或關閉視窗會隱藏到系統匣。

🔑 **密碼保護**：取消計時前必須輸入目前登入帳號密碼，避免被小朋友隨便關掉。





## 編譯與發佈

### 普通編譯

使用 visual studio 編譯

### 打包成發佈用的單一執行檔

打包成單檔 EXE（Framework-dependent）

```shell
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true --self-contained false -p:PublishSingleFile=true 
```

- `-c Release` → 用 Release 模式
- `-r win-x64` → 目標平台是 Windows x64
- `-p:PublishSingleFile=true` → 打包成單一檔案
- `--self-contained false` → 不打包 .NET Runtime，檔案會小很多
- `-p:PublishSingleFile=true` → 單檔 EXE



編譯完成的執行會出現在專案目錄的 `.\bin\Release\net8.0-windows\win-x64\publish\` 中