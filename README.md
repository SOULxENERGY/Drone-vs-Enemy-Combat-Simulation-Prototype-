🎮 Controls
W / S: Rotate the drone around its Transform.right axis.

(Note: This is technically "Pitch" according to Unity’s coordinate system, but in the script, it is mistakenly named "Roll.")

A / D: Rotate the drone around its Transform.forward axis.

(Note: This is technically "Roll" according to Unity’s coordinate system, but in the script, it is mistakenly named "Pitch.")

Mouse Move: Rotate the drone around its Transform.up axis (Yaw).

Spacebar: Fire a missile.

✨ Features
Physics-Based Drone Controller:
The drone’s motion is fully physics-driven. It uses its four rotors to generate thrust, and the thrust directly affects its movement.

Health System:
The drone has a health system that decreases when it is hit by enemy fire.

Enemy AI:
Enemies can patrol, shoot, and be destroyed.


🐛 Known Issues
Limited testing has been performed, so there may be undiscovered bugs.

When the drone collides with other rigidbodies, controls may appear unresponsive.

This is not actually a bug — the behavior occurs because the other rigidbody applies torque to the drone.





