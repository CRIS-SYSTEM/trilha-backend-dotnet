Algoritmo "crescente_decrescente_01"


Var

   x, y: real


Inicio

   Escreval("Digite o valor do 1º número: ")
   Leia(x)
   Escreval("Digite o valor do 2º número: ")
   Leia(y)

   Enquanto (x <> y) faca

      se x > y entao
         Escreval("DECRESCENTE")
      senao
         Escreval("CRESCENTE")
      fimse

      Escreval("Digite o valor do 1º número: ")
      Leia(x)
      Escreval("Digite o valor do 2º número: ")
      Leia(y)

   Fimenquanto

   Escreval("Os dígitos são iguais!")

Fimalgoritmo