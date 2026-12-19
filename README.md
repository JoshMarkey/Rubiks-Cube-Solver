# Rubik's Cube Solver

An interactive Rubik's Cube solver developed in Unity for Android.
The application uses Kociemba's two-phase algorithm to generate
solutions and visualise each move in real time.

![Solver Demo](Solver.gif)

## Features

- Real-time 3D cube visualisation
- Random cube scrambling
- Two-phase solving algorithm
- Precomputed move and pruning tables
- Adjustable playback speed and pausing
- Solution progress tracking

## Implementation

The cube is represented using a custom data structure which tracks
the position and orientation of each corner and edge independently
of the visual representation in Unity.

The solver uses Kociemba's two-phase algorithm, splitting the
solving process into two separate search problems. Both phases use
iterative deepening search alongside precomputed move and pruning
tables to reduce the number of states explored.

The resulting sequence of moves is passed to a separate animation
system.

## Performance

The solver was tested against 100 cubes, each scrambled using
25 randomly selected moves.

| Metric | Result |
| --- | --- |
| Successful solves | 100/100 |
| Average solving time | 39.35 ms |
| Maximum solving time | 266.08 ms |
| Average solution length | 22.98 moves |
| Maximum solution length | 25 moves |

Benchmark timings exclude lookup table generation and animation.

## Technologies

- C#
- Unity
- Android

## Project Page

[Portfolio](https://joshmarkey.github.io/projects/rubiks-cube.html)