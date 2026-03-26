# Rubik's Cube Solver App

## Overview
This project is a Rubik’s Cube solving android application developed in Unity. It allows users to generate scrambled cube states and visualise a full solution in real time.

The project focuses on combining algorithmic problem solving with an interactive, mobile-friendly interface. The solver operates on a custom cube representation and produces efficient move sequences which are animated for the user.
---

## Demo

![Demo](Solver.gif)

---

## Features

- Real-time 3D cube visualisation
- Adjustable solve speed controls
- Scramble generation
- Mobile deployment (Android)

---

## How It Works

### Cube Representation
The cube is represented using structured data for corners and edges, tracking both position and orientation. This allows accurate simulation of all cube states.

### Solving Approach - Old Pochmann
The solver resolves the cube using a well known strategy, commonly used within human blindfolded solves:
- Each sticker is encoded with a letter to identify it
- Cube is analysed once at the start, with all moves generated at once
- Edge pieces are placed into the correct position 1 by 1
- Edge parity is detected and solved
- Corners are placed into their correct positions

More information on the solving algorithm can be found here:  
[Blind Solving Algorithms Guide](https://www.speedcubereview.com/blind-solving-algorithms.html)

### Move System
Moves are represented as discrete operations which can be:
- Applied to the cube state
- Stored as a sequence
- Simplified by combining consecutive moves on the same face

This reduces redundant moves and produces cleaner solutions.

---

## Technical Details

- Built in Unity using C#
- Custom cube state implementation (no external libraries)
- Coroutine-based animation system for smooth playback
- Move simplification system for optimisation
