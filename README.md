# Redes Neurais Artificiais (Color Picking)
### STUDENT:  ISAAC REIS
### PROFESSOR:  MURILO BORATTO
### COURSE:   ARTIFICIAL INTELLIGENCE


O que foi feito: Implementamos uma Rede Neural no Unity que aprende qual cor de texto (preto ou branco) é mais fácil de ler em fundos de cores aleatórias.

Como funciona:

a) Como a Rede Neural seleciona a cor? Ela recebe os valores RGB do fundo como entrada. Durante a interação, o usuário clica na cor que acha mais legível (preto ou branco). A rede treina com esses dados e, após 10 tentativas, passa a prever e mostrar automaticamente qual cor é a melhor escolha para o fundo gerado.

b) Treinamento e Uso: O treinamento ocorre enquanto o usuário interage (Feedback). A rede ajusta os pesos internos para minimizar o erro. Após treinada (trained = true), a rede apenas calcula (Compute) a resposta para novas cores, exibindo o ponteiro na cor escolhida.

c) Variação do Código: Uma variação possível seria usar a Rede Neural para prever a dificuldade de um nível de jogo baseado no tempo de reação do jogador e na quantidade de inimigos na tela.

Resultado: A rede foi capaz de aprender e prever a cor de maior contraste após poucas iterações.
