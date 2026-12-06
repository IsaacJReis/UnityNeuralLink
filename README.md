# Practical Report - Unity Laboratory
### STUDENT: ISAAC REIS
### PROFESSOR: MURILO BORATTO
### COURSE: ARTIFICIAL INTELLIGENCE
1. Pathfinding (The Houses Pathfinding)
What was done: The objective was to modify a system that allowed the user to manually choose a path between two houses, changing it so it automatically calculates the shortest path using the Breadth-First Search (BFS) algorithm.

How it was solved: The Node script already built a graph automatically (using Raycast to check which houses were neighbors, ignoring blockages). The main change was in the MapController and Pathfinder. We replaced the old logic with a pure BFS, which uses a Queue to explore the houses in layers. When the user clicks "From" and "To", the script calculates the shortest route, reconstructs the path using a dictionary of "parents", and draws the line on the map using the LineRenderer.

Result: The system shows the shortest path in green, avoiding the black obstacles, and displays the message: "Shortest path found: X streets away."

<img width="835" height="510" alt="Captura de tela 2026-12-06 122405" src="https://github.com/user-attachments/assets/05f640b3-bc70-4aa8-a223-cd3f318685b9" />



<img width="830" height="516" alt="Captura de tela 2026-12-06 122400" src="https://github.com/user-attachments/assets/ee9b31db-eb4e-4bb1-b859-5401ceff7ed2" />
