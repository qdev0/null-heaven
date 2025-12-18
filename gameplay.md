# Grav Combat Core – Design + Implementation Plan

## 0. High-Level Fantasy (Mechanics-Only Version)

- You control a **single main core** (the “player body”) that floats anywhere on screen.
- **Objects** spawn at the edges and drift inward under gravity.
- The main core:
  - Attracts objects physically.
  - Emits periodic **gravity pulses** that damage / shred nearby objects.
  - Must hover over dropped **light pieces** to collect them.
- Over time, you unlock:
  - **Copies** of the core that behave like autonomous grav cores.
  - Stronger gravity, faster pulses, better light collection, etc.
- A session is limited by **Causality**:
  - A resource that drains over time and when you deal damage.
  - Upgrades manage, delay, or twist this drain.

Everything below is about how to implement this step by step, no code.

---

## 1. Entities and Data Model

### 1.1 Main Core (Player Body)

**Stored data:**

- Position, velocity.
- Mass / grav_strength.
- Pulse radius.
- Pulse interval (seconds).
- Pulse damage.
- Light collection radius.
- Causality efficiency (how much causality is spent per damage).

**Behavior:**

- Floaty movement via input:
  - Input accelerates the main core, not instant teleport.
- Is affected by:
  - Global gravity toward center (weak).
  - Drag / friction so it doesn’t drift forever.
- Attracts nearby objects:
  - Pull force falls off with distance and scales with mass.
- Emits periodic pulses:
  - Every `pulse_interval` seconds:
    - Find nearby objects within `pulse_radius`.
    - Apply damage and optional knockback.

**Important rule:**

- Only this main core responds to player input.
- Copies never listen to input.

---

### 1.2 Copies (Autonomous Grav Cores)

**Stored data:**

- Position, velocity.
- Mass / grav_strength (usually lower than main).
- Pulse radius, interval, damage.
- Movement behavior pattern.

**Behavior:**

- Movement is **autonomous**:
  - Example behaviors:
    - Orbit around main core at some radius.
    - Wander randomly within the arena while still pulled by global gravity.
- Attract objects just like the main core, but slightly weaker.
- Emit pulses like the main core but with their own cooldowns.
- Can collect light pieces if they overlap them (optional design choice).
- Do NOT consume or manipulate player input; they just react to forces.

**Design note:**

- Core logic for gravity + pulses should be shared between main core and copies, with:
  - A flag like `is_main` only affecting input and possibly some multipliers.

---

### 1.3 Objects (Targets / Enemies)

**Stored data:**

- Position, velocity.
- Mass (affects how much they’re pulled).
- Base inward drift speed.
- Health.
- Light yield on death.
- Causality damage weight (how much causality is consumed when you hurt/kill them).

**Behavior:**

- Spawn at screen edges with:
  - Initial position just outside the visible area.
  - Initial velocity roughly toward the arena center.
- Every simulation step:
  - Pulled by:
    - Global center gravity.
    - Main core and all copies.
- When hit by a pulse:
  - Lose health.
  - Optional knockback or orbit deflection.
- On death:
  - Spawn light pieces.
  - Trigger causality cost / reward effects.

---

### 1.4 Light Pieces

**Stored data:**

- Position, velocity (small drift or static).
- Amount of light value.

**Behavior:**

- Spawn at object death location.
- Optionally lightly pulled by nearby cores.
- Collected when:
  - Main core (and optionally copies) come within a small radius.
- On collection:
  - Increase global **Light** resource.
  - Optional tiny screen flash or pulse to reinforce feedback.

---

### 1.5 Global Systems

#### Global Gravity Well

- Center of the screen defined as world origin or a fixed point.
- Applies a weak attractive force to:
  - Main core
  - Copies
  - Objects
- Tuned so that:
  - Objects naturally move inward.
  - Player can still move freely anywhere.

#### Causality

- Session-wide resource:
  - `CausalityCurrent`
  - `CausalityMax`
- Drains in two main ways:
  - Constant drain per second (baseline reality-breaking cost).
  - Extra drain per damage dealt or per object killed.
- Upgrades modify:
  - Drain rate (e.g., -X% drain per second).
  - Damage efficiency (less causality per damage).
  - Max causality (longer session).
  - Maybe partial regen from specific events.

**End condition for session:**

- When `CausalityCurrent` reaches 0:
  - Session ends or transitions to a summary / meta-upgrade screen.

---

## 2. Simulation Design for Gravity and Pulses

### 2.1 Force Calculation Approach

You need a system that scales to multiple cores and many objects without melting CPU.

**For each object:**

1. Start with base inward velocity (toward center).
2. Add force from global center well.
3. For each core (main + copies):
   - If distance < core’s influence radius:
     - Add attraction force toward that core.

**For each core:**

- Apply:
  - Global center gravity.
  - Drag/friction to prevent infinite acceleration.

**Optimization-ready:**

- Core list is small (1 + small number of copies).
- Objects list can be large but each object only loops over cores (small N), not all objects → O(objects * cores) which is manageable.

---

### 2.2 Pulse Timing

Each core has an internal timer:

- `pulse_timer += delta`
- When `pulse_timer >= pulse_interval`:
  - Trigger pulse:
    - Find objects within `pulse_radius`.
    - Apply damage and knockback.
    - Increase causality drain accordingly.
  - Reset `pulse_timer`.

This is easily extended for:

- Pulse upgrades (shorter interval, bigger radius, higher damage).
- Special pulse types (slows, stuns, extra light drops).

---

## 3. Causality System – First Pass

### 3.1 Basic Rules

At session start:

- `CausalityCurrent = CausalityMax`.

Per second:

- Subtract `causality_drain_per_second`.

Per damage event:

- Every time a core deals damage:
  - Compute `damage_cost = damage_amount * causality_per_damage`.
  - Subtract from `CausalityCurrent`.

### 3.2 Upgrades (future but planned)

Keep the design open for later:

- **Causality Efficiency:**
  - Reduce `causality_per_damage` for main core and/or copies.
- **Causality Stabilizers:**
  - Reduce constant drain per second.
- **Temporal Buffers:**
  - When you collect light, temporarily stop causality drain for a short time.
- **Overflow:**
  - Past a certain light threshold, some fraction of light reinforces causality instead of only powering upgrades.

---

## 4. Implementation Roadmap (No Code, Just Steps)

### Milestone 1 – Free-Floating Main Core

1. Implement main core entity:
   - Position + velocity.
   - Floaty input-based movement (no gravity yet).
2. Camera / screen bounds:
   - Keep core within screen using clamping.

Goal: moving around feels responsive but slightly floaty.

---

### Milestone 2 – Global Gravity Well

1. Define global center point.
2. Apply weak attractive force from center to:
   - Main core.
3. Add friction so core stabilizes into drift, not runaway speed.

Goal: you feel like you’re in a subtle invisible well, not in free space.

---

### Milestone 3 – Object Spawning and Gravity

1. Implement object spawner:
   - Spawn objects at random edges at intervals.
2. Give objects:
   - Initial inward velocity.
   - Force from global well.
   - Attraction from main core.
3. Tune:
   - Pull strength so objects noticeably curve toward you if you pass near.

Goal: you can “fish” objects towards you by passing nearby.

---

### Milestone 4 – Pulses and Damage

1. Add a pulse system to main core:
   - Internal timer with simple cooldown.
2. When pulse triggers:
   - Damage objects in a radius.
   - Apply slight knockback.
3. Add a quick visual cue:
   - Flash or expansion of lens radius when pulse happens.

Goal: hovering near a cluster and waiting for the pulse feels satisfying.

---

### Milestone 5 – Light Pieces and Collection

1. When an object dies:
   - Spawn 1–N light pieces at its position.
2. Light piece behavior:
   - Static or small drift.
   - Maybe slight pull toward the closest core.
3. Main core collection:
   - On overlap, increment global light resource.
   - UI: minimal counter showing current light.

Goal: you deliberately hover over debris fields to vacuum up rewards.

---

### Milestone 6 – Causality Timer (Session Limit)

1. Add causality resource:
   - Max & current.
2. Drain over time:
   - Constant per-second drain.
3. Drain on damage:
   - Subtract per-damage-cost when pulses hit.
4. Add UI:
   - Simple bar or number decreasing over time.
5. End-of-session:
   - When `CausalityCurrent <= 0`, freeze objects and show “Run Over” screen.

Goal: you feel pressure to use power efficiently, not just spam pulses.

---

### Milestone 7 – First Copy Core

1. Create a second core entity type (copy):
   - Same gravity + pulse logic, different parameters.
2. Movement behavior:
   - Orbit main core or wander within a radius.
   - Does NOT listen to input; only forces & its behavior script.
3. Attraction:
   - Objects are pulled by:
     - Global center well.
     - Main core.
     - All copies.
4. Unlock:
   - When light reaches some threshold, spawn first copy.

Goal: you see multiple cores bending paths and pulsing, but you still only directly control one.

---

### Milestone 8 – First Simple Upgrade Hooks

Without building a full UI tree yet, expose a few parameters to be changed by light:

- Pulse interval.
- Pulse radius.
- Causality efficiency.
- Number of copies (up to 2–3).

This prepares the system for the later “automation black hole” screen without overcomplicating right now.

---

## 5. Design Guardrails (Specific to This Gravity System)

- Main core:
  - Only entity tied to input.
  - Always feels slightly heavier / more central than copies.
- Copies:
  - Share gravity & pulse logic, but:
    - Lower mass or smaller radii to avoid total chaos.
  - Movement is **behavior-driven**, never input-driven.
- Forces:
  - Use relatively short influence radii to avoid global chaos.
  - Prefer soft curves (not 1/r² singularities) to keep paths readable.
- Causality:
  - Constant drain is always present.
  - Damage-based drain is bigger component; encourages smart positioning and pulse timing.

Once this skeleton is in place and feeling good, you can safely skin it with any theme (god fragments, abstraction layers, etc.) without redesigning the underlying systems.
