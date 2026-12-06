# PeggleTemplate

**GAME 220: Core Principles Programming — SCAD**

A complete, working Peggle-like prototype. You are not building this game from scratch. You are going to **read** it, understand it, and then change how it behaves.

Think of it like an English class. Before you write, you learn to read.

---

## Before You Start

Install these in order. The order matters.

| Tool | Version | Notes |
|------|---------|-------|
| **Unity Hub** | Latest | Download from [unity.com/download](https://unity.com/download) |
| **Unity Editor** | **6000.6.0f1** | Install *through Unity Hub*. Other versions may break the project. |
| **Git LFS** | Latest | [git-lfs.com](https://git-lfs.com) — **install this BEFORE you clone** |
| **GitHub Desktop** | Latest | [desktop.github.com](https://desktop.github.com) |
| **VS Code** | Latest | [code.visualstudio.com](https://code.visualstudio.com) |
| **.NET SDK** | Latest | [dot.net](https://dot.net) — VS Code needs this to understand C# |

**Restart your computer after installing everything.** VS Code won't find the .NET SDK until you do.

> **Git LFS is not optional.** This project stores images, audio, and fonts through Git LFS. If you clone before installing it, those files arrive as small text placeholders instead of real assets, and the project will look broken. If that happens: install Git LFS, then run `git lfs pull`.

---

## Setup

### 1. Fork this repository

Click **Fork** at the top right of this page. This makes your own copy under your GitHub account. You will submit *your fork*, so don't skip this.

### 2. Clone your fork

In GitHub Desktop: **File → Clone Repository**, pick your fork, choose a local folder.

Avoid folders synced by OneDrive, Dropbox, or Google Drive. They fight with Unity and cause file-lock errors.

**Windows:** keep the project in a short path such as `C:\Peggle`, not deep inside `Downloads` or `Documents`. Unity's package cache has very long file paths, and Windows refuses paths over 260 characters. This matters most if you download the ZIP: extracting it inside Downloads nests the folder twice.

Or from a terminal:

```bash
git lfs install && git clone https://github.com/YOUR-USERNAME/PeggleTemplate.git
```

### 3. Open the project in Unity

1. Open **Unity Hub → Add → Add project from disk**
2. Select the folder you just cloned
3. Make sure the editor version reads **6000.6.0f1**, then open it

> **If Unity Hub offers to open or upgrade the project with a newer editor, say no.** Unity
> ships patch updates constantly, and Hub nudges you toward the newest one. This project is
> pinned to 6000.6.0f1 — the version installed on the lab machines. Upgrading makes your
> copy stop matching everyone else's, and it is not a change you can easily undo.

First open takes several minutes — Unity is importing and compiling everything. This is normal. Let it finish.

### 4. Connect Unity to VS Code

1. In Unity: **Edit → Preferences → External Tools**
2. Set **External Script Editor** to **Visual Studio Code**
3. Click **Regenerate project files**
4. Double-click any script in `Assets/Scripts/`. It opens in VS Code.
5. VS Code offers to install the recommended extensions — click **Install**. You get
   **Unity** (autocomplete and debugging) and **Google Antigravity** (your AI tutor).

**Test it:** in any script, type `transform.` — a list of suggestions should pop up. If it
doesn't, see *When Something Breaks* below.

To sign in to your AI tutor, follow **Before Week 1** in [STUDENT_GUIDE.md](STUDENT_GUIDE.md).

### 5. Open the game scene

On a fresh project, Unity opens it for you. If you still see an empty **Untitled** scene, go to `Assets/Scenes/` in the **Project** window and double-click **`Peggle_Prototype_01.unity`**.

If you see an empty scene with just a camera and a light, you opened `SampleScene` by mistake. Open the right one.

### 6. Press Play

You should see a grid of orange and blue pegs, a launcher at the top, and a bucket sliding along the bottom.

---

## How to Play

| Input | Action |
|-------|--------|
| **Move mouse** | Aim the launcher |
| **Left click** or **Space** | Launch a ball |

These are not hardcoded. Select the Launcher and look at its **Input Actions** in the
Inspector — you can rebind them without touching a script. See
[`Assets/Scripts/INPUT_SYSTEM.md`](Assets/Scripts/INPUT_SYSTEM.md).

**The rules:**
- You start with **10 balls**
- Hitting any peg scores points
- Hitting several pegs with one ball multiplies your score — the combo resets every shot
- Clear all **25 orange pegs** to win
- Land a ball in the moving bucket to get that ball back
- Run out of balls before clearing the orange pegs and it's game over

---

## What Now?

Read **[STUDENT_GUIDE.md](STUDENT_GUIDE.md)**. It walks you through the code week by week and tells you what to look for.

The short version of your assignment:

1. **Read** the scripts in `Assets/Scripts/`
2. **Annotate** them — the code is full of comments that ask questions. Answer them in your own comments.
3. **Modify** one behavior. Not a sprite. A *behavior*.
4. **Explain** what you changed and why it feels different to play
5. **Push** to your fork and submit the link

**Grading:** Annotation quality (25%) + Behavioral modification (35%) + Design justification (25%) + It runs (15%)

Swapping sprites and calling it done is worth 15% at best. The grade is in the reading.

---

## The Scripts

Each file has one job. You should be able to guess what's inside before you open it.

| File | Its one job |
|------|-------------|
| `GameManager.cs` | Game state, round flow, win and lose conditions |
| `BallLauncher.cs` | Aiming and launching input |
| `BallBehavior.cs` | What a ball does after it's launched |
| `PegBehavior.cs` | How one peg reacts to being hit |
| `BucketBehavior.cs` | The moving bucket at the bottom |
| `ScoreManager.cs` | Score and combo math |
| `UIController.cs` | Putting numbers on the screen |

---

## When Something Breaks

**DirectoryNotFoundException for a file under `Library\PackageCache` (Windows)** — The project path is too long. Close Unity, move the project folder to a short path such as `C:\Peggle`, and reopen it from Unity Hub.

**Missing or placeholder sprites** — Git LFS wasn't installed before cloning. Run `git lfs pull`.

**Bright magenta objects** — That's a shader that doesn't match the render pipeline. This
project uses the Universal Render Pipeline. Select the object, look at its Material, and
switch it to a URP shader.

**"The type or namespace name 'TMPro' could not be found"** — First, let Unity finish
importing, then **Assets → Reimport All**. That fixes the common case.

If it comes back, the problem is almost certainly *not* TextMeshPro. When Unity fails to
load its packages, TextMeshPro is simply one of the things that goes missing, and it is
the one that shows up in the error. Scroll to the very top of the Console and look for a
red **"Project has invalid dependencies"** message instead — that is the real error, and
it usually means your editor version doesn't match the one this project expects.

Do **not** delete the `Assets/TextMesh Pro/` folder. It is supposed to be there. Deleting
it breaks all the text in the game and fixes nothing.

**"The name 'Input' does not exist in the current context"** — You used the old input
system. This project uses the new one, on purpose. `Input.GetKeyDown(KeyCode.Space)`
becomes `someAction.WasPressedThisFrame()`. Read
[`Assets/Scripts/INPUT_SYSTEM.md`](Assets/Scripts/INPUT_SYSTEM.md). Most tutorials you
find online are still teaching the old way.

**Aiming or firing does nothing, and there's no error** — An Input Action that was never
enabled fails silently. Check `OnEnable()` in `BallLauncher.cs`, then check that the
action still has a binding in the Inspector.

**Console errors the moment you press Play** — Read the error. It names a file and a line number. Double-click it. That habit is most of this class.

**Nothing happens when you click** — Check that you're in `Peggle_Prototype_01`, not `SampleScene`.

**Unity won't open the project, or quits right after you open it** — Confirm the editor
version is **6000.6.0f1** in Unity Hub. If Hub shows a different version next to the
project, or warns that the project was made with another version, that's the problem.
Install 6000.6.0f1 from **Unity Hub → Installs → Install Editor → Archive** and open with
that. Don't let Hub upgrade the project to a newer editor.

**You pulled new changes and now things are broken** — Unity caches everything it imports
in a `Library/` folder that isn't part of the repository. After a big update that cache
can be stale. Close Unity, delete the `Library/` folder inside your project, and reopen.
Unity rebuilds it from scratch — takes a few minutes, and you lose nothing.

**Unity keeps switching to "Unity Version Control" or asking you to sign in to it** — This
project uses Git, not Unity's version control. Unity 6.6 turns it back on every launch
if the **Version Control** package is installed.
1. **Window → Package Manager**, find **Version Control**, click **Remove**
2. **Edit → Project Settings → Version Control**, set **Mode** to **Visible Meta Files**
3. Restart Unity. It should stay on Visible Meta Files.

**No autocomplete in VS Code, or red errors on scripts that work fine in Unity** — VS Code
can't find the .NET SDK. Make sure it's installed, then restart your computer. Still
broken? In Unity, **Edit → Preferences → External Tools → Regenerate project files**.

**AI tutor sign-in ends on "localhost refused to connect"** — Signing in from the VS Code
panel is broken right now. Sign in from PowerShell instead: see **Before Week 1** in
[STUDENT_GUIDE.md](STUDENT_GUIDE.md).

Still stuck? Bring the exact error text to class or office hours. "It doesn't work" is not an error message.

## AI disclosure

AI-Assisted Materials Disclosure: This project was developed by Tim Lindsey with AI assistance (Claude). All pedagogical decisions, course structure, and curricular framing are the instructor's own. AI was used to accelerate code and document drafting, formatting, and structural organization. Consistent with the Epistemic Stewardship Framework.

## License

The code in this project is MIT licensed. See [LICENSE](LICENSE).

Written guides and original art by Tim Lindsey are licensed [CC BY-NC-SA 4.0](LICENSE-docs). You can share and adapt them for non-commercial use, with credit, under the same license.

Third-party assets keep their own licenses.
