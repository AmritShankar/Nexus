
# Known Issues

No issues have been formally recorded yet.

## Issue Reporting Format

- Issue ID:
- Description:
- Platform:
- Reproduction steps:
- Expected behavior:
- Actual behavior:
- Severity:
- Status:

## NEX-001 — Intermittent Android performance degradation

- Platform: Android
- Severity: High when occurring
- Reproducibility: Unconfirmed
- Status: Monitoring

### Description

Significant gameplay lag was observed during the initial
Android sandbox test despite minimal scene complexity.

### Retest Observations

The same Android build was tested again after an interval
without any changes to the project.

Gameplay was smooth, and the previously observed lag
could not be reproduced.

### Potential Causes

- Thermal throttling.
- Background application activity.
- USB connection or charging conditions.
- Device resource contention.

The actual cause remains unconfirmed.

### Planned Investigation

- Establish Android performance baseline.
- Measure FPS and frame times.
- Evaluate sustained gameplay performance.
- Investigate further if the issue reappears.
## NEX-002 — Mobile control ergonomics

- Platform: Android
- Severity: Low
- Status: Open

### Description

Mobile controls function correctly, but button placement
and sizes require ergonomic refinement.

### Planned Improvements

- Refine button sizes and positions.
- Evaluate dynamic joystick behavior.
- Evaluate alternative sprint controls.
- Design a combat-compatible control layout.
- Test across different screen sizes.
