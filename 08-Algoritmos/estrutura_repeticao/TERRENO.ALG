Algoritmo "terreno"
// Disciplina   : [Linguagem e Lógica de Programação] 
// Professor   : Antonio Carlos Nicolodi 

Var
    comprimento, largura : inteiro
    preco, area, valor : real
    

Inicio

         Escreval("Digite  a largura do terreno, ")
         Leia(largura)
         Escreval("digite o comprimento do terreno ")
         Leia(comprimento)
         Escreval("Digite o valor do metro quadrado ")
         Leia(valor)
         
         Area <- (largura * comprimento)
         preco <- (area * valor)
         
         Escreval("A área do terreno é de ",area:2:1, " metros ")
         Escreval()
         Escreval("O preço do terreno é de ",preco:5:2)

Fimalgoritmo