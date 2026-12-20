Algoritmo "idadeMedia_"

Var
   idade1, idade2, media: real
   nome1, nome2: caractere

Inicio
   Escreva("Digite o nome e idade da primeira pessoa: ")
   Leia(nome1)
   Leia(idade1)
   Escreva("Digite o nome e idade da segunda pessoa: ")
   Leia(nome2)
   Leia(idade2)

   media <- (idade1 + idade2) / 2

   Escreval("A idade média de" , nome1 , " e " , nome2 , " é de " , media:2:1 , "anos")

Fimalgoritmo

