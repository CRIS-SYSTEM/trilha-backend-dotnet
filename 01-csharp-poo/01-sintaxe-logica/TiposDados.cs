using System;


//Este programa demonstra como declarar, inicializar e exibir no console os principais tipos de dados básicos
//da linguagem C#. Ele abrange valores lógicos (bool), caracteres e códigos Unicode (char), números inteiros 
//de diferentes capacidades (byte, int, long), números decimais (float, double), cadeias de texto (String) 
//e o tipo genérico (Object), que aceita qualquer valor.
public class Class1
{
    public Class1()
    {

        bool completo = false;
        char genero = 'F';
        char letra = '\u0041';
        byte n1 = 126;
        int n2 = 1000;
        int n3 = 2147483647;
        long n4 = 2147483648L;
        float n5 = 4.5f;
        double n6 = 4.5;
        String nome = "Maria Green";
        Object obj1 = "Alex Brown";
        Object obj2 = 4.5f;
        Console.WriteLine(completo);
        Console.WriteLine(genero);
        Console.WriteLine(letra);
        Console.WriteLine(n1);
        Console.WriteLine(n2);
        Console.WriteLine(n3);
        Console.WriteLine(n4);
        Console.WriteLine(n5);
        Console.WriteLine(n6);
        Console.WriteLine(nome);
        Console.WriteLine(obj1);
        Console.WriteLine(obj2);



    }
}
