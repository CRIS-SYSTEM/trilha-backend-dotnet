Algoritmo "tempo_jogo_2"

Var
   hora_inicial, hora_final, duracao : inteiro

Inicio
       Escreva("Hora inicial: ")
       Leia(hora_inicial)
       Escreval("Hora final: ")
       Leia(hora_final)
       
       se hora_inicial < hora_final entao
       duracao <- hora_final - hora_inicial
       senao
            duracao <- 24 - hora_inicial + hora_final
       fimse
       
       Escreval("O JOGO DUROU: ",duracao, " HORA(S)")



Fimalgoritmo