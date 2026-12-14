Algoritmo "temperatura"

Var
    C, F : real
    unidade : caractere


Inicio

        Escreva("Voce vai digitar a temperatura em qual escala (C/F) ? ")
        Leia(unidade)

          se unidade = "F" entao
            escreva ("Digite a temperatura em Fahrenheit:  ")
            Leia(f)
            C <- 5 / 9 *(F - 32)
            escreval("Temperatura equivalente em celsius: ", C:4:2)
          senao
             escreva("Digite a temperatura em celsius:  ")
             Leia(c)
             F <-  9 * c / 5 + 32
             escreval("Temperatura equivalente em Fahrenheit: ", F:4:2)
             
          fimse
          
          
Fimalgoritmo