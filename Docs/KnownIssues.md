# Known Issues

No issues have been formally recorded yet.

## Issue Reporting Format

* Issue ID:
* Description:
* Platform:
* Reproduction steps:
* Expected behavior:
* Actual behavior:
* Severity:
* Status:

## NEX-001 — Intermittent Android performance degradation

* Platform: Android
* Severity: High when occurring
* Reproducibility: Unconfirmed
* Status: Monitoring### Milestone 01 Performance Validation



* Sustained 30 FPS and 60 FPS successfully achieved.
* No persistent performance degradation observed.
* Original lag issue could not be reproduced.
* Root cause remains unconfirmed.



* Status remains Monitoring.

### Description

Significant gameplay lag was observed during the initial
Android sandbox test despite minimal scene complexity.

### Retest Observations

The same Android build was tested again after an interval
without any changes to the project.

Gameplay was smooth, and the previously observed lag
could not be reproduced.

### Potential Causes

* Thermal throttling.
* Background application activity.
* USB connection or charging conditions.
* Device resource contention.

The actual cause remains unconfirmed.

### Planned Investigation

* Establish Android performance baseline.
* Measure FPS and frame times.
* Evaluate sustained gameplay performance.
* Investigate further if the issue reappears.

## NEX-002 — Mobile control ergonomics

* Platform: Android
* Severity: Low
* Status: Open

### Description

Mobile controls function correctly, but button placement
and sizes require ergonomic refinement.

### Planned Improvements

* Refine button sizes and positions.
* Evaluate dynamic joystick behavior.
* Evaluate alternative sprint controls.
* Design a combat-compatible control layout.
* Test across different screen sizes.

## NEX-003 — Steep slope traversal through jumping

* Platform: Character movement (observed during traversal testing)
* Severity: Low
* Status: Deferred

### Description

The player can ascend a 55-degree slope by jumping,
despite the CharacterController having a 45-degree
slope limit.

### Potential Improvements

* Slope-aware grounding.
* Steep-surface sliding.
* Jump restrictions on unwalkable surfaces.
* Character-specific traversal capabilities.

### Decision

Retain the current behavior during early prototyping.
Reevaluate when implementing actual world progression,
traversal abilities and restricted exploration areas.

## NEX-004 — Characters walking on air

- Platform: All
- Severity: High
- Status: Fixed
- Discovered: 2026-12-14
- Resolved: 2026-12-14

### Description

The player and enemies could walk beyond terrain
boundaries without falling.

### Root Cause

The vertical displacement assignment in CharacterMotor.Move()
was accidentally removed during knockback integration.

### Resolution

Restored the following statement before calling
CharacterController.Move():

displacement.y = verticalDisplacement;

### Verification

- Normal jumping and gravity restored.
- Characters fall when leaving terrain boundaries.
