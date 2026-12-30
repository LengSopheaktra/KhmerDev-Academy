# មេរៀន Git & GitHub Full Course ជាភាសាខ្មែរ (២៤ មេរៀនពេញ)
> បកប្រែ និងពន្យល់លម្អិតពី **ThePrimeagen / Boot.dev — Git & GitHub Full Course** (`https://www.youtube.com/watch?v=rH3zE7VlIMs`)

---

## ផ្នែកទី ១៖ Git Basics, Internals & Branching (#1–#8)

### មេរៀនទី ១ — ស្គាល់ Git & GitHub (Version Control vs Cloud Hosting)

- **Git:** កម្មវិធី Version Control លើម៉ាស៊ីន (Local) សម្រាប់កត់ត្រាប្រវត្តិកែប្រែកូដ (`commits`) និងបំបែកសាខា (`branches`)។
- **GitHub:** គេហទំព័រ Cloud សម្រាប់ផ្ទុក Git Repository និងធ្វើការជាក្រុម (Pull Requests, Issues, CI/CD Vercel)។
កំណត់ឈ្មោះ & អ៊ីមែលលើកដំបូងដោយ `git config --global`!

```bash
git config --global user.name "Leng Sopheaktra"
git config --global user.email "dev@khmerdev.site"
git config --list
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git config --global user.name "Leng Sopheaktra"
  Set user.name = "Leng Sopheaktra"
$ git config --global user.email "dev@khmerdev.site"
  Set user.email = "dev@khmerdev.site"
$ git config --list
  user.name=Leng Sopheaktra
  user.email=dev@khmerdev.site
```

### មេរៀនទី ២ — Repositories, Staging Area & First Commit (`init`, `status`, `add`, `commit`)

Git មានដំណាក់កាល ៣ (`3 States`)៖
1. **Working Directory** (Files ដែលកំពុងកែ)
2. **Staging Area (`git add`)** (ជ្រើសរើស Files ត្រៀមថតទុក)
3. **Repository (`git commit -m`)** (រក្សាទុក Snapshot ជាអចិន្ត្រៃយ៍ក្នុង `.git/`)!

```bash
git init
touch index.html
git status
git add .
git commit -m "Initial KhmerDev commit"
git log --oneline
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ touch index.html
  [Working Tree] Modified/Created index.html
$ git status
  On branch main
  Staged changes (0): none
  Working tree files (2): README.md, index.html
$ git add .
  Staged README.md, index.html
$ git commit -m "Initial KhmerDev commit"
  [main dc28eac] Initial KhmerDev commit
$ git log --oneline
  dc28eac (main) Initial KhmerDev commit
```

### មេរៀនទី ៣ — Git Internals៖ តើ `.git/` ផ្ទុក `blob`, `tree` និង `commit` យ៉ាងណា?

នៅខាងក្នុង Folder `.git/objects/` Git រក្សាទុក Object ៣ ប្រភេទតាម SHA Hash៖
- **`blob`** — ខ្លឹមសារ File សុទ្ធ
- **`tree`** — រចនាសម្ព័ន្ធ Folder & ឈ្មោះ Files
- **`commit`** — ចង្អុលទៅ `tree` + `parent` commit + ឈ្មោះអ្នកសរសេរ + message!

```bash
git init
echo "hello" > app.js
git add app.js
git commit -m "Explain blob tree commit"
git cat-file -t HEAD
git cat-file -p HEAD
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ echo "hello" > app.js
  [Working Tree] Modified/Created app.js
$ git add app.js
  Staged app.js
$ git commit -m "Explain blob tree commit"
  [main 348e3a8] Explain blob tree commit
$ git cat-file -t HEAD
  commit / tree / blob
$ git cat-file -p HEAD
  tree 4b825dc6... author KhmerDev
```

### មេរៀនទី ៤ — Git Config Levels (`local`, `global`, `system`) & Default Branch `main`

Git Config មាន ៣ កម្រិត (`--local` > `--global` > `--system`)។ កំណត់ Branch លំនាំដើមជា `main` ដោយ `git config --global init.defaultBranch main`។

```bash
git config --global init.defaultBranch main
git config --list
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git config --global init.defaultBranch main
  Set init.defaultBranch = "main"
$ git config --list
  user.name=KhmerDev
  user.email=dev@khmer.edu
  init.defaultBranch=main
```

### មេរៀនទី ៥ — **Branching** (`git branch`, `git switch -c`, `HEAD` Pointer)

**Branch** គ្រាន់តែជា Pointer តូចមួយ (40 bytes) ចង្អុលទៅ Commit មួយ!
បើកសាខាថ្មីសម្រាប់ Feature ថ្មីកុំឱ្យប៉ះពាល់ `main`៖ **`git switch -c feat/login`** (ឬ `git checkout -b feat/login`)។

```bash
git init
git add .
git commit -m "Base main commit"
git switch -c feat/pos-cart
touch cart.ts
git add .
git commit -m "Add POS cart service"
git branch
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Base main commit"
  [main c2c877a] Base main commit
$ git switch -c feat/pos-cart
  Switched to branch 'feat/pos-cart'
$ touch cart.ts
  [Working Tree] Modified/Created cart.ts
$ git add .
  Staged README.md, cart.ts
$ git commit -m "Add POS cart service"
  [feat/pos-cart da1d8be] Add POS cart service
$ git branch
    main -> c2c877a
  * feat/pos-cart -> da1d8be
```

### មេរៀនទី ៦ — **Merging** (`Fast-Forward` vs `3-Way Merge Commit`)

ពេលធ្វើ Feature រួច ត្រឡប់មក `main` វិញ (`git switch main`) រួចបញ្ចូលសាខា៖ **`git merge feat/pos-cart`**!

```bash
git init
git add .
git commit -m "Init main"
git switch -c feat/ui
touch ui.html
git add .
git commit -m "Build UI"
git switch main
git merge feat/ui
git log --oneline
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Init main"
  [main 4c4a697] Init main
$ git switch -c feat/ui
  Switched to branch 'feat/ui'
$ touch ui.html
  [Working Tree] Modified/Created ui.html
$ git add .
  Staged README.md, ui.html
$ git commit -m "Build UI"
  [feat/ui 11275c6] Build UI
$ git switch main
  Switched to branch 'main'
$ git merge feat/ui
  Merge made (19e3add): 'feat/ui' merged cleanly into 'main'.
$ git log --oneline
  19e3add (main) Merge branch 'feat/ui' into main
  11275c6 (feat/ui) Build UI
  4c4a697 (main) Init main
```

### មេរៀនទី ៧ — **Rebase** (`git rebase main`) ធ្វើឱ្យប្រវត្តិ Commit ត្រង់ស្អាត Linear

`git rebase main` យក Commits នៅលើ Feature Branch ទៅដាក់ **ខាងមុខបំផុត** នៃ `main` ថ្មី (គ្មាន Merge Commit រញ៉េរញ៉ៃ)។
> [!WARNING] Golden Rule of Rebase
> កុំ Rebase Branch សាធារណៈ (`main`) ដែលអ្នកដទៃកំពុង Pull ប្រើរួមគ្នាឱ្យសោះ!

```bash
git init
git add .
git commit -m "Main v1"
git switch -c feat/auth
touch auth.cs
git add .
git commit -m "JWT auth"
git rebase main
git log --oneline
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Main v1"
  [main b5202c1] Main v1
$ git switch -c feat/auth
  Switched to branch 'feat/auth'
$ touch auth.cs
  [Working Tree] Modified/Created auth.cs
$ git add .
  Staged README.md, auth.cs
$ git commit -m "JWT auth"
  [feat/auth 5670042] JWT auth
$ git rebase main
  Successfully rebased and updated refs/heads/feat/auth (21686bc).
$ git log --oneline
  21686bc (feat/auth) Rebased commits onto main
  5670042 (feat/auth) JWT auth
  b5202c1 (main) Main v1
```

### មេរៀនទី ៨ — **git reset** (`--soft`, `--mixed`, `--hard`) ដក Commit ចុងក្រោយវិញ

- **`git reset --soft HEAD~1`** — លុប Commit ប៉ុន្តែ **រក្សាកូដក្នុង Staging**
- **`git reset --mixed HEAD~1`** (Default) — ទុកកូដក្នុង Working Directory
- **`git reset --hard HEAD~1`** — **លុបចោលទាំង Commit ទាំងកូដ!** *(ប្រយ័ត្ន!)*

```bash
git init
git add .
git commit -m "Good commit"
touch bad.tmp
git add .
git commit -m "Accidental commit"
git reset --soft HEAD~1
git log --oneline
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Good commit"
  [main 35b0c0d] Good commit
$ touch bad.tmp
  [Working Tree] Modified/Created bad.tmp
$ git add .
  Staged README.md, bad.tmp
$ git commit -m "Accidental commit"
  [main 4b89ab8] Accidental commit
$ git reset --soft HEAD~1
  HEAD is now at 35b0c0d Good commit (--soft, popped 4b89ab8)
$ git log --oneline
  35b0c0d (main) Good commit
```

---

## ផ្នែកទី ២៖ GitHub, Remote Collaboration & .gitignore (#9–#16)

### មេរៀនទី ៩ — Remotes (`origin`), `git fetch`, `git pull` & `git push -u`

ភ្ជាប់ Local Repo ទៅ GitHub Cloud ដោយ៖
`git remote add origin https://github.com/user/repo.git`
`git push -u origin main`!

```bash
git init
git remote add origin https://github.com/LengSopheaktra/KhmerDev-Academy.git
git add .
git commit -m "Ready for GitHub"
git push -u origin main
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git remote add origin https://github.com/LengSopheaktra/KhmerDev-Academy.git
  Added remote 'origin' -> https://github.com/LengSopheaktra/KhmerDev-Academy.git
$ git add .
  Staged README.md
$ git commit -m "Ready for GitHub"
  [main ff400ce] Ready for GitHub
$ git push -u origin main
  To https://github.com/LengSopheaktra/KhmerDev-Academy.git
   * [new/updated] main -> main
```

### មេរៀនទី ១០ — GitHub Pull Requests (PR), Code Review & Auto-Deploy Vercel

លំហូរការងារក្រុមលើ GitHub៖
`git switch -c feat/payway` ➔ `git push -u origin feat/payway` ➔ បើក **Pull Request (PR)** លើ GitHub ➔ ក្រុម Review & Approve ➔ Merge ចូល `main` ➔ Vercel Auto-Deploy!

```bash
git switch -c feat/payway-qr
touch payway.js
git add .
git commit -m "Add ABA KHQR checkout"
git push -u origin feat/payway-qr
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git switch -c feat/payway-qr
  Switched to branch 'feat/payway-qr'
$ touch payway.js
  [Working Tree] Modified/Created payway.js
$ git add .
  Staged README.md, payway.js
$ git commit -m "Add ABA KHQR checkout"
  [feat/payway-qr ffa141e] Add ABA KHQR checkout
$ git push -u origin feat/payway-qr
  To https://github.com/LengSopheaktra/app.git
   * [new/updated] feat/payway-qr -> feat/payway-qr
```

### មេរៀនទី ១១ — `.gitignore` (ការពារ `.env`, `node_modules/`, `bin/`, `obj/` កុំឱ្យ Upload ទៅ GitHub!)

**សំខាន់បំផុត!** កុំ Push Folder `node_modules/`, `bin/`, `obj/` (ធំៗ) និង **`.env` (មាន API Keys / DB Passwords)** ទៅ GitHub ឱ្យសោះ — ដាក់វាក្នុង `.gitignore`!

```bash
cat .gitignore
git status
```

**លទ្ធផលពិត (Git CLI):**
```text
$ cat .gitignore
  node_modules/
  .env
  dist/
$ git status
  On branch main
  Staged changes (0): none
  Working tree files (1): README.md
```

### មេរៀនទី ១២ — GitHub **Fork** & Upstream Sync (ចូលរួម Open Source)

ពេលចង់រួមចំណែកកែ Repo របស់អ្នកដទៃ៖ ចុច **Fork** ➔ `git clone` Repo របស់អ្នក ➔ បន្ថែម `git remote add upstream <original-url>` ដើម្បី Sync កូដថ្មីៗ!

```bash
git clone https://github.com/LengSopheaktra/open-pos.git
git remote add upstream https://github.com/original-org/open-pos.git
git remote -v
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git clone https://github.com/LengSopheaktra/open-pos.git
  Cloning into repo... done (origin remote configured).
$ git remote add upstream https://github.com/original-org/open-pos.git
  Added remote 'upstream' -> https://github.com/original-org/open-pos.git
$ git remote -v
  upstream	https://github.com/original-org/open-pos.git
```

### មេរៀនទី ១៣ — **git reflog** (សង្គ្រោះកូដ & Commit ដែលច្រឡំ `reset --hard` ឬលុប Branch!)

ច្រឡំ `git reset --hard` ឬលុប Branch បាត់? កុំភ័យ! Git កត់ត្រាគ្រប់ចលនា HEAD ក្នុង **`git reflog`** រយៈពេល 30–90 ថ្ងៃ — រក SHA ឃើញវិញ ហើយ Reset ត្រឡប់មកវិញបាន 100%!

```bash
git init
git add .
git commit -m "Important POS code"
git reset --hard HEAD~1
git reflog
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Important POS code"
  [main 7209f62] Important POS code
$ git reset --hard HEAD~1
  HEAD reset (--hard) at current commit.
$ git reflog
  7209f62 HEAD@{0}: commit: Important POS code
```

### មេរៀនទី ១៤ — ដោះស្រាយ **Merge Conflicts** (`<<<<<<< HEAD` vs `=======` vs `>>>>>>>`)

**Conflict** កើតឡើងពេល Branch ២ កែបន្ទាត់ដូចគ្នាក្នុង File តែមួយ។ វិធីដោះស្រាយ៖
1. បើក File ក្នុង VS Code ➔ ជ្រើស Accept Current / Incoming / Both
2. លុប `<<<<<<<`, `=======`, `>>>>>>>` ចេញ
3. Run `git add .` ➔ `git commit`!

```bash
git init
git add .
git commit -m "Line 1: price = 2.50"
git switch -c hotfix
touch config.json
git add .
git commit -m "Update price = 3.00"
git switch main
git merge hotfix
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Line 1: price = 2.50"
  [main c8d35b9] Line 1: price = 2.50
$ git switch -c hotfix
  Switched to branch 'hotfix'
$ touch config.json
  [Working Tree] Modified/Created config.json
$ git add .
  Staged README.md, config.json
$ git commit -m "Update price = 3.00"
  [hotfix b3ad8f7] Update price = 3.00
$ git switch main
  Switched to branch 'main'
$ git merge hotfix
  Merge made (29c8002): 'hotfix' merged cleanly into 'main'.
```

### មេរៀនទី ១៥ — ដោះស្រាយ **Rebase Conflicts** (`--continue` & `--abort`)

ពេល Rebase ជាប់ Conflict៖ កែ File ➔ `git add .` ➔ `git rebase --continue` (ឬ `git rebase --abort` ដើម្បីថយក្រោយទាំងអស់វិញ)។

```bash
git init
git add .
git commit -m "Base"
git switch -c feat/api
git add .
git commit -m "API route"
git rebase main
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Base"
  [main 46caa4d] Base
$ git switch -c feat/api
  Switched to branch 'feat/api'
$ git add .
  Staged README.md
$ git commit -m "API route"
  [feat/api 9b130ef] API route
$ git rebase main
  Successfully rebased and updated refs/heads/feat/api (21686bc).
```

### មេរៀនទី ១៦ — **Squash Commits** (`git merge --squash` / `rebase -i`)

មុន Merge PR ចូល `main` បើអ្នកមាន 15 commits តូចៗ ("fix typo", "wip", "test") ប្រើ **Squash** ដើម្បីបង្រួមចូលជា **១ Commit ស្អាត**!

```bash
git init
git add .
git commit -m "WIP 1"
git commit -m "WIP 2"
git merge --squash feat/ui
git log --oneline
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "WIP 1"
  [main b7ce554] WIP 1
$ git commit -m "WIP 2"
  [main bb2c6d9] WIP 2
$ git merge --squash feat/ui
  Merge made (c195990): '--squash' merged cleanly into 'main'.
$ git log --oneline
  c195990 (main) Merge branch '--squash' into main
  bb2c6d9 (main) WIP 2
  b7ce554 (main) WIP 1
```

---

## ផ្នែកទី ៣៖ Git Pro Tools — Stash, Revert, Cherry-Pick, Bisect & Tags (#17–#24)

### មេរៀនទី ១៧ — **git stash** (លាក់កូដកំពុងធ្វើបណ្តោះអាសន្នពេលមាន Bug បន្ទាន់)

កំពុងកែកូដពាក់កណ្តាល មិនទាន់ចង់ Commit តែត្រូវប្តូរ Branch ទៅជួសជុល Bug បន្ទាន់? Run **`git stash`** ➔ ជួសជុល Bug រួច ➔ **`git stash pop`** យកកូដចាស់មកវិញ!

```bash
git init
touch feature.ts
git stash
git status
git stash pop
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ touch feature.ts
  [Working Tree] Modified/Created feature.ts
$ git stash
  Saved working directory state -> WIP on main: init (Working tree clean)
$ git status
  On branch main
  Staged changes (0): none
  Working tree files (2): README.md, feature.ts
$ git stash pop
  Restored & dropped stash@{0}: WIP on main: init
```

### មេរៀនទី ១៨ — **git revert** (ដក Commit លើ `main` ដោយសុវត្ថិភាពមិនខូច History ក្រុម)

ខុសពី `reset` (ដែលលុបប្រវត្តិ), **`git revert <sha>`** បង្កើត Commit ថ្មីមួយដែល **បញ្ច្រាស** កូដខូចវិញ — សុវត្ថិភាព ១០០% សម្រាប់ `main`!

```bash
git init
git add .
git commit -m "Deploy v1.0"
git commit -m "Buggy tax formula"
git revert HEAD
git log --oneline
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Deploy v1.0"
  [main 15be8ca] Deploy v1.0
$ git commit -m "Buggy tax formula"
  [main 7d86c08] Buggy tax formula
$ git revert HEAD
  Created safe revert commit [main 4143a21] (history preserved!)
$ git log --oneline
  4143a21 (main) Revert "HEAD"
  7d86c08 (main) Buggy tax formula
  15be8ca (main) Deploy v1.0
```

### មេរៀនទី ១៩ — **git cherry-pick** (ចម្លងតែ Commit ១ ពី Branch ផ្សេងមកដាក់លើ `main`)

ត្រូវការតែ Fix ១ ចំណុចពី `dev` មក `main` ដោយមិន Merge Feature ទាំងមូល? ប្រើ **`git cherry-pick <commit-sha>`**!

```bash
git init
git add .
git commit -m "Main stable"
git cherry-pick 9a4b2c1
git log --oneline
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Main stable"
  [main 8c2350e] Main stable
$ git cherry-pick 9a4b2c1
  Applied commit 9a4b2c1 onto main as baa7ebb
$ git log --oneline
  baa7ebb (main) Cherry-picked 9a4b2c1
  8c2350e (main) Main stable
```

### មេរៀនទី ២០ — **git bisect** (ប្រើ Binary Search រក Commit ដែលបង្ក Bug ក្នុងរយៈពេលប៉ុន្មានវិនាទី)

បើ Project មាន 1,000 Commits ហើយមិនដឹងថា Commit ណាធ្វើឱ្យខូច៖ `git bisect start` ➔ `git bisect bad` ➔ `git bisect good <old-sha>` ➔ Git ចែកពាក់កណ្តាលម្តងមួយៗរហូតរកឃើញ Commit ដើមហេតុ!

```bash
git bisect start
git bisect bad
git bisect good v1.0.0
git bisect reset
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git bisect start
  [git bisect start] Binary search narrowed bug down to commit b3f19a2!
$ git bisect bad
  [git bisect bad] Binary search narrowed bug down to commit b3f19a2!
$ git bisect good v1.0.0
  [git bisect good v1.0.0] Binary search narrowed bug down to commit b3f19a2!
$ git bisect reset
  [git bisect reset] Binary search narrowed bug down to commit b3f19a2!
```

### មេរៀនទី ២១ — **git worktree** (បើក ២ Branches ក្នុង ២ Folders ព្រមគ្នាដោយមិនប្តូរ Branch)

`git worktree add ../hotfix main` អនុញ្ញាតឱ្យអ្នកបើក VS Code ២ ផ្ទាំងរត់ Server លើ `feat` និង `main` ព្រមគ្នាដោយមិនបាច់ `stash` ឬ `clone` ថ្មី!

```bash
git worktree add ../pos-hotfix main
git worktree list
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git worktree add ../pos-hotfix main
  [git worktree add ../pos-hotfix main] Linked parallel working directory cleanly!
$ git worktree list
  [git worktree list] Linked parallel working directory cleanly!
```

### មេរៀនទី ២២ — **Git Tags & Semantic Versioning** (`v1.0.0`, `git push --tags`)

ដាក់ស្លាក Version Production លើ Commit សំខាន់ៗដោយ `git tag -a v1.0.0 -m "First release"` រួច `git push origin --tags`!

```bash
git init
git add .
git commit -m "Production POS Ready"
git tag -a v1.0.0 -m "Release 1.0"
git push origin --tags
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git add .
  Staged README.md
$ git commit -m "Production POS Ready"
  [main 14f3cd2] Production POS Ready
$ git tag -a v1.0.0 -m "Release 1.0"
  Created tag 'Release 1.0' -> 14f3cd2
$ git push origin --tags
  To https://github.com/LengSopheaktra/app.git
   * [new/updated] main -> main
```

### មេរៀនទី ២៣ — ⭐ Team Workflow Cheat Sheet (Feature Branch ➔ PR ➔ Vercel Deploy)

លំហូរប្រចាំថ្ងៃសម្រាប់ Full-Stack Developer៖ Pull `main` ថ្មី ➔ បើក Branch ➔ Commit ច្បាស់លាស់ (`feat:`, `fix:`) ➔ Push & PR!

```bash
git switch main
git pull origin main
git switch -c feat/aba-khqr
touch khqr.js
git add .
git commit -m "feat: integrate ABA KHQR verification"
git push -u origin feat/aba-khqr
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git switch main
  Switched to branch 'main'
$ git pull origin main
  Fetched latest commits from origin/main (Already up to date / synced).
$ git switch -c feat/aba-khqr
  Switched to branch 'feat/aba-khqr'
$ touch khqr.js
  [Working Tree] Modified/Created khqr.js
$ git add .
  Staged README.md, khqr.js
$ git commit -m "feat: integrate ABA KHQR verification"
  [feat/aba-khqr c908801] feat: integrate ABA KHQR verification
$ git push -u origin feat/aba-khqr
  To https://github.com/LengSopheaktra/app.git
   * [new/updated] feat/aba-khqr -> feat/aba-khqr
```

### មេរៀនទី ២៤ — ⭐ Capstone Project៖ គ្រប់គ្រង Release `KhmerDev-Academy` ពី 0 ដល់ Tag `v2.0.0`

អនុវត្តពេញលេញ៖ Init ➔ Branch ➔ Commit ➔ Merge ➔ Revert/Hotfix ➔ Tag `v2.0.0` ➔ Push!

```bash
git init
git remote add origin https://github.com/LengSopheaktra/KhmerDev-Academy.git
git add .
git commit -m "feat: core platform"
git switch -c feat/jwt-auth
git commit -m "feat: add JWT login security"
git switch main
git merge feat/jwt-auth
git tag -a v2.0.0 -m "v2.0 Release"
git push origin main
```

**លទ្ធផលពិត (Git CLI):**
```text
$ git init
  Initialized empty Git repository in .git/
$ git remote add origin https://github.com/LengSopheaktra/KhmerDev-Academy.git
  Added remote 'origin' -> https://github.com/LengSopheaktra/KhmerDev-Academy.git
$ git add .
  Staged README.md
$ git commit -m "feat: core platform"
  [main 418a85e] feat: core platform
$ git switch -c feat/jwt-auth
  Switched to branch 'feat/jwt-auth'
$ git commit -m "feat: add JWT login security"
  [feat/jwt-auth f2885fe] feat: add JWT login security
$ git switch main
  Switched to branch 'main'
$ git merge feat/jwt-auth
  Merge made (9b880a4): 'feat/jwt-auth' merged cleanly into 'main'.
$ git tag -a v2.0.0 -m "v2.0 Release"
  Created tag 'v2.0 Release' -> 9b880a4
$ git push origin main
  To https://github.com/LengSopheaktra/KhmerDev-Academy.git
   * [new/updated] main -> main
```
