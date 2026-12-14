Algoritmo "validacao_de_nota"



Var

   A1, A2, Media: real

Inicio

          Escreval("Digite a 1° nota: ")
          Leia(A1)
          
          enquanto (A1 < 0) ou (A1 > 10) faca
                Escreval("Nota Inválida!")
                Escreval("Digite a 1° nota: ")
                Leia(A1)
          fimenquanto
          
          Escreval("Digite a 2° nota: ")
          Leia(A2)
          
          enquanto (A2 < 0) ou (A2 > 10) faca
                Escreval("Nota Inválida!")
                Escreval("Digite a 2° nota: ")
                Leia(A2)
          fimenquanto
          
          Media <- (A1 + A2) / 2.0
          
          Escreva("MÉDIA = ", Media)




Fimalgoritmo
