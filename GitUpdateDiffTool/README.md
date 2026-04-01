# GitUpdateDiffTool

`GitUpdateDiffTool` 是一個 `Windows Forms` 小工具，可依兩個 Git commit 之間的差異檔案，建立一個差異更新用的 `ZIP`。

## 功能

- 選擇 Git Repository 資料夾
- 輸入舊版 commit 與新版 commit
- 依 `diff-filter=ACMRT` 取得差異檔案
- 使用 `git archive` 匯出差異檔案為 `ZIP`
- 將畫面上的執行紀錄一併寫入 ZIP 內的 `.txt` 檔

---

## 建置成單一執行檔

本專案已提供發佈設定檔：

- `GitUpdateDiffTool/Properties/PublishProfiles/Win-x64-SingleFile.pubxml`

此設定會輸出：

- `win-x64`
- `Self-contained`
- `Single-file`

代表可發佈成一個單一的 `exe`，並可在另一台 `64-bit Windows` 電腦上直接執行，通常不需另外安裝 `.NET 8 Runtime`。

### 方法 1：使用 Visual Studio 發佈

1. 在 Visual Studio 開啟專案。
2. 於 `方案總管` 中對 `GitUpdateDiffTool` 專案按右鍵。
3. 選擇 `發佈`。
4. 選擇已存在的發佈設定檔 `Win-x64-SingleFile`。
5. 按下 `發佈`。

發佈完成後，單一執行檔位置如下：

`GitUpdateDiffTool\bin\Release\net8.0-windows\publish\win-x64-singlefile\GitUpdateDiffTool.exe`

### 方法 2：使用命令列發佈

在專案根目錄執行：

`dotnet publish .\GitUpdateDiffTool\GitUpdateDiffTool.csproj /p:PublishProfile=Win-x64-SingleFile`

如果目前所在目錄就是專案資料夾，也可以執行：

`dotnet publish .\GitUpdateDiffTool.csproj /p:PublishProfile=Win-x64-SingleFile`

發佈成功後，輸出檔案位置為：

`bin\Release\net8.0-windows\publish\win-x64-singlefile\GitUpdateDiffTool.exe`

---

## 單檔發佈設定內容

目前使用的關鍵設定如下：

- `RuntimeIdentifier=win-x64`
- `SelfContained=true`
- `PublishSingleFile=true`
- `IncludeNativeLibrariesForSelfExtract=true`
- `EnableCompressionInSingleFile=true`
- `DebugSymbols=false`

這些設定可讓輸出結果盡量保持為單一 `exe`。

---

## 執行需求

- 作業系統：`Windows 64-bit`
- 目標電腦需可執行 `win-x64` 應用程式
- 若工具需要操作 Git Repository，目標電腦仍需安裝 `Git`，並可在命令列使用 `git`

可在命令列測試：

`git --version`

若出現版本資訊，表示 Git 可正常使用。

---

## 備註

- 本工具雖然已可打包成單一 `exe`，但執行時仍會呼叫系統上的 `git` 指令。
- 若目標電腦沒有安裝 Git，工具將無法取得差異檔案或建立 ZIP。
- 若之後需要支援 `x86`、`arm64` 或安裝包格式，可另外新增對應的發佈設定。
