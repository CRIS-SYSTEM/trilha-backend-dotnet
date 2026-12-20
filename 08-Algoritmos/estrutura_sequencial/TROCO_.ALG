Algoritmo "troco"

Var
    valorProduto, valorTotal, valorPago, valorTroco: real
    quantidadeProduto : inteiro

Inicio

      Escreva("Digite o valor unitario do produto: ")
      Leia(valorProduto)
      Escreva("Digite a quantidade comprada do produto: ")
      Leia(quantidadeProduto)
      Escreva("Digite o valor pago pela compra: ")
      Leia(valorPago)
      
      
       valorTotal <- quantidadeProduto * valorProduto
       valorTroco <- valorpago - valortotal
       
       Escreval("Valor total da compra: ", valorTotal:4:2)
       Escreval("Valor total da pago: ", valorpago:4:2)
       Escreval("Valor total do troco: ", valorTroco:4:2)
Fimalgoritmo