# CharacterControllerSystem
This is a character system developed for a 3D platformer in Unity, designed to be reusable and extendable for other games.
The system is built around a state machine that controls the character’s behavior. The player can enter different states, such as idle, running, attacking, and swimming, with each state defining its possible transitions and managing its own logic.

Movement functionality is separated into different MonoBehaviours, including MovementController, ClimbingController, and SwimmingController. Each state interacts with the appropriate controller to handle its movement behavior.
