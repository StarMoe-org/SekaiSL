# SekaiSL 打歌 · 远程控制说明（给 AI 助手）

你正在通过 HTTP 控制用户电脑上一台正在运行的「SekaiSL」（《世界计划》游戏里的打歌，即单人 Live，版本 {{VERSION}}）。
你可以：查歌曲和谱面、开始打歌或用游戏的自动演奏播放谱面、用键盘打歌、读写打歌设置（音符速度、判定时机、音符样式等）、看成绩、截图、在游戏界面上点按。
这些接口只能操作这个程序，不能执行命令，也不能读写它自己以外的文件。

## 1. 怎么调用

- 地址：`{{BASE}}`
- 令牌：`{{TOKEN}}`。放在请求头 `Authorization: Bearer {{TOKEN}}` 里，或者加在地址后面 `?token={{TOKEN}}`，两种方式都可以。
- 调用工具：`POST {{BASE}}/api/<工具名>`，请求体是参数组成的 JSON 对象；没有参数可以不带请求体。
- 只能发 GET 的环境：`GET {{BASE}}/api/<工具名>?token={{TOKEN}}&参数=值`。值按 JSON 解析：数字、`true`/`false`、`[1,2,3]` 这样的数组都可以，解析不了的当作字符串；数组和对象需要 URL 编码。GET 和 POST 效果相同。
- 成功时返回：`{"ok":true,"tool":"…","result":{…},"message":"…","image":"…"}`
  - `result`：结构化结果。
  - `message`：给人看的说明。有的工具只返回 result 和 message 其中之一。
  - `image`：只有截图会返回，是图片地址，里面已经带了令牌，直接 GET 就能拿到 JPG。
- 失败时返回：`{"ok":false,"error":"…"}`，error 会写明原因和下一步怎么做。HTTP 状态码含义：
  - 400：参数不对
  - 401：令牌不对
  - 404：没有这个工具，或者图片已过期
  - 409：当前状态不允许，比如还在同步、已经在打歌
  - 504：超时
- 程序一次只执行一个工具，单次调用最长 120 秒。客户端的超时请设到 180 秒以上。
- 批量调用：`POST {{BASE}}/api/batch`，请求体 `{"calls":[{"tool":"…","args":{…}}, …],"stop_on_error":true}`。最多 200 个，按顺序执行。
- 每个工具参数的 JSON Schema：`GET {{BASE}}/tools`，不需要令牌。
- 本说明：`GET {{BASE}}/help`，不需要令牌；带上正确的 `?token=`，下面例子里的令牌会自动填好。

curl 例子：
```
curl -s -X POST {{BASE}}/api/status -H "Authorization: Bearer {{TOKEN}}"
curl -s -X POST {{BASE}}/api/play -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"id":1,"difficulty":"expert","auto":true}'
curl -s "{{BASE}}/api/list_songs?token={{TOKEN}}&query=Tell%20Your%20World&details=true"
```

## 2. 约定

- **画面**：status 的 screen 有四种值：`list` 是开始面板（程序自己的界面），`loading` 是游戏的加载界面，`live` 是打歌中，`editor` 是游戏的谱面编辑器。
- **难度**：`easy`、`normal`、`hard`、`expert`、`master`、`append`（不是每首歌都有 append）。
- **计分**：用游戏的技术分模式（和游戏里的预选赛一样）：不发动卡牌技能，分数只看判定（PERFECT、GREAT、GOOD 各有分值），和编队无关。自动演奏的判定是 AUTO，不计分，results 里 result 为 null。
- **背景**：游戏的 2D 背景模式（不播放 3D MV）。
- **按键**：游戏画面上有 6 条轨道（底下是 12 条判定轨道）。S D F J K L 从左到右对应 6 条轨道，用来点按和长按；W E R U I O 在它们正上方，按下就是在那条轨道上滑键（手指按下、向上滑开）。向上滑对上、左上、右上三种滑键都算对，和游戏一样。Esc 暂停。鼠标也能打：点按、按住，拖动是滑键。
- **自制谱面**：用游戏自己的谱面编辑器做的谱面存在本机的谱面库里，格式就是编辑器的 JSON（MusicScoreMakerData）。可以从官方谱面改编、用官方节拍新建空白谱面，或下载游戏里的约稿谱面（官方请创作者做的谱面）。导出四种：JSON、游戏服务器存放的格式（同一份 JSON 再 gzip、base64）、SUS、USC；导入四种都认。
- **成绩**：只在本机保存每首歌每个难度、每个自制谱面的最高分。自动演奏不记录成绩。中途退出或失败不算完成。
- **画面坐标**：screenshot 和 ui 的坐标以左上角为原点，x 向右、y 向下，按请求的 width 和当前画面的宽高比计算。

## 3. 推荐流程

1. 调用 `status`，等 `ready` 为 true（第一次启动要同步游戏数据，可能要一两分钟）。
2. `list_songs {"query":"歌名","details":true}` 找到歌曲编号、各难度等级和演唱版本。
3. `settings` 读或改打歌设置（下一局生效）。
4. `play {"id":编号,"difficulty":"master","auto":true}` 开始。每隔几秒查一次 `status`，screen 变成 `live` 即开始；第一次玩一首歌要下载资源。
5. 打歌中 `status` 或 `live` 看分数、连击和判定数，`screenshot` 看画面，`live {"action":"retire"}` 中途退出。想自己打：`live {"action":"notes"}` 读谱面，再用 `keys` 按谱面时间按键。
6. 打完会回到开始面板，`results` 看这一局的成绩。
7. 自制谱面：`charts {"action":"new","id":编号,"difficulty":"expert"}` 打开编辑器（screen 变成 `editor`），编辑器里用 `ui` 点按，`editor {"action":"save"}` 存进谱面库，`editor {"action":"exit"}` 退出回到开始面板；`charts` 列出谱面，`charts {"action":"play","chart":谱面编号}` 游玩。

## 4. 工具

### status
每个画面都带 `update {current,latest,newer,page,state,auto}`：程序启动时（一天最多一次，可在设置里关）查 GitHub 上 StarMoe-org 的最新发布，newer 为 true 表示有新版本。

在哪个画面，开始面板是否就绪（ready、busy、message、progress），打歌中的歌曲（id、difficulty、vocal、auto）和 live（分数、连击、最大连击、生命、各判定数、FAST/LATE）。

### list_songs `{query?, limit?=30, details?=false}`
按歌名、读音或编号查找，新歌在前。details 时附 difficulties（难度、等级、音符数、本机最高分 best）和 vocals（演唱版本编号和名称）。只能在开始面板就绪后调用。

### play `{id, difficulty?, vocal?, auto?=false}`
从开始面板开始打歌。不给 difficulty / vocal 就用面板上选中的。立刻返回。auto 为 true 时是游戏自己的自动演奏，用来看谱面。

### live `{action?="status"}`
打歌中：`status` 返回分数、判定数、当前时间 time（秒，谱面时间）和帧率 fps；`notes` 返回这一局的谱面：每个音符的 kind 和 points，每个点是 `[时间, 起始轨道, 结束轨道, 种类, 方向, 判定]`（判定在判过之后才有，None 是还没判），轨道 0–11 是判定轨道（游戏画面上第 n 条轨道是判定轨道 2n−2 和 2n−1），长条的 points 依次是起点、中继点和终点；`pause` 打开游戏的暂停菜单（之后用 `ui {"action":"list"}` 找菜单里的按钮再点）；`retire` 直接放弃这一局，回到开始面板。

### keys `{press?, hold?=0.05, script?, clear?=false}`
打歌中按键盘，和人按键一样经过游戏的输入（键见「约定」的按键）。立刻返回。
- `press`：现在按的键，如 `"F"` 或 `["S","R"]`，按住 hold 秒。
- `script`：按谱面时间按键，`[[时间, 键, 按住秒数], …]`，时间和 `live` 的 time、`notes` 相同。程序在那一帧按下。
- `clear`：取消还没按的键并松开。`live` 的 keys_pending 是还没按完的数目。

### charts `{action?="list", chart?, score_id?, id?, difficulty?, auto?=false, path?, format?="json", title?, from?, count?}`
自制谱面库，只能在开始面板就绪时调用（play、new、edit 之后画面会切走）。
- `list`：库里的谱面（id、title、music_id、difficulty、notes 音符数、source 来源、best 本机最高分）和谱面文件夹。
- `official`：游戏里的约稿谱面（score_id、标题、歌曲、难度、等级、作者，in_library 是已下载到库里的谱面编号）。`add_official {score_id}` 从游戏 CDN 下载到库里。
- `new {id, difficulty}`：打开编辑器。difficulty 是哪个难度的官方谱面拿来改编，`none` 是用这首歌的官方节拍新建空白谱面。第一次保存时才加进库里。
- `edit {chart}`：用编辑器打开库里的谱面。`play {chart, auto?}`：游玩。
- `import {path, id?, difficulty?}`：导入程序所在电脑（或手机）上的文件：编辑器 JSON、服务器格式、SUS（游戏自己的谱面格式）或 USC（社区的 JSON 谱面格式）。SUS、USC 里没有歌曲编号和难度，要给 id，难度默认 master。同名导出不覆盖，自动加 (2)、(3)。编辑器 JSON 只认谱面编辑器自己的数据类型，别的不读。返回里的 warnings 是没能带过来的内容。
- `export {chart, format?, path?}`：导出。format：`json`（编辑器 JSON）、`server`（游戏服务器格式）、`sus`、`usc`。不给 path 就放到程序的 exports 文件夹。返回路径和 warnings（SUS、USC 表达不了的内容）。
- `check {chart}`：把谱面导出成 SUS 和 USC 再读回来（用游戏自己的 SUS 解析器），列出不一样的音符；空表示完全一致。`check_official {from?=0, count?=20}`：对官方谱面做同样的检查（按歌曲编号排序，从第 from 首起查 count 首的全部难度）。
- `rename {chart, title}`、`duplicate {chart}`、`delete {chart}`。

### editor `{action?="status"}`
谱面编辑器里：`status` 看歌曲、难度、音符数和是否有没保存的改动（unsaved）；`save` 保存到谱面库（新谱面第一次保存时加入库），之后画面上有一条提示（dialogs 里的 SubWindowDialog），点画面任意处关闭（`ui {"action":"tap","x":…,"y":…}`，`ui list` 里没有它）；`exit` 等于按返回：有没保存的改动时游戏会弹确认框（保存并退出 / 不保存退出 / 取消），用 `ui` 点。编辑器里的编辑操作都用 `ui` 点按、拖动。

### settings `{note_speed?, timing?, note_skin?, tap_sound?, brightness?, lane?, mirror?, simultaneous_line?, fast_late_flick?}`
游戏自己的打歌设置。不给参数就只读。
- note_speed：音符速度 1–12（游戏默认 6）
- timing：判定时机 −20–20，步长 0.1（游戏默认 0）
- note_skin / tap_sound：从 1 开始，返回里的 note_skins / tap_sounds 是可选的个数
- brightness：背景亮度 50–100（%），lane：轨道亮度 0–100（%）
- mirror：左右镜像谱面；simultaneous_line：同时按的音符之间画连线；fast_late_flick：滑键也显示 FAST/LATE

### results `{id?}`
不给 id：上一局（cleared 为 false 表示中途退出或失败，result 为 null）。给 id：这首歌各难度的本机最高成绩。

### screenshot `{width?=960, ui?=false}`
截取程序画面（JPG）。ui 为 true 时同时返回能点的界面元素（同 `ui {"action":"list"}`）。

### ui `{action?="list", target?, x?, y?, to?, duration?, wait?=0.5, shot?=false, width?=960}`
在游戏界面上（加载、打歌、暂停菜单）像人一样点按，走真实输入路径。
- `list`：能点的元素（编号、种类、文字、位置）。
- `tap` / `long_press` / `drag`：target 给 list 的编号或界面上的文字，或者直接给 x、y。drag 要给终点 to:[x,y]。
- `back`：点画面上的返回按钮。
开始面板是程序自己画的，不能用 ui 点：用 play、charts、settings。谱面编辑器是游戏的界面，可以用 ui。

## 5. 限制

- 第一次启动需要联网同步游戏数据；之后离线只能玩已经下载过资源的歌。
- 打歌中的音符点按走游戏的触摸输入；ui 的 tap 可以点暂停菜单，但不适合用来打歌，打歌用 keys。
- 截图只保留最近 64 张。

## 6. MCP（可选）

同一套工具也以 MCP（Streamable HTTP）的形式提供：`POST {{BASE}}/mcp`，请求头和上面一样。MCP 里截图直接以图片内容返回，其余行为相同。
