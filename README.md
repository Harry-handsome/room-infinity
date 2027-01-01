# 無限夢境 ROOM ∞

第一人稱解謎逃脫遊戲，用 Unity 6 和 C# 製作。電腦版和網頁版是橫式畫面，Android 手機版是直式畫面。

## 玩遊戲

用電腦的 Chrome 或 Edge 打開[網頁版](https://harry-handsome.github.io/room-infinity/play/)就能玩，不用安裝。

其他版本到 [Releases](https://github.com/Harry-handsome/room-infinity/releases/latest) 下載：

| 檔案 | 用途 |
|---|---|
| `RoomInfinity.apk` | Android 手機安裝檔（直式），需要 Android 8.0 以上 |
| `RoomInfinity-Windows.zip` | Windows 版（橫式），解壓縮後開 `Room.exe` |
| `RoomInfinity-Slides.pdf` | 簡報 |
| `RoomInfinity-Script.docx` | 講稿 |

## 這裡放了什麼

| 位置 | 內容 |
|---|---|
| `Unity/Assets/RoomInfinity/Scripts/Core` | 遊戲規則：出題、答案檢查、夢魘逼近、雲路 |
| `Unity/Assets/RoomInfinity/Scripts/Gameplay` | 3D 場景、鏡頭、燈光、音效 |
| `Unity/Assets/RoomInfinity/Scripts/UI` | 每個頁面、按鈕、動畫、手機搖桿 |
| `Unity/Assets/RoomInfinity/Resources` | 介面圖片、字型、音效、特效 |
| `Unity/Assets/RoomInfinity/Editor` | 建置 Windows、Android、網頁版的程式 |
| `Unity/Tools` | 製作模型、音效和檢查題目用的小工具 |
| `index.html`、`play` | 下載網頁和網頁版遊戲 |

## 用 Unity 開啟

1. 安裝 Unity 6000.7.1f1。要做手機版的話，加裝 Android Build Support。
2. 按這一頁的 **Code > Download ZIP**，解壓縮。
3. 在 Unity Hub 選 **Add project from disk**，選裡面的 `Unity` 資料夾。第一次開啟要等幾分鐘。
4. 開啟 `Assets/RoomInfinity/Scenes` 裡的 `Main`，按 Play。

建置手機版：先把平台切換成 Android，再選上方選單 **Room Infinity > Build Android APK**。

## 字型授權

`Dream.ttf` 和 `DreamTitle.ttf` 由 Noto Sans TC 和 Noto Serif TC 製作，採 SIL Open Font License 1.1，授權全文在字型旁邊。
