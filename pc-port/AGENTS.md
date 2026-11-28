# Project invariants

- Work only under this repository. Scratch, downloaded tools and decompilation belong in repository-root `work/`; build/cache files belong in `pc-port/.local/` or project-local bin/obj.
- The primary game is `prototype/装甲特战队.jar`. `装甲前线2.jar` is auxiliary; the user described its additions as cheat optimizations. Never switch priorities based on version numbers or archive entry counts.
- Same-name resource conflicts always select the primary. Track hashes and preserve alternatives. Fall back only when the logical name is absent after PAK expansion.
- Preserve pixel art: expose exact 2x/4x nearest-neighbor scaling, no bilinear filtering or smoothing. Keep game-world coordinates independent of zoom.
- Do not modify `prototype/` or `demo/`. Keep imported content reproducible; put user changes in `user-data/`.
- Core logic must have no Windows Forms or drawing dependency. Resource adapters must reject invalid input and unsafe archive paths.
- Gameplay must pass through TacticalCommand validation. AI, local UI, replay and network use the same engine; clients never submit HP/AP/RNG state. Separate player ownership from alliances.
- Treat `original-core-v1` as a partial port of the original mechanics. Keep unsupported area effects, skills, events and campaign inheritance explicit. Do not enable zero-stat or campaign-dependent deployments as standalone scenarios.
- Content packs use scoped IDs, explicit asset inheritance and pinned hashes. Never mutate match definitions at runtime. Bump TacticalBattle.Compatibility whenever simulation behavior changes.
- Preserve the main game's 48-bit Java RNG and operation order in verified formulas. Animation clocks and local material selection must not affect simulation state or match fingerprints.
- Label `pc-sandbox-v1` as new extension rules, never as restored original combat. Imported maps are not migrated campaigns; preserved bytes are not implemented event behavior.
- Validate meaningful changes with `scripts/check.ps1`; rendering changes additionally require `scripts/smoke.ps1`, `scripts/tactical-smoke.ps1` and image inspection. Keep the current report `outputs/第二阶段迁移与扩展.md` accurate; `分析与进度.md` retains the phase-1 audit.
