---
name: git-commit
description: 先 pull 遠端分支並解決衝突，再根據目前的修改內容撰寫 git commit 訊息並提交，列出每個修改位置（檔案:行號），最後詢問使用者是否 push 上傳。適用 Heal-Route 與 Heal-Route-counseling-backend 兩個 repo。使用者說「commit」「提交」「寫 commit」「幫我上傳修改」時使用。
---

# 撰寫 commit 並詢問是否上傳

本資料夾下有兩個獨立的 git repo，各自 commit、各自 push：
- `Heal-Route/`（前端，remote: tk-technology-software/Heal-Route）
- `Heal-Route-counseling-backend/`（後端，remote: tk-technology-software/Heal-Route-counseling-backend）

根目錄 `心療航線/` 本身的 repo 不要 commit。

## 1. 找出有修改的 repo

對兩個 repo 各跑 `git -C <repo> status --short`，只處理有變更的 repo。都沒有變更就告知使用者並結束。

## 2. 先 pull 遠端分支

commit 之前一定要先同步遠端，避免之後 push 被拒。

1. 先記下使用者已暫存的檔案：`git -C <repo> diff --cached --name-only`（pull 的 autostash 可能把暫存狀態還原成未暫存，第 3 步要重新暫存回去）。
2. `git -C <repo> fetch origin`，再用 `git -C <repo> rev-list --count HEAD..@{u}` 看落後幾個 commit。
   - 分支沒有 upstream：跳過 pull，告知使用者。
   - 落後 0：不用 pull，直接到第 3 步。
3. 有落後就執行 `git -C <repo> pull --rebase --autostash`（本機修改會先暫存起來，拉完再套回）。
4. 告訴使用者拉下來了哪些 commit（`git -C <repo> log --oneline ORIG_HEAD..HEAD` 或 fetch 前後的範圍）。

### 有衝突時先修改

衝突可能出現在兩種情況，先用 `git -C <repo> status` 判斷：

- **套回本機修改（autostash）時衝突**：git 會顯示 `Applying autostash resulted in conflicts`，你的修改仍保留在 stash 裡。
- **rebase 本機尚未 push 的 commit 時衝突**：`status` 顯示 `rebase in progress`。

處理方式：
1. 用 `git -C <repo> diff --name-only --diff-filter=U` 列出衝突檔案，逐一讀出 `<<<<<<<` / `=======` / `>>>>>>>` 區塊。
2. 理解兩邊的意圖後合併：同時保留遠端的新改動和本機的修改，不要直接整段選一邊。
   兩邊邏輯真的互相矛盾、無法判斷要留哪個時，停下來把兩個版本給使用者看，請使用者決定。
3. 移除所有衝突標記，確認 `git -C <repo> diff --check` 沒有殘留標記。
4. 收尾：
   - autostash 衝突：`git -C <repo> restore --staged <檔案>` 把檔案放回未暫存狀態（之後由第 3 步暫存），確認修改都在了再 `git -C <repo> stash drop`。
   - rebase 衝突：`git -C <repo> add <檔案>` 後 `git -C <repo> rebase --continue`；之後若 autostash 再衝突，照上面處理。
5. 向使用者回報每個衝突的位置（可點擊連結 `[檔案:行號](路徑#L行號)`）以及怎麼合併的。
6. 前端有改到 `.ts/.tsx` 時，解完衝突後一定要跑第 4 步的型別檢查。

**不要**用 `git reset --hard`、`git checkout -- .`、`git stash clear`，也不要 `--abort` 後丟棄修改。真的處理不了時，回報目前狀態給使用者，不要繼續 commit。

## 3. 暫存檔案

- 使用者有指定檔案就只加那些；否則加入所有修改與新檔案。
- 逐一列出檔案，**不要**用 `git add -A` / `git add .`。
- 一律排除：`.DS_Store`、`.env*`、金鑰/憑證、`node_modules`、`.next`、`dist`。發現疑似機密檔就先停下來問。
- 若使用者原本就有暫存的內容（第 2 步記下的清單），只重新暫存那些檔案，其他檔案在使用者要求時才加。

## 4. 檢查（僅前端）

若 `Heal-Route` 有 `.ts/.tsx` 變更，執行 `ts-check` skill 的型別檢查。有錯誤時列出並詢問要先修正還是照樣提交，不要自行修改。

## 5. 標記修改位置

執行 `bash .claude/skills/git-commit/scripts/changed-locations.sh <repo>`，取得每個變更區塊的 `路徑:行號範圍`。
再讀 `git -C <repo> diff --cached` 理解每個區塊實際改了什麼。

## 6. 撰寫 commit 訊息

延續該 repo 現有風格（先看 `git -C <repo> log -10 --format=%s`）：繁體中文、標題簡短。

```
<標題：一句話說明這次改了什麼與目的，50 字內>

修改內容：
- <說明 1>
- <說明 2>

修改位置：
- src/app/xxx/page.tsx:42-58 — <這段改了什麼>
- src/components/Yyy.tsx:10 — <這段改了什麼>

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
```

- 標題寫「為什麼/做什麼」，不要只寫「修改」「更新」。
- 若變更明顯屬於不相關的多件事，建議使用者拆成多個 commit。
- 用 HEREDOC 傳入訊息執行 `git -C <repo> commit -F - <<'EOF' ... EOF`。
- 不要使用 `--amend`、`--no-verify`。pre-commit hook 失敗就修正問題後建立新的 commit。

## 7. 回報並詢問是否上傳

commit 完成後向使用者顯示：
- repo 名稱、分支、commit hash 與完整訊息
- 修改位置清單，用可點擊的 markdown 連結，例如 `[page.tsx:42-58](Heal-Route/src/app/xxx/page.tsx#L42-L58)`

接著用 AskUserQuestion 詢問是否 push（每個有 commit 的 repo 各問一次，或合併成一題多選）：
- 「上傳 (git push)」
- 「先不要上傳」

只有使用者選擇上傳才執行 `git -C <repo> push`（分支沒有 upstream 時用 `git push -u origin <branch>`）。
**絕對不要** force push。push 被拒（例如遠端有新 commit）時，回報原因並詢問使用者是否回到第 2 步重新 pull。
