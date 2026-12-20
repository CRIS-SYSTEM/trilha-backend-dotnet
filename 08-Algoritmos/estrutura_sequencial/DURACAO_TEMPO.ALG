Algoritmo "duracao_tempo"


Var

    duracao, hora, minuto, segundo, resto: inteiro

Inicio

       escreva("Digite o tempo de duracao em segundos: ")
       Leia(duracao)
       
       hora <- duracao \ 3600
       resto <- duracao mod 3600
       minuto <- resto \ 60
       segundo <- resto mod 60
       
       Escreval(hora,":",minuto,":",segundo)


Fimalgoritmo