# Automating a Cooperative Agent using MPPI in Unity

## Disclaimer

This is a port of the project from the repository in Unity Cloud (where it was developed) so it can be shared using Github.

## Contributions
This was a project built on top of the Space Explorer VR game built by Andrew Tate.

Other contributors in incorporating MPPI into the game and preparing accompanying materials.
1. Andrew Tate
2. Austin Tackett (myself)
2. Alex Chistensen
3. Austin Kim

## Goal 

Incorporate Model Predictive Path Integral (MPPI) control into a real time VR game for generating a motion path that avoids collision. 
https://sites.gatech.edu/acds/mppi/,
https://arxiv.org/pdf/1509.01149 

The original works were designed for moving real physical robots in a dynamic environment, but we wanted to implement it in a dynamic game environment.

The algorithm works by sampling potential paths in a short time horizon, assigning scores to each path, and using the scores to update the path to take within that time horizon.

The simulation of each path had to be implemented on the GPU so each path can be sampled and tested in parallel to reach real time performance.

The whole game (including rendering) had to be performant enough to run on an Oculus Quest with a Snapdragon processor in realtime.

## Result

The MPPI algorithm was implemented for a cooperative agent that tracks the player and gives them the ability to reload their weapons so they can fight the enemy UFOS while they fly through space.

## Videos

### Video of the Agent's Navigation

https://github.com/user-attachments/assets/66a55c46-2a5c-40f6-8fd4-cda4acbddc94

Agent (spiky looking ball with glowing aura) navigates through planets to reach the goal position.

### Video of the Game

https://github.com/user-attachments/assets/193cc70b-af2d-4854-b354-3fae384707be
