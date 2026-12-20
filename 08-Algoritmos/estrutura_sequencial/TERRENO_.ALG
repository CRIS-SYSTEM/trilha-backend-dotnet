Algoritmo "terreno_"

Var
    l, c, p, area, precoTerreno: real

Inicio

       Escreval("Digite a largura do terreno: ")
       Leia(l)
       Escreval("Digite o comprimento do terreno: ")
       Leia(c)
       Escreval("Digite o preço do metro quadrado: ")
       Leia(p)
       
       area <- l * c
       precoTerreno <- area * p
       
       Escreval("Area do terreno: ", area)
       Escreval("Preço do terreno: ", precoTerreno:4:2)


Fimalgoritmo