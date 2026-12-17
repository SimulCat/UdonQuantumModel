# VRChat Wave/Particle Demo

This repository contains assets and example scenes that demonstrate how to build and recreate the 2D particle simulations used in VRChat worlds published by K_Cat (KilkennyCat).

The repository currently contains one pre-configured scene: **BasicParticleDemo**.

## Technical notes:
Because GPU compute shaders are not permitted in VRChat world projects, the assets here were built using a related component called a Custom Render Texture (CRT).
This technique lets numerical solutions run on the GPU. The output is passed directly to rendering shaders as a render texture without requiring data to pass through the CPU. From there, custom fragment or surface shaders can then display the output.

Another benefit is that, like a compute shader, the CRT can be run selectively, updating only when required, not every frame. This results in a very efficient model that allows these simulations to run on mobile devices and standalone VR headsets. 

## Prerequisite

Begin with a new VRChat world project (Unity 2022 or Unity 6) note you may need to add TextMeshPro (just the essentials), as this is used in the demo user interface.

## Usage

With the base project established, clone the repository, then copy its contents into the Assets folder.

Once the new assets are imported, the demo scene(s) (more to add later) should be available:
### BasicParticleDemo: 
![Simulated Double Slit Pattern](https://github.com/SimulCat/simulcat.github.io/blob/main/particledemo/VRCparticleblue.gif)
This simulation comprises two overlaid quantum scattering simulations generated from the same quantum scattering model.
  1. A particle scattering simulation that operates in two modes, pulsed and continuous.
  2. A probability density overlay.
