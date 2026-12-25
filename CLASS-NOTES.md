# Class notes: ProjectMental2030

This is the running log of lessons. Read it at the start of every session, and add an entry after every lesson. It's the record of what has been learned and what needs revisiting.

**Current milestone:** First-person character controller (walk, sprint, attack placeholder, mouse look, collision).

## Open decisions

- [ ] Input system: Unity's new Input System (recommended, handles keyboard, mouse, and gamepad) or the legacy Input Manager. Owner to decide.
- [x] Unity version: 6000.3.5f2 (from `ProjectSettings/ProjectVersion.txt`). Installed on ORONIUSLAPTOP.
- [ ] Unity's External Script Editor set to Visual Studio 2026? Owner to check in Edit > Preferences > External Tools.
- [ ] Uncommitted work in the repo (`Assets/Scripts/PlayerCam.cs`, `SampleScene.unity`, `.idea/`, `ProjectSettings/SceneTemplateSettings.json`). At session 1, `git status` was clean, and these files are already tracked and committed. Owner to check GitHub Desktop's Changes tab and update this item.

## Revisit list

Concepts the owner should review again before moving on. Remove an item once the owner explains it back correctly.

- Merge conflicts vs automatic merges (Lesson 0). Owner needed a worked example. Explain back without a hint before removing.

## Lesson log

Copy this template for each lesson:

```
### Lesson N: Title
**Date:**
**Computer:**
**Covered:** The concept(s) and why they matter for the controller.
**Built:** What the owner wrote, and where (file names).
**Explained back:** Yes / Partly / No, and what was missing.
**Still unclear:**
**Revisit:**
**Next step:**
```

---

### Lesson 0: Setup
**Date:** 2026-12-25
**Computer:** ORONIUSLAPTOP
**Status:** Complete. Setup confirmed, External Script Editor set, Git explained (merge conflicts moved to the revisit list).
**Covered:** Installed tools: Unity 6000.3.5f2 (via Unity Hub), Visual Studio Community 2026, GitHub Desktop, and Git. Git basics: commit saves a snapshot in the history on this computer. Push sends commits to GitHub. Pull brings in other computers' commits, so pull before starting work. Git merges automatically when two people change different parts of a file. A merge conflict happens when both change the same part, and a person must choose.
**Built:** Nothing in code. No game files changed.
**Explained back:** Partly. Commit, push, and pull were right after hints. Merge conflicts needed a worked example. The owner first answered "I don't know," then got both merge cases right.
**Still unclear:** Merge conflicts in a real file, not just the paragraph example.
**Revisit:** Merge conflicts vs automatic merges. The habit of pulling before you start work.
**Next step:** None. Lesson 0 is complete.

---

### Lesson 1: GameObjects and components
**Date:** 2026-12-25
**Computer:** ORONIUSLAPTOP
**Status:** In progress.
**Covered:** Everything in a scene is a GameObject. Components add behavior to a GameObject: Transform (position, rotation, scale), Camera, CharacterController, and your own scripts. The Inspector shows a selected GameObject's components.
**Built:** Not yet.
**Explained back:** Not yet.
**Still unclear:** Not yet.
**Revisit:** None yet.
**Next step:** Owner looks at the player in SampleScene: which GameObjects are in the Hierarchy, and which components the player has in the Inspector. Then the owner explains it back.
