# Artificial Neural Networks (Color Picking)

### STUDENT: ISAAC REIS

### PROFESSOR: MURILO BORATTO

### COURSE: ARTIFICIAL INTELLIGENCE


What was done: We implemented a Neural Network in Unity that learns which text color (black or white) is easier to read on random background colors.

How it works:

a) How does the Neural Network select the "easiest color to read"? It receives the RGB values of the background as input. During interaction, the user clicks on the color they find more legible (black or white). The network trains with this data and, after 10 attempts, starts predicting and automatically showing which color is the best choice for the generated background.

b) Training and Use: Training occurs while the user interacts (Feedback). The network adjusts its internal weights to minimize the error. Once trained (trained = true), the network just calculates (Compute) the response for new colors, displaying the pointer on the chosen color.

c) Code Variation: A possible variation would be to use the Neural Network to predict the difficulty of a game level based on the player's reaction time and the number of enemies on the screen.

Result: The network was able to learn and predict the highest contrast color after just a few iterations.

<img width="830" height="516" alt="Captura de tela 2026-12-06 122400" src="https://github.com/user-attachments/assets/842298c4-ec79-4047-8f1b-e4f373a529f6" />


<img width="835" height="510" alt="Captura de tela 2026-12-06 122405" src="https://github.com/user-attachments/assets/92dc57a6-a5d9-4f40-8d3a-90264838ccff" />

  
