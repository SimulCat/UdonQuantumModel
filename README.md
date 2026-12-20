# VRChat Particle Demo

This repository contains assets and example scenes that demonstrate how to build and recreate the 2D particle simulations used in VRChat worlds published by K_Cat (KilkennyCat).


The repository currently contains one pre-configured scene: **BasicParticleDemo**.

## Technical notes:

Because VRChat world projects are limited by the tightly constrained U# programming environment, which does not allow GPU compute shaders that would simplify building these simulations, this project uses a related feature called a Custom Render Texture (CRT) together with purpose-written shaders to emulate wave and particle systems by shifting the computational load to the GPU.

One benefit of adopting the CRT approach is that each CRT's output buffer can link directly into the input textures of a purpose-written shader without copying data or passing it through the CPU. Another benefit is that, like a compute shader, the CRT can be run selectively and updated only when required, not every frame. The result is a highly efficient model that lets these simulations run at reasonable frame rates on mobile devices and standalone VR headsets. 

While these techniques provide an efficient computational path, each item in the computational chain is managed through properties on custom materials that must be individually configured and then updated at runtime, which leads to relatively complex configuration tasks and runtime code that often needs to update settings across a collection of materials each time a setting is modified in the UI.
 
## Prerequisite

Begin with a new VRChat world project (Unity 2022 or Unity 6) preferably with TextMeshPro (just the essentials) installed for the demo scene's user interfaces in the demonstrations to work.

## Usage

With the base project established, clone the repository, then copy its contents into the Assets folder.

Once the new assets are imported, the demo scene(s) (more to add later) should be available:
### BasicParticleDemo: 
![Simulated Double Slit Pattern](https://github.com/SimulCat/simulcat.github.io/blob/main/particledemo/VRCparticleblue.gif)
This simulation comprises two overlaid quantum scattering simulations generated from the same quantum scattering model.
  1. A particle scattering simulation that operates in two modes: pulsed and continuous.
  2. A probability density overlay.
